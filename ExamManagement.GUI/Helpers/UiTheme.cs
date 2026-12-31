using System.Drawing.Drawing2D;

namespace ExamManagement.GUI.Helpers;

public static class UiTheme
{
    public static readonly Color SidebarBg = Color.FromArgb(30, 41, 59);        // Slate 800
    public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);     // Slate 700
    public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);   // Blue 600
    public static readonly Color ContentBg = Color.FromArgb(241, 245, 249);     // Slate 100
    public static readonly Color CardBg = Color.White;
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryDark = Color.FromArgb(30, 58, 138);
    public static readonly Color Success = Color.FromArgb(5, 150, 105);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Secondary = Color.FromArgb(71, 85, 105);
    public static readonly Color GridAltRow = Color.FromArgb(248, 250, 252);
    public static readonly Color GridSelectBg = Color.FromArgb(219, 234, 254);
    public static readonly Color GridSelectFg = Color.FromArgb(30, 58, 138);
    public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);

    public static void StyleDataGridView(DataGridView dgv, bool readOnly = true)
    {
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.FixedSingle;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = BorderColor;
        dgv.EnableHeadersVisualStyles = false;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.ReadOnly = readOnly;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.RowTemplate.Height = 32;
        dgv.ColumnHeadersHeight = 36;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = PrimaryDark,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 6, 0)
        };

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
            SelectionBackColor = GridSelectBg,
            SelectionForeColor = GridSelectFg,
            Padding = new Padding(6, 2, 6, 2)
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridAltRow,
            ForeColor = Color.FromArgb(15, 23, 42),
            SelectionBackColor = GridSelectBg,
            SelectionForeColor = GridSelectFg
        };
    }

    public static void StyleButton(Button btn, Color bgColor, Color? fgColor = null)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = bgColor;
        btn.ForeColor = fgColor ?? Color.White;
        btn.Cursor = Cursors.Hand;
        btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
    }
}

public static class UiHelper
{
    public static void ShowInfo(string message, string title = "Thông báo")
        => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowWarning(string message, string title = "Cảnh báo")
        => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void ShowError(string message, string title = "Lỗi")
        => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string message, string title = "Xác nhận")
        => MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static async Task RunSafeAsync(Control owner, Func<Task> action)
    {
        try
        {
            owner.Cursor = Cursors.WaitCursor;
            await action();
        }
        catch (Exception ex)
        {
            ShowError($"Đã xảy ra lỗi: {ex.Message}");
        }
        finally
        {
            if (!owner.IsDisposed)
            {
                owner.Cursor = Cursors.Default;
            }
        }
    }
}
