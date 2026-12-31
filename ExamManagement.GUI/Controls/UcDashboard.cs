using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Controls;

public partial class UcDashboard : UserControl
{
    private readonly AppSessionManager? _session;
    private DashboardSummaryDto _summary = new();

    public UcDashboard()
    {
        InitializeComponent();
    }

    public UcDashboard(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcDashboard_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        await LoadDataAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var statsService = _session.GetService<IStatisticsService>();
            _summary = await statsService.GetDashboardSummaryAsync();

            lblValStudents.Text = _summary.TotalStudents.ToString("N0");
            lblValLecturers.Text = _summary.TotalLecturers.ToString("N0");
            lblValSubjectsRooms.Text = $"{_summary.TotalSubjects} môn / {_summary.TotalRooms} phòng";
            lblValQuestionsPapers.Text = $"{_summary.TotalQuestions} câu / {_summary.TotalExamPapers} đề";
            lblValSessions.Text = $"{_summary.TotalExamSessions} ca ({_summary.UpcomingSessionsCount} sắp tới)";
            lblValPassRate.Text = $"{_summary.OverallPassRatePercent:0.#}% (TB: {_summary.OverallAverageScore:0.00})";

            pnlBarChart.Invalidate();
            pnlPieChart.Invalidate();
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

        var items = _summary.ScoreDistribution
            .Select((b, idx) => new ChartItem(b.RangeLabel, b.Count, palette[idx % palette.Length]))
            .ToList();

        ChartRenderer.DrawBarChart(e.Graphics, pnlBarChart.ClientRectangle, "Phổ điểm thi toàn hệ thống", items);
    }

    private void pnlPieChart_Paint(object sender, PaintEventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        var items = new List<ChartItem>
        {
            new("Đậu", _summary.TotalPassedEntries, UiTheme.Success),
            new("Rớt (Thi không đạt)", Math.Max(0, _summary.TotalFailedEntries - _summary.TotalAbsentOrSuspended), UiTheme.Warning),
            new("Vắng / Đình chỉ", _summary.TotalAbsentOrSuspended, UiTheme.Danger)
        };

        ChartRenderer.DrawDonutChart(e.Graphics, pnlPieChart.ClientRectangle, "Tỷ lệ Đậu / Rớt / Vắng thi", items);
    }

    private void pnlCharts_Resize(object sender, EventArgs e)
    {
        pnlBarChart.Invalidate();
        pnlPieChart.Invalidate();
    }
}
