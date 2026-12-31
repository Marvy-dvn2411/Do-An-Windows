using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Controls;

public partial class UcReports : UserControl
{
    private readonly AppSessionManager? _session;
    private DashboardSummaryDto _data = new();

    public UcReports()
    {
        InitializeComponent();
    }

    public UcReports(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcReports_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvSubjects, readOnly: true);
        UiTheme.StyleDataGridView(dgvProctors, readOnly: true);

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var catalog = _session.GetService<ICatalogService>();

            var periods = new List<ExamPeriodDto> { new() { Id = 0, PeriodCode = "ALL", PeriodName = "Tất cả kỳ thi", AcademicYear = "Tất cả" } };
            periods.AddRange(await scheduling.GetPeriodsAsync());
            cboPeriod.DataSource = periods;
            cboPeriod.DisplayMember = nameof(ExamPeriodDto.DisplayName);
            cboPeriod.ValueMember = nameof(ExamPeriodDto.Id);

            var subjects = new List<SubjectDto> { new() { Id = 0, SubjectName = "-- Tất cả môn học --" } };
            subjects.AddRange(await catalog.GetSubjectsAsync());
            cboSubject.DataSource = subjects;
            cboSubject.DisplayMember = nameof(SubjectDto.SubjectName);
            cboSubject.ValueMember = nameof(SubjectDto.Id);

            var classes = new List<StudentClassDto> { new() { Id = 0, ClassName = "-- Tất cả lớp --" } };
            classes.AddRange(await catalog.GetClassesAsync());
            cboClass.DataSource = classes;
            cboClass.DisplayMember = nameof(StudentClassDto.ClassName);
            cboClass.ValueMember = nameof(StudentClassDto.Id);

            await LoadReportAsync();
        });
    }

    private ReportFilterDto BuildFilter() => new()
    {
        ExamPeriodId = cboPeriod.SelectedValue is int p && p > 0 ? p : null,
        SubjectId = cboSubject.SelectedValue is int s && s > 0 ? s : null,
        ClassId = cboClass.SelectedValue is int c && c > 0 ? c : null
    };

    private async Task LoadReportAsync()
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var stats = _session.GetService<IStatisticsService>();
            _data = await stats.GetDashboardSummaryAsync(BuildFilter());

            dgvSubjects.DataSource = _data.SubjectPassRates.Select(x => new
            {
                x.SubjectCode,
                x.SubjectName,
                x.TotalStudents,
                x.GradedCount,
                x.PassedCount,
                x.FailedCount,
                x.AbsentOrSuspendedCount,
                x.AverageScore,
                TyLeDau = $"{x.PassRatePercent:0.##}%"
            }).ToList();

            if (dgvSubjects.Columns.Count > 0)
            {
                dgvSubjects.Columns["SubjectCode"]!.HeaderText = "Mã môn";
                dgvSubjects.Columns["SubjectName"]!.HeaderText = "Tên môn học";
                dgvSubjects.Columns["TotalStudents"]!.HeaderText = "Tổng SV";
                dgvSubjects.Columns["GradedCount"]!.HeaderText = "Đã chấm";
                dgvSubjects.Columns["PassedCount"]!.HeaderText = "Đậu";
                dgvSubjects.Columns["FailedCount"]!.HeaderText = "Rớt";
                dgvSubjects.Columns["AbsentOrSuspendedCount"]!.HeaderText = "Vắng/Đình chỉ";
                dgvSubjects.Columns["AverageScore"]!.HeaderText = "Điểm TB";
                dgvSubjects.Columns["TyLeDau"]!.HeaderText = "Tỷ lệ Đậu";
            }

            dgvProctors.DataSource = _data.ProctorWorkloads.Select(p => new
            {
                p.LecturerCode,
                p.FullName,
                p.Department,
                p.Proctor1Count,
                p.Proctor2Count,
                p.TotalSessions
            }).ToList();

            if (dgvProctors.Columns.Count > 0)
            {
                dgvProctors.Columns["LecturerCode"]!.HeaderText = "Mã GV";
                dgvProctors.Columns["FullName"]!.HeaderText = "Giảng viên / Giám thị";
                dgvProctors.Columns["Department"]!.HeaderText = "Khoa / Bộ môn";
                dgvProctors.Columns["Proctor1Count"]!.HeaderText = "Ca Giám thị 1";
                dgvProctors.Columns["Proctor2Count"]!.HeaderText = "Ca Giám thị 2";
                dgvProctors.Columns["TotalSessions"]!.HeaderText = "Tổng số ca coi thi";
            }

            pnlBarChart.Invalidate();
            pnlPieChart.Invalidate();
        });
    }

    private async void btnRunReport_Click(object sender, EventArgs e) => await LoadReportAsync();

    private async void btnExportExcel_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"BaoCaoThongKe_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var export = _session.GetService<IExportService>();
            var res = await export.ExportStatisticsToExcelAsync(BuildFilter(), sfd.FileName);
            if (res.Success) UiHelper.ShowInfo(res.Message);
            else UiHelper.ShowError(res.Message);
        });
    }

    private void pnlBarChart_Paint(object sender, PaintEventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        Color[] palette =
        {
            Color.FromArgb(220, 38, 38),
            Color.FromArgb(245, 158, 11),
            Color.FromArgb(59, 130, 246),
            Color.FromArgb(14, 165, 233),
            Color.FromArgb(16, 185, 129),
            Color.FromArgb(5, 150, 105)
        };
        var items = _data.ScoreDistribution
            .Select((b, idx) => new ChartItem(b.RangeLabel, b.Count, palette[idx % palette.Length]))
            .ToList();
        ChartRenderer.DrawBarChart(e.Graphics, pnlBarChart.ClientRectangle, "Phổ điểm theo bộ lọc", items);
    }

    private void pnlPieChart_Paint(object sender, PaintEventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        var items = new List<ChartItem>
        {
            new("Đậu", _data.TotalPassedEntries, UiTheme.Success),
            new("Rớt", Math.Max(0, _data.TotalFailedEntries - _data.TotalAbsentOrSuspended), UiTheme.Warning),
            new("Vắng / Đình chỉ", _data.TotalAbsentOrSuspended, UiTheme.Danger)
        };
        ChartRenderer.DrawDonutChart(e.Graphics, pnlPieChart.ClientRectangle, $"Tỷ lệ Đậu: {_data.OverallPassRatePercent:0.#}% (TB: {_data.OverallAverageScore:0.00})", items);
    }

    private void tlpCharts_Resize(object sender, EventArgs e)
    {
        pnlBarChart.Invalidate();
        pnlPieChart.Invalidate();
    }
}
