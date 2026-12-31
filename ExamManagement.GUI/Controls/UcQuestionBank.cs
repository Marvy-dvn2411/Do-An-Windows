using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;

namespace ExamManagement.GUI.Controls;

public partial class UcQuestionBank : UserControl
{
    private readonly AppSessionManager? _session;
    private List<QuestionDto> _questions = new();
    private List<SubjectDto> _subjects = new();
    private int _selectedId;
    private bool _loading;

    public UcQuestionBank()
    {
        InitializeComponent();
    }

    public UcQuestionBank(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcQuestionBank_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvQuestions, readOnly: true);

        bool canEdit = _session.CurrentUser?.Role is UserRole.Admin or UserRole.Lecturer;
        btnNew.Visible = canEdit;
        btnSave.Visible = canEdit;
        btnDelete.Visible = canEdit;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            _loading = true;
            var catalog = _session.GetService<ICatalogService>();
            _subjects = await catalog.GetSubjectsAsync();

            var filterSubs = new List<SubjectDto> { new() { Id = 0, SubjectName = "-- Tất cả môn học --" } };
            filterSubs.AddRange(_subjects);
            cboFilterSubject.DataSource = filterSubs;
            cboFilterSubject.DisplayMember = nameof(SubjectDto.SubjectName);
            cboFilterSubject.ValueMember = nameof(SubjectDto.Id);

            cboSubject.DataSource = _subjects.ToList();
            cboSubject.DisplayMember = nameof(SubjectDto.SubjectName);
            cboSubject.ValueMember = nameof(SubjectDto.Id);

            var filterTypes = new List<object> { new { Value = (QuestionType?)null, Text = "-- Tất cả loại --" } };
            filterTypes.AddRange(Enum.GetValues<QuestionType>().Select(x => (object)new { Value = (QuestionType?)x, Text = x.ToVietnamese() }));
            cboFilterType.DataSource = filterTypes;
            cboFilterType.DisplayMember = "Text";
            cboFilterType.ValueMember = "Value";

            var filterDiffs = new List<object> { new { Value = (DifficultyLevel?)null, Text = "-- Tất cả độ khó --" } };
            filterDiffs.AddRange(Enum.GetValues<DifficultyLevel>().Select(x => (object)new { Value = (DifficultyLevel?)x, Text = x.ToVietnamese() }));
            cboFilterDiff.DataSource = filterDiffs;
            cboFilterDiff.DisplayMember = "Text";
            cboFilterDiff.ValueMember = "Value";

            cboType.DataSource = Enum.GetValues<QuestionType>().Select(x => new { Value = x, Text = x.ToVietnamese() }).ToList();
            cboType.DisplayMember = "Text";
            cboType.ValueMember = "Value";

            cboDifficulty.DataSource = Enum.GetValues<DifficultyLevel>().Select(x => new { Value = x, Text = x.ToVietnamese() }).ToList();
            cboDifficulty.DisplayMember = "Text";
            cboDifficulty.ValueMember = "Value";

            cboCorrect.Items.Clear();
            cboCorrect.Items.AddRange(new object[] { "A", "B", "C", "D" });
            cboCorrect.SelectedIndex = 0;

            _loading = false;
            await LoadChaptersForEditorAsync();
            ToggleQuestionTypeFields();
            await SearchQuestionsAsync();
        });
    }

    private async Task LoadChaptersForEditorAsync()
    {
        if (_session is null || cboSubject.SelectedValue is not int subId) return;
        var catalog = _session.GetService<ICatalogService>();
        var chapters = await catalog.GetChaptersBySubjectAsync(subId);
        var items = new List<ChapterDto> { new() { Id = 0, ChapterNumber = 0, Title = "Chung (không chọn chương)" } };
        items.AddRange(chapters);
        cboChapter.DataSource = items;
        cboChapter.DisplayMember = nameof(ChapterDto.DisplayName);
        cboChapter.ValueMember = nameof(ChapterDto.Id);
    }

    private async Task SearchQuestionsAsync()
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IQuestionService>();
            int? subId = cboFilterSubject.SelectedValue is int s && s > 0 ? s : null;
            _questions = await svc.SearchAsync(new QuestionFilterDto
            {
                SubjectId = subId,
                QuestionType = cboFilterType.SelectedValue as QuestionType?,
                Difficulty = cboFilterDiff.SelectedValue as DifficultyLevel?,
                Keyword = txtSearch.Text.Trim(),
                OnlyActive = true
            });

            dgvQuestions.DataSource = _questions.Select(q => new
            {
                q.Id,
                Mon = q.SubjectName,
                Chuong = q.ChapterDisplay,
                Loai = q.QuestionTypeDisplay,
                DoKho = q.DifficultyDisplay,
                Diem = q.DefaultPoint,
                NoiDung = q.Content
            }).ToList();

            if (dgvQuestions.Columns.Count > 0)
            {
                dgvQuestions.Columns["Id"]!.Visible = false;
                dgvQuestions.Columns["Mon"]!.HeaderText = "Môn học";
                dgvQuestions.Columns["Mon"]!.FillWeight = 90;
                dgvQuestions.Columns["Chuong"]!.HeaderText = "Chương";
                dgvQuestions.Columns["Chuong"]!.FillWeight = 75;
                dgvQuestions.Columns["Loai"]!.HeaderText = "Loại";
                dgvQuestions.Columns["Loai"]!.FillWeight = 60;
                dgvQuestions.Columns["DoKho"]!.HeaderText = "Độ khó";
                dgvQuestions.Columns["DoKho"]!.FillWeight = 55;
                dgvQuestions.Columns["Diem"]!.HeaderText = "Điểm";
                dgvQuestions.Columns["Diem"]!.FillWeight = 40;
                dgvQuestions.Columns["NoiDung"]!.HeaderText = "Nội dung câu hỏi";
                dgvQuestions.Columns["NoiDung"]!.FillWeight = 200;
            }
        });
    }

    private void ToggleQuestionTypeFields()
    {
        bool isMc = cboType.SelectedValue is QuestionType qt && qt == QuestionType.MultipleChoice;
        pnlMcOptions.Visible = isMc;
        pnlEssayGuide.Visible = !isMc;
    }

    private void ClearForm()
    {
        _selectedId = 0;
        txtContent.Text = string.Empty;
        txtOptA.Text = string.Empty;
        txtOptB.Text = string.Empty;
        txtOptC.Text = string.Empty;
        txtOptD.Text = string.Empty;
        cboCorrect.SelectedIndex = 0;
        txtEssayGuide.Text = string.Empty;
        numPoint.Value = 1.0m;
        lblMode.Text = "Thêm câu hỏi mới";
    }

    private async void cboSubject_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        await LoadChaptersForEditorAsync();
    }

    private void cboType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        ToggleQuestionTypeFields();
    }

    private async void dgvQuestions_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading || dgvQuestions.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvQuestions.CurrentRow.Cells["Id"].Value);
        var q = _questions.FirstOrDefault(x => x.Id == id);
        if (q is null) return;

        _loading = true;
        _selectedId = q.Id;
        cboSubject.SelectedValue = q.SubjectId;
        await LoadChaptersForEditorAsync();
        cboChapter.SelectedValue = q.ChapterId ?? 0;
        cboType.SelectedValue = q.QuestionType;
        cboDifficulty.SelectedValue = q.Difficulty;
        numPoint.Value = Math.Clamp(q.DefaultPoint, 0.25m, 10m);
        txtContent.Text = q.Content;
        txtOptA.Text = q.OptionA ?? string.Empty;
        txtOptB.Text = q.OptionB ?? string.Empty;
        txtOptC.Text = q.OptionC ?? string.Empty;
        txtOptD.Text = q.OptionD ?? string.Empty;
        cboCorrect.SelectedItem = string.IsNullOrWhiteSpace(q.CorrectOption) ? "A" : q.CorrectOption;
        txtEssayGuide.Text = q.EssayAnswerGuide ?? string.Empty;
        lblMode.Text = $"Đang sửa câu hỏi #{q.Id}";
        _loading = false;
        ToggleQuestionTypeFields();
    }

    private async void btnSearch_Click(object sender, EventArgs e) => await SearchQuestionsAsync();
    private void btnNew_Click(object sender, EventArgs e) => ClearForm();

    private async void btnSave_Click(object sender, EventArgs e)
    {
        if (_session is null || cboSubject.SelectedValue is not int subId) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IQuestionService>();
            var dto = new QuestionDto
            {
                Id = _selectedId,
                SubjectId = subId,
                ChapterId = cboChapter.SelectedValue is int cid && cid > 0 ? cid : null,
                QuestionType = cboType.SelectedValue is QuestionType qt ? qt : QuestionType.MultipleChoice,
                Difficulty = cboDifficulty.SelectedValue is DifficultyLevel dl ? dl : DifficultyLevel.Medium,
                Content = txtContent.Text.Trim(),
                OptionA = txtOptA.Text.Trim(),
                OptionB = txtOptB.Text.Trim(),
                OptionC = txtOptC.Text.Trim(),
                OptionD = txtOptD.Text.Trim(),
                CorrectOption = cboCorrect.SelectedItem?.ToString() ?? "A",
                EssayAnswerGuide = txtEssayGuide.Text.Trim(),
                DefaultPoint = numPoint.Value,
                CreatedByLecturerId = _session.CurrentUser?.LecturerId,
                IsActive = true
            };

            var res = await svc.SaveAsync(dto);
            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message);
                return;
            }

            UiHelper.ShowInfo(res.Message);
            ClearForm();
            await SearchQuestionsAsync();
        });
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (_session is null || _selectedId == 0) return;
        if (!UiHelper.Confirm("Xóa câu hỏi đang chọn khỏi ngân hàng?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IQuestionService>();
            var res = await svc.DeleteAsync(_selectedId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                ClearForm();
                await SearchQuestionsAsync();
            }
        });
    }
}
