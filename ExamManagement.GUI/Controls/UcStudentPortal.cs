using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Controls;

public partial class UcStudentPortal : UserControl
{
    private readonly AppSessionManager? _session;

    public UcStudentPortal()
    {
        InitializeComponent();
    }

    public UcStudentPortal(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcStudentPortal_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session?.CurrentUser is null) return;

        UiTheme.StyleDataGridView(dgvSchedule, readOnly: true);
        UiTheme.StyleDataGridView(dgvResults, readOnly: true);

        lblStudentInfo.Text = $"Sinh viên: {_session.CurrentUser.FullName} ({_session.CurrentUser.StudentCode ?? _session.CurrentUser.Username})";

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var periods = await scheduling.GetPeriodsAsync();
            var items = new List<ExamPeriodDto> { new() { Id = 0, PeriodCode = "ALL", PeriodName = "Tất cả kỳ thi", AcademicYear = "Tất cả" } };
            items.AddRange(periods);

            cboPeriod.DataSource = items;
            cboPeriod.DisplayMember = nameof(ExamPeriodDto.DisplayName);
            cboPeriod.ValueMember = nameof(ExamPeriodDto.Id);

            await LoadPortalDataAsync();
        });
    }

    private async Task LoadPortalDataAsync()
    {
        if (_session?.CurrentUser?.StudentId is not int studentId)
        {
            lblSummary.Text = "Tài khoản này chưa được liên kết với hồ sơ Sinh viên.";
            return;
        }

        int? periodId = cboPeriod.SelectedValue is int pid && pid > 0 ? pid : null;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var grading = _session.GetService<IGradingService>();

            var schedules = await scheduling.GetStudentScheduleAsync(studentId, periodId);
            dgvSchedule.DataSource = schedules.Select(s => new
            {
                s.PeriodName,
                s.SessionCode,
                s.SubjectCode,
                s.SubjectName,
                s.Credits,
                NgayThi = s.ExamDate.ToString("dd/MM/yyyy"),
                GioThi = s.TimeRange,
                s.RoomCode,
                s.Building,
                s.SeatNumber,
                s.ProctorInfo
            }).ToList();

            if (dgvSchedule.Columns.Count > 0)
            {
                dgvSchedule.Columns["PeriodName"]!.HeaderText = "Kỳ thi";
                dgvSchedule.Columns["SessionCode"]!.HeaderText = "Mã ca";
                dgvSchedule.Columns["SubjectCode"]!.HeaderText = "Mã môn";
                dgvSchedule.Columns["SubjectName"]!.HeaderText = "Môn thi";
                dgvSchedule.Columns["Credits"]!.HeaderText = "TC";
                dgvSchedule.Columns["NgayThi"]!.HeaderText = "Ngày thi";
                dgvSchedule.Columns["GioThi"]!.HeaderText = "Giờ thi";
                dgvSchedule.Columns["RoomCode"]!.HeaderText = "Phòng";
                dgvSchedule.Columns["Building"]!.HeaderText = "Tòa nhà";
                dgvSchedule.Columns["SeatNumber"]!.HeaderText = "Số báo danh";
                dgvSchedule.Columns["ProctorInfo"]!.HeaderText = "Giám thị";
            }

            var results = await grading.GetStudentResultsAsync(studentId, periodId);
            dgvResults.DataSource = results.Select(r => new
            {
                r.PeriodName,
                r.SubjectCode,
                r.SubjectName,
                r.Credits,
                NgayThi = r.ExamDate.ToString("dd/MM/yyyy"),
                r.SeatNumber,
                TrangThai = r.AttendanceStatusDisplay,
                Diem = r.Score?.ToString("0.00") ?? "Chưa chấm",
                KetQua = r.PassFail,
                XepLoai = r.Classification,
                GhiChu = r.Note ?? string.Empty
            }).ToList();

            if (dgvResults.Columns.Count > 0)
            {
                dgvResults.Columns["PeriodName"]!.HeaderText = "Kỳ thi";
                dgvResults.Columns["SubjectCode"]!.HeaderText = "Mã môn";
                dgvResults.Columns["SubjectName"]!.HeaderText = "Môn học";
                dgvResults.Columns["Credits"]!.HeaderText = "TC";
                dgvResults.Columns["NgayThi"]!.HeaderText = "Ngày thi";
                dgvResults.Columns["SeatNumber"]!.HeaderText = "SBD";
                dgvResults.Columns["TrangThai"]!.HeaderText = "Trạng thái";
                dgvResults.Columns["Diem"]!.HeaderText = "Điểm";
                dgvResults.Columns["KetQua"]!.HeaderText = "Kết quả";
                dgvResults.Columns["XepLoai"]!.HeaderText = "Xếp loại";
                dgvResults.Columns["GhiChu"]!.HeaderText = "Ghi chú";
            }

            var graded = results.Where(r => r.Score.HasValue).ToList();
            int passed = results.Count(r => r.IsPassed);
            decimal avg = graded.Count == 0 ? 0 : Math.Round(graded.Average(r => r.Score!.Value), 2);
            lblSummary.Text = $"Tổng số ca thi: {schedules.Count} | Đã có điểm: {graded.Count} | Số môn Đậu: {passed} | Điểm trung bình: {avg:0.00}";
        });
    }

    private async void btnFilter_Click(object sender, EventArgs e) => await LoadPortalDataAsync();
}
