namespace ExamManagement.GUI.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblBrandDesc = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.grpDemo = new System.Windows.Forms.GroupBox();
            this.lnkDemoSinhVien = new System.Windows.Forms.LinkLabel();
            this.lnkDemoGiangVien = new System.Windows.Forms.LinkLabel();
            this.lnkDemoGiaoVu = new System.Windows.Forms.LinkLabel();
            this.lnkDemoAdmin = new System.Windows.Forms.LinkLabel();
            this.btnDbConfig = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblLoginHeader = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.grpDemo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlLeft.Controls.Add(this.lblBrandDesc);
            this.pnlLeft.Controls.Add(this.lblBrandSub);
            this.pnlLeft.Controls.Add(this.lblBrandTitle);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(300, 470);
            this.pnlLeft.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(24, 90);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(252, 72);
            this.lblBrandTitle.TabIndex = 0;
            this.lblBrandTitle.Text = "HỆ THỐNG QUẢN LÝ THI CỬ";
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblBrandSub.Location = new System.Drawing.Point(24, 174);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(252, 28);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = ".NET 10 • EF Core • SQL Server";
            // 
            // lblBrandDesc
            // 
            this.lblBrandDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBrandDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblBrandDesc.Location = new System.Drawing.Point(24, 214);
            this.lblBrandDesc.Name = "lblBrandDesc";
            this.lblBrandDesc.Size = new System.Drawing.Size(252, 180);
            this.lblBrandDesc.TabIndex = 2;
            this.lblBrandDesc.Text = "• Quản lý sinh viên, môn học, phòng thi\r\n• Ngân hàng câu hỏi & trộn mã đề\r\n• Xếp lịch thi thông minh chống trùng\r\n• Nhập điểm, khóa điểm & lịch sử sửa\r\n• Thống kê biểu đồ & xuất Excel/Word/PDF";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.grpDemo);
            this.pnlRight.Controls.Add(this.btnDbConfig);
            this.pnlRight.Controls.Add(this.btnExit);
            this.pnlRight.Controls.Add(this.btnLogin);
            this.pnlRight.Controls.Add(this.chkShowPassword);
            this.pnlRight.Controls.Add(this.txtPassword);
            this.pnlRight.Controls.Add(this.lblPassword);
            this.pnlRight.Controls.Add(this.txtUsername);
            this.pnlRight.Controls.Add(this.lblUsername);
            this.pnlRight.Controls.Add(this.lblLoginHeader);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(300, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(420, 470);
            this.pnlRight.TabIndex = 1;
            // 
            // lblLoginHeader
            // 
            this.lblLoginHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLoginHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblLoginHeader.Location = new System.Drawing.Point(36, 28);
            this.lblLoginHeader.Name = "lblLoginHeader";
            this.lblLoginHeader.Size = new System.Drawing.Size(348, 36);
            this.lblLoginHeader.TabIndex = 0;
            this.lblLoginHeader.Text = "ĐĂNG NHẬP HỆ THỐNG";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(36, 82);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(107, 17);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Tên đăng nhập";
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtUsername.Location = new System.Drawing.Point(36, 104);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(348, 26);
            this.txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.Location = new System.Drawing.Point(36, 146);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(70, 17);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Mật khẩu";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPassword.Location = new System.Drawing.Point(36, 168);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(348, 26);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowPassword.Location = new System.Drawing.Point(36, 204);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(124, 19);
            this.chkShowPassword.TabIndex = 5;
            this.chkShowPassword.Text = "Hiển thị mật khẩu";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(36, 240);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(218, 40);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(264, 240);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(120, 40);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnDbConfig
            // 
            this.btnDbConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnDbConfig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDbConfig.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDbConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDbConfig.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDbConfig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnDbConfig.Location = new System.Drawing.Point(36, 290);
            this.btnDbConfig.Name = "btnDbConfig";
            this.btnDbConfig.Size = new System.Drawing.Size(348, 32);
            this.btnDbConfig.TabIndex = 8;
            this.btnDbConfig.Text = "Cấu hình kết nối SQL Server...";
            this.btnDbConfig.UseVisualStyleBackColor = false;
            this.btnDbConfig.Click += new System.EventHandler(this.btnDbConfig_Click);
            // 
            // grpDemo
            // 
            this.grpDemo.Controls.Add(this.lnkDemoSinhVien);
            this.grpDemo.Controls.Add(this.lnkDemoGiangVien);
            this.grpDemo.Controls.Add(this.lnkDemoGiaoVu);
            this.grpDemo.Controls.Add(this.lnkDemoAdmin);
            this.grpDemo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpDemo.Location = new System.Drawing.Point(36, 336);
            this.grpDemo.Name = "grpDemo";
            this.grpDemo.Size = new System.Drawing.Size(348, 112);
            this.grpDemo.TabIndex = 9;
            this.grpDemo.TabStop = false;
            this.grpDemo.Text = "Tài khoản mẫu (Nhấp để điền nhanh)";
            // 
            // lnkDemoAdmin
            // 
            this.lnkDemoAdmin.AutoSize = true;
            this.lnkDemoAdmin.Location = new System.Drawing.Point(14, 24);
            this.lnkDemoAdmin.Name = "lnkDemoAdmin";
            this.lnkDemoAdmin.Size = new System.Drawing.Size(173, 15);
            this.lnkDemoAdmin.TabIndex = 0;
            this.lnkDemoAdmin.TabStop = true;
            this.lnkDemoAdmin.Text = "Admin: admin / Admin@123";
            this.lnkDemoAdmin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkDemoAdmin_LinkClicked);
            // 
            // lnkDemoGiaoVu
            // 
            this.lnkDemoGiaoVu.AutoSize = true;
            this.lnkDemoGiaoVu.Location = new System.Drawing.Point(14, 46);
            this.lnkDemoGiaoVu.Name = "lnkDemoGiaoVu";
            this.lnkDemoGiaoVu.Size = new System.Drawing.Size(193, 15);
            this.lnkDemoGiaoVu.TabIndex = 1;
            this.lnkDemoGiaoVu.TabStop = true;
            this.lnkDemoGiaoVu.Text = "Giáo vụ: giaovu / Giaovu@123";
            this.lnkDemoGiaoVu.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkDemoGiaoVu_LinkClicked);
            // 
            // lnkDemoGiangVien
            // 
            this.lnkDemoGiangVien.AutoSize = true;
            this.lnkDemoGiangVien.Location = new System.Drawing.Point(14, 68);
            this.lnkDemoGiangVien.Name = "lnkDemoGiangVien";
            this.lnkDemoGiangVien.Size = new System.Drawing.Size(191, 15);
            this.lnkDemoGiangVien.TabIndex = 2;
            this.lnkDemoGiangVien.TabStop = true;
            this.lnkDemoGiangVien.Text = "Giảng viên: gv001 / Gv@123456";
            this.lnkDemoGiangVien.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkDemoGiangVien_LinkClicked);
            // 
            // lnkDemoSinhVien
            // 
            this.lnkDemoSinhVien.AutoSize = true;
            this.lnkDemoSinhVien.Location = new System.Drawing.Point(14, 88);
            this.lnkDemoSinhVien.Name = "lnkDemoSinhVien";
            this.lnkDemoSinhVien.Size = new System.Drawing.Size(186, 15);
            this.lnkDemoSinhVien.TabIndex = 3;
            this.lnkDemoSinhVien.TabStop = true;
            this.lnkDemoSinhVien.Text = "Sinh viên: sv001 / Sv@123456";
            this.lnkDemoSinhVien.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkDemoSinhVien_LinkClicked);
            // 
            // FrmLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 470);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - Hệ thống Quản lý Thi cử";
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.grpDemo.ResumeLayout(false);
            this.grpDemo.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblBrandDesc;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblLoginHeader;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDbConfig;
        private System.Windows.Forms.GroupBox grpDemo;
        private System.Windows.Forms.LinkLabel lnkDemoAdmin;
        private System.Windows.Forms.LinkLabel lnkDemoGiaoVu;
        private System.Windows.Forms.LinkLabel lnkDemoGiangVien;
        private System.Windows.Forms.LinkLabel lnkDemoSinhVien;
    }
}
