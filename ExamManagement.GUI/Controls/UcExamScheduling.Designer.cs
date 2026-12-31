namespace ExamManagement.GUI.Controls
{
    partial class UcExamScheduling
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabSessions = new System.Windows.Forms.TabPage();
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.pnlSessionEditor = new System.Windows.Forms.Panel();
            this.btnExportRoster = new System.Windows.Forms.Button();
            this.btnAssignStudents = new System.Windows.Forms.Button();
            this.btnDeleteSession = new System.Windows.Forms.Button();
            this.btnSaveSession = new System.Windows.Forms.Button();
            this.btnCheckConflict = new System.Windows.Forms.Button();
            this.btnNewSession = new System.Windows.Forms.Button();
            this.txtSessionNote = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.cboProctor2 = new System.Windows.Forms.ComboBox();
            this.lblProctor2 = new System.Windows.Forms.Label();
            this.cboProctor1 = new System.Windows.Forms.ComboBox();
            this.lblProctor1 = new System.Windows.Forms.Label();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpExamDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cboPaper = new System.Windows.Forms.ComboBox();
            this.lblPaper = new System.Windows.Forms.Label();
            this.cboRoom = new System.Windows.Forms.ComboBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.cboPeriod = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.txtSessionCode = new System.Windows.Forms.TextBox();
            this.lblSessionCode = new System.Windows.Forms.Label();
            this.lblSessionMode = new System.Windows.Forms.Label();
            this.pnlSessionFilter = new System.Windows.Forms.Panel();
            this.btnFilterSession = new System.Windows.Forms.Button();
            this.cboFilterPeriod = new System.Windows.Forms.ComboBox();
            this.lblFilterPeriod = new System.Windows.Forms.Label();
            this.tabPeriods = new System.Windows.Forms.TabPage();
            this.dgvPeriods = new System.Windows.Forms.DataGridView();
            this.pnlPeriodEditor = new System.Windows.Forms.Panel();
            this.btnDeletePeriod = new System.Windows.Forms.Button();
            this.btnSavePeriod = new System.Windows.Forms.Button();
            this.btnNewPeriod = new System.Windows.Forms.Button();
            this.dtpPeriodEnd = new System.Windows.Forms.DateTimePicker();
            this.lblPEnd = new System.Windows.Forms.Label();
            this.dtpPeriodStart = new System.Windows.Forms.DateTimePicker();
            this.lblPStart = new System.Windows.Forms.Label();
            this.txtPeriodSemester = new System.Windows.Forms.TextBox();
            this.lblPSem = new System.Windows.Forms.Label();
            this.txtPeriodYear = new System.Windows.Forms.TextBox();
            this.lblPYear = new System.Windows.Forms.Label();
            this.txtPeriodName = new System.Windows.Forms.TextBox();
            this.lblPName = new System.Windows.Forms.Label();
            this.txtPeriodCode = new System.Windows.Forms.TextBox();
            this.lblPCode = new System.Windows.Forms.Label();
            this.tabMain.SuspendLayout();
            this.tabSessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            this.pnlSessionEditor.SuspendLayout();
            this.pnlSessionFilter.SuspendLayout();
            this.tabPeriods.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriods)).BeginInit();
            this.pnlPeriodEditor.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabSessions);
            this.tabMain.Controls.Add(this.tabPeriods);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabMain.Location = new System.Drawing.Point(16, 16);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1028, 628);
            this.tabMain.TabIndex = 0;
            // 
            // tabSessions
            // 
            this.tabSessions.Controls.Add(this.dgvSessions);
            this.tabSessions.Controls.Add(this.pnlSessionEditor);
            this.tabSessions.Controls.Add(this.pnlSessionFilter);
            this.tabSessions.Location = new System.Drawing.Point(4, 26);
            this.tabSessions.Name = "tabSessions";
            this.tabSessions.Padding = new System.Windows.Forms.Padding(6);
            this.tabSessions.Size = new System.Drawing.Size(1020, 598);
            this.tabSessions.TabIndex = 0;
            this.tabSessions.Text = "Xếp lịch Ca thi & Phân công Giám thị";
            this.tabSessions.UseVisualStyleBackColor = true;
            // 
            // pnlSessionFilter
            // 
            this.pnlSessionFilter.BackColor = System.Drawing.Color.White;
            this.pnlSessionFilter.Controls.Add(this.btnFilterSession);
            this.pnlSessionFilter.Controls.Add(this.cboFilterPeriod);
            this.pnlSessionFilter.Controls.Add(this.lblFilterPeriod);
            this.pnlSessionFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSessionFilter.Location = new System.Drawing.Point(6, 6);
            this.pnlSessionFilter.Name = "pnlSessionFilter";
            this.pnlSessionFilter.Size = new System.Drawing.Size(1008, 46);
            this.pnlSessionFilter.TabIndex = 0;
            // 
            // lblFilterPeriod
            // 
            this.lblFilterPeriod.AutoSize = true;
            this.lblFilterPeriod.Location = new System.Drawing.Point(12, 14);
            this.lblFilterPeriod.Name = "lblFilterPeriod";
            this.lblFilterPeriod.Size = new System.Drawing.Size(76, 17);
            this.lblFilterPeriod.TabIndex = 0;
            this.lblFilterPeriod.Text = "Lọc kỳ thi:";
            // 
            // cboFilterPeriod
            // 
            this.cboFilterPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboFilterPeriod.Location = new System.Drawing.Point(94, 10);
            this.cboFilterPeriod.Name = "cboFilterPeriod";
            this.cboFilterPeriod.Size = new System.Drawing.Size(340, 24);
            this.cboFilterPeriod.TabIndex = 1;
            // 
            // btnFilterSession
            // 
            this.btnFilterSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnFilterSession.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilterSession.FlatAppearance.BorderSize = 0;
            this.btnFilterSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterSession.ForeColor = System.Drawing.Color.White;
            this.btnFilterSession.Location = new System.Drawing.Point(444, 8);
            this.btnFilterSession.Name = "btnFilterSession";
            this.btnFilterSession.Size = new System.Drawing.Size(96, 28);
            this.btnFilterSession.TabIndex = 2;
            this.btnFilterSession.Text = "Lọc lịch";
            this.btnFilterSession.UseVisualStyleBackColor = false;
            this.btnFilterSession.Click += new System.EventHandler(this.btnFilterSession_Click);
            // 
            // pnlSessionEditor
            // 
            this.pnlSessionEditor.AutoScroll = true;
            this.pnlSessionEditor.BackColor = System.Drawing.Color.White;
            this.pnlSessionEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSessionEditor.Controls.Add(this.btnExportRoster);
            this.pnlSessionEditor.Controls.Add(this.btnAssignStudents);
            this.pnlSessionEditor.Controls.Add(this.btnDeleteSession);
            this.pnlSessionEditor.Controls.Add(this.btnSaveSession);
            this.pnlSessionEditor.Controls.Add(this.btnCheckConflict);
            this.pnlSessionEditor.Controls.Add(this.btnNewSession);
            this.pnlSessionEditor.Controls.Add(this.txtSessionNote);
            this.pnlSessionEditor.Controls.Add(this.lblNote);
            this.pnlSessionEditor.Controls.Add(this.cboProctor2);
            this.pnlSessionEditor.Controls.Add(this.lblProctor2);
            this.pnlSessionEditor.Controls.Add(this.cboProctor1);
            this.pnlSessionEditor.Controls.Add(this.lblProctor1);
            this.pnlSessionEditor.Controls.Add(this.dtpEndTime);
            this.pnlSessionEditor.Controls.Add(this.lblEnd);
            this.pnlSessionEditor.Controls.Add(this.dtpStartTime);
            this.pnlSessionEditor.Controls.Add(this.lblStart);
            this.pnlSessionEditor.Controls.Add(this.dtpExamDate);
            this.pnlSessionEditor.Controls.Add(this.lblDate);
            this.pnlSessionEditor.Controls.Add(this.cboPaper);
            this.pnlSessionEditor.Controls.Add(this.lblPaper);
            this.pnlSessionEditor.Controls.Add(this.cboRoom);
            this.pnlSessionEditor.Controls.Add(this.lblRoom);
            this.pnlSessionEditor.Controls.Add(this.cboSubject);
            this.pnlSessionEditor.Controls.Add(this.lblSubject);
            this.pnlSessionEditor.Controls.Add(this.cboPeriod);
            this.pnlSessionEditor.Controls.Add(this.lblPeriod);
            this.pnlSessionEditor.Controls.Add(this.txtSessionCode);
            this.pnlSessionEditor.Controls.Add(this.lblSessionCode);
            this.pnlSessionEditor.Controls.Add(this.lblSessionMode);
            this.pnlSessionEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSessionEditor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlSessionEditor.Location = new System.Drawing.Point(634, 52);
            this.pnlSessionEditor.Name = "pnlSessionEditor";
            this.pnlSessionEditor.Size = new System.Drawing.Size(380, 540);
            this.pnlSessionEditor.TabIndex = 2;
            // 
            // lblSessionMode
            // 
            this.lblSessionMode.AutoSize = true;
            this.lblSessionMode.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSessionMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblSessionMode.Location = new System.Drawing.Point(12, 8);
            this.lblSessionMode.Name = "lblSessionMode";
            this.lblSessionMode.Size = new System.Drawing.Size(118, 19);
            this.lblSessionMode.TabIndex = 0;
            this.lblSessionMode.Text = "Thông tin Ca thi";
            // 
            // lblSessionCode
            // 
            this.lblSessionCode.AutoSize = true;
            this.lblSessionCode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSessionCode.Location = new System.Drawing.Point(12, 34);
            this.lblSessionCode.Name = "lblSessionCode";
            this.lblSessionCode.Size = new System.Drawing.Size(60, 15);
            this.lblSessionCode.TabIndex = 1;
            this.lblSessionCode.Text = "Mã ca thi:";
            // 
            // txtSessionCode
            // 
            this.txtSessionCode.Location = new System.Drawing.Point(12, 51);
            this.txtSessionCode.Name = "txtSessionCode";
            this.txtSessionCode.Size = new System.Drawing.Size(140, 23);
            this.txtSessionCode.TabIndex = 2;
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPeriod.Location = new System.Drawing.Point(160, 34);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(44, 15);
            this.lblPeriod.TabIndex = 3;
            this.lblPeriod.Text = "Kỳ thi:";
            // 
            // cboPeriod
            // 
            this.cboPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriod.Location = new System.Drawing.Point(160, 51);
            this.cboPeriod.Name = "cboPeriod";
            this.cboPeriod.Size = new System.Drawing.Size(196, 23);
            this.cboPeriod.TabIndex = 4;
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSubject.Location = new System.Drawing.Point(12, 80);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(57, 15);
            this.lblSubject.TabIndex = 5;
            this.lblSubject.Text = "Môn thi:";
            // 
            // cboSubject
            // 
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.Location = new System.Drawing.Point(12, 97);
            this.cboSubject.Name = "cboSubject";
            this.cboSubject.Size = new System.Drawing.Size(344, 23);
            this.cboSubject.TabIndex = 6;
            this.cboSubject.SelectedIndexChanged += new System.EventHandler(this.cboSubject_SelectedIndexChanged);
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRoom.Location = new System.Drawing.Point(12, 126);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(64, 15);
            this.lblRoom.TabIndex = 7;
            this.lblRoom.Text = "Phòng thi:";
            // 
            // cboRoom
            // 
            this.cboRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoom.Location = new System.Drawing.Point(12, 143);
            this.cboRoom.Name = "cboRoom";
            this.cboRoom.Size = new System.Drawing.Size(344, 23);
            this.cboRoom.TabIndex = 8;
            // 
            // lblPaper
            // 
            this.lblPaper.AutoSize = true;
            this.lblPaper.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPaper.Location = new System.Drawing.Point(12, 172);
            this.lblPaper.Name = "lblPaper";
            this.lblPaper.Size = new System.Drawing.Size(88, 15);
            this.lblPaper.TabIndex = 9;
            this.lblPaper.Text = "Đề thi (tùy chọn):";
            // 
            // cboPaper
            // 
            this.cboPaper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaper.Location = new System.Drawing.Point(12, 189);
            this.cboPaper.Name = "cboPaper";
            this.cboPaper.Size = new System.Drawing.Size(344, 23);
            this.cboPaper.TabIndex = 10;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(12, 218);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(58, 15);
            this.lblDate.TabIndex = 11;
            this.lblDate.Text = "Ngày thi:";
            // 
            // dtpExamDate
            // 
            this.dtpExamDate.CustomFormat = "dd/MM/yyyy";
            this.dtpExamDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExamDate.Location = new System.Drawing.Point(12, 235);
            this.dtpExamDate.Name = "dtpExamDate";
            this.dtpExamDate.Size = new System.Drawing.Size(130, 23);
            this.dtpExamDate.TabIndex = 12;
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStart.Location = new System.Drawing.Point(150, 218);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(70, 15);
            this.lblStart.TabIndex = 13;
            this.lblStart.Text = "Giờ bắt đầu:";
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.CustomFormat = "HH:mm";
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartTime.Location = new System.Drawing.Point(150, 235);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.ShowUpDown = true;
            this.dtpStartTime.Size = new System.Drawing.Size(96, 23);
            this.dtpStartTime.TabIndex = 14;
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEnd.Location = new System.Drawing.Point(256, 218);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(74, 15);
            this.lblEnd.TabIndex = 15;
            this.lblEnd.Text = "Giờ kết thúc:";
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.CustomFormat = "HH:mm";
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEndTime.Location = new System.Drawing.Point(256, 235);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.ShowUpDown = true;
            this.dtpEndTime.Size = new System.Drawing.Size(100, 23);
            this.dtpEndTime.TabIndex = 16;
            // 
            // lblProctor1
            // 
            this.lblProctor1.AutoSize = true;
            this.lblProctor1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblProctor1.Location = new System.Drawing.Point(12, 264);
            this.lblProctor1.Name = "lblProctor1";
            this.lblProctor1.Size = new System.Drawing.Size(70, 15);
            this.lblProctor1.TabIndex = 17;
            this.lblProctor1.Text = "Giám thị 1:";
            // 
            // cboProctor1
            // 
            this.cboProctor1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProctor1.Location = new System.Drawing.Point(12, 281);
            this.cboProctor1.Name = "cboProctor1";
            this.cboProctor1.Size = new System.Drawing.Size(344, 23);
            this.cboProctor1.TabIndex = 18;
            // 
            // lblProctor2
            // 
            this.lblProctor2.AutoSize = true;
            this.lblProctor2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblProctor2.Location = new System.Drawing.Point(12, 310);
            this.lblProctor2.Name = "lblProctor2";
            this.lblProctor2.Size = new System.Drawing.Size(70, 15);
            this.lblProctor2.TabIndex = 19;
            this.lblProctor2.Text = "Giám thị 2:";
            // 
            // cboProctor2
            // 
            this.cboProctor2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProctor2.Location = new System.Drawing.Point(12, 327);
            this.cboProctor2.Name = "cboProctor2";
            this.cboProctor2.Size = new System.Drawing.Size(344, 23);
            this.cboProctor2.TabIndex = 20;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNote.Location = new System.Drawing.Point(12, 356);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(52, 15);
            this.lblNote.TabIndex = 21;
            this.lblNote.Text = "Ghi chú:";
            // 
            // txtSessionNote
            // 
            this.txtSessionNote.Location = new System.Drawing.Point(12, 373);
            this.txtSessionNote.Name = "txtSessionNote";
            this.txtSessionNote.Size = new System.Drawing.Size(344, 23);
            this.txtSessionNote.TabIndex = 22;
            // 
            // btnNewSession
            // 
            this.btnNewSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnNewSession.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewSession.FlatAppearance.BorderSize = 0;
            this.btnNewSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewSession.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnNewSession.ForeColor = System.Drawing.Color.White;
            this.btnNewSession.Location = new System.Drawing.Point(12, 406);
            this.btnNewSession.Name = "btnNewSession";
            this.btnNewSession.Size = new System.Drawing.Size(110, 32);
            this.btnNewSession.TabIndex = 23;
            this.btnNewSession.Text = "Tạo mới";
            this.btnNewSession.UseVisualStyleBackColor = false;
            this.btnNewSession.Click += new System.EventHandler(this.btnNewSession_Click);
            // 
            // btnCheckConflict
            // 
            this.btnCheckConflict.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.btnCheckConflict.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckConflict.FlatAppearance.BorderSize = 0;
            this.btnCheckConflict.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckConflict.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCheckConflict.ForeColor = System.Drawing.Color.White;
            this.btnCheckConflict.Location = new System.Drawing.Point(128, 406);
            this.btnCheckConflict.Name = "btnCheckConflict";
            this.btnCheckConflict.Size = new System.Drawing.Size(116, 32);
            this.btnCheckConflict.TabIndex = 24;
            this.btnCheckConflict.Text = "Kiểm tra trùng";
            this.btnCheckConflict.UseVisualStyleBackColor = false;
            this.btnCheckConflict.Click += new System.EventHandler(this.btnCheckConflict_Click);
            // 
            // btnSaveSession
            // 
            this.btnSaveSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveSession.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveSession.FlatAppearance.BorderSize = 0;
            this.btnSaveSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSession.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveSession.ForeColor = System.Drawing.Color.White;
            this.btnSaveSession.Location = new System.Drawing.Point(250, 406);
            this.btnSaveSession.Name = "btnSaveSession";
            this.btnSaveSession.Size = new System.Drawing.Size(106, 32);
            this.btnSaveSession.TabIndex = 25;
            this.btnSaveSession.Text = "Lưu ca thi";
            this.btnSaveSession.UseVisualStyleBackColor = false;
            this.btnSaveSession.Click += new System.EventHandler(this.btnSaveSession_Click);
            // 
            // btnAssignStudents
            // 
            this.btnAssignStudents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnAssignStudents.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignStudents.FlatAppearance.BorderSize = 0;
            this.btnAssignStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignStudents.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAssignStudents.ForeColor = System.Drawing.Color.White;
            this.btnAssignStudents.Location = new System.Drawing.Point(12, 446);
            this.btnAssignStudents.Name = "btnAssignStudents";
            this.btnAssignStudents.Size = new System.Drawing.Size(232, 34);
            this.btnAssignStudents.TabIndex = 26;
            this.btnAssignStudents.Text = "Phân bổ Sinh viên & Sinh SBD...";
            this.btnAssignStudents.UseVisualStyleBackColor = false;
            this.btnAssignStudents.Click += new System.EventHandler(this.btnAssignStudents_Click);
            // 
            // btnDeleteSession
            // 
            this.btnDeleteSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteSession.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSession.FlatAppearance.BorderSize = 0;
            this.btnDeleteSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSession.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSession.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSession.Location = new System.Drawing.Point(250, 446);
            this.btnDeleteSession.Name = "btnDeleteSession";
            this.btnDeleteSession.Size = new System.Drawing.Size(106, 34);
            this.btnDeleteSession.TabIndex = 27;
            this.btnDeleteSession.Text = "Xóa ca thi";
            this.btnDeleteSession.UseVisualStyleBackColor = false;
            this.btnDeleteSession.Click += new System.EventHandler(this.btnDeleteSession_Click);
            // 
            // btnExportRoster
            // 
            this.btnExportRoster.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnExportRoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportRoster.FlatAppearance.BorderSize = 0;
            this.btnExportRoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportRoster.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportRoster.ForeColor = System.Drawing.Color.White;
            this.btnExportRoster.Location = new System.Drawing.Point(12, 488);
            this.btnExportRoster.Name = "btnExportRoster";
            this.btnExportRoster.Size = new System.Drawing.Size(344, 34);
            this.btnExportRoster.TabIndex = 28;
            this.btnExportRoster.Text = "Xuất danh sách phòng thi ra Excel (.xlsx)";
            this.btnExportRoster.UseVisualStyleBackColor = false;
            this.btnExportRoster.Click += new System.EventHandler(this.btnExportRoster_Click);
            // 
            // dgvSessions
            // 
            this.dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSessions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSessions.Location = new System.Drawing.Point(6, 52);
            this.dgvSessions.Name = "dgvSessions";
            this.dgvSessions.Size = new System.Drawing.Size(628, 540);
            this.dgvSessions.TabIndex = 1;
            this.dgvSessions.SelectionChanged += new System.EventHandler(this.dgvSessions_SelectionChanged);
            // 
            // tabPeriods
            // 
            this.tabPeriods.Controls.Add(this.dgvPeriods);
            this.tabPeriods.Controls.Add(this.pnlPeriodEditor);
            this.tabPeriods.Location = new System.Drawing.Point(4, 26);
            this.tabPeriods.Name = "tabPeriods";
            this.tabPeriods.Padding = new System.Windows.Forms.Padding(6);
            this.tabPeriods.Size = new System.Drawing.Size(1020, 598);
            this.tabPeriods.TabIndex = 1;
            this.tabPeriods.Text = "Quản lý Kỳ thi / Đợt thi";
            this.tabPeriods.UseVisualStyleBackColor = true;
            // 
            // pnlPeriodEditor
            // 
            this.pnlPeriodEditor.BackColor = System.Drawing.Color.White;
            this.pnlPeriodEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPeriodEditor.Controls.Add(this.btnDeletePeriod);
            this.pnlPeriodEditor.Controls.Add(this.btnSavePeriod);
            this.pnlPeriodEditor.Controls.Add(this.btnNewPeriod);
            this.pnlPeriodEditor.Controls.Add(this.dtpPeriodEnd);
            this.pnlPeriodEditor.Controls.Add(this.lblPEnd);
            this.pnlPeriodEditor.Controls.Add(this.dtpPeriodStart);
            this.pnlPeriodEditor.Controls.Add(this.lblPStart);
            this.pnlPeriodEditor.Controls.Add(this.txtPeriodSemester);
            this.pnlPeriodEditor.Controls.Add(this.lblPSem);
            this.pnlPeriodEditor.Controls.Add(this.txtPeriodYear);
            this.pnlPeriodEditor.Controls.Add(this.lblPYear);
            this.pnlPeriodEditor.Controls.Add(this.txtPeriodName);
            this.pnlPeriodEditor.Controls.Add(this.lblPName);
            this.pnlPeriodEditor.Controls.Add(this.txtPeriodCode);
            this.pnlPeriodEditor.Controls.Add(this.lblPCode);
            this.pnlPeriodEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPeriodEditor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlPeriodEditor.Location = new System.Drawing.Point(674, 6);
            this.pnlPeriodEditor.Name = "pnlPeriodEditor";
            this.pnlPeriodEditor.Size = new System.Drawing.Size(340, 586);
            this.pnlPeriodEditor.TabIndex = 1;
            // 
            // lblPCode
            // 
            this.lblPCode.AutoSize = true;
            this.lblPCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPCode.Location = new System.Drawing.Point(16, 20);
            this.lblPCode.Name = "lblPCode";
            this.lblPCode.Size = new System.Drawing.Size(66, 15);
            this.lblPCode.TabIndex = 0;
            this.lblPCode.Text = "Mã kỳ thi:";
            // 
            // txtPeriodCode
            // 
            this.txtPeriodCode.Location = new System.Drawing.Point(16, 40);
            this.txtPeriodCode.Name = "txtPeriodCode";
            this.txtPeriodCode.Size = new System.Drawing.Size(304, 23);
            this.txtPeriodCode.TabIndex = 1;
            // 
            // lblPName
            // 
            this.lblPName.AutoSize = true;
            this.lblPName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPName.Location = new System.Drawing.Point(16, 76);
            this.lblPName.Name = "lblPName";
            this.lblPName.Size = new System.Drawing.Size(70, 15);
            this.lblPName.TabIndex = 2;
            this.lblPName.Text = "Tên kỳ thi:";
            // 
            // txtPeriodName
            // 
            this.txtPeriodName.Location = new System.Drawing.Point(16, 96);
            this.txtPeriodName.Name = "txtPeriodName";
            this.txtPeriodName.Size = new System.Drawing.Size(304, 23);
            this.txtPeriodName.TabIndex = 3;
            // 
            // lblPYear
            // 
            this.lblPYear.AutoSize = true;
            this.lblPYear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPYear.Location = new System.Drawing.Point(16, 132);
            this.lblPYear.Name = "lblPYear";
            this.lblPYear.Size = new System.Drawing.Size(62, 15);
            this.lblPYear.TabIndex = 4;
            this.lblPYear.Text = "Năm học:";
            // 
            // txtPeriodYear
            // 
            this.txtPeriodYear.Location = new System.Drawing.Point(16, 152);
            this.txtPeriodYear.Name = "txtPeriodYear";
            this.txtPeriodYear.Size = new System.Drawing.Size(304, 23);
            this.txtPeriodYear.TabIndex = 5;
            // 
            // lblPSem
            // 
            this.lblPSem.AutoSize = true;
            this.lblPSem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPSem.Location = new System.Drawing.Point(16, 188);
            this.lblPSem.Name = "lblPSem";
            this.lblPSem.Size = new System.Drawing.Size(53, 15);
            this.lblPSem.TabIndex = 6;
            this.lblPSem.Text = "Học kỳ:";
            // 
            // txtPeriodSemester
            // 
            this.txtPeriodSemester.Location = new System.Drawing.Point(16, 208);
            this.txtPeriodSemester.Name = "txtPeriodSemester";
            this.txtPeriodSemester.Size = new System.Drawing.Size(304, 23);
            this.txtPeriodSemester.TabIndex = 7;
            // 
            // lblPStart
            // 
            this.lblPStart.AutoSize = true;
            this.lblPStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPStart.Location = new System.Drawing.Point(16, 244);
            this.lblPStart.Name = "lblPStart";
            this.lblPStart.Size = new System.Drawing.Size(88, 15);
            this.lblPStart.TabIndex = 8;
            this.lblPStart.Text = "Ngày bắt đầu:";
            // 
            // dtpPeriodStart
            // 
            this.dtpPeriodStart.CustomFormat = "dd/MM/yyyy";
            this.dtpPeriodStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPeriodStart.Location = new System.Drawing.Point(16, 264);
            this.dtpPeriodStart.Name = "dtpPeriodStart";
            this.dtpPeriodStart.Size = new System.Drawing.Size(304, 23);
            this.dtpPeriodStart.TabIndex = 9;
            // 
            // lblPEnd
            // 
            this.lblPEnd.AutoSize = true;
            this.lblPEnd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPEnd.Location = new System.Drawing.Point(16, 300);
            this.lblPEnd.Name = "lblPEnd";
            this.lblPEnd.Size = new System.Drawing.Size(92, 15);
            this.lblPEnd.TabIndex = 10;
            this.lblPEnd.Text = "Ngày kết thúc:";
            // 
            // dtpPeriodEnd
            // 
            this.dtpPeriodEnd.CustomFormat = "dd/MM/yyyy";
            this.dtpPeriodEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPeriodEnd.Location = new System.Drawing.Point(16, 320);
            this.dtpPeriodEnd.Name = "dtpPeriodEnd";
            this.dtpPeriodEnd.Size = new System.Drawing.Size(304, 23);
            this.dtpPeriodEnd.TabIndex = 11;
            // 
            // btnNewPeriod
            // 
            this.btnNewPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnNewPeriod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewPeriod.FlatAppearance.BorderSize = 0;
            this.btnNewPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewPeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNewPeriod.ForeColor = System.Drawing.Color.White;
            this.btnNewPeriod.Location = new System.Drawing.Point(16, 368);
            this.btnNewPeriod.Name = "btnNewPeriod";
            this.btnNewPeriod.Size = new System.Drawing.Size(96, 34);
            this.btnNewPeriod.TabIndex = 12;
            this.btnNewPeriod.Text = "Thêm mới";
            this.btnNewPeriod.UseVisualStyleBackColor = false;
            this.btnNewPeriod.Click += new System.EventHandler(this.btnNewPeriod_Click);
            // 
            // btnSavePeriod
            // 
            this.btnSavePeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSavePeriod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePeriod.FlatAppearance.BorderSize = 0;
            this.btnSavePeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSavePeriod.ForeColor = System.Drawing.Color.White;
            this.btnSavePeriod.Location = new System.Drawing.Point(120, 368);
            this.btnSavePeriod.Name = "btnSavePeriod";
            this.btnSavePeriod.Size = new System.Drawing.Size(102, 34);
            this.btnSavePeriod.TabIndex = 13;
            this.btnSavePeriod.Text = "Lưu kỳ thi";
            this.btnSavePeriod.UseVisualStyleBackColor = false;
            this.btnSavePeriod.Click += new System.EventHandler(this.btnSavePeriod_Click);
            // 
            // btnDeletePeriod
            // 
            this.btnDeletePeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeletePeriod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeletePeriod.FlatAppearance.BorderSize = 0;
            this.btnDeletePeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeletePeriod.ForeColor = System.Drawing.Color.White;
            this.btnDeletePeriod.Location = new System.Drawing.Point(230, 368);
            this.btnDeletePeriod.Name = "btnDeletePeriod";
            this.btnDeletePeriod.Size = new System.Drawing.Size(90, 34);
            this.btnDeletePeriod.TabIndex = 14;
            this.btnDeletePeriod.Text = "Xóa";
            this.btnDeletePeriod.UseVisualStyleBackColor = false;
            this.btnDeletePeriod.Click += new System.EventHandler(this.btnDeletePeriod_Click);
            // 
            // dgvPeriods
            // 
            this.dgvPeriods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPeriods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPeriods.Location = new System.Drawing.Point(6, 6);
            this.dgvPeriods.Name = "dgvPeriods";
            this.dgvPeriods.Size = new System.Drawing.Size(668, 586);
            this.dgvPeriods.TabIndex = 0;
            this.dgvPeriods.SelectionChanged += new System.EventHandler(this.dgvPeriods_SelectionChanged);
            // 
            // UcExamScheduling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tabMain);
            this.Name = "UcExamScheduling";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1060, 660);
            this.Load += new System.EventHandler(this.UcExamScheduling_Load);
            this.tabMain.ResumeLayout(false);
            this.tabSessions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            this.pnlSessionEditor.ResumeLayout(false);
            this.pnlSessionEditor.PerformLayout();
            this.pnlSessionFilter.ResumeLayout(false);
            this.pnlSessionFilter.PerformLayout();
            this.tabPeriods.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriods)).EndInit();
            this.pnlPeriodEditor.ResumeLayout(false);
            this.pnlPeriodEditor.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabSessions;
        private System.Windows.Forms.Panel pnlSessionFilter;
        private System.Windows.Forms.Label lblFilterPeriod;
        private System.Windows.Forms.ComboBox cboFilterPeriod;
        private System.Windows.Forms.Button btnFilterSession;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.Panel pnlSessionEditor;
        private System.Windows.Forms.Label lblSessionMode;
        private System.Windows.Forms.Label lblSessionCode;
        private System.Windows.Forms.TextBox txtSessionCode;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.ComboBox cboPeriod;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.ComboBox cboRoom;
        private System.Windows.Forms.Label lblPaper;
        private System.Windows.Forms.ComboBox cboPaper;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpExamDate;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.Label lblProctor1;
        private System.Windows.Forms.ComboBox cboProctor1;
        private System.Windows.Forms.Label lblProctor2;
        private System.Windows.Forms.ComboBox cboProctor2;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtSessionNote;
        private System.Windows.Forms.Button btnNewSession;
        private System.Windows.Forms.Button btnCheckConflict;
        private System.Windows.Forms.Button btnSaveSession;
        private System.Windows.Forms.Button btnAssignStudents;
        private System.Windows.Forms.Button btnDeleteSession;
        private System.Windows.Forms.Button btnExportRoster;
        private System.Windows.Forms.TabPage tabPeriods;
        private System.Windows.Forms.DataGridView dgvPeriods;
        private System.Windows.Forms.Panel pnlPeriodEditor;
        private System.Windows.Forms.Label lblPCode;
        private System.Windows.Forms.TextBox txtPeriodCode;
        private System.Windows.Forms.Label lblPName;
        private System.Windows.Forms.TextBox txtPeriodName;
        private System.Windows.Forms.Label lblPYear;
        private System.Windows.Forms.TextBox txtPeriodYear;
        private System.Windows.Forms.Label lblPSem;
        private System.Windows.Forms.TextBox txtPeriodSemester;
        private System.Windows.Forms.Label lblPStart;
        private System.Windows.Forms.DateTimePicker dtpPeriodStart;
        private System.Windows.Forms.Label lblPEnd;
        private System.Windows.Forms.DateTimePicker dtpPeriodEnd;
        private System.Windows.Forms.Button btnNewPeriod;
        private System.Windows.Forms.Button btnSavePeriod;
        private System.Windows.Forms.Button btnDeletePeriod;
    }
}
