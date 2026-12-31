using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Forms;

public partial class FrmSessionStudents : Form
{
    private readonly AppSessionManager? _session;
    private readonly int _sessionId;
    private readonly bool _readOnly;
    private List<ExamRegistrationDto> _registrations = new();

    public FrmSessionStudents()
    {
        InitializeComponent();
    }

    public FrmSessionStudents(AppSessionManager session, int sessionId, bool readOnly = false) : this()
    {
        _session = session;
        _sessionId = sessionId;
        _readOnly = readOnly;
    }

    private async void FrmSessionStudents_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvStudents, readOnly: true);

        if (_readOnly)
        {
            pnlAssign.Visible = false;
            btnRemove.Visible = false;
        }

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var catalog = _session.GetService<ICatalogService>();
            var classes = await catalog.GetClassesAsync();
            cboClass.DataSource = classes;
            cboClass.DisplayMember = nameof(StudentClassDto.ClassName);
            cboClass.ValueMember = nameof(StudentClassDto.Id);

            var allStudents = await catalog.GetStudentsAsync();
            cboSingleStudent.DataSource = allStudents.Select(s => new
            {
                s.Id,
                Display = $"{s.StudentCode} - {s.FullName} ({s.ClassCode})"
            }).ToList();
            cboSingleStudent.DisplayMember = "Display";
            cboSingleStudent.ValueMember = "Id";

            await ReloadSessionAndRosterAsync();
        });
    }

    private async Task ReloadSessionAndRosterAsync()
    {
        if (_session is null) return;
        var scheduling = _session.GetService<IExamSchedulingService>();
        var info = await scheduling.GetSessionByIdAsync(_sessionId);
        if (info is not null)
        {
            lblHeaderInfo.Text = $"Ca thi: {info.SessionCode} | Môn: {info.SubjectCode} - {info.SubjectName} | Ngày: {info.ExamDate:dd/MM/yyyy} ({info.TimeRange}) | Phòng: {info.RoomCode} ({info.CapacityUsage})";
            if (info.IsScoreLocked && !_readOnly)
            {
                pnlAssign.Enabled = false;
                btnRemove.Enabled = false;
            }
        }

        _registrations = await scheduling.GetSessionRegistrationsAsync(_sessionId);
        dgvStudents.DataSource = _registrations.Select(r => new
        {
            r.Id,
            r.SeatNumber,
            r.StudentCode,
            r.StudentName,
            r.ClassCode,
            NgaySinh = r.DateOfBirth.ToString("dd/MM/yyyy"),
            TrangThai = r.AttendanceStatusDisplay,
            Diem = r.Score?.ToString("0.00") ?? "-"
        }).ToList();

        if (dgvStudents.Columns.Count > 0)
        {
            dgvStudents.Columns["Id"]!.Visible = false;
            dgvStudents.Columns["SeatNumber"]!.HeaderText = "Số báo danh";
            dgvStudents.Columns["StudentCode"]!.HeaderText = "Mã SV";
            dgvStudents.Columns["StudentName"]!.HeaderText = "Họ và tên";
            dgvStudents.Columns["ClassCode"]!.HeaderText = "Lớp";
            dgvStudents.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
            dgvStudents.Columns["TrangThai"]!.HeaderText = "Trạng thái thi";
            dgvStudents.Columns["Diem"]!.HeaderText = "Điểm";
        }

        lblStatus.Text = $"Tổng thí sinh trong phòng: {_registrations.Count}";
    }

    private async void btnAssignClass_Click(object sender, EventArgs e)
    {
        if (_session is null || cboClass.SelectedValue is not int classId) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var res = await scheduling.AutoAssignStudentsAsync(new AutoAssignStudentsRequest
            {
                ExamSessionId = _sessionId,
                ClassId = classId,
                SeatPrefix = txtSeatPrefix.Text.Trim()
            });

            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message);
                return;
            }

            var detail = res.Message;
            if (res.Data?.SkippedReasons.Count > 0)
            {
                detail += "\n\nChi tiết bỏ qua / trùng lịch:\n" + string.Join("\n", res.Data.SkippedReasons.Take(12));
            }
            UiHelper.ShowInfo(detail, "Kết quả phân bổ thí sinh");
            await ReloadSessionAndRosterAsync();
        });
    }

    private async void btnAssignSingle_Click(object sender, EventArgs e)
    {
        if (_session is null || cboSingleStudent.SelectedValue is not int studentId) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var res = await scheduling.AutoAssignStudentsAsync(new AutoAssignStudentsRequest
            {
                ExamSessionId = _sessionId,
                SpecificStudentIds = new List<int> { studentId },
                SeatPrefix = txtSeatPrefix.Text.Trim()
            });

            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message);
                return;
            }

            if (res.Data?.AssignedCount == 0 && res.Data.SkippedReasons.Count > 0)
            {
                UiHelper.ShowWarning(string.Join("\n", res.Data.SkippedReasons), "Không thể thêm thí sinh");
            }
            else
            {
                UiHelper.ShowInfo(res.Message);
            }
            await ReloadSessionAndRosterAsync();
        });
    }

    private async void btnRemove_Click(object sender, EventArgs e)
    {
        if (_session is null || dgvStudents.CurrentRow is null) return;
        int regId = Convert.ToInt32(dgvStudents.CurrentRow.Cells["Id"].Value);
        if (!UiHelper.Confirm("Xóa thí sinh đang chọn khỏi ca thi này?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var res = await scheduling.RemoveRegistrationAsync(regId);
            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message);
                return;
            }
            await ReloadSessionAndRosterAsync();
        });
    }

    private async void btnExportExcel_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"DanhSachPhongThi_Ca{_sessionId}_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var export = _session.GetService<IExportService>();
            var res = await export.ExportRoomRosterToExcelAsync(_sessionId, sfd.FileName);
            if (res.Success) UiHelper.ShowInfo(res.Message);
            else UiHelper.ShowError(res.Message);
        });
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();
}
