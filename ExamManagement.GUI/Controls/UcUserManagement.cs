using System.ComponentModel;
using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Helpers;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;

namespace ExamManagement.GUI.Controls;

public partial class UcUserManagement : UserControl
{
    private readonly AppSessionManager? _session;
    private List<UserDto> _users = new();
    private int _selectedId;

    public UcUserManagement()
    {
        InitializeComponent();
    }

    public UcUserManagement(AppSessionManager session) : this()
    {
        _session = session;
    }

    private async void UcUserManagement_Load(object sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        UiTheme.StyleDataGridView(dgvUsers, readOnly: true);

        var filterRoles = new List<object> { new { Value = (UserRole?)null, Text = "-- Tất cả vai trò --" } };
        filterRoles.AddRange(Enum.GetValues<UserRole>().Select(r => (object)new { Value = (UserRole?)r, Text = r.ToVietnamese() }));
        cboFilterRole.DataSource = filterRoles;
        cboFilterRole.DisplayMember = "Text";
        cboFilterRole.ValueMember = "Value";

        cboRole.DataSource = Enum.GetValues<UserRole>().Select(r => new { Value = r, Text = r.ToVietnamese() }).ToList();
        cboRole.DisplayMember = "Text";
        cboRole.ValueMember = "Value";

        await LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IUserService>();
            var role = cboFilterRole.SelectedValue as UserRole?;
            _users = await svc.GetAllAsync(role, txtSearch.Text.Trim());

            dgvUsers.DataSource = _users.Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                VaiTro = u.RoleDisplay,
                u.Email,
                u.Phone,
                TrangThai = u.StatusDisplay,
                NgayTao = u.CreatedAt.ToString("dd/MM/yyyy")
            }).ToList();

            if (dgvUsers.Columns.Count > 0)
            {
                dgvUsers.Columns["Id"]!.Visible = false;
                dgvUsers.Columns["Username"]!.HeaderText = "Tên đăng nhập";
                dgvUsers.Columns["FullName"]!.HeaderText = "Họ và tên";
                dgvUsers.Columns["VaiTro"]!.HeaderText = "Vai trò";
                dgvUsers.Columns["Email"]!.HeaderText = "Email";
                dgvUsers.Columns["Phone"]!.HeaderText = "Điện thoại";
                dgvUsers.Columns["TrangThai"]!.HeaderText = "Trạng thái";
                dgvUsers.Columns["NgayTao"]!.HeaderText = "Ngày tạo";
            }
        });
    }

    private void ClearForm()
    {
        _selectedId = 0;
        txtUsername.Text = string.Empty;
        txtFullName.Text = string.Empty;
        txtEmail.Text = string.Empty;
        txtPhone.Text = string.Empty;
        txtPassword.Text = string.Empty;
        cboRole.SelectedValue = UserRole.AcademicAffairs;
        chkActive.Checked = true;
        lblFormMode.Text = "Thêm mới tài khoản";
    }

    private void dgvUsers_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow is null) return;
        int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);
        var u = _users.FirstOrDefault(x => x.Id == id);
        if (u is null) return;

        _selectedId = u.Id;
        txtUsername.Text = u.Username;
        txtFullName.Text = u.FullName;
        txtEmail.Text = u.Email ?? string.Empty;
        txtPhone.Text = u.Phone ?? string.Empty;
        txtPassword.Text = string.Empty;
        cboRole.SelectedValue = u.Role;
        chkActive.Checked = u.IsActive;
        lblFormMode.Text = $"Đang sửa: {u.Username}";
    }

    private async void btnSearch_Click(object sender, EventArgs e) => await LoadUsersAsync();
    private void btnNew_Click(object sender, EventArgs e) => ClearForm();

    private async void btnSave_Click(object sender, EventArgs e)
    {
        if (_session is null) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IUserService>();
            var res = await svc.SaveAsync(new SaveUserRequest
            {
                Id = _selectedId,
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Role = cboRole.SelectedValue is UserRole r ? r : UserRole.Student,
                IsActive = chkActive.Checked
            });

            if (!res.Success)
            {
                UiHelper.ShowWarning(res.Message);
                return;
            }

            UiHelper.ShowInfo(res.Message);
            ClearForm();
            await LoadUsersAsync();
        });
    }

    private async void btnToggleLock_Click(object sender, EventArgs e)
    {
        if (_session is null || _selectedId == 0) return;
        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IUserService>();
            var res = await svc.ToggleActiveAsync(_selectedId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else UiHelper.ShowInfo(res.Message);
            await LoadUsersAsync();
        });
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (_session?.CurrentUser is null || _selectedId == 0) return;
        if (!UiHelper.Confirm("Xóa tài khoản đang chọn?")) return;

        await UiHelper.RunSafeAsync(this, async () =>
        {
            var svc = _session.GetService<IUserService>();
            var res = await svc.DeleteAsync(_selectedId, _session.CurrentUser.UserId);
            if (!res.Success) UiHelper.ShowWarning(res.Message);
            else
            {
                UiHelper.ShowInfo(res.Message);
                ClearForm();
                await LoadUsersAsync();
            }
        });
    }
}
