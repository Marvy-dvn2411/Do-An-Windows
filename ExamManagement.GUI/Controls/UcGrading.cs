using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Forms;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;

namespace ExamManagement.GUI.Controls;

public partial class UcGrading : UserControl
{
    private readonly AppSessionManager? _session;
    private List<ExamSessionDto> _sessions = new();
    private ExamSessionDto? _currentSession;
    private List<GradeEntryDto> _entries = new();
    private readonly BindingSource _gradesBinding = new();
    private bool _loading;

    public UcGrading()
    {
        InitializeComponent();
    }

    public UcGrading(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcGrading_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvGrades, readOnly: false);

        bool canUnlock = _session.CurrentUser?.Role is UserRole.Admin or UserRole.AcademicAffairs;
        btnUnlock.Visible = canUnlock;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            _loading = true;
            var scheduling = _session.GetService<IExamSchedulingService>();
            var periods = await scheduling.GetPeriodsAsync();
            var items = new List<ExamPeriodDto> { new() { Id = 0, PeriodCode = "ALL", PeriodName = "Tất cả kỳ thi", AcademicYear = "Tất cả" } };
            items.AddRange(periods);

            cboPeriod.DataSource = items;
            cboPeriod.DisplayMember = nameof(ExamPeriodDto.DisplayName);
            cboPeriod.ValueMember = nameof(ExamPeriodDto.Id);
            _loading = false;

            await LoadSessionsAsync();
        });
    }

    private async Task LoadSessionsAsync()
    {
        if (_session is null) return;
        int? periodId = cboPeriod.SelectedValue is int pid && pid > 0 ? pid : null;

        _loading = true;
        var scheduling = _session.GetService<IExamSchedulingService>();
        _sessions = await scheduling.GetSessionsAsync(periodId, null);

        cboSession.DisplayMember = nameof(ExamSessionDto.DisplayName);
        cboSession.ValueMember = nameof(ExamSessionDto.Id);
        cboSession.DataSource = _sessions;
        _loading = false;

        await LoadGradeSheetAsync();
    }

    private async Task LoadGradeSheetAsync()
    {
        if (_session is null) return;
        if (cboSession.SelectedValue is not int sessionId)
        {
            _currentSession = null;
            dgvGrades.DataSource = null;
            dgvGrades.Columns.Clear();
            lblLockStatus.Text = "Chưa chọn ca thi";
            return;
        }

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var scheduling = _session.GetService<IExamSchedulingService>();
            var grading = _session.GetService<IGradingService>();
            _currentSession = await scheduling.GetSessionByIdAsync(sessionId);
            _entries = await grading.GetGradeEntriesAsync(sessionId);

            bool isLocked = _currentSession?.IsScoreLocked == true;
            lblLockStatus.Text = isLocked ? "TRẠNG THÁI: ĐÃ KHÓA BẢNG ĐIỂM" : "TRẠNG THÁI: ĐANG MỞ NHẬP ĐIỂM";
            lblLockStatus.ForeColor = isLocked ? UiTheme.Danger : UiTheme.Success;

            btnSaveGrades.Enabled = !isLocked;
            btnLock.Enabled = !isLocked;
            btnUnlock.Enabled = isLocked;
            txtChangeReason.Enabled = !isLocked;

            dgvGrades.DataSource = null;
            dgvGrades.Columns.Clear();
            dgvGrades.AutoGenerateColumns = false;
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "ExamRegistrationId", DataPropertyName = "ExamRegistrationId", Visible = false });
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "SeatNumber", HeaderText = "SBD", DataPropertyName = "SeatNumber", ReadOnly = true, FillWeight = 55 });
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "StudentCode", HeaderText = "Mã SV", DataPropertyName = "StudentCode", ReadOnly = true, FillWeight = 65 });
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "StudentName", HeaderText = "Họ và tên", DataPropertyName = "StudentName", ReadOnly = true, FillWeight = 135 });
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "ClassCode", HeaderText = "Lớp", DataPropertyName = "ClassCode", ReadOnly = true, FillWeight = 65 });

            var statusCol = new DataGridViewComboBoxColumn
            {
                Name = "AttendanceStatus",
                HeaderText = "Trạng thái thi",
                DataPropertyName = "AttendanceStatus",
                DataSource = Enum.GetValues<AttendanceStatus>().Select(x => new { Value = x, Text = x.ToVietnamese() }).ToList(),
                DisplayMember = "Text",
                ValueMember = "Value",
                ReadOnly = isLocked,
                FillWeight = 90
            };
            dgvGrades.Columns.Add(statusCol);

            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Score",
                HeaderText = "Điểm (0-10)",
                DataPropertyName = "Score",
                ReadOnly = isLocked,
                FillWeight = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" }
            });
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "PassFail", HeaderText = "Kết quả", DataPropertyName = "PassFail", ReadOnly = true, FillWeight = 75 });
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "Classification", HeaderText = "Xếp loại", DataPropertyName = "Classification", ReadOnly = true, FillWeight = 70 });
            dgvGrades.Columns.Add(new DataGridViewTextBoxColumn { Name = "Note", HeaderText = "Ghi chú", DataPropertyName = "Note", ReadOnly = isLocked, FillWeight = 120 });

            _gradesBinding.AllowNew = false;
            _gradesBinding.DataSource = new BindingList<GradeEntryDto>(_entries);
            dgvGrades.DataSource = _gradesBinding;

            var graded = _entries.Where(x => x.Score.HasValue).ToList();
            int passed = _entries.Count(x => x.PassFail == "Đậu");
            lblSummary.Text = $"Sĩ số: {_entries.Count} | Đã chấm: {graded.Count} | Đậu: {passed} | Điểm TB: {(graded.Count == 0 ? 0 : Math.Round(graded.Average(x => x.Score!.Value), 2)):0.00}";
        });
    }

    private async void cboPeriod_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        await LoadSessionsAsync();
    }

    private async void cboSession_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        await LoadGradeSheetAsync();
    }

    private void dgvGrades_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _entries.Count) return;
        var item = _entries[e.RowIndex];
        if (item.AttendanceStatus is AttendanceStatus.Absent or AttendanceStatus.Suspended)
        {
            item.Score = 0m;
        }
        else if (item.Score.HasValue && item.AttendanceStatus == AttendanceStatus.Registered)
        {
            item.AttendanceStatus = AttendanceStatus.Attended;
        }
        dgvGrades.InvalidateRow(e.RowIndex);
    }

    private void dgvGrades_DataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        UiHelper.ShowWarning("Giá trị điểm không hợp lệ. Vui lòng nhập số từ 0.00 đến 10.00.");
        e.Cancel = true;
    }

    private async void btnSaveGrades_Click(object sender, EventArgs e)
    {
        if (_session?.CurrentUser is null || _currentSession is null) return;
        dgvGrades.EndEdit();

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var grading = _session.GetService<IGradingService>();
            var req = new SaveGradesRequest
            {
                ExamSessionId = _currentSession.Id,
                ChangedByUserId = _session.CurrentUser.UserId,
                ChangeReason = txtChangeReason.Text.Trim(),
                Items = _entries.Select(x => new UpdateGradeItemDto
                {
                    ExamRegistrationId = x.ExamRegistrationId,
                    AttendanceStatus = x.AttendanceStatus,
                    Score = x.Score,
                    Note = x.Note
                }).ToList()
            };

            var res = await grading.SaveGradesAsync(req);
            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message);
                return;
            }

            txtChangeReason.Text = string.Empty;
            UiHelper.ShowInfo(res.Message);
            await LoadGradeSheetAsync();
        });
    }

    private async void btnLock_Click(object sender, EventArgs e)
    {
        if (_session?.CurrentUser is null || _currentSession is null) return;
        if (!UiHelper.Confirm("Khóa bảng điểm ca thi này? Sau khi khóa, Giảng viên không thể chỉnh sửa điểm.")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var grading = _session.GetService<IGradingService>();
            var res = await grading.SetScoreLockAsync(_currentSession.Id, true, _session.CurrentUser.UserId, _session.CurrentUser.Role);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else UiHelper.ShowInfo(res.Message);
            await LoadGradeSheetAsync();
        });
    }

    private async void btnUnlock_Click(object sender, EventArgs e)
    {
        if (_session?.CurrentUser is null || _currentSession is null) return;
        if (!UiHelper.Confirm("Mở khóa bảng điểm ca thi này để cho phép chỉnh sửa?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var grading = _session.GetService<IGradingService>();
            var res = await grading.SetScoreLockAsync(_currentSession.Id, false, _session.CurrentUser.UserId, _session.CurrentUser.Role);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else UiHelper.ShowInfo(res.Message);
            await LoadGradeSheetAsync();
        });
    }

    private void btnHistory_Click(object sender, EventArgs e)
    {
        if (_session is null || _currentSession is null) return;
        using var frm = new FrmScoreHistory(_session, _currentSession.Id, _currentSession.DisplayName);
        frm.ShowDialog(FindForm());
    }

    private async void btnExportExcel_Click(object sender, EventArgs e)
    {
        if (_session is null || _currentSession is null) return;
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"BangDiem_{_currentSession.SessionCode}_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var export = _session.GetService<IExportService>();
            var res = await export.ExportGradesToExcelAsync(_currentSession.Id, sfd.FileName);
            if (res.Success) UiHelper.ShowInfo(res.Message);
            else UiHelper.ShowError(res.Message);
        });
    }
}
