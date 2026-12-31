using System.ComponentModel;
using System.Text;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Forms;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;

namespace ExamManagement.GUI.Controls;

public partial class UcExamPaperManagement : UserControl
{
    private readonly AppSessionManager? _session;
    private List<ExamPaperDto> _papers = new();

    public UcExamPaperManagement()
    {
        InitializeComponent();
    }

    public UcExamPaperManagement(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcExamPaperManagement_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvPapers, readOnly: true);

        bool canEdit = _session.CurrentUser?.Role is UserRole.Admin or UserRole.Lecturer;
        btnCreate.Visible = canEdit;
        btnEdit.Visible = canEdit;
        btnShuffle.Visible = canEdit;
        btnApprove.Visible = _session.CurrentUser?.Role is UserRole.Admin or UserRole.Lecturer or UserRole.AcademicAffairs;
        btnDelete.Visible = canEdit;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var catalog = _session.GetService<ICatalogService>();
            var subjects = await catalog.GetSubjectsAsync();
            var items = new List<SubjectDto> { new() { Id = 0, SubjectName = "-- Tất cả môn học --" } };
            items.AddRange(subjects);
            cboSubject.DataSource = items;
            cboSubject.DisplayMember = nameof(SubjectDto.SubjectName);
            cboSubject.ValueMember = nameof(SubjectDto.Id);

            await LoadPapersAsync();
        });
    }

    private int? GetSelectedPaperId()
    {
        if (dgvPapers.CurrentRow is null) return null;
        return Convert.ToInt32(dgvPapers.CurrentRow.Cells["Id"].Value);
    }

    private async Task LoadPapersAsync()
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamPaperService>();
            int? subId = cboSubject.SelectedValue is int s && s > 0 ? s : null;
            _papers = await svc.GetAllAsync(subId);

            dgvPapers.DataSource = _papers.Select(p => new
            {
                p.Id,
                p.PaperCode,
                p.Title,
                MonHoc = p.SubjectName,
                SoCau = p.QuestionCount,
                ThoiGian = $"{p.DurationMinutes} phút",
                TongDiem = p.TotalScore,
                DeGoc = p.ParentPaperCode ?? "-",
                TrangThai = p.StatusDisplay,
                NguoiTao = p.CreatedByName
            }).ToList();

            if (dgvPapers.Columns.Count > 0)
            {
                dgvPapers.Columns["Id"]!.Visible = false;
                dgvPapers.Columns["PaperCode"]!.HeaderText = "Mã đề";
                dgvPapers.Columns["Title"]!.HeaderText = "Tiêu đề đề thi";
                dgvPapers.Columns["Title"]!.FillWeight = 180;
                dgvPapers.Columns["MonHoc"]!.HeaderText = "Môn học";
                dgvPapers.Columns["SoCau"]!.HeaderText = "Số câu";
                dgvPapers.Columns["ThoiGian"]!.HeaderText = "Thời lượng";
                dgvPapers.Columns["TongDiem"]!.HeaderText = "Tổng điểm";
                dgvPapers.Columns["DeGoc"]!.HeaderText = "Trộn từ đề";
                dgvPapers.Columns["TrangThai"]!.HeaderText = "Trạng thái";
                dgvPapers.Columns["NguoiTao"]!.HeaderText = "Giảng viên soạn";
            }

            if (_papers.Count == 0)
            {
                txtPreview.Text = "Chưa có đề thi nào.";
            }
        });
    }

    private async void dgvPapers_SelectionChanged(object sender, EventArgs e)
    {
        if (_session is null) return;
        var paperId = GetSelectedPaperId();
        if (!paperId.HasValue) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamPaperService>();
            var detail = await svc.GetDetailAsync(paperId.Value);
            if (detail is null) return;

            var sb = new StringBuilder();
            sb.AppendLine($"MÃ ĐỀ: {detail.PaperCode} | {detail.Title}");
            sb.AppendLine($"Môn: {detail.SubjectName} ({detail.SubjectCode}) | Thời lượng: {detail.DurationMinutes} phút | Tổng điểm: {detail.TotalScore:0.##} | {detail.Semester} ({detail.AcademicYear})");
            sb.AppendLine(new string('=', 88));
            int i = 1;
            foreach (var q in detail.Questions.OrderBy(x => x.OrderIndex))
            {
                sb.AppendLine($"Câu {i} ({q.Point:0.##} điểm - {q.QuestionTypeDisplay} / {q.DifficultyDisplay}): {q.Content}");
                if (q.QuestionType == QuestionType.MultipleChoice)
                {
                    var (opts, correct) = q.GetRenderedOptions();
                    foreach (var (lbl, txt) in opts)
                    {
                        sb.AppendLine($"    {lbl}. {txt}");
                    }
                    if (chkIncludeAnswer.Checked)
                    {
                        sb.AppendLine($"    => Đáp án đúng: {correct}");
                    }
                }
                else if (chkIncludeAnswer.Checked && !string.IsNullOrWhiteSpace(q.EssayAnswerGuide))
                {
                    sb.AppendLine($"    => Hướng dẫn chấm: {q.EssayAnswerGuide}");
                }
                sb.AppendLine();
                i++;
            }

            txtPreview.Text = sb.ToString();
        });
    }

    private async void btnFilter_Click(object sender, EventArgs e) => await LoadPapersAsync();

    private async void btnCreate_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        using var frm = new FrmExamPaperBuilder(_session);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await LoadPapersAsync();
        }
    }

    private async void btnEdit_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        var paperId = GetSelectedPaperId();
        if (!paperId.HasValue) return;

        using var frm = new FrmExamPaperBuilder(_session, paperId.Value);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await LoadPapersAsync();
        }
    }

    private async void btnShuffle_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        var paperId = GetSelectedPaperId();
        if (!paperId.HasValue) return;

        int variants = (int)numVariantCount.Value;
        if (!UiHelper.Confirm($"Tạo {variants} mã đề trộn mới (đảo thứ tự câu hỏi và đảo phương án A/B/C/D) từ đề đang chọn?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamPaperService>();
            var res = await svc.ShuffleAndCreateVariantsAsync(new ShufflePaperRequest
            {
                SourcePaperId = paperId.Value,
                VariantCount = variants,
                ShuffleQuestions = true,
                ShuffleOptions = true,
                CreatedByLecturerId = _session.CurrentUser?.LecturerId
            });

            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                await LoadPapersAsync();
            }
        });
    }

    private async void btnApprove_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        var paperId = GetSelectedPaperId();
        if (!paperId.HasValue) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamPaperService>();
            var res = await svc.UpdateStatusAsync(paperId.Value, ExamPaperStatus.Approved);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                await LoadPapersAsync();
            }
        });
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        var paperId = GetSelectedPaperId();
        if (!paperId.HasValue) return;
        if (!UiHelper.Confirm("Xóa đề thi đang chọn?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IExamPaperService>();
            var res = await svc.DeleteAsync(paperId.Value);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                await LoadPapersAsync();
            }
        });
    }

    private async void btnExportWord_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        var paperId = GetSelectedPaperId();
        if (!paperId.HasValue) return;
        var paper = _papers.FirstOrDefault(p => p.Id == paperId.Value);

        using var sfd = new SaveFileDialog
        {
            Filter = "Word Document (*.docx)|*.docx",
            FileName = $"DeThi_{paper?.PaperCode ?? paperId.Value.ToString()}.docx"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var export = _session.GetService<IExportService>();
            var res = await export.ExportExamPaperToDocxAsync(paperId.Value, sfd.FileName, chkIncludeAnswer.Checked);
            if (res.Success) UiHelper.ShowInfo(res.Message);
            else UiHelper.ShowError(res.Message);
        });
    }

    private async void btnExportPdf_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        var paperId = GetSelectedPaperId();
        if (!paperId.HasValue) return;
        var paper = _papers.FirstOrDefault(p => p.Id == paperId.Value);

        using var sfd = new SaveFileDialog
        {
            Filter = "PDF Document (*.pdf)|*.pdf",
            FileName = $"DeThi_{paper?.PaperCode ?? paperId.Value.ToString()}.pdf"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var export = _session.GetService<IExportService>();
            var res = await export.ExportExamPaperToPdfAsync(paperId.Value, sfd.FileName, chkIncludeAnswer.Checked);
            if (res.Success) UiHelper.ShowInfo(res.Message);
            else UiHelper.ShowError(res.Message);
        });
    }

    private void chkIncludeAnswer_CheckedChanged(object sender, EventArgs e)
    {
        dgvPapers_SelectionChanged(sender, e);
    }
}
