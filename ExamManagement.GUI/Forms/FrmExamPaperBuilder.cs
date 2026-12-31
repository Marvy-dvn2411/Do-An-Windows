using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;

namespace ExamManagement.GUI.Forms;

public partial class FrmExamPaperBuilder : Form
{
    private readonly AppSessionManager? _session;
    private readonly int? _editingPaperId;
    private List<QuestionDto> _bankQuestions = new();
    private List<ExamPaperQuestionItemDto> _selectedQuestions = new();
    private readonly BindingSource _bankBinding = new();
    private readonly BindingSource _selectedBinding = new();
    private bool _loading;

    public FrmExamPaperBuilder()
    {
        InitializeComponent();
    }

    public FrmExamPaperBuilder(AppSessionManager session, int? editingPaperId = null) : this()
    {
        _session = session;
        _editingPaperId = editingPaperId;
    }

    private async void FrmExamPaperBuilder_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvBank, readOnly: true);
        UiTheme.StyleDataGridView(dgvSelected, readOnly: false);
        dgvSelected.DataError += dgvSelected_DataError;
        ConfigureSelectedGridColumns();

        await UiHelper.RunSafeAsync(this, async () =>
        {
            _loading = true;
            var catalog = _session.GetService<ICatalogService>();
            var subjects = await catalog.GetSubjectsAsync();
            cboSubject.DisplayMember = nameof(SubjectDto.SubjectName);
            cboSubject.ValueMember = nameof(SubjectDto.Id);
            cboSubject.DataSource = subjects;

            cboStatus.DisplayMember = "Text";
            cboStatus.ValueMember = "Value";
            cboStatus.DataSource = Enum.GetValues<ExamPaperStatus>()
                .Select(s => new { Value = s, Text = s.ToVietnamese() }).ToList();

            if (_editingPaperId.HasValue)
            {
                var paperService = _session.GetService<IExamPaperService>();
                var detail = await paperService.GetDetailAsync(_editingPaperId.Value);
                if (detail is not null)
                {
                    Text = $"Chỉnh sửa đề thi - {detail.PaperCode}";
                    txtPaperCode.Text = detail.PaperCode;
                    txtTitle.Text = detail.Title;
                    cboSubject.SelectedValue = detail.SubjectId;
                    numDuration.Value = Math.Clamp(detail.DurationMinutes, 10, 300);
                    txtAcademicYear.Text = detail.AcademicYear;
                    txtSemester.Text = detail.Semester;
                    cboStatus.SelectedValue = detail.Status;
                    _selectedQuestions = detail.Questions.OrderBy(q => q.OrderIndex).ToList();
                }
            }
            else
            {
                txtPaperCode.Text = $"DE-{DateTime.Now:MMddHHmm}";
                txtAcademicYear.Text = "2026-2027";
                txtSemester.Text = "Học kỳ 1";
                numDuration.Value = 60;
            }

            _loading = false;
            await LoadQuestionBankAsync();
            BindSelectedGrid();
        });
    }

    private async void cboSubject_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        await LoadQuestionBankAsync();
    }

    private async Task LoadQuestionBankAsync()
    {
        if (_session is null || cboSubject.SelectedValue is not int subjectId) return;
        var qService = _session.GetService<IQuestionService>();
        _bankQuestions = await qService.SearchAsync(new QuestionFilterDto
        {
            SubjectId = subjectId,
            Keyword = txtSearchBank.Text.Trim(),
            OnlyActive = true
        });

        var bankRows = _bankQuestions.Select(q => new
        {
            q.Id,
            Loai = q.QuestionTypeDisplay,
            DoKho = q.DifficultyDisplay,
            Chuong = q.ChapterDisplay,
            Diem = q.DefaultPoint,
            NoiDung = q.Content
        }).ToList();

        _bankBinding.DataSource = bankRows;
        dgvBank.DataSource = _bankBinding;

        if (dgvBank.Columns.Count > 0)
        {
            dgvBank.Columns["Id"]!.Visible = false;
            dgvBank.Columns["Loai"]!.HeaderText = "Loại";
            dgvBank.Columns["Loai"]!.FillWeight = 60;
            dgvBank.Columns["DoKho"]!.HeaderText = "Độ khó";
            dgvBank.Columns["DoKho"]!.FillWeight = 55;
            dgvBank.Columns["Chuong"]!.HeaderText = "Chương";
            dgvBank.Columns["Chuong"]!.FillWeight = 75;
            dgvBank.Columns["Diem"]!.HeaderText = "Điểm";
            dgvBank.Columns["Diem"]!.FillWeight = 45;
            dgvBank.Columns["NoiDung"]!.HeaderText = "Nội dung câu hỏi";
            dgvBank.Columns["NoiDung"]!.FillWeight = 220;
        }
    }

    private void ConfigureSelectedGridColumns()
    {
        dgvSelected.DataSource = null;
        dgvSelected.Columns.Clear();
        dgvSelected.AutoGenerateColumns = false;
        dgvSelected.Columns.Add(new DataGridViewTextBoxColumn { Name = "OrderIndex", HeaderText = "STT", DataPropertyName = "OrderIndex", ReadOnly = true, FillWeight = 35 });
        dgvSelected.Columns.Add(new DataGridViewTextBoxColumn { Name = "QuestionTypeDisplay", HeaderText = "Loại", DataPropertyName = "QuestionTypeDisplay", ReadOnly = true, FillWeight = 60 });
        dgvSelected.Columns.Add(new DataGridViewTextBoxColumn { Name = "DifficultyDisplay", HeaderText = "Độ khó", DataPropertyName = "DifficultyDisplay", ReadOnly = true, FillWeight = 55 });
        dgvSelected.Columns.Add(new DataGridViewTextBoxColumn { Name = "Point", HeaderText = "Điểm", DataPropertyName = "Point", ReadOnly = false, FillWeight = 50 });
        dgvSelected.Columns.Add(new DataGridViewTextBoxColumn { Name = "Content", HeaderText = "Nội dung câu hỏi", DataPropertyName = "Content", ReadOnly = true, FillWeight = 220 });

        _selectedBinding.AllowNew = false;
        _selectedBinding.DataSource = new BindingList<ExamPaperQuestionItemDto>();
        dgvSelected.DataSource = _selectedBinding;
    }

    private void BindSelectedGrid()
    {
        dgvSelected.EndEdit();
        for (int i = 0; i < _selectedQuestions.Count; i++)
        {
            _selectedQuestions[i].OrderIndex = i + 1;
        }

        _selectedBinding.DataSource = new BindingList<ExamPaperQuestionItemDto>(_selectedQuestions.ToList());
        _selectedBinding.ResetBindings(false);
        UpdateTotalSummary();
    }

    private void dgvSelected_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        UiHelper.ShowWarning("Giá trị điểm không hợp lệ. Vui lòng nhập số thập phân hợp lệ (ví dụ: 0.5 hoặc 1.0).");
        e.Cancel = true;
    }

    private void UpdateTotalSummary()
    {
        decimal total = _selectedQuestions.Sum(q => q.Point);
        lblTotalScore.Text = $"Tổng số câu: {_selectedQuestions.Count} | Tổng điểm: {total:0.##}";
    }

    private async void btnSearchBank_Click(object sender, EventArgs e)
    {
        await UiHelper.RunSafeAsync(this, LoadQuestionBankAsync);
    }

    private void btnAddQuestion_Click(object sender, EventArgs e)
    {
        if (dgvBank.CurrentRow is null) return;
        int qId = Convert.ToInt32(dgvBank.CurrentRow.Cells["Id"].Value);
        if (_selectedQuestions.Any(x => x.QuestionId == qId))
        {
            UiHelper.ShowWarning("Câu hỏi này đã có trong đề thi.");
            return;
        }

        var src = _bankQuestions.FirstOrDefault(q => q.Id == qId);
        if (src is null) return;

        _selectedQuestions.Add(new ExamPaperQuestionItemDto
        {
            QuestionId = src.Id,
            OrderIndex = _selectedQuestions.Count + 1,
            Point = src.DefaultPoint,
            QuestionType = src.QuestionType,
            Difficulty = src.Difficulty,
            ChapterDisplay = src.ChapterDisplay,
            Content = src.Content,
            OptionA = src.OptionA,
            OptionB = src.OptionB,
            OptionC = src.OptionC,
            OptionD = src.OptionD,
            CorrectOption = src.CorrectOption,
            EssayAnswerGuide = src.EssayAnswerGuide,
            ShuffledOptionOrder = "A,B,C,D"
        });

        BindSelectedGrid();
    }

    private async void btnAutoGenerate_Click(object sender, EventArgs e)
    {
        if (_session is null || cboSubject.SelectedValue is not int subjectId) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var paperService = _session.GetService<IExamPaperService>();
            var res = await paperService.AutoGenerateQuestionsAsync(new AutoGeneratePaperRequest
            {
                SubjectId = subjectId,
                EasyCount = (int)numEasy.Value,
                MediumCount = (int)numMedium.Value,
                HardCount = (int)numHard.Value,
                TargetTotalScore = numTargetScore.Value
            });

            if (!res.Success || res.Data is null)
            {
                UiHelper.ShowWarning(res.Message, "Không đủ câu hỏi trong ngân hàng");
                return;
            }

            _selectedQuestions = res.Data;
            BindSelectedGrid();
            UiHelper.ShowInfo(res.Message);
        });
    }

    private void btnRemoveQuestion_Click(object sender, EventArgs e)
    {
        if (dgvSelected.CurrentRow is null) return;
        int idx = dgvSelected.CurrentRow.Index;
        if (idx >= 0 && idx < _selectedQuestions.Count)
        {
            _selectedQuestions.RemoveAt(idx);
            BindSelectedGrid();
        }
    }

    private void btnMoveUp_Click(object sender, EventArgs e)
    {
        if (dgvSelected.CurrentRow is null) return;
        int idx = dgvSelected.CurrentRow.Index;
        if (idx > 0 && idx < _selectedQuestions.Count)
        {
            (_selectedQuestions[idx - 1], _selectedQuestions[idx]) = (_selectedQuestions[idx], _selectedQuestions[idx - 1]);
            BindSelectedGrid();
            if (idx - 1 < dgvSelected.Rows.Count)
            {
                dgvSelected.ClearSelection();
                dgvSelected.Rows[idx - 1].Selected = true;
                dgvSelected.CurrentCell = dgvSelected.Rows[idx - 1].Cells[0];
            }
        }
    }

    private void btnMoveDown_Click(object sender, EventArgs e)
    {
        if (dgvSelected.CurrentRow is null) return;
        int idx = dgvSelected.CurrentRow.Index;
        if (idx >= 0 && idx < _selectedQuestions.Count - 1)
        {
            (_selectedQuestions[idx + 1], _selectedQuestions[idx]) = (_selectedQuestions[idx], _selectedQuestions[idx + 1]);
            BindSelectedGrid();
            if (idx + 1 < dgvSelected.Rows.Count)
            {
                dgvSelected.ClearSelection();
                dgvSelected.Rows[idx + 1].Selected = true;
                dgvSelected.CurrentCell = dgvSelected.Rows[idx + 1].Cells[0];
            }
        }
    }

    private void dgvSelected_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        if (_selectedBinding.DataSource is BindingList<ExamPaperQuestionItemDto> list)
        {
            _selectedQuestions = list.ToList();
        }
        UpdateTotalSummary();
    }

    private async void btnSavePaper_Click(object sender, EventArgs e)
    {
        if (_session is null || cboSubject.SelectedValue is not int subjectId) return;
        dgvSelected.EndEdit();

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var paperService = _session.GetService<IExamPaperService>();
            var req = new SaveExamPaperRequest
            {
                Id = _editingPaperId ?? 0,
                PaperCode = txtPaperCode.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                SubjectId = subjectId,
                DurationMinutes = (int)numDuration.Value,
                AcademicYear = txtAcademicYear.Text.Trim(),
                Semester = txtSemester.Text.Trim(),
                CreatedByLecturerId = _session.CurrentUser?.LecturerId,
                Status = cboStatus.SelectedValue is ExamPaperStatus st ? st : ExamPaperStatus.Draft,
                Questions = _selectedQuestions.Select((q, i) => new ExamPaperQuestionSelectionDto
                {
                    QuestionId = q.QuestionId,
                    OrderIndex = i + 1,
                    Point = q.Point,
                    ShuffledOptionOrder = q.ShuffledOptionOrder
                }).ToList()
            };

            var res = await paperService.SaveAsync(req);
            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message);
                return;
            }

            UiHelper.ShowInfo(res.Message);
            DialogResult = DialogResult.OK;
            Close();
        });
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
