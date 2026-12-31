using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;

namespace ExamManagement.GUI.Forms;

public partial class FrmScoreHistory : Form
{
    private readonly AppSessionManager? _session;
    private readonly int _sessionId;
    private readonly string _sessionTitle = string.Empty;

    public FrmScoreHistory()
    {
        InitializeComponent();
    }

    public FrmScoreHistory(AppSessionManager session, int sessionId, string sessionTitle) : this()
    {
        _session = session;
        _sessionId = sessionId;
        _sessionTitle = sessionTitle;
    }

    private async void FrmScoreHistory_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        UiTheme.StyleDataGridView(dgvHistory, readOnly: true);
        lblSubTitle.Text = $"Ca thi: {_sessionTitle}";

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var grading = _session.GetService<IGradingService>();
            var logs = await grading.GetSessionAuditLogsAsync(_sessionId);
            dgvHistory.DataSource = logs.Select(l => new
            {
                ThoiDiem = l.ChangedAt.ToString("dd/MM/yyyy HH:mm:ss"),
                MaSV = l.StudentCode,
                HoTen = l.StudentName,
                DiemCu = l.OldScore?.ToString("0.00") ?? "-",
                DiemMoi = l.NewScore?.ToString("0.00") ?? "-",
                TrangThaiCu = l.OldStatusDisplay,
                TrangThaiMoi = l.NewStatusDisplay,
                LyDo = l.Reason,
                NguoiSua = l.ChangedByName
            }).ToList();

            if (dgvHistory.Columns.Count > 0)
            {
                dgvHistory.Columns["ThoiDiem"]!.HeaderText = "Thời điểm";
                dgvHistory.Columns["MaSV"]!.HeaderText = "Mã SV";
                dgvHistory.Columns["HoTen"]!.HeaderText = "Họ và tên";
                dgvHistory.Columns["DiemCu"]!.HeaderText = "Điểm cũ";
                dgvHistory.Columns["DiemMoi"]!.HeaderText = "Điểm mới";
                dgvHistory.Columns["TrangThaiCu"]!.HeaderText = "TT cũ";
                dgvHistory.Columns["TrangThaiMoi"]!.HeaderText = "TT mới";
                dgvHistory.Columns["LyDo"]!.HeaderText = "Lý do chỉnh sửa";
                dgvHistory.Columns["NguoiSua"]!.HeaderText = "Người thực hiện";
            }

            lblCount.Text = $"Tổng số bản ghi lịch sử: {logs.Count}";
        });
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();
}
