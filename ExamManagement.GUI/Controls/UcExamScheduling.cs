using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Forms;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Controls;

public partial class UcExamScheduling : UserControl
{
    private readonly AppSessionManager? _session;
    private List<ExamPeriodDto> _periods = new();
    private List<ExamSessionDto> _sessions = new();
    private List<SubjectDto> _subjects = new();
    private List<ExamRoomDto> _rooms = new();
    private List<LecturerDto> _lecturers = new();
    private List<ExamPaperDto> _papers = new();
    private int _selectedSessionId;
    private int _selectedPeriodId;
    private bool _loading;

    public UcExamScheduling()
    {
        InitializeComponent();
    }

    public UcExamScheduling(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcExamScheduling_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvSessions, readOnly: true);
        UiTheme.StyleDataGridView(dgvPeriods, readOnly: true);

        dtpStartTime.Value = DateTime.Today.AddHours(7).AddMinutes(30);
        dtpEndTime.Value = DateTime.Today.AddHours(9).AddMinutes(0);

        await ReloadAllMetadataAndDataAsync();
    }

    private async Task ReloadAllMetadataAndDataAsync()
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            _loading = true;
            var scheduling = _session.GetService<IExamSchedulingService>();
            var catalog = _session.GetService<ICatalogService>();
            var paperSvc = _session.GetService<IExamPaperService>();

            _periods = await scheduling.GetPeriodsAsync();
            _subjects = await catalog.GetSubjectsAsync();
            _rooms = await catalog.GetRoomsAsync(onlyActive: true);
            _lecturers = await catalog.GetLecturersAsync();
            _papers = await paperSvc.GetAllAsync();

            var filterPeriods = new List<ExamPeriodDto> { new() { Id = 0, PeriodCode = "ALL", PeriodName = "Tất cả kỳ thi", AcademicYear = "Tất cả" } };
            filterPeriods.AddRange(_periods);
            cboFilterPeriod.DataSource = filterPeriods;
            cboFilterPeriod.DisplayMember = nameof(ExamPeriodDto.DisplayName);
            cboFilterPeriod.ValueMember = nameof(ExamPeriodDto.Id);

            cboPeriod.DataSource = _periods.ToList();
            cboPeriod.DisplayMember = nameof(ExamPeriodDto.DisplayName);
            cboPeriod.ValueMember = nameof(ExamPeriodDto.Id);

            cboSubject.DataSource = _subjects.ToList();
            cboSubject.DisplayMember = nameof(SubjectDto.SubjectName);
            cboSubject.ValueMember = nameof(SubjectDto.Id);

            cboRoom.DataSource = _rooms.ToList();
            cboRoom.DisplayMember = nameof(ExamRoomDto.DisplayName);
            cboRoom.ValueMember = nameof(ExamRoomDto.Id);

            cboProctor1.DataSource = _lecturers.ToList();
            cboProctor1.DisplayMember = nameof(LecturerDto.FullName);
            cboProctor1.ValueMember = nameof(LecturerDto.Id);

            var proctor2List = new List<LecturerDto> { new() { Id = 0, FullName = "-- Không chọn giám thị 2 --" } };
            proctor2List.AddRange(_lecturers);
            cboProctor2.DataSource = proctor2List;
            cboProctor2.DisplayMember = nameof(LecturerDto.FullName);
            cboProctor2.ValueMember = nameof(LecturerDto.Id);

            BindPapersForSelectedSubject();
            BindPeriodsGrid();
            _loading = false;

            await LoadSessionsAsync();
        });
    }

    private void BindPapersForSelectedSubject()
    {
        int subId = cboSubject.SelectedValue is int s ? s : 0;
        var filtered = new List<ExamPaperDto> { new() { Id = 0, PaperCode = "---", Title = "Chưa gán đề thi" } };
        filtered.AddRange(_papers.Where(p => p.SubjectId == subId));
        cboPaper.DataSource = filtered;
        cboPaper.DisplayMember = nameof(ExamPaperDto.DisplayName);
        cboPaper.ValueMember = nameof(ExamPaperDto.Id);
    }

    private async Task LoadSessionsAsync()
    {
        if (_session is null) return;
        int? periodId = cboFilterPeriod.SelectedValue is int pid && pid > 0 ? pid : null;
        var scheduling = _session.GetService<IExamSchedulingService>();
        _sessions = await scheduling.GetSessionsAsync(periodId, null);

        dgvSessions.DataSource = _sessions.Select(s => new
        {
            s.Id,
            s.SessionCode,
            KyThi = s.PeriodName,
            Mon = $"{s.SubjectCode} - {s.SubjectName}",
            NgayThi = s.ExamDate.ToString("dd/MM/yyyy"),
            GioThi = s.TimeRange,
            Phong = s.RoomCode,
            SiSo = s.CapacityUsage,
            GiamThi1 = s.Proctor1Name,
            GiamThi2 = s.Proctor2Name ?? "-",
            MaDe = s.ExamPaperCode ?? "-",
            KhoaDiem = s.LockStatusDisplay
        }).ToList();

        if (dgvSessions.Columns.Count > 0)
        {
            dgvSessions.Columns["Id"]!.Visible = false;
            dgvSessions.Columns["SessionCode"]!.HeaderText = "Mã ca";
            dgvSessions.Columns["KyThi"]!.HeaderText = "Kỳ thi";
            dgvSessions.Columns["Mon"]!.HeaderText = "Môn thi";
            dgvSessions.Columns["NgayThi"]!.HeaderText = "Ngày thi";
            dgvSessions.Columns["GioThi"]!.HeaderText = "Giờ thi";
            dgvSessions.Columns["Phong"]!.HeaderText = "Phòng";
            dgvSessions.Columns["SiSo"]!.HeaderText = "Sĩ số/Sức chứa";
            dgvSessions.Columns["GiamThi1"]!.HeaderText = "Giám thị 1";
            dgvSessions.Columns["GiamThi2"]!.HeaderText = "Giám thị 2";
            dgvSessions.Columns["MaDe"]!.HeaderText = "Mã đề";
            dgvSessions.Columns["KhoaDiem"]!.HeaderText = "Điểm";
        }
    }

    private void BindPeriodsGrid()
    {
        dgvPeriods.DataSource = _periods.Select(p => new
        {
            p.Id,
            p.PeriodCode,
            p.PeriodName,
            p.AcademicYear,
            p.Semester,
            TuNgay = p.StartDate.ToString("dd/MM/yyyy"),
            DenNgay = p.EndDate.ToString("dd/MM/yyyy"),
            SoCa = p.SessionCount
        }).ToList();

        if (dgvPeriods.Columns.Count > 0)
        {
            dgvPeriods.Columns["Id"]!.Visible = false;
            dgvPeriods.Columns["PeriodCode"]!.HeaderText = "Mã kỳ thi";
            dgvPeriods.Columns["PeriodName"]!.HeaderText = "Tên kỳ thi";
            dgvPeriods.Columns["AcademicYear"]!.HeaderText = "Năm học";
            dgvPeriods.Columns["Semester"]!.HeaderText = "Học kỳ";
            dgvPeriods.Columns["TuNgay"]!.HeaderText = "Từ ngày";
            dgvPeriods.Columns["DenNgay"]!.HeaderText = "Đến ngày";
            dgvPeriods.Columns["SoCa"]!.HeaderText = "Số ca thi";
        }
    }

    private SaveExamSessionRequest BuildSessionRequest() => new()
    {
        Id = _selectedSessionId,
        SessionCode = txtSessionCode.Text.Trim(),
        ExamPeriodId = cboPeriod.SelectedValue is int pid ? pid : 0,
        SubjectId = cboSubject.SelectedValue is int sid ? sid : 0,
        ExamRoomId = cboRoom.SelectedValue is int rid ? rid : 0,
        ExamPaperId = cboPaper.SelectedValue is int eid && eid > 0 ? eid : null,
        ExamDate = dtpExamDate.Value.Date,
        StartTime = new TimeSpan(dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, 0),
        EndTime = new TimeSpan(dtpEndTime.Value.Hour, dtpEndTime.Value.Minute, 0),
        Proctor1Id = cboProctor1.SelectedValue is int p1 ? p1 : 0,
        Proctor2Id = cboProctor2.SelectedValue is int p2 && p2 > 0 ? p2 : null,
        Note = txtSessionNote.Text.Trim()
    };

    private void ClearSessionForm()
    {
        _selectedSessionId = 0;
        txtSessionCode.Text = $"CA-{DateTime.Now:MMddHHmm}";
        dtpExamDate.Value = DateTime.Today.AddDays(3);
        dtpStartTime.Value = DateTime.Today.AddHours(7).AddMinutes(30);
        dtpEndTime.Value = DateTime.Today.AddHours(9).AddMinutes(0);
        cboProctor2.SelectedValue = 0;
        txtSessionNote.Text = string.Empty;
        lblSessionMode.Text = "Tạo ca thi mới";
    }

    private void cboSubject_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        BindPapersForSelectedSubject();
    }

    private async void btnFilterSession_Click(object sender, EventArgs e)
    {
        await UiHelper.RunSafeAsync(this, LoadSessionsAsync);
    }

    private void dgvSessions_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvSessions.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvSessions.CurrentRow.Cells["Id"].Value);
        var s = _sessions.FirstOrDefault(x => x.Id == id);
        if (s is null) return;

        _loading = true;
        _selectedSessionId = s.Id;
        txtSessionCode.Text = s.SessionCode;
        cboPeriod.SelectedValue = s.ExamPeriodId;
        cboSubject.SelectedValue = s.SubjectId;
        BindPapersForSelectedSubject();
        cboPaper.SelectedValue = s.ExamPaperId ?? 0;
        cboRoom.SelectedValue = s.ExamRoomId;
        dtpExamDate.Value = s.ExamDate;
        dtpStartTime.Value = DateTime.Today.Add(s.StartTime);
        dtpEndTime.Value = DateTime.Today.Add(s.EndTime);
        cboProctor1.SelectedValue = s.Proctor1Id;
        cboProctor2.SelectedValue = s.Proctor2Id ?? 0;
        txtSessionNote.Text = s.Note ?? string.Empty;
        lblSessionMode.Text = $"Đang sửa ca: {s.SessionCode}";
        _loading = false;
    }

    private void btnNewSession_Click(object sender, EventArgs e) => ClearSessionForm();

    private async void btnCheckConflict_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamSchedulingService>();
            var res = await svc.CheckSessionConflictsAsync(BuildSessionRequest());
            if (!res.HasConflicts)
            {
                UiHelper.ShowInfo("Không phát hiện trùng lịch Phòng thi, Giám thị hay Sinh viên. Lịch thi hợp lệ!", "Kiểm tra trùng lịch");
            }
            else
            {
                UiHelper.ShowWarning("Phát hiện xung đột lịch thi:\n\n" + string.Join("\n", res.Conflicts.Select(c => $"• {c.Message}")), "Cảnh báo trùng lịch");
            }
        });
    }

    private async void btnSaveSession_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamSchedulingService>();
            var res = await svc.SaveSessionAsync(BuildSessionRequest());
            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message, "Không thể lưu ca thi");
                return;
            }

            UiHelper.ShowInfo(res.Message);
            await LoadSessionsAsync();
        });
    }

    private async void btnDeleteSession_Click(object sender, EventArgs e)
    {
        if (_session is null || _selectedSessionId == 0) return;
        if (!UiHelper.Confirm("Xóa ca thi đang chọn?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamSchedulingService>();
            var res = await svc.DeleteSessionAsync(_selectedSessionId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                ClearSessionForm();
                await LoadSessionsAsync();
            }
        });
    }

    private async void btnAssignStudents_Click(object sender, EventArgs e)
    {
        if (_session is null || _selectedSessionId == 0)
        {
            UiHelper.ShowWarning("Vui lòng chọn một ca thi trong danh sách.");
            return;
        }

        using var frm = new FrmSessionStudents(_session, _selectedSessionId, readOnly: false);
        frm.ShowDialog(FindForm());
        await LoadSessionsAsync();
    }

    private async void btnExportRoster_Click(object sender, EventArgs e)
    {
        if (_session is null || _selectedSessionId == 0)
        {
            UiHelper.ShowWarning("Vui lòng chọn một ca thi trong danh sách.");
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"DanhSachPhongThi_{txtSessionCode.Text.Trim()}_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var export = _session.GetService<IExportService>();
            var res = await export.ExportRoomRosterToExcelAsync(_selectedSessionId, sfd.FileName);
            if (res.Success) UiHelper.ShowInfo(res.Message);
            else UiHelper.ShowError(res.Message);
        });
    }

    // ==================== PERIOD CRUD ====================
    private void dgvPeriods_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvPeriods.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvPeriods.CurrentRow.Cells["Id"].Value);
        var p = _periods.FirstOrDefault(x => x.Id == id);
        if (p is null) return;

        _selectedPeriodId = p.Id;
        txtPeriodCode.Text = p.PeriodCode;
        txtPeriodName.Text = p.PeriodName;
        txtPeriodYear.Text = p.AcademicYear;
        txtPeriodSemester.Text = p.Semester;
        dtpPeriodStart.Value = p.StartDate;
        dtpPeriodEnd.Value = p.EndDate;
    }

    private void btnNewPeriod_Click(object sender, EventArgs e)
    {
        _selectedPeriodId = 0;
        txtPeriodCode.Text = string.Empty;
        txtPeriodName.Text = string.Empty;
        txtPeriodYear.Text = "2026-2027";
        txtPeriodSemester.Text = "Học kỳ 1";
        dtpPeriodStart.Value = DateTime.Today;
        dtpPeriodEnd.Value = DateTime.Today.AddDays(30);
    }

    private async void btnSavePeriod_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamSchedulingService>();
            var res = await svc.SavePeriodAsync(new ExamPeriodDto
            {
                Id = _selectedPeriodId,
                PeriodCode = txtPeriodCode.Text.Trim(),
                PeriodName = txtPeriodName.Text.Trim(),
                AcademicYear = txtPeriodYear.Text.Trim(),
                Semester = txtPeriodSemester.Text.Trim(),
                StartDate = dtpPeriodStart.Value.Date,
                EndDate = dtpPeriodEnd.Value.Date,
                IsActive = true
            });

            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                await ReloadAllMetadataAndDataAsync();
            }
        });
    }

    private async void btnDeletePeriod_Click(object sender, EventArgs e)
    {
        if (_session is null || _selectedPeriodId == 0) return;
        if (!UiHelper.Confirm("Xóa kỳ thi đang chọn?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamSchedulingService>();
            var res = await svc.DeletePeriodAsync(_selectedPeriodId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                btnNewPeriod_Click(sender, e);
                await ReloadAllMetadataAndDataAsync();
            }
        });
    }
}
