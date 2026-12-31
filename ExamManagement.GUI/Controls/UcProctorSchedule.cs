using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Forms;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Controls;

public partial class UcProctorSchedule : UserControl
{
    private readonly AppSessionManager? _session;
    private List<ProctorScheduleDto> _schedules = new();

    public UcProctorSchedule()
    {
        InitializeComponent();
    }

    public UcProctorSchedule(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcProctorSchedule_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session?.CurrentUser is null) return;

        UiTheme.StyleDataGridView(dgvSchedule, readOnly: true);
        lblInfo.Text = $"Giảng viên / Giám thị: {_session.CurrentUser.FullName} ({_session.CurrentUser.LecturerCode ?? _session.CurrentUser.Username})";

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var periods = await scheduling.GetPeriodsAsync();
            var items = new List<ExamPeriodDto> { new() { Id = 0, PeriodCode = "ALL", PeriodName = "Tất cả kỳ thi", AcademicYear = "Tất cả" } };
            items.AddRange(periods);

            cboPeriod.DataSource = items;
            cboPeriod.DisplayMember = nameof(ExamPeriodDto.DisplayName);
            cboPeriod.ValueMember = nameof(ExamPeriodDto.Id);

            await LoadScheduleAsync();
        });
    }

    private async Task LoadScheduleAsync()
    {
        if (_session?.CurrentUser?.LecturerId is not int lecturerId)
        {
            lblStatus.Text = "Tài khoản này chưa được liên kết với hồ sơ Giảng viên.";
            return;
        }

        int? periodId = cboPeriod.SelectedValue is int pid && pid > 0 ? pid : null;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            _schedules = await scheduling.GetProctorScheduleAsync(lecturerId, periodId);

            dgvSchedule.DataSource = _schedules.Select(s => new
            {
                s.ExamSessionId,
                s.PeriodName,
                s.SessionCode,
                MonThi = $"{s.SubjectCode} - {s.SubjectName}",
                NgayThi = s.ExamDate.ToString("dd/MM/yyyy"),
                GioThi = s.TimeRange,
                Phong = $"{s.RoomCode} ({s.Building})",
                VaiTro = s.RoleInRoom,
                GiamThiCungPhong = s.CoProctorName,
                SiSo = s.StudentCount
            }).ToList();

            if (dgvSchedule.Columns.Count > 0)
            {
                dgvSchedule.Columns["ExamSessionId"]!.Visible = false;
                dgvSchedule.Columns["PeriodName"]!.HeaderText = "Kỳ thi";
                dgvSchedule.Columns["SessionCode"]!.HeaderText = "Mã ca";
                dgvSchedule.Columns["MonThi"]!.HeaderText = "Môn thi";
                dgvSchedule.Columns["NgayThi"]!.HeaderText = "Ngày thi";
                dgvSchedule.Columns["GioThi"]!.HeaderText = "Khung giờ";
                dgvSchedule.Columns["Phong"]!.HeaderText = "Phòng thi";
                dgvSchedule.Columns["VaiTro"]!.HeaderText = "Vai trò";
                dgvSchedule.Columns["GiamThiCungPhong"]!.HeaderText = "Giám thị phối hợp";
                dgvSchedule.Columns["SiSo"]!.HeaderText = "Sĩ số";
            }

            lblStatus.Text = $"Tổng số ca coi thi được phân công: {_schedules.Count}";
        });
    }

    private async void btnFilter_Click(object sender, EventArgs e) => await LoadScheduleAsync();

    private void btnViewStudents_Click(object sender, EventArgs e)
    {
        if (_session is null || dgvSchedule.CurrentRow is null) return;
        int sessionId = Convert.ToInt32(dgvSchedule.CurrentRow.Cells["ExamSessionId"].Value);
        using var frm = new FrmSessionStudents(_session, sessionId, readOnly: true);
        frm.ShowDialog(FindForm());
    }

    private async void btnExportExcel_Click(object sender, EventArgs e)
    {
        if (_session is null || dgvSchedule.CurrentRow is null) return;
        int sessionId = Convert.ToInt32(dgvSchedule.CurrentRow.Cells["ExamSessionId"].Value);
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"DanhSachPhongThi_Ca{sessionId}_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var export = _session.GetService<IExportService>();
            var res = await export.ExportRoomRosterToExcelAsync(sessionId, sfd.FileName);
            if (res.Success) UiHelper.ShowInfo(res.Message);
            else UiHelper.ShowError(res.Message);
        });
    }
}
