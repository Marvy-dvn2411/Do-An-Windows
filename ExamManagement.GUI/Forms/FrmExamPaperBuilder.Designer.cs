namespace ExamManagement.GUI.Forms
{
    partial class FrmExamPaperBuilder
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
            this.pnlMeta = new System.Windows.Forms.Panel();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtSemester = new System.Windows.Forms.TextBox();
            this.lblSemester = new System.Windows.Forms.Label();
            this.txtAcademicYear = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lblDuration = new System.Windows.Forms.Label();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblPaperTitle = new System.Windows.Forms.Label();
            this.txtPaperCode = new System.Windows.Forms.TextBox();
            this.lblPaperCode = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgvBank = new System.Windows.Forms.DataGridView();
            this.pnlBankSearch = new System.Windows.Forms.Panel();
            this.btnAddQuestion = new System.Windows.Forms.Button();
            this.btnSearchBank = new System.Windows.Forms.Button();
            this.txtSearchBank = new System.Windows.Forms.TextBox();
            this.lblBankHeader = new System.Windows.Forms.Label();
            this.grpMatrix = new System.Windows.Forms.GroupBox();
            this.btnAutoGenerate = new System.Windows.Forms.Button();
            this.numTargetScore = new System.Windows.Forms.NumericUpDown();
            this.lblTargetScore = new System.Windows.Forms.Label();
            this.numHard = new System.Windows.Forms.NumericUpDown();
            this.lblHard = new System.Windows.Forms.Label();
            this.numMedium = new System.Windows.Forms.NumericUpDown();
            this.lblMedium = new System.Windows.Forms.Label();
            this.numEasy = new System.Windows.Forms.NumericUpDown();
            this.lblEasy = new System.Windows.Forms.Label();
            this.dgvSelected = new System.Windows.Forms.DataGridView();
            this.pnlSelectedTop = new System.Windows.Forms.Panel();
            this.btnRemoveQuestion = new System.Windows.Forms.Button();
            this.btnMoveDown = new System.Windows.Forms.Button();
            this.btnMoveUp = new System.Windows.Forms.Button();
            this.lblSelectedHeader = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSavePaper = new System.Windows.Forms.Button();
            this.lblTotalScore = new System.Windows.Forms.Label();
            this.pnlMeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBank)).BeginInit();
            this.pnlBankSearch.SuspendLayout();
            this.grpMatrix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTargetScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMedium)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEasy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelected)).BeginInit();
            this.pnlSelectedTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMeta
            // 
            this.pnlMeta.BackColor = System.Drawing.Color.White;
            this.pnlMeta.Controls.Add(this.cboStatus);
            this.pnlMeta.Controls.Add(this.lblStatus);
            this.pnlMeta.Controls.Add(this.txtSemester);
            this.pnlMeta.Controls.Add(this.lblSemester);
            this.pnlMeta.Controls.Add(this.txtAcademicYear);
            this.pnlMeta.Controls.Add(this.lblYear);
            this.pnlMeta.Controls.Add(this.numDuration);
            this.pnlMeta.Controls.Add(this.lblDuration);
            this.pnlMeta.Controls.Add(this.cboSubject);
            this.pnlMeta.Controls.Add(this.lblSubject);
            this.pnlMeta.Controls.Add(this.txtTitle);
            this.pnlMeta.Controls.Add(this.lblPaperTitle);
            this.pnlMeta.Controls.Add(this.txtPaperCode);
            this.pnlMeta.Controls.Add(this.lblPaperCode);
            this.pnlMeta.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMeta.Location = new System.Drawing.Point(0, 0);
            this.pnlMeta.Name = "pnlMeta";
            this.pnlMeta.Size = new System.Drawing.Size(1180, 96);
            this.pnlMeta.TabIndex = 0;
            // 
            // lblPaperCode
            // 
            this.lblPaperCode.AutoSize = true;
            this.lblPaperCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPaperCode.Location = new System.Drawing.Point(14, 14);
            this.lblPaperCode.Name = "lblPaperCode";
            this.lblPaperCode.Size = new System.Drawing.Size(64, 15);
            this.lblPaperCode.TabIndex = 0;
            this.lblPaperCode.Text = "Mã đề thi:";
            // 
            // txtPaperCode
            // 
            this.txtPaperCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPaperCode.Location = new System.Drawing.Point(86, 10);
            this.txtPaperCode.Name = "txtPaperCode";
            this.txtPaperCode.Size = new System.Drawing.Size(140, 24);
            this.txtPaperCode.TabIndex = 1;
            // 
            // lblPaperTitle
            // 
            this.lblPaperTitle.AutoSize = true;
            this.lblPaperTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPaperTitle.Location = new System.Drawing.Point(242, 14);
            this.lblPaperTitle.Name = "lblPaperTitle";
            this.lblPaperTitle.Size = new System.Drawing.Size(55, 15);
            this.lblPaperTitle.TabIndex = 2;
            this.lblPaperTitle.Text = "Tiêu đề:";
            // 
            // txtTitle
            // 
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTitle.Location = new System.Drawing.Point(304, 10);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(370, 24);
            this.txtTitle.TabIndex = 3;
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubject.Location = new System.Drawing.Point(692, 14);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(60, 15);
            this.lblSubject.TabIndex = 4;
            this.lblSubject.Text = "Môn học:";
            // 
            // cboSubject
            // 
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSubject.Location = new System.Drawing.Point(758, 10);
            this.cboSubject.Name = "cboSubject";
            this.cboSubject.Size = new System.Drawing.Size(240, 24);
            this.cboSubject.TabIndex = 5;
            this.cboSubject.SelectedIndexChanged += new System.EventHandler(this.cboSubject_SelectedIndexChanged);
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDuration.Location = new System.Drawing.Point(1014, 14);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(74, 15);
            this.lblDuration.TabIndex = 6;
            this.lblDuration.Text = "Phút làm bài:";
            // 
            // numDuration
            // 
            this.numDuration.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numDuration.Location = new System.Drawing.Point(1096, 10);
            this.numDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.numDuration.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numDuration.Name = "numDuration";
            this.numDuration.Size = new System.Drawing.Size(68, 24);
            this.numDuration.TabIndex = 7;
            this.numDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYear.Location = new System.Drawing.Point(14, 54);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(62, 15);
            this.lblYear.TabIndex = 8;
            this.lblYear.Text = "Năm học:";
            // 
            // txtAcademicYear
            // 
            this.txtAcademicYear.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAcademicYear.Location = new System.Drawing.Point(86, 50);
            this.txtAcademicYear.Name = "txtAcademicYear";
            this.txtAcademicYear.Size = new System.Drawing.Size(140, 24);
            this.txtAcademicYear.TabIndex = 9;
            // 
            // lblSemester
            // 
            this.lblSemester.AutoSize = true;
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSemester.Location = new System.Drawing.Point(242, 54);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(53, 15);
            this.lblSemester.TabIndex = 10;
            this.lblSemester.Text = "Học kỳ:";
            // 
            // txtSemester
            // 
            this.txtSemester.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSemester.Location = new System.Drawing.Point(304, 50);
            this.txtSemester.Name = "txtSemester";
            this.txtSemester.Size = new System.Drawing.Size(170, 24);
            this.txtSemester.TabIndex = 11;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(496, 54);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(70, 15);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Trạng thái:";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboStatus.Location = new System.Drawing.Point(574, 50);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(150, 24);
            this.cboStatus.TabIndex = 13;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 96);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.dgvBank);
            this.splitMain.Panel1.Controls.Add(this.pnlBankSearch);
            this.splitMain.Panel1.Controls.Add(this.grpMatrix);
            this.splitMain.Panel2.Controls.Add(this.dgvSelected);
            this.splitMain.Panel2.Controls.Add(this.pnlSelectedTop);
            this.splitMain.Size = new System.Drawing.Size(1180, 520);
            this.splitMain.SplitterDistance = 590;
            this.splitMain.TabIndex = 1;
            // 
            // grpMatrix
            // 
            this.grpMatrix.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.grpMatrix.Controls.Add(this.btnAutoGenerate);
            this.grpMatrix.Controls.Add(this.numTargetScore);
            this.grpMatrix.Controls.Add(this.lblTargetScore);
            this.grpMatrix.Controls.Add(this.numHard);
            this.grpMatrix.Controls.Add(this.lblHard);
            this.grpMatrix.Controls.Add(this.numMedium);
            this.grpMatrix.Controls.Add(this.lblMedium);
            this.grpMatrix.Controls.Add(this.numEasy);
            this.grpMatrix.Controls.Add(this.lblEasy);
            this.grpMatrix.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpMatrix.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpMatrix.Location = new System.Drawing.Point(0, 0);
            this.grpMatrix.Name = "grpMatrix";
            this.grpMatrix.Size = new System.Drawing.Size(590, 74);
            this.grpMatrix.TabIndex = 0;
            this.grpMatrix.TabStop = false;
            this.grpMatrix.Text = "Sinh đề tự động theo Ma trận độ khó";
            // 
            // lblEasy
            // 
            this.lblEasy.AutoSize = true;
            this.lblEasy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEasy.Location = new System.Drawing.Point(10, 34);
            this.lblEasy.Name = "lblEasy";
            this.lblEasy.Size = new System.Drawing.Size(27, 15);
            this.lblEasy.TabIndex = 0;
            this.lblEasy.Text = "Dễ:";
            // 
            // numEasy
            // 
            this.numEasy.Location = new System.Drawing.Point(40, 30);
            this.numEasy.Name = "numEasy";
            this.numEasy.Size = new System.Drawing.Size(50, 23);
            this.numEasy.TabIndex = 1;
            this.numEasy.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblMedium
            // 
            this.lblMedium.AutoSize = true;
            this.lblMedium.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMedium.Location = new System.Drawing.Point(100, 34);
            this.lblMedium.Name = "lblMedium";
            this.lblMedium.Size = new System.Drawing.Size(26, 15);
            this.lblMedium.TabIndex = 2;
            this.lblMedium.Text = "TB:";
            // 
            // numMedium
            // 
            this.numMedium.Location = new System.Drawing.Point(130, 30);
            this.numMedium.Name = "numMedium";
            this.numMedium.Size = new System.Drawing.Size(50, 23);
            this.numMedium.TabIndex = 3;
            this.numMedium.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblHard
            // 
            this.lblHard.AutoSize = true;
            this.lblHard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHard.Location = new System.Drawing.Point(190, 34);
            this.lblHard.Name = "lblHard";
            this.lblHard.Size = new System.Drawing.Size(32, 15);
            this.lblHard.TabIndex = 4;
            this.lblHard.Text = "Khó:";
            // 
            // numHard
            // 
            this.numHard.Location = new System.Drawing.Point(226, 30);
            this.numHard.Name = "numHard";
            this.numHard.Size = new System.Drawing.Size(50, 23);
            this.numHard.TabIndex = 5;
            this.numHard.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblTargetScore
            // 
            this.lblTargetScore.AutoSize = true;
            this.lblTargetScore.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTargetScore.Location = new System.Drawing.Point(286, 34);
            this.lblTargetScore.Name = "lblTargetScore";
            this.lblTargetScore.Size = new System.Drawing.Size(66, 15);
            this.lblTargetScore.TabIndex = 6;
            this.lblTargetScore.Text = "Tổng điểm:";
            // 
            // numTargetScore
            // 
            this.numTargetScore.DecimalPlaces = 1;
            this.numTargetScore.Location = new System.Drawing.Point(356, 30);
            this.numTargetScore.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numTargetScore.Name = "numTargetScore";
            this.numTargetScore.Size = new System.Drawing.Size(60, 23);
            this.numTargetScore.TabIndex = 7;
            this.numTargetScore.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnAutoGenerate
            // 
            this.btnAutoGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.btnAutoGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAutoGenerate.FlatAppearance.BorderSize = 0;
            this.btnAutoGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAutoGenerate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAutoGenerate.ForeColor = System.Drawing.Color.White;
            this.btnAutoGenerate.Location = new System.Drawing.Point(430, 26);
            this.btnAutoGenerate.Name = "btnAutoGenerate";
            this.btnAutoGenerate.Size = new System.Drawing.Size(148, 30);
            this.btnAutoGenerate.TabIndex = 8;
            this.btnAutoGenerate.Text = "Sinh đề tự động";
            this.btnAutoGenerate.UseVisualStyleBackColor = false;
            this.btnAutoGenerate.Click += new System.EventHandler(this.btnAutoGenerate_Click);
            // 
            // pnlBankSearch
            // 
            this.pnlBankSearch.BackColor = System.Drawing.Color.White;
            this.pnlBankSearch.Controls.Add(this.btnAddQuestion);
            this.pnlBankSearch.Controls.Add(this.btnSearchBank);
            this.pnlBankSearch.Controls.Add(this.txtSearchBank);
            this.pnlBankSearch.Controls.Add(this.lblBankHeader);
            this.pnlBankSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBankSearch.Location = new System.Drawing.Point(0, 74);
            this.pnlBankSearch.Name = "pnlBankSearch";
            this.pnlBankSearch.Size = new System.Drawing.Size(590, 46);
            this.pnlBankSearch.TabIndex = 1;
            // 
            // lblBankHeader
            // 
            this.lblBankHeader.AutoSize = true;
            this.lblBankHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBankHeader.Location = new System.Drawing.Point(8, 14);
            this.lblBankHeader.Name = "lblBankHeader";
            this.lblBankHeader.Size = new System.Drawing.Size(134, 17);
            this.lblBankHeader.TabIndex = 0;
            this.lblBankHeader.Text = "Ngân hàng câu hỏi:";
            // 
            // txtSearchBank
            // 
            this.txtSearchBank.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearchBank.Location = new System.Drawing.Point(148, 10);
            this.txtSearchBank.Name = "txtSearchBank";
            this.txtSearchBank.Size = new System.Drawing.Size(200, 24);
            this.txtSearchBank.TabIndex = 1;
            // 
            // btnSearchBank
            // 
            this.btnSearchBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnSearchBank.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchBank.FlatAppearance.BorderSize = 0;
            this.btnSearchBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchBank.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchBank.ForeColor = System.Drawing.Color.White;
            this.btnSearchBank.Location = new System.Drawing.Point(354, 9);
            this.btnSearchBank.Name = "btnSearchBank";
            this.btnSearchBank.Size = new System.Drawing.Size(70, 28);
            this.btnSearchBank.TabIndex = 2;
            this.btnSearchBank.Text = "Lọc";
            this.btnSearchBank.UseVisualStyleBackColor = false;
            this.btnSearchBank.Click += new System.EventHandler(this.btnSearchBank_Click);
            // 
            // btnAddQuestion
            // 
            this.btnAddQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnAddQuestion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddQuestion.FlatAppearance.BorderSize = 0;
            this.btnAddQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddQuestion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddQuestion.ForeColor = System.Drawing.Color.White;
            this.btnAddQuestion.Location = new System.Drawing.Point(432, 9);
            this.btnAddQuestion.Name = "btnAddQuestion";
            this.btnAddQuestion.Size = new System.Drawing.Size(148, 28);
            this.btnAddQuestion.TabIndex = 3;
            this.btnAddQuestion.Text = "Thêm vào đề >>";
            this.btnAddQuestion.UseVisualStyleBackColor = false;
            this.btnAddQuestion.Click += new System.EventHandler(this.btnAddQuestion_Click);
            // 
            // dgvBank
            // 
            this.dgvBank.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBank.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBank.Location = new System.Drawing.Point(0, 120);
            this.dgvBank.Name = "dgvBank";
            this.dgvBank.Size = new System.Drawing.Size(590, 400);
            this.dgvBank.TabIndex = 2;
            // 
            // pnlSelectedTop
            // 
            this.pnlSelectedTop.BackColor = System.Drawing.Color.White;
            this.pnlSelectedTop.Controls.Add(this.btnRemoveQuestion);
            this.pnlSelectedTop.Controls.Add(this.btnMoveDown);
            this.pnlSelectedTop.Controls.Add(this.btnMoveUp);
            this.pnlSelectedTop.Controls.Add(this.lblSelectedHeader);
            this.pnlSelectedTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSelectedTop.Location = new System.Drawing.Point(0, 0);
            this.pnlSelectedTop.Name = "pnlSelectedTop";
            this.pnlSelectedTop.Size = new System.Drawing.Size(586, 46);
            this.pnlSelectedTop.TabIndex = 0;
            // 
            // lblSelectedHeader
            // 
            this.lblSelectedHeader.AutoSize = true;
            this.lblSelectedHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblSelectedHeader.Location = new System.Drawing.Point(10, 14);
            this.lblSelectedHeader.Name = "lblSelectedHeader";
            this.lblSelectedHeader.Size = new System.Drawing.Size(218, 17);
            this.lblSelectedHeader.TabIndex = 0;
            this.lblSelectedHeader.Text = "Câu hỏi trong đề (sửa được Điểm)";
            // 
            // btnMoveUp
            // 
            this.btnMoveUp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMoveUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnMoveUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoveUp.FlatAppearance.BorderSize = 0;
            this.btnMoveUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoveUp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMoveUp.ForeColor = System.Drawing.Color.White;
            this.btnMoveUp.Location = new System.Drawing.Point(344, 9);
            this.btnMoveUp.Name = "btnMoveUp";
            this.btnMoveUp.Size = new System.Drawing.Size(64, 28);
            this.btnMoveUp.TabIndex = 1;
            this.btnMoveUp.Text = "Lên";
            this.btnMoveUp.UseVisualStyleBackColor = false;
            this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);
            // 
            // btnMoveDown
            // 
            this.btnMoveDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMoveDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnMoveDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoveDown.FlatAppearance.BorderSize = 0;
            this.btnMoveDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoveDown.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMoveDown.ForeColor = System.Drawing.Color.White;
            this.btnMoveDown.Location = new System.Drawing.Point(414, 9);
            this.btnMoveDown.Name = "btnMoveDown";
            this.btnMoveDown.Size = new System.Drawing.Size(64, 28);
            this.btnMoveDown.TabIndex = 2;
            this.btnMoveDown.Text = "Xuống";
            this.btnMoveDown.UseVisualStyleBackColor = false;
            this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);
            // 
            // btnRemoveQuestion
            // 
            this.btnRemoveQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoveQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRemoveQuestion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveQuestion.FlatAppearance.BorderSize = 0;
            this.btnRemoveQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveQuestion.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveQuestion.ForeColor = System.Drawing.Color.White;
            this.btnRemoveQuestion.Location = new System.Drawing.Point(484, 9);
            this.btnRemoveQuestion.Name = "btnRemoveQuestion";
            this.btnRemoveQuestion.Size = new System.Drawing.Size(92, 28);
            this.btnRemoveQuestion.TabIndex = 3;
            this.btnRemoveQuestion.Text = "Bỏ câu";
            this.btnRemoveQuestion.UseVisualStyleBackColor = false;
            this.btnRemoveQuestion.Click += new System.EventHandler(this.btnRemoveQuestion_Click);
            // 
            // dgvSelected
            // 
            this.dgvSelected.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSelected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSelected.Location = new System.Drawing.Point(0, 46);
            this.dgvSelected.Name = "dgvSelected";
            this.dgvSelected.Size = new System.Drawing.Size(586, 474);
            this.dgvSelected.TabIndex = 1;
            this.dgvSelected.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSelected_CellEndEdit);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnSavePaper);
            this.pnlBottom.Controls.Add(this.lblTotalScore);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 616);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1180, 56);
            this.pnlBottom.TabIndex = 2;
            // 
            // lblTotalScore
            // 
            this.lblTotalScore.AutoSize = true;
            this.lblTotalScore.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblTotalScore.Location = new System.Drawing.Point(16, 18);
            this.lblTotalScore.Name = "lblTotalScore";
            this.lblTotalScore.Size = new System.Drawing.Size(218, 19);
            this.lblTotalScore.TabIndex = 0;
            this.lblTotalScore.Text = "Tổng số câu: 0 | Tổng điểm: 0";
            // 
            // btnSavePaper
            // 
            this.btnSavePaper.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSavePaper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSavePaper.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePaper.FlatAppearance.BorderSize = 0;
            this.btnSavePaper.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePaper.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSavePaper.ForeColor = System.Drawing.Color.White;
            this.btnSavePaper.Location = new System.Drawing.Point(918, 10);
            this.btnSavePaper.Name = "btnSavePaper";
            this.btnSavePaper.Size = new System.Drawing.Size(140, 36);
            this.btnSavePaper.TabIndex = 1;
            this.btnSavePaper.Text = "Lưu đề thi";
            this.btnSavePaper.UseVisualStyleBackColor = false;
            this.btnSavePaper.Click += new System.EventHandler(this.btnSavePaper_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(1066, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(98, 36);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FrmExamPaperBuilder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 672);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlMeta);
            this.Name = "FrmExamPaperBuilder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Soạn đề thi & Sinh đề theo Ma trận";
            this.Load += new System.EventHandler(this.FrmExamPaperBuilder_Load);
            this.pnlMeta.ResumeLayout(false);
            this.pnlMeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBank)).EndInit();
            this.pnlBankSearch.ResumeLayout(false);
            this.pnlBankSearch.PerformLayout();
            this.grpMatrix.ResumeLayout(false);
            this.grpMatrix.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTargetScore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMedium)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEasy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelected)).EndInit();
            this.pnlSelectedTop.ResumeLayout(false);
            this.pnlSelectedTop.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMeta;
        private System.Windows.Forms.Label lblPaperCode;
        private System.Windows.Forms.TextBox txtPaperCode;
        private System.Windows.Forms.Label lblPaperTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.TextBox txtAcademicYear;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.TextBox txtSemester;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.GroupBox grpMatrix;
        private System.Windows.Forms.Label lblEasy;
        private System.Windows.Forms.NumericUpDown numEasy;
        private System.Windows.Forms.Label lblMedium;
        private System.Windows.Forms.NumericUpDown numMedium;
        private System.Windows.Forms.Label lblHard;
        private System.Windows.Forms.NumericUpDown numHard;
        private System.Windows.Forms.Label lblTargetScore;
        private System.Windows.Forms.NumericUpDown numTargetScore;
        private System.Windows.Forms.Button btnAutoGenerate;
        private System.Windows.Forms.Panel pnlBankSearch;
        private System.Windows.Forms.Label lblBankHeader;
        private System.Windows.Forms.TextBox txtSearchBank;
        private System.Windows.Forms.Button btnSearchBank;
        private System.Windows.Forms.Button btnAddQuestion;
        private System.Windows.Forms.DataGridView dgvBank;
        private System.Windows.Forms.Panel pnlSelectedTop;
        private System.Windows.Forms.Label lblSelectedHeader;
        private System.Windows.Forms.Button btnMoveUp;
        private System.Windows.Forms.Button btnMoveDown;
        private System.Windows.Forms.Button btnRemoveQuestion;
        private System.Windows.Forms.DataGridView dgvSelected;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblTotalScore;
        private System.Windows.Forms.Button btnSavePaper;
        private System.Windows.Forms.Button btnCancel;
    }
}
