namespace ExamManagement.GUI.Forms
{
    partial class FrmMain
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavCatalog = new System.Windows.Forms.Button();
            this.btnNavQuestions = new System.Windows.Forms.Button();
            this.btnNavExamPapers = new System.Windows.Forms.Button();
            this.btnNavScheduling = new System.Windows.Forms.Button();
            this.btnNavGrading = new System.Windows.Forms.Button();
            this.btnNavProctor = new System.Windows.Forms.Button();
            this.btnNavStudentPortal = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblAppSub = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblScreenTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(242, 740);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlBrand.Controls.Add(this.lblAppSub);
            this.pnlBrand.Controls.Add(this.lblAppTitle);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(242, 74);
            this.pnlBrand.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(16, 14);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(172, 25);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "QUẢN LÝ THI CỬ";
            // 
            // lblAppSub
            // 
            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblAppSub.Location = new System.Drawing.Point(16, 42);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Size = new System.Drawing.Size(174, 15);
            this.lblAppSub.TabIndex = 1;
            this.lblAppSub.Text = ".NET 10 • EF Core • 3-Layer UoW";
            // 
            // flpMenu
            // 
            this.flpMenu.AutoScroll = true;
            this.flpMenu.Controls.Add(this.btnNavDashboard);
            this.flpMenu.Controls.Add(this.btnNavUsers);
            this.flpMenu.Controls.Add(this.btnNavCatalog);
            this.flpMenu.Controls.Add(this.btnNavQuestions);
            this.flpMenu.Controls.Add(this.btnNavExamPapers);
            this.flpMenu.Controls.Add(this.btnNavScheduling);
            this.flpMenu.Controls.Add(this.btnNavGrading);
            this.flpMenu.Controls.Add(this.btnNavProctor);
            this.flpMenu.Controls.Add(this.btnNavStudentPortal);
            this.flpMenu.Controls.Add(this.btnNavReports);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(0, 74);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(8, 12, 8, 8);
            this.flpMenu.Size = new System.Drawing.Size(242, 666);
            this.flpMenu.TabIndex = 1;
            this.flpMenu.WrapContents = false;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(10, 14);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(222, 42);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "Tổng quan (Dashboard)";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavUsers.FlatAppearance.BorderSize = 0;
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavUsers.ForeColor = System.Drawing.Color.White;
            this.btnNavUsers.Location = new System.Drawing.Point(10, 62);
            this.btnNavUsers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavUsers.Size = new System.Drawing.Size(222, 42);
            this.btnNavUsers.TabIndex = 1;
            this.btnNavUsers.Text = "Tài khoản & Phân quyền";
            this.btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUsers.UseVisualStyleBackColor = false;
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            // 
            // btnNavCatalog
            // 
            this.btnNavCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavCatalog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCatalog.FlatAppearance.BorderSize = 0;
            this.btnNavCatalog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCatalog.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavCatalog.ForeColor = System.Drawing.Color.White;
            this.btnNavCatalog.Location = new System.Drawing.Point(10, 110);
            this.btnNavCatalog.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavCatalog.Name = "btnNavCatalog";
            this.btnNavCatalog.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavCatalog.Size = new System.Drawing.Size(222, 42);
            this.btnNavCatalog.TabIndex = 2;
            this.btnNavCatalog.Text = "Danh mục (SV, GV, Môn, Phòng)";
            this.btnNavCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCatalog.UseVisualStyleBackColor = false;
            this.btnNavCatalog.Click += new System.EventHandler(this.btnNavCatalog_Click);
            // 
            // btnNavQuestions
            // 
            this.btnNavQuestions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavQuestions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavQuestions.FlatAppearance.BorderSize = 0;
            this.btnNavQuestions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavQuestions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavQuestions.ForeColor = System.Drawing.Color.White;
            this.btnNavQuestions.Location = new System.Drawing.Point(10, 158);
            this.btnNavQuestions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavQuestions.Name = "btnNavQuestions";
            this.btnNavQuestions.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavQuestions.Size = new System.Drawing.Size(222, 42);
            this.btnNavQuestions.TabIndex = 3;
            this.btnNavQuestions.Text = "Ngân hàng Câu hỏi";
            this.btnNavQuestions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavQuestions.UseVisualStyleBackColor = false;
            this.btnNavQuestions.Click += new System.EventHandler(this.btnNavQuestions_Click);
            // 
            // btnNavExamPapers
            // 
            this.btnNavExamPapers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavExamPapers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavExamPapers.FlatAppearance.BorderSize = 0;
            this.btnNavExamPapers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavExamPapers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavExamPapers.ForeColor = System.Drawing.Color.White;
            this.btnNavExamPapers.Location = new System.Drawing.Point(10, 206);
            this.btnNavExamPapers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavExamPapers.Name = "btnNavExamPapers";
            this.btnNavExamPapers.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavExamPapers.Size = new System.Drawing.Size(222, 42);
            this.btnNavExamPapers.TabIndex = 4;
            this.btnNavExamPapers.Text = "Soạn đề & Trộn mã đề";
            this.btnNavExamPapers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavExamPapers.UseVisualStyleBackColor = false;
            this.btnNavExamPapers.Click += new System.EventHandler(this.btnNavExamPapers_Click);
            // 
            // btnNavScheduling
            // 
            this.btnNavScheduling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavScheduling.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavScheduling.FlatAppearance.BorderSize = 0;
            this.btnNavScheduling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavScheduling.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavScheduling.ForeColor = System.Drawing.Color.White;
            this.btnNavScheduling.Location = new System.Drawing.Point(10, 254);
            this.btnNavScheduling.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavScheduling.Name = "btnNavScheduling";
            this.btnNavScheduling.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavScheduling.Size = new System.Drawing.Size(222, 42);
            this.btnNavScheduling.TabIndex = 5;
            this.btnNavScheduling.Text = "Xếp lịch Ca thi & Giám thị";
            this.btnNavScheduling.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavScheduling.UseVisualStyleBackColor = false;
            this.btnNavScheduling.Click += new System.EventHandler(this.btnNavScheduling_Click);
            // 
            // btnNavGrading
            // 
            this.btnNavGrading.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavGrading.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavGrading.FlatAppearance.BorderSize = 0;
            this.btnNavGrading.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavGrading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavGrading.ForeColor = System.Drawing.Color.White;
            this.btnNavGrading.Location = new System.Drawing.Point(10, 302);
            this.btnNavGrading.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavGrading.Name = "btnNavGrading";
            this.btnNavGrading.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavGrading.Size = new System.Drawing.Size(222, 42);
            this.btnNavGrading.TabIndex = 6;
            this.btnNavGrading.Text = "Nhập điểm & Khóa điểm";
            this.btnNavGrading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavGrading.UseVisualStyleBackColor = false;
            this.btnNavGrading.Click += new System.EventHandler(this.btnNavGrading_Click);
            // 
            // btnNavProctor
            // 
            this.btnNavProctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavProctor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProctor.FlatAppearance.BorderSize = 0;
            this.btnNavProctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProctor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavProctor.ForeColor = System.Drawing.Color.White;
            this.btnNavProctor.Location = new System.Drawing.Point(10, 350);
            this.btnNavProctor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavProctor.Name = "btnNavProctor";
            this.btnNavProctor.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavProctor.Size = new System.Drawing.Size(222, 42);
            this.btnNavProctor.TabIndex = 7;
            this.btnNavProctor.Text = "Lịch coi thi của tôi";
            this.btnNavProctor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProctor.UseVisualStyleBackColor = false;
            this.btnNavProctor.Click += new System.EventHandler(this.btnNavProctor_Click);
            // 
            // btnNavStudentPortal
            // 
            this.btnNavStudentPortal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavStudentPortal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavStudentPortal.FlatAppearance.BorderSize = 0;
            this.btnNavStudentPortal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavStudentPortal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavStudentPortal.ForeColor = System.Drawing.Color.White;
            this.btnNavStudentPortal.Location = new System.Drawing.Point(10, 398);
            this.btnNavStudentPortal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavStudentPortal.Name = "btnNavStudentPortal";
            this.btnNavStudentPortal.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavStudentPortal.Size = new System.Drawing.Size(222, 42);
            this.btnNavStudentPortal.TabIndex = 8;
            this.btnNavStudentPortal.Text = "Tra cứu Lịch thi & Điểm";
            this.btnNavStudentPortal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavStudentPortal.UseVisualStyleBackColor = false;
            this.btnNavStudentPortal.Click += new System.EventHandler(this.btnNavStudentPortal_Click);
            // 
            // btnNavReports
            // 
            this.btnNavReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(10, 446);
            this.btnNavReports.Margin = new System.Windows.Forms.Padding(2, 2, 2, 4);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(222, 42);
            this.btnNavReports.TabIndex = 9;
            this.btnNavReports.Text = "Thống kê & Báo cáo";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.UseVisualStyleBackColor = false;
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.btnChangePassword);
            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Controls.Add(this.lblScreenTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(242, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1078, 58);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblScreenTitle
            // 
            this.lblScreenTitle.AutoSize = true;
            this.lblScreenTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblScreenTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblScreenTitle.Location = new System.Drawing.Point(18, 17);
            this.lblScreenTitle.Name = "lblScreenTitle";
            this.lblScreenTitle.Size = new System.Drawing.Size(188, 23);
            this.lblScreenTitle.TabIndex = 0;
            this.lblScreenTitle.Text = "Hệ thống Quản lý Thi cử";
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUserInfo.Location = new System.Drawing.Point(456, 19);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(376, 20);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.Text = "Người dùng";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnChangePassword.Location = new System.Drawing.Point(842, 13);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(116, 32);
            this.btnChangePassword.TabIndex = 2;
            this.btnChangePassword.Text = "Đổi mật khẩu";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(966, 13);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(96, 32);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(242, 58);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1078, 682);
            this.pnlContent.TabIndex = 2;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1320, 740);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1120, 660);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Thi cử (.NET 10 - EF Core)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSub;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnNavCatalog;
        private System.Windows.Forms.Button btnNavQuestions;
        private System.Windows.Forms.Button btnNavExamPapers;
        private System.Windows.Forms.Button btnNavScheduling;
        private System.Windows.Forms.Button btnNavGrading;
        private System.Windows.Forms.Button btnNavProctor;
        private System.Windows.Forms.Button btnNavStudentPortal;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblScreenTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
    }
}
