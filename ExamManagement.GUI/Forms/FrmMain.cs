using System.ComponentModel;
using ExamManagement.GUI.Controls;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.Enums;

namespace ExamManagement.GUI.Forms;

public partial class FrmMain : Form
{
    private readonly AppSessionManager? _session;
    private Button? _activeNavButton;

    public FrmMain()
    {
        InitializeComponent();
    }

    public FrmMain(AppSessionManager session) : this()
    {
        _session = session;
    }

    private void FrmMain_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session?.CurrentUser is null) return;

        var user = _session.CurrentUser;
        lblUserInfo.Text = $"{user.FullName}  |  {user.RoleDisplay} ({user.Username})";

        ApplyRolePermissions(user.Role);

        // Mở màn hình mặc định phù hợp với vai trò
        if (user.Role == UserRole.Student)
        {
            OpenControl(new UcStudentPortal(_session), btnNavStudentPortal, "Cổng tra cứu Sinh viên");
        }
        else
        {
            OpenControl(new UcDashboard(_session), btnNavDashboard, "Tổng quan hệ thống");
        }
    }

    private void ApplyRolePermissions(UserRole role)
    {
        btnNavDashboard.Visible = role is UserRole.Admin or UserRole.AcademicAffairs or UserRole.Lecturer;
        btnNavUsers.Visible = role == UserRole.Admin;
        btnNavCatalog.Visible = role is UserRole.Admin or UserRole.AcademicAffairs or UserRole.Lecturer;
        btnNavQuestions.Visible = role is UserRole.Admin or UserRole.AcademicAffairs or UserRole.Lecturer;
        btnNavExamPapers.Visible = role is UserRole.Admin or UserRole.AcademicAffairs or UserRole.Lecturer;
        btnNavScheduling.Visible = role is UserRole.Admin or UserRole.AcademicAffairs;
        btnNavGrading.Visible = role is UserRole.Admin or UserRole.AcademicAffairs or UserRole.Lecturer;
        btnNavProctor.Visible = role == UserRole.Lecturer;
        btnNavStudentPortal.Visible = role == UserRole.Student;
        btnNavReports.Visible = role is UserRole.Admin or UserRole.AcademicAffairs or UserRole.Lecturer;
    }

    private void OpenControl(UserControl control, Button navButton, string screenTitle)
    {
        foreach (Control old in pnlContent.Controls)
        {
            old.Dispose();
        }
        pnlContent.Controls.Clear();

        control.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(control);
        lblScreenTitle.Text = screenTitle;

        if (_activeNavButton is not null)
        {
            _activeNavButton.BackColor = UiTheme.SidebarBg;
        }
        _activeNavButton = navButton;
        _activeNavButton.BackColor = UiTheme.SidebarActive;
    }

    private void btnNavDashboard_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcDashboard(_session), btnNavDashboard, "Tổng quan hệ thống");
    }

    private void btnNavUsers_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcUserManagement(_session), btnNavUsers, "Quản lý Tài khoản & Phân quyền");
    }

    private void btnNavCatalog_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcAcademicCatalog(_session), btnNavCatalog, "Quản lý Danh mục Học vụ");
    }

    private void btnNavQuestions_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcQuestionBank(_session), btnNavQuestions, "Ngân hàng Câu hỏi");
    }

    private void btnNavExamPapers_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcExamPaperManagement(_session), btnNavExamPapers, "Quản lý Đề thi & Xuất đề");
    }

    private void btnNavScheduling_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcExamScheduling(_session), btnNavScheduling, "Xếp lịch Ca thi & Phân công Giám thị");
    }

    private void btnNavGrading_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcGrading(_session), btnNavGrading, "Nhập điểm & Kiểm soát bảng điểm");
    }

    private void btnNavProctor_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcProctorSchedule(_session), btnNavProctor, "Lịch coi thi Giám thị");
    }

    private void btnNavStudentPortal_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcStudentPortal(_session), btnNavStudentPortal, "Cổng tra cứu Sinh viên");
    }

    private void btnNavReports_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        OpenControl(new UcReports(_session), btnNavReports, "Thống kê, Biểu đồ & Báo cáo");
    }

    private void btnChangePassword_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        using var frm = new FrmChangePassword(_session);
        frm.ShowDialog(this);
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        if (!UiHelper.Confirm("Bạn có chắc muốn đăng xuất khỏi hệ thống?")) return;
        DialogResult = DialogResult.Retry;
        Close();
    }
}
