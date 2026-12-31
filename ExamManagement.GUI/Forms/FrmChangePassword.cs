using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;

namespace ExamManagement.GUI.Forms;

public partial class FrmChangePassword : Form
{
    private readonly AppSessionManager? _session;

    public FrmChangePassword()
    {
        InitializeComponent();
    }

    public FrmChangePassword(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        if (_session?.CurrentUser is null) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var authService = _session.GetService<IAuthService>();
            var res = await authService.ChangePasswordAsync(new ChangePasswordRequest
            {
                UserId = _session.CurrentUser.UserId,
                CurrentPassword = txtCurrent.Text,
                NewPassword = txtNew.Text,
                ConfirmPassword = txtConfirm.Text
            });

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
