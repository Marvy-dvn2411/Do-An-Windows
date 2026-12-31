namespace ExamManagement.GUI.Forms
{
    partial class FrmSessionStudents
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblHeaderInfo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlAssign = new System.Windows.Forms.Panel();
            this.btnAssignSingle = new System.Windows.Forms.Button();
            this.cboSingleStudent = new System.Windows.Forms.ComboBox();
            this.lblSingle = new System.Windows.Forms.Label();
            this.btnAssignClass = new System.Windows.Forms.Button();
            this.txtSeatPrefix = new System.Windows.Forms.TextBox();
            this.lblPrefix = new System.Windows.Forms.Label();
            this.cboClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlAssign.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblHeaderInfo);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(960, 68);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(344, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "DANH SÁCH THÍ SINH & PHÂN BỔ SỐ BÁO DANH";
            // 
            // lblHeaderInfo
            // 
            this.lblHeaderInfo.AutoSize = true;
            this.lblHeaderInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHeaderInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblHeaderInfo.Location = new System.Drawing.Point(16, 40);
            this.lblHeaderInfo.Name = "lblHeaderInfo";
            this.lblHeaderInfo.Size = new System.Drawing.Size(113, 17);
            this.lblHeaderInfo.TabIndex = 1;
            this.lblHeaderInfo.Text = "Thông tin ca thi...";
            // 
            // pnlAssign
            // 
            this.pnlAssign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlAssign.Controls.Add(this.btnAssignSingle);
            this.pnlAssign.Controls.Add(this.cboSingleStudent);
            this.pnlAssign.Controls.Add(this.lblSingle);
            this.pnlAssign.Controls.Add(this.btnAssignClass);
            this.pnlAssign.Controls.Add(this.txtSeatPrefix);
            this.pnlAssign.Controls.Add(this.lblPrefix);
            this.pnlAssign.Controls.Add(this.cboClass);
            this.pnlAssign.Controls.Add(this.lblClass);
            this.pnlAssign.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAssign.Location = new System.Drawing.Point(0, 68);
            this.pnlAssign.Name = "pnlAssign";
            this.pnlAssign.Size = new System.Drawing.Size(960, 92);
            this.pnlAssign.TabIndex = 1;
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClass.Location = new System.Drawing.Point(16, 14);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(99, 15);
            this.lblClass.TabIndex = 0;
            this.lblClass.Text = "Phân bổ theo Lớp:";
            // 
            // cboClass
            // 
            this.cboClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClass.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboClass.Location = new System.Drawing.Point(132, 10);
            this.cboClass.Name = "cboClass";
            this.cboClass.Size = new System.Drawing.Size(260, 24);
            this.cboClass.TabIndex = 1;
            // 
            // lblPrefix
            // 
            this.lblPrefix.AutoSize = true;
            this.lblPrefix.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrefix.Location = new System.Drawing.Point(412, 14);
            this.lblPrefix.Name = "lblPrefix";
            this.lblPrefix.Size = new System.Drawing.Size(79, 15);
            this.lblPrefix.TabIndex = 2;
            this.lblPrefix.Text = "Tiền tố SBD:";
            // 
            // txtSeatPrefix
            // 
            this.txtSeatPrefix.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSeatPrefix.Location = new System.Drawing.Point(496, 10);
            this.txtSeatPrefix.Name = "txtSeatPrefix";
            this.txtSeatPrefix.Size = new System.Drawing.Size(80, 24);
            this.txtSeatPrefix.TabIndex = 3;
            this.txtSeatPrefix.Text = "SBD";
            // 
            // btnAssignClass
            // 
            this.btnAssignClass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAssignClass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignClass.FlatAppearance.BorderSize = 0;
            this.btnAssignClass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignClass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAssignClass.ForeColor = System.Drawing.Color.White;
            this.btnAssignClass.Location = new System.Drawing.Point(592, 8);
            this.btnAssignClass.Name = "btnAssignClass";
            this.btnAssignClass.Size = new System.Drawing.Size(210, 30);
            this.btnAssignClass.TabIndex = 4;
            this.btnAssignClass.Text = "Phân bổ tự động cả lớp";
            this.btnAssignClass.UseVisualStyleBackColor = false;
            this.btnAssignClass.Click += new System.EventHandler(this.btnAssignClass_Click);
            // 
            // lblSingle
            // 
            this.lblSingle.AutoSize = true;
            this.lblSingle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSingle.Location = new System.Drawing.Point(16, 54);
            this.lblSingle.Name = "lblSingle";
            this.lblSingle.Size = new System.Drawing.Size(108, 15);
            this.lblSingle.TabIndex = 5;
            this.lblSingle.Text = "Hoặc thêm từng SV:";
            // 
            // cboSingleStudent
            // 
            this.cboSingleStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSingleStudent.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSingleStudent.Location = new System.Drawing.Point(132, 50);
            this.cboSingleStudent.Name = "cboSingleStudent";
            this.cboSingleStudent.Size = new System.Drawing.Size(444, 24);
            this.cboSingleStudent.TabIndex = 6;
            // 
            // btnAssignSingle
            // 
            this.btnAssignSingle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnAssignSingle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignSingle.FlatAppearance.BorderSize = 0;
            this.btnAssignSingle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignSingle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAssignSingle.ForeColor = System.Drawing.Color.White;
            this.btnAssignSingle.Location = new System.Drawing.Point(592, 48);
            this.btnAssignSingle.Name = "btnAssignSingle";
            this.btnAssignSingle.Size = new System.Drawing.Size(210, 30);
            this.btnAssignSingle.TabIndex = 7;
            this.btnAssignSingle.Text = "Thêm sinh viên (Kiểm tra trùng)";
            this.btnAssignSingle.UseVisualStyleBackColor = false;
            this.btnAssignSingle.Click += new System.EventHandler(this.btnAssignSingle_Click);
            // 
            // dgvStudents
            // 
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStudents.Location = new System.Drawing.Point(0, 160);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.Size = new System.Drawing.Size(960, 360);
            this.dgvStudents.TabIndex = 2;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Controls.Add(this.btnExportExcel);
            this.pnlBottom.Controls.Add(this.btnRemove);
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 520);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(960, 54);
            this.pnlBottom.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(16, 18);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(172, 17);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Tổng thí sinh trong phòng: 0";
            // 
            // btnRemove
            // 
            this.btnRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(490, 10);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(156, 34);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "Xóa khỏi ca thi";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.FlatAppearance.BorderSize = 0;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(654, 10);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(188, 34);
            this.btnExportExcel.TabIndex = 2;
            this.btnExportExcel.Text = "Xuất DS phòng thi (.xlsx)";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(850, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(94, 34);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FrmSessionStudents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 574);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlAssign);
            this.Controls.Add(this.pnlTop);
            this.Name = "FrmSessionStudents";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Phân bổ thí sinh & Số báo danh";
            this.Load += new System.EventHandler(this.FrmSessionStudents_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlAssign.ResumeLayout(false);
            this.pnlAssign.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeaderInfo;
        private System.Windows.Forms.Panel pnlAssign;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cboClass;
        private System.Windows.Forms.Label lblPrefix;
        private System.Windows.Forms.TextBox txtSeatPrefix;
        private System.Windows.Forms.Button btnAssignClass;
        private System.Windows.Forms.Label lblSingle;
        private System.Windows.Forms.ComboBox cboSingleStudent;
        private System.Windows.Forms.Button btnAssignSingle;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnClose;
    }
}
