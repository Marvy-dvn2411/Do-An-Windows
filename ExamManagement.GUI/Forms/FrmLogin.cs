using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Forms;

public partial class FrmLogin : Form
{
    private readonly AppSessionManager? _session;

    public FrmLogin()
    {
        InitializeComponent();
    }

    public FrmLogin(AppSessionManager session) : this()
    {
        _session = session;
    }

    private void FrmLogin_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        txtUsername.Focus();
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        if (_session is null) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            btnLogin.Enabled = false;
            try
            {
                var authService = _session.GetService<IAuthService>();
                var result = await authService.LoginAsync(new LoginRequest
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text
                });

                if (!result.Success || result.Data is null)
                {
                    UiHelper.ShowWarning(result.Message, "Đăng nhập thất bại");
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }

                _session.CurrentUser = result.Data;
                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                if (!IsDisposed) btnLogin.Enabled = true;
            }
        });
    }

    private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void btnDbConfig_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        using var cfg = new FrmDatabaseConfig(_session);
        if (cfg.ShowDialog(this) == DialogResult.OK)
        {
            UiHelper.ShowInfo("Đã cập nhật cấu hình kết nối CSDL thành công.");
        }
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void lnkDemoAdmin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        txtUsername.Text = "admin";
        txtPassword.Text = "Admin@123";
    }

    private void lnkDemoGiaoVu_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        txtUsername.Text = "giaovu";
        txtPassword.Text = "Giaovu@123";
    }

    private void lnkDemoGiangVien_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        txtUsername.Text = "gv001";
        txtPassword.Text = "Gv@123456";
    }

    private void lnkDemoSinhVien_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        txtUsername.Text = "sv001";
        txtPassword.Text = "Sv@123456";
    }
}
