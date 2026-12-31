using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Forms;

public partial class FrmDatabaseConfig : Form
{
    private readonly AppSessionManager? _session;

    public FrmDatabaseConfig()
    {
        InitializeComponent();
    }

    public FrmDatabaseConfig(AppSessionManager session) : this()
    {
        _session = session;
    }

    private void FrmDatabaseConfig_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_session is null) return;

        var dbService = _session.GetService<IDatabaseService>();
        var cfg = dbService.ParseConnectionString(_session.ConnectionString);

        txtServer.Text = cfg.Server;
        txtDatabase.Text = cfg.Database;
        rdoWindowsAuth.Checked = cfg.IntegratedSecurity;
        rdoSqlAuth.Checked = !cfg.IntegratedSecurity;
        txtSqlUser.Text = cfg.Username;
        txtSqlPassword.Text = cfg.Password;
        chkTrustCert.Checked = cfg.TrustServerCertificate;
        ToggleSqlCredentials();
    }

    private void AuthMode_CheckedChanged(object sender, EventArgs e)
    {
        ToggleSqlCredentials();
    }

    private void ToggleSqlCredentials()
    {
        bool sqlAuth = rdoSqlAuth.Checked;
        txtSqlUser.Enabled = sqlAuth;
        txtSqlPassword.Enabled = sqlAuth;
    }

    private DatabaseConfigDto BuildDto() => new()
    {
        Server = txtServer.Text.Trim(),
        Database = txtDatabase.Text.Trim(),
        IntegratedSecurity = rdoWindowsAuth.Checked,
        Username = txtSqlUser.Text.Trim(),
        Password = txtSqlPassword.Text,
        TrustServerCertificate = chkTrustCert.Checked
    };

    private async void btnTest_Click(object sender, EventArgs e)
    {
        if (_session is null) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            btnTest.Enabled = false;
            try
            {
                var dbService = _session.GetService<IDatabaseService>();
                var res = await dbService.TestConnectionAsync(BuildDto().BuildConnectionString());
                if (res.Success)
                {
                    UiHelper.ShowInfo(res.Message, "Kiểm tra kết nối");
                }
                else
                {
                    UiHelper.ShowError(res.Message, "Kết nối thất bại");
                }
            }
            finally
            {
                if (!IsDisposed) btnTest.Enabled = true;
            }
        });
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        var dto = BuildDto();
        if (string.IsNullOrWhiteSpace(dto.Server) || string.IsNullOrWhiteSpace(dto.Database))
        {
            UiHelper.ShowWarning("Vui lòng nhập đầy đủ Tên Server và Tên Database.");
            return;
        }

        await UiHelper.RunSafeAsync(this, async () =>
        {
            btnSave.Enabled = false;
            try
            {
                var connStr = dto.BuildConnectionString();
                var dbService = _session.GetService<IDatabaseService>();
                var test = await dbService.TestConnectionAsync(connStr);
                if (!test.Success)
                {
                    if (!UiHelper.Confirm($"{test.Message}\n\nBạn vẫn muốn lưu cấu hình này?"))
                    {
                        return;
                    }
                }

                _session.SaveAndApplyConnectionString(connStr);
                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                if (!IsDisposed) btnSave.Enabled = true;
            }
        });
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
