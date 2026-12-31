using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;

namespace ExamManagement.GUI.Controls;

public partial class UcAcademicCatalog : UserControl
{
    private readonly AppSessionManager? _session;
    private List<StudentClassDto> _classes = new();
    private List<StudentDto> _students = new();
    private List<LecturerDto> _lecturers = new();
    private List<SubjectDto> _subjects = new();
    private List<ChapterDto> _chapters = new();
    private List<ExamRoomDto> _rooms = new();

    private int _selClassId;
    private int _selStudentId;
    private int _selLecturerId;
    private int _selSubjectId;
    private int _selChapterId;
    private int _selRoomId;
    private bool _loading;

    public UcAcademicCatalog()
    {
        InitializeComponent();
    }

    public UcAcademicCatalog(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcAcademicCatalog_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvClasses, readOnly: true);
        UiTheme.StyleDataGridView(dgvStudents, readOnly: true);
        UiTheme.StyleDataGridView(dgvLecturers, readOnly: true);
        UiTheme.StyleDataGridView(dgvSubjects, readOnly: true);
        UiTheme.StyleDataGridView(dgvChapters, readOnly: true);
        UiTheme.StyleDataGridView(dgvRooms, readOnly: true);

        cboStuGender.Items.Clear();
        cboStuGender.Items.AddRange(new object[] { "Nam", "Nữ" });
        cboStuGender.SelectedIndex = 0;

        bool canEdit = _session.CurrentUser?.Role is UserRole.Admin or UserRole.AcademicAffairs;
        SetReadOnlyMode(!canEdit);

        await ReloadAllAsync();
    }

    private void SetReadOnlyMode(bool readOnly)
    {
        bool enabled = !readOnly;
        btnClassNew.Visible = btnClassSave.Visible = btnClassDelete.Visible = enabled;
        btnStuNew.Visible = btnStuSave.Visible = btnStuDelete.Visible = enabled;
        btnLecNew.Visible = btnLecSave.Visible = btnLecDelete.Visible = enabled;
        btnSubNew.Visible = btnSubSave.Visible = btnSubDelete.Visible = enabled;
        btnChapSave.Visible = btnChapDelete.Visible = enabled;
        btnRoomNew.Visible = btnRoomSave.Visible = btnRoomDelete.Visible = enabled;
    }

    private async Task ReloadAllAsync()
    {
        await UiHelper.RunSafeAsync(this, async () =>
        {
            await LoadClassesAsync();
            await LoadStudentsAsync();
            await LoadLecturersAsync();
            await LoadSubjectsAsync();
            await LoadRoomsAsync();
        });
    }

    // ==================== 1. CLASSES ====================
    private async Task LoadClassesAsync()
    {
        if (_session is null) return;
        _loading = true;
        var svc = _session.GetService<ICatalogService>();
        _classes = await svc.GetClassesAsync();
        dgvClasses.DataSource = _classes.Select(c => new
        {
            c.Id,
            c.ClassCode,
            c.ClassName,
            c.Department,
            c.AcademicYear,
            SiSo = c.StudentCount
        }).ToList();

        if (dgvClasses.Columns.Count > 0)
        {
            dgvClasses.Columns["Id"]!.Visible = false;
            dgvClasses.Columns["ClassCode"]!.HeaderText = "Mã lớp";
            dgvClasses.Columns["ClassName"]!.HeaderText = "Tên lớp";
            dgvClasses.Columns["Department"]!.HeaderText = "Khoa";
            dgvClasses.Columns["AcademicYear"]!.HeaderText = "Niên khóa";
            dgvClasses.Columns["SiSo"]!.HeaderText = "Sĩ số";
        }

        // Cập nhật combobox lớp ở tab Sinh viên
        var filterClasses = new List<StudentClassDto> { new() { Id = 0, ClassName = "-- Tất cả lớp --" } };
        filterClasses.AddRange(_classes);
        cboStuFilterClass.DataSource = filterClasses;
        cboStuFilterClass.DisplayMember = nameof(StudentClassDto.ClassName);
        cboStuFilterClass.ValueMember = nameof(StudentClassDto.Id);

        cboStuClass.DataSource = _classes.ToList();
        cboStuClass.DisplayMember = nameof(StudentClassDto.ClassName);
        cboStuClass.ValueMember = nameof(StudentClassDto.Id);
        _loading = false;
    }

    private void dgvClasses_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvClasses.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvClasses.CurrentRow.Cells["Id"].Value);
        var c = _classes.FirstOrDefault(x => x.Id == id);
        if (c is null) return;

        _selClassId = c.Id;
        txtClassCode.Text = c.ClassCode;
        txtClassName.Text = c.ClassName;
        txtClassDept.Text = c.Department;
        txtClassYear.Text = c.AcademicYear;
    }

    private void btnClassNew_Click(object sender, EventArgs e)
    {
        _selClassId = 0;
        txtClassCode.Text = txtClassName.Text = txtClassDept.Text = string.Empty;
        txtClassYear.Text = "2024-2028";
    }

    private async void btnClassSave_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<ICatalogService>();
            var res = await svc.SaveClassAsync(new StudentClassDto
            {
                Id = _selClassId,
                ClassCode = txtClassCode.Text.Trim(),
                ClassName = txtClassName.Text.Trim(),
                Department = txtClassDept.Text.Trim(),
                AcademicYear = txtClassYear.Text.Trim()
            });
            if (!res.Success) { UiHelper.ShowWarning(res.Message); return; }
            UiHelper.ShowInfo(res.Message);
            btnClassNew_Click(sender, e);
            await LoadClassesAsync();
        });
    }

    private async void btnClassDelete_Click(object sender, EventArgs e)
    {
        if (_session is null || _selClassId == 0) return;
        if (!UiHelper.Confirm("Xóa lớp học đang chọn?")) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().DeleteClassAsync(_selClassId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else { UiHelper.ShowInfo(res.Message); btnClassNew_Click(sender, e); await LoadClassesAsync(); }
        });
    }

    // ==================== 2. STUDENTS ====================
    private async Task LoadStudentsAsync()
    {
        if (_session is null) return;
        _loading = true;
        int? classId = cboStuFilterClass.SelectedValue is int cid && cid > 0 ? cid : null;
        _students = await _session.GetService<ICatalogService>().GetStudentsAsync(classId, txtStuSearch.Text.Trim());

        dgvStudents.DataSource = _students.Select(s => new
        {
            s.Id,
            s.StudentCode,
            s.FullName,
            NgaySinh = s.DateOfBirth.ToString("dd/MM/yyyy"),
            s.Gender,
            Lop = s.ClassCode,
            s.Email,
            TaiKhoan = s.Username ?? "-"
        }).ToList();

        if (dgvStudents.Columns.Count > 0)
        {
            dgvStudents.Columns["Id"]!.Visible = false;
            dgvStudents.Columns["StudentCode"]!.HeaderText = "Mã SV";
            dgvStudents.Columns["FullName"]!.HeaderText = "Họ và tên";
            dgvStudents.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
            dgvStudents.Columns["Gender"]!.HeaderText = "Giới tính";
            dgvStudents.Columns["Lop"]!.HeaderText = "Lớp";
            dgvStudents.Columns["Email"]!.HeaderText = "Email";
            dgvStudents.Columns["TaiKhoan"]!.HeaderText = "Tài khoản";
        }
        _loading = false;
    }

    private async void btnStuSearch_Click(object sender, EventArgs e)
        => await UiHelper.RunSafeAsync(this, LoadStudentsAsync);

    private void dgvStudents_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvStudents.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvStudents.CurrentRow.Cells["Id"].Value);
        var s = _students.FirstOrDefault(x => x.Id == id);
        if (s is null) return;

        _selStudentId = s.Id;
        txtStuCode.Text = s.StudentCode;
        txtStuName.Text = s.FullName;
        dtpStuDob.Value = s.DateOfBirth < dtpStuDob.MinDate ? new DateTime(2005, 1, 1) : s.DateOfBirth;
        cboStuGender.SelectedItem = s.Gender;
        cboStuClass.SelectedValue = s.ClassId;
        txtStuEmail.Text = s.Email ?? string.Empty;
        txtStuPhone.Text = s.Phone ?? string.Empty;
    }

    private void btnStuNew_Click(object sender, EventArgs e)
    {
        _selStudentId = 0;
        txtStuCode.Text = txtStuName.Text = txtStuEmail.Text = txtStuPhone.Text = string.Empty;
        dtpStuDob.Value = new DateTime(2005, 1, 1);
        cboStuGender.SelectedIndex = 0;
    }

    private async void btnStuSave_Click(object sender, EventArgs e)
    {
        if (_session is null || cboStuClass.SelectedValue is not int classId) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().SaveStudentAsync(new StudentDto
            {
                Id = _selStudentId,
                StudentCode = txtStuCode.Text.Trim(),
                FullName = txtStuName.Text.Trim(),
                DateOfBirth = dtpStuDob.Value.Date,
                Gender = cboStuGender.SelectedItem?.ToString() ?? "Nam",
                ClassId = classId,
                Email = txtStuEmail.Text.Trim(),
                Phone = txtStuPhone.Text.Trim()
            }, autoCreateAccount: chkStuAutoAcc.Checked);

            if (!res.Success) { UiHelper.ShowWarning(res.Message); return; }
            UiHelper.ShowInfo(res.Message);
            btnStuNew_Click(sender, e);
            await LoadClassesAsync();
            await LoadStudentsAsync();
        });
    }

    private async void btnStuDelete_Click(object sender, EventArgs e)
    {
        if (_session is null || _selStudentId == 0) return;
        if (!UiHelper.Confirm("Xóa sinh viên đang chọn?")) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().DeleteStudentAsync(_selStudentId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else { UiHelper.ShowInfo(res.Message); btnStuNew_Click(sender, e); await LoadClassesAsync(); await LoadStudentsAsync(); }
        });
    }

    // ==================== 3. LECTURERS ====================
    private async Task LoadLecturersAsync()
    {
        if (_session is null) return;
        _loading = true;
        _lecturers = await _session.GetService<ICatalogService>().GetLecturersAsync(txtLecSearch.Text.Trim());
        dgvLecturers.DataSource = _lecturers.Select(l => new
        {
            l.Id,
            l.LecturerCode,
            l.FullName,
            l.Department,
            l.Degree,
            l.Email,
            TaiKhoan = l.Username ?? "-"
        }).ToList();

        if (dgvLecturers.Columns.Count > 0)
        {
            dgvLecturers.Columns["Id"]!.Visible = false;
            dgvLecturers.Columns["LecturerCode"]!.HeaderText = "Mã GV";
            dgvLecturers.Columns["FullName"]!.HeaderText = "Họ và tên";
            dgvLecturers.Columns["Department"]!.HeaderText = "Khoa / Bộ môn";
            dgvLecturers.Columns["Degree"]!.HeaderText = "Học vị";
            dgvLecturers.Columns["Email"]!.HeaderText = "Email";
            dgvLecturers.Columns["TaiKhoan"]!.HeaderText = "Tài khoản";
        }
        _loading = false;
    }

    private async void btnLecSearch_Click(object sender, EventArgs e)
        => await UiHelper.RunSafeAsync(this, LoadLecturersAsync);

    private void dgvLecturers_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvLecturers.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvLecturers.CurrentRow.Cells["Id"].Value);
        var l = _lecturers.FirstOrDefault(x => x.Id == id);
        if (l is null) return;

        _selLecturerId = l.Id;
        txtLecCode.Text = l.LecturerCode;
        txtLecName.Text = l.FullName;
        txtLecDept.Text = l.Department;
        txtLecDegree.Text = l.Degree;
        txtLecEmail.Text = l.Email ?? string.Empty;
        txtLecPhone.Text = l.Phone ?? string.Empty;
    }

    private void btnLecNew_Click(object sender, EventArgs e)
    {
        _selLecturerId = 0;
        txtLecCode.Text = txtLecName.Text = txtLecDept.Text = txtLecEmail.Text = txtLecPhone.Text = string.Empty;
        txtLecDegree.Text = "Thạc sĩ";
    }

    private async void btnLecSave_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().SaveLecturerAsync(new LecturerDto
            {
                Id = _selLecturerId,
                LecturerCode = txtLecCode.Text.Trim(),
                FullName = txtLecName.Text.Trim(),
                Department = txtLecDept.Text.Trim(),
                Degree = txtLecDegree.Text.Trim(),
                Email = txtLecEmail.Text.Trim(),
                Phone = txtLecPhone.Text.Trim()
            }, autoCreateAccount: chkLecAutoAcc.Checked);

            if (!res.Success) { UiHelper.ShowWarning(res.Message); return; }
            UiHelper.ShowInfo(res.Message);
            btnLecNew_Click(sender, e);
            await LoadLecturersAsync();
        });
    }

    private async void btnLecDelete_Click(object sender, EventArgs e)
    {
        if (_session is null || _selLecturerId == 0) return;
        if (!UiHelper.Confirm("Xóa giảng viên đang chọn?")) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().DeleteLecturerAsync(_selLecturerId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else { UiHelper.ShowInfo(res.Message); btnLecNew_Click(sender, e); await LoadLecturersAsync(); }
        });
    }

    // ==================== 4. SUBJECTS & CHAPTERS ====================
    private async Task LoadSubjectsAsync()
    {
        if (_session is null) return;
        _loading = true;
        _subjects = await _session.GetService<ICatalogService>().GetSubjectsAsync();
        dgvSubjects.DataSource = _subjects.Select(s => new
        {
            s.Id,
            s.SubjectCode,
            s.SubjectName,
            s.Credits,
            DiemDat = s.PassScore,
            SoChuong = s.ChapterCount,
            SoCauHoi = s.QuestionCount
        }).ToList();

        if (dgvSubjects.Columns.Count > 0)
        {
            dgvSubjects.Columns["Id"]!.Visible = false;
            dgvSubjects.Columns["SubjectCode"]!.HeaderText = "Mã môn";
            dgvSubjects.Columns["SubjectName"]!.HeaderText = "Tên môn học";
            dgvSubjects.Columns["Credits"]!.HeaderText = "TC";
            dgvSubjects.Columns["DiemDat"]!.HeaderText = "Điểm đạt";
            dgvSubjects.Columns["SoChuong"]!.HeaderText = "Số chương";
            dgvSubjects.Columns["SoCauHoi"]!.HeaderText = "Số câu hỏi";
        }
        _loading = false;

        if (_subjects.Count > 0 && _selSubjectId == 0)
        {
            _selSubjectId = _subjects[0].Id;
            await LoadChaptersAsync(_selSubjectId);
        }
    }

    private async Task LoadChaptersAsync(int subjectId)
    {
        if (_session is null || subjectId <= 0) return;
        _chapters = await _session.GetService<ICatalogService>().GetChaptersBySubjectAsync(subjectId);
        dgvChapters.DataSource = _chapters.Select(c => new
        {
            c.Id,
            SoChuong = c.ChapterNumber,
            TieuDe = c.Title
        }).ToList();

        if (dgvChapters.Columns.Count > 0)
        {
            dgvChapters.Columns["Id"]!.Visible = false;
            dgvChapters.Columns["SoChuong"]!.HeaderText = "Chương số";
            dgvChapters.Columns["SoChuong"]!.FillWeight = 45;
            dgvChapters.Columns["TieuDe"]!.HeaderText = "Tên chương";
            dgvChapters.Columns["TieuDe"]!.FillWeight = 180;
        }
    }

    private async void dgvSubjects_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvSubjects.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvSubjects.CurrentRow.Cells["Id"].Value);
        var s = _subjects.FirstOrDefault(x => x.Id == id);
        if (s is null) return;

        _selSubjectId = s.Id;
        txtSubCode.Text = s.SubjectCode;
        txtSubName.Text = s.SubjectName;
        numSubCredits.Value = Math.Clamp(s.Credits, 1, 15);
        numSubPass.Value = Math.Clamp(s.PassScore, 0, 10);
        txtSubDesc.Text = s.Description ?? string.Empty;

        _selChapterId = 0;
        txtChapTitle.Text = string.Empty;
        await LoadChaptersAsync(s.Id);
    }

    private void dgvChapters_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvChapters.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvChapters.CurrentRow.Cells["Id"].Value);
        var ch = _chapters.FirstOrDefault(x => x.Id == id);
        if (ch is null) return;

        _selChapterId = ch.Id;
        numChapNum.Value = Math.Clamp(ch.ChapterNumber, 1, 50);
        txtChapTitle.Text = ch.Title;
    }

    private void btnSubNew_Click(object sender, EventArgs e)
    {
        _selSubjectId = 0;
        txtSubCode.Text = txtSubName.Text = txtSubDesc.Text = string.Empty;
        numSubCredits.Value = 3;
        numSubPass.Value = 5.0m;
    }

    private async void btnSubSave_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().SaveSubjectAsync(new SubjectDto
            {
                Id = _selSubjectId,
                SubjectCode = txtSubCode.Text.Trim(),
                SubjectName = txtSubName.Text.Trim(),
                Credits = (int)numSubCredits.Value,
                PassScore = numSubPass.Value,
                Description = txtSubDesc.Text.Trim()
            });
            if (!res.Success) { UiHelper.ShowWarning(res.Message); return; }
            UiHelper.ShowInfo(res.Message);
            await LoadSubjectsAsync();
        });
    }

    private async void btnSubDelete_Click(object sender, EventArgs e)
    {
        if (_session is null || _selSubjectId == 0) return;
        if (!UiHelper.Confirm("Xóa môn học đang chọn?")) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().DeleteSubjectAsync(_selSubjectId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else { UiHelper.ShowInfo(res.Message); btnSubNew_Click(sender, e); await LoadSubjectsAsync(); }
        });
    }

    private async void btnChapSave_Click(object sender, EventArgs e)
    {
        if (_session is null || _selSubjectId <= 0)
        {
            UiHelper.ShowWarning("Vui lòng chọn một môn học trước khi thêm/sửa chương.");
            return;
        }
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().SaveChapterAsync(new ChapterDto
            {
                Id = _selChapterId,
                SubjectId = _selSubjectId,
                ChapterNumber = (int)numChapNum.Value,
                Title = txtChapTitle.Text.Trim()
            });
            if (!res.Success) { UiHelper.ShowWarning(res.Message); return; }
            _selChapterId = 0;
            txtChapTitle.Text = string.Empty;
            await LoadChaptersAsync(_selSubjectId);
            await LoadSubjectsAsync();
        });
    }

    private async void btnChapDelete_Click(object sender, EventArgs e)
    {
        if (_session is null || _selChapterId == 0) return;
        if (!UiHelper.Confirm("Xóa chương đang chọn?")) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().DeleteChapterAsync(_selChapterId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else { _selChapterId = 0; txtChapTitle.Text = string.Empty; await LoadChaptersAsync(_selSubjectId); await LoadSubjectsAsync(); }
        });
    }

    // ==================== 5. ROOMS ====================
    private async Task LoadRoomsAsync()
    {
        if (_session is null) return;
        _loading = true;
        _rooms = await _session.GetService<ICatalogService>().GetRoomsAsync();
        dgvRooms.DataSource = _rooms.Select(r => new
        {
            r.Id,
            r.RoomCode,
            r.RoomName,
            r.Building,
            r.Capacity,
            TrangThai = r.StatusDisplay
        }).ToList();

        if (dgvRooms.Columns.Count > 0)
        {
            dgvRooms.Columns["Id"]!.Visible = false;
            dgvRooms.Columns["RoomCode"]!.HeaderText = "Mã phòng";
            dgvRooms.Columns["RoomName"]!.HeaderText = "Tên phòng thi";
            dgvRooms.Columns["Building"]!.HeaderText = "Tòa nhà / Khu";
            dgvRooms.Columns["Capacity"]!.HeaderText = "Sức chứa";
            dgvRooms.Columns["TrangThai"]!.HeaderText = "Trạng thái";
        }
        _loading = false;
    }

    private void dgvRooms_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvRooms.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvRooms.CurrentRow.Cells["Id"].Value);
        var r = _rooms.FirstOrDefault(x => x.Id == id);
        if (r is null) return;

        _selRoomId = r.Id;
        txtRoomCode.Text = r.RoomCode;
        txtRoomName.Text = r.RoomName;
        txtRoomBuilding.Text = r.Building;
        numRoomCap.Value = Math.Clamp(r.Capacity, 1, 500);
        chkRoomActive.Checked = r.IsActive;
    }

    private void btnRoomNew_Click(object sender, EventArgs e)
    {
        _selRoomId = 0;
        txtRoomCode.Text = txtRoomName.Text = txtRoomBuilding.Text = string.Empty;
        numRoomCap.Value = 30;
        chkRoomActive.Checked = true;
    }

    private async void btnRoomSave_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().SaveRoomAsync(new ExamRoomDto
            {
                Id = _selRoomId,
                RoomCode = txtRoomCode.Text.Trim(),
                RoomName = txtRoomName.Text.Trim(),
                Building = txtRoomBuilding.Text.Trim(),
                Capacity = (int)numRoomCap.Value,
                IsActive = chkRoomActive.Checked
            });
            if (!res.Success) { UiHelper.ShowWarning(res.Message); return; }
            UiHelper.ShowInfo(res.Message);
            btnRoomNew_Click(sender, e);
            await LoadRoomsAsync();
        });
    }

    private async void btnRoomDelete_Click(object sender, EventArgs e)
    {
        if (_session is null || _selRoomId == 0) return;
        if (!UiHelper.Confirm("Xóa phòng thi đang chọn?")) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var res = await _session.GetService<ICatalogService>().DeleteRoomAsync(_selRoomId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else { UiHelper.ShowInfo(res.Message); btnRoomNew_Click(sender, e); await LoadRoomsAsync(); }
        });
    }
}
