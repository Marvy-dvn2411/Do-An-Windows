namespace ExamManagement.GUI.Controls
{
    partial class UcQuestionBank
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboFilterDiff = new System.Windows.Forms.ComboBox();
            this.cboFilterType = new System.Windows.Forms.ComboBox();
            this.cboFilterSubject = new System.Windows.Forms.ComboBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvQuestions = new System.Windows.Forms.DataGridView();
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.pnlEssayGuide = new System.Windows.Forms.Panel();
            this.txtEssayGuide = new System.Windows.Forms.TextBox();
            this.lblEssayGuide = new System.Windows.Forms.Label();
            this.pnlMcOptions = new System.Windows.Forms.Panel();
            this.cboCorrect = new System.Windows.Forms.ComboBox();
            this.lblCorrect = new System.Windows.Forms.Label();
            this.txtOptD = new System.Windows.Forms.TextBox();
            this.lblOptD = new System.Windows.Forms.Label();
            this.txtOptC = new System.Windows.Forms.TextBox();
            this.lblOptC = new System.Windows.Forms.Label();
            this.txtOptB = new System.Windows.Forms.TextBox();
            this.lblOptB = new System.Windows.Forms.Label();
            this.txtOptA = new System.Windows.Forms.TextBox();
            this.lblOptA = new System.Windows.Forms.Label();
            this.txtContent = new System.Windows.Forms.TextBox();
            this.lblContent = new System.Windows.Forms.Label();
            this.numPoint = new System.Windows.Forms.NumericUpDown();
            this.lblPoint = new System.Windows.Forms.Label();
            this.cboDifficulty = new System.Windows.Forms.ComboBox();
            this.lblDiff = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboChapter = new System.Windows.Forms.ComboBox();
            this.lblChapter = new System.Windows.Forms.Label();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
            this.pnlEditor.SuspendLayout();
            this.pnlEssayGuide.SuspendLayout();
            this.pnlMcOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPoint)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.cboFilterDiff);
            this.pnlTop.Controls.Add(this.cboFilterType);
            this.pnlTop.Controls.Add(this.cboFilterSubject);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(16, 16);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1028, 76);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblTitle.Location = new System.Drawing.Point(14, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(222, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "NGÂN HÀNG CÂU HỎI THI";
            // 
            // cboFilterSubject
            // 
            this.cboFilterSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboFilterSubject.Location = new System.Drawing.Point(14, 42);
            this.cboFilterSubject.Name = "cboFilterSubject";
            this.cboFilterSubject.Size = new System.Drawing.Size(220, 23);
            this.cboFilterSubject.TabIndex = 1;
            // 
            // cboFilterType
            // 
            this.cboFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboFilterType.Location = new System.Drawing.Point(242, 42);
            this.cboFilterType.Name = "cboFilterType";
            this.cboFilterType.Size = new System.Drawing.Size(140, 23);
            this.cboFilterType.TabIndex = 2;
            // 
            // cboFilterDiff
            // 
            this.cboFilterDiff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterDiff.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboFilterDiff.Location = new System.Drawing.Point(390, 42);
            this.cboFilterDiff.Name = "cboFilterDiff";
            this.cboFilterDiff.Size = new System.Drawing.Size(140, 23);
            this.cboFilterDiff.TabIndex = 3;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(538, 42);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Tìm nội dung câu hỏi...";
            this.txtSearch.Size = new System.Drawing.Size(220, 23);
            this.txtSearch.TabIndex = 4;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(766, 40);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(96, 27);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "Lọc câu hỏi";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // pnlEditor
            // 
            this.pnlEditor.AutoScroll = true;
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditor.Controls.Add(this.btnDelete);
            this.pnlEditor.Controls.Add(this.btnSave);
            this.pnlEditor.Controls.Add(this.btnNew);
            this.pnlEditor.Controls.Add(this.pnlEssayGuide);
            this.pnlEditor.Controls.Add(this.pnlMcOptions);
            this.pnlEditor.Controls.Add(this.txtContent);
            this.pnlEditor.Controls.Add(this.lblContent);
            this.pnlEditor.Controls.Add(this.numPoint);
            this.pnlEditor.Controls.Add(this.lblPoint);
            this.pnlEditor.Controls.Add(this.cboDifficulty);
            this.pnlEditor.Controls.Add(this.lblDiff);
            this.pnlEditor.Controls.Add(this.cboType);
            this.pnlEditor.Controls.Add(this.lblType);
            this.pnlEditor.Controls.Add(this.cboChapter);
            this.pnlEditor.Controls.Add(this.lblChapter);
            this.pnlEditor.Controls.Add(this.cboSubject);
            this.pnlEditor.Controls.Add(this.lblSubject);
            this.pnlEditor.Controls.Add(this.lblMode);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEditor.Location = new System.Drawing.Point(644, 92);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Size = new System.Drawing.Size(400, 552);
            this.pnlEditor.TabIndex = 2;
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblMode.Location = new System.Drawing.Point(14, 10);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(134, 19);
            this.lblMode.TabIndex = 0;
            this.lblMode.Text = "Chi tiết câu hỏi";
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSubject.Location = new System.Drawing.Point(14, 36);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(57, 15);
            this.lblSubject.TabIndex = 1;
            this.lblSubject.Text = "Môn học:";
            // 
            // cboSubject
            // 
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.Location = new System.Drawing.Point(14, 54);
            this.cboSubject.Name = "cboSubject";
            this.cboSubject.Size = new System.Drawing.Size(176, 23);
            this.cboSubject.TabIndex = 2;
            this.cboSubject.SelectedIndexChanged += new System.EventHandler(this.cboSubject_SelectedIndexChanged);
            // 
            // lblChapter
            // 
            this.lblChapter.AutoSize = true;
            this.lblChapter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblChapter.Location = new System.Drawing.Point(198, 36);
            this.lblChapter.Name = "lblChapter";
            this.lblChapter.Size = new System.Drawing.Size(51, 15);
            this.lblChapter.TabIndex = 3;
            this.lblChapter.Text = "Chương:";
            // 
            // cboChapter
            // 
            this.cboChapter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChapter.Location = new System.Drawing.Point(198, 54);
            this.cboChapter.Name = "cboChapter";
            this.cboChapter.Size = new System.Drawing.Size(178, 23);
            this.cboChapter.TabIndex = 4;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblType.Location = new System.Drawing.Point(14, 84);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(56, 15);
            this.lblType.TabIndex = 5;
            this.lblType.Text = "Loại câu:";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Location = new System.Drawing.Point(14, 102);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(130, 23);
            this.cboType.TabIndex = 6;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.cboType_SelectedIndexChanged);
            // 
            // lblDiff
            // 
            this.lblDiff.AutoSize = true;
            this.lblDiff.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDiff.Location = new System.Drawing.Point(152, 84);
            this.lblDiff.Name = "lblDiff";
            this.lblDiff.Size = new System.Drawing.Size(48, 15);
            this.lblDiff.TabIndex = 7;
            this.lblDiff.Text = "Độ khó:";
            // 
            // cboDifficulty
            // 
            this.cboDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDifficulty.Location = new System.Drawing.Point(152, 102);
            this.cboDifficulty.Name = "cboDifficulty";
            this.cboDifficulty.Size = new System.Drawing.Size(130, 23);
            this.cboDifficulty.TabIndex = 8;
            // 
            // lblPoint
            // 
            this.lblPoint.AutoSize = true;
            this.lblPoint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPoint.Location = new System.Drawing.Point(290, 84);
            this.lblPoint.Name = "lblPoint";
            this.lblPoint.Size = new System.Drawing.Size(60, 15);
            this.lblPoint.TabIndex = 9;
            this.lblPoint.Text = "Điểm MĐ:";
            // 
            // numPoint
            // 
            this.numPoint.DecimalPlaces = 2;
            this.numPoint.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            this.numPoint.Location = new System.Drawing.Point(290, 102);
            this.numPoint.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numPoint.Minimum = new decimal(new int[] { 25, 0, 0, 131072 });
            this.numPoint.Name = "numPoint";
            this.numPoint.Size = new System.Drawing.Size(86, 23);
            this.numPoint.TabIndex = 10;
            this.numPoint.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblContent
            // 
            this.lblContent.AutoSize = true;
            this.lblContent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblContent.Location = new System.Drawing.Point(14, 132);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(106, 15);
            this.lblContent.TabIndex = 11;
            this.lblContent.Text = "Nội dung câu hỏi:";
            // 
            // txtContent
            // 
            this.txtContent.Location = new System.Drawing.Point(14, 150);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContent.Size = new System.Drawing.Size(362, 76);
            this.txtContent.TabIndex = 12;
            // 
            // pnlMcOptions
            // 
            this.pnlMcOptions.Controls.Add(this.cboCorrect);
            this.pnlMcOptions.Controls.Add(this.lblCorrect);
            this.pnlMcOptions.Controls.Add(this.txtOptD);
            this.pnlMcOptions.Controls.Add(this.lblOptD);
            this.pnlMcOptions.Controls.Add(this.txtOptC);
            this.pnlMcOptions.Controls.Add(this.lblOptC);
            this.pnlMcOptions.Controls.Add(this.txtOptB);
            this.pnlMcOptions.Controls.Add(this.lblOptB);
            this.pnlMcOptions.Controls.Add(this.txtOptA);
            this.pnlMcOptions.Controls.Add(this.lblOptA);
            this.pnlMcOptions.Location = new System.Drawing.Point(14, 232);
            this.pnlMcOptions.Name = "pnlMcOptions";
            this.pnlMcOptions.Size = new System.Drawing.Size(362, 236);
            this.pnlMcOptions.TabIndex = 13;
            // 
            // lblOptA
            // 
            this.lblOptA.AutoSize = true;
            this.lblOptA.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOptA.Location = new System.Drawing.Point(0, 4);
            this.lblOptA.Name = "lblOptA";
            this.lblOptA.Size = new System.Drawing.Size(66, 15);
            this.lblOptA.TabIndex = 0;
            this.lblOptA.Text = "Đáp án A:";
            // 
            // txtOptA
            // 
            this.txtOptA.Location = new System.Drawing.Point(0, 21);
            this.txtOptA.Name = "txtOptA";
            this.txtOptA.Size = new System.Drawing.Size(360, 23);
            this.txtOptA.TabIndex = 1;
            // 
            // lblOptB
            // 
            this.lblOptB.AutoSize = true;
            this.lblOptB.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOptB.Location = new System.Drawing.Point(0, 49);
            this.lblOptB.Name = "lblOptB";
            this.lblOptB.Size = new System.Drawing.Size(65, 15);
            this.lblOptB.TabIndex = 2;
            this.lblOptB.Text = "Đáp án B:";
            // 
            // txtOptB
            // 
            this.txtOptB.Location = new System.Drawing.Point(0, 66);
            this.txtOptB.Name = "txtOptB";
            this.txtOptB.Size = new System.Drawing.Size(360, 23);
            this.txtOptB.TabIndex = 3;
            // 
            // lblOptC
            // 
            this.lblOptC.AutoSize = true;
            this.lblOptC.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOptC.Location = new System.Drawing.Point(0, 94);
            this.lblOptC.Name = "lblOptC";
            this.lblOptC.Size = new System.Drawing.Size(65, 15);
            this.lblOptC.TabIndex = 4;
            this.lblOptC.Text = "Đáp án C:";
            // 
            // txtOptC
            // 
            this.txtOptC.Location = new System.Drawing.Point(0, 111);
            this.txtOptC.Name = "txtOptC";
            this.txtOptC.Size = new System.Drawing.Size(360, 23);
            this.txtOptC.TabIndex = 5;
            // 
            // lblOptD
            // 
            this.lblOptD.AutoSize = true;
            this.lblOptD.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOptD.Location = new System.Drawing.Point(0, 139);
            this.lblOptD.Name = "lblOptD";
            this.lblOptD.Size = new System.Drawing.Size(66, 15);
            this.lblOptD.TabIndex = 6;
            this.lblOptD.Text = "Đáp án D:";
            // 
            // txtOptD
            // 
            this.txtOptD.Location = new System.Drawing.Point(0, 156);
            this.txtOptD.Name = "txtOptD";
            this.txtOptD.Size = new System.Drawing.Size(360, 23);
            this.txtOptD.TabIndex = 7;
            // 
            // lblCorrect
            // 
            this.lblCorrect.AutoSize = true;
            this.lblCorrect.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCorrect.Location = new System.Drawing.Point(0, 194);
            this.lblCorrect.Name = "lblCorrect";
            this.lblCorrect.Size = new System.Drawing.Size(88, 15);
            this.lblCorrect.TabIndex = 8;
            this.lblCorrect.Text = "Đáp án đúng:";
            // 
            // cboCorrect
            // 
            this.cboCorrect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCorrect.Location = new System.Drawing.Point(96, 190);
            this.cboCorrect.Name = "cboCorrect";
            this.cboCorrect.Size = new System.Drawing.Size(110, 23);
            this.cboCorrect.TabIndex = 9;
            // 
            // pnlEssayGuide
            // 
            this.pnlEssayGuide.Controls.Add(this.txtEssayGuide);
            this.pnlEssayGuide.Controls.Add(this.lblEssayGuide);
            this.pnlEssayGuide.Location = new System.Drawing.Point(14, 232);
            this.pnlEssayGuide.Name = "pnlEssayGuide";
            this.pnlEssayGuide.Size = new System.Drawing.Size(362, 236);
            this.pnlEssayGuide.TabIndex = 14;
            this.pnlEssayGuide.Visible = false;
            // 
            // lblEssayGuide
            // 
            this.lblEssayGuide.AutoSize = true;
            this.lblEssayGuide.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEssayGuide.Location = new System.Drawing.Point(0, 4);
            this.lblEssayGuide.Name = "lblEssayGuide";
            this.lblEssayGuide.Size = new System.Drawing.Size(192, 15);
            this.lblEssayGuide.TabIndex = 0;
            this.lblEssayGuide.Text = "Đáp án gợi ý / Thang điểm chấm:";
            // 
            // txtEssayGuide
            // 
            this.txtEssayGuide.Location = new System.Drawing.Point(0, 24);
            this.txtEssayGuide.Multiline = true;
            this.txtEssayGuide.Name = "txtEssayGuide";
            this.txtEssayGuide.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEssayGuide.Size = new System.Drawing.Size(360, 196);
            this.txtEssayGuide.TabIndex = 1;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(14, 480);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(112, 34);
            this.btnNew.TabIndex = 15;
            this.btnNew.Text = "Thêm mới";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(134, 480);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(124, 34);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Lưu câu hỏi";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(266, 480);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 34);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dgvQuestions
            // 
            this.dgvQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuestions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvQuestions.Location = new System.Drawing.Point(16, 92);
            this.dgvQuestions.Name = "dgvQuestions";
            this.dgvQuestions.Size = new System.Drawing.Size(628, 552);
            this.dgvQuestions.TabIndex = 1;
            this.dgvQuestions.SelectionChanged += new System.EventHandler(this.dgvQuestions_SelectionChanged);
            // 
            // UcQuestionBank
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.dgvQuestions);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlTop);
            this.Name = "UcQuestionBank";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1060, 660);
            this.Load += new System.EventHandler(this.UcQuestionBank_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            this.pnlEssayGuide.ResumeLayout(false);
            this.pnlEssayGuide.PerformLayout();
            this.pnlMcOptions.ResumeLayout(false);
            this.pnlMcOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPoint)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cboFilterSubject;
        private System.Windows.Forms.ComboBox cboFilterType;
        private System.Windows.Forms.ComboBox cboFilterDiff;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvQuestions;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.Label lblChapter;
        private System.Windows.Forms.ComboBox cboChapter;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label lblDiff;
        private System.Windows.Forms.ComboBox cboDifficulty;
        private System.Windows.Forms.Label lblPoint;
        private System.Windows.Forms.NumericUpDown numPoint;
        private System.Windows.Forms.Label lblContent;
        private System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.Panel pnlMcOptions;
        private System.Windows.Forms.Label lblOptA;
        private System.Windows.Forms.TextBox txtOptA;
        private System.Windows.Forms.Label lblOptB;
        private System.Windows.Forms.TextBox txtOptB;
        private System.Windows.Forms.Label lblOptC;
        private System.Windows.Forms.TextBox txtOptC;
        private System.Windows.Forms.Label lblOptD;
        private System.Windows.Forms.TextBox txtOptD;
        private System.Windows.Forms.Label lblCorrect;
        private System.Windows.Forms.ComboBox cboCorrect;
        private System.Windows.Forms.Panel pnlEssayGuide;
        private System.Windows.Forms.Label lblEssayGuide;
        private System.Windows.Forms.TextBox txtEssayGuide;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
    }
}
