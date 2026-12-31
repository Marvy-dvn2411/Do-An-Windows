namespace ExamManagement.GUI.Controls
{
    partial class UcReports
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
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.cboClass = new System.Windows.Forms.ComboBox();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.cboPeriod = new System.Windows.Forms.ComboBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBarChart = new System.Windows.Forms.Panel();
            this.pnlPieChart = new System.Windows.Forms.Panel();
            this.tabDetails = new System.Windows.Forms.TabControl();
            this.tabSubjectStats = new System.Windows.Forms.TabPage();
            this.dgvSubjects = new System.Windows.Forms.DataGridView();
            this.tabProctorStats = new System.Windows.Forms.TabPage();
            this.dgvProctors = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            this.tabDetails.SuspendLayout();
            this.tabSubjectStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).BeginInit();
            this.tabProctorStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProctors)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.btnExportExcel);
            this.pnlTop.Controls.Add(this.btnRunReport);
            this.pnlTop.Controls.Add(this.cboClass);
            this.pnlTop.Controls.Add(this.cboSubject);
            this.pnlTop.Controls.Add(this.cboPeriod);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(16, 16);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1028, 78);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblTitle.Location = new System.Drawing.Point(14, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THỐNG KÊ BÁO CÁO & BIỂU ĐỒ";
            // 
            // cboPeriod
            // 
            this.cboPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriod.Location = new System.Drawing.Point(14, 42);
            this.cboPeriod.Name = "cboPeriod";
            this.cboPeriod.Size = new System.Drawing.Size(240, 23);
            this.cboPeriod.TabIndex = 1;
            // 
            // cboSubject
            // 
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.Location = new System.Drawing.Point(262, 42);
            this.cboSubject.Name = "cboSubject";
            this.cboSubject.Size = new System.Drawing.Size(220, 23);
            this.cboSubject.TabIndex = 2;
            // 
            // cboClass
            // 
            this.cboClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClass.Location = new System.Drawing.Point(490, 42);
            this.cboClass.Name = "cboClass";
            this.cboClass.Size = new System.Drawing.Size(200, 23);
            this.cboClass.TabIndex = 3;
            // 
            // btnRunReport
            // 
            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Location = new System.Drawing.Point(700, 39);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(116, 29);
            this.btnRunReport.TabIndex = 4;
            this.btnRunReport.Text = "Xem thống kê";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.FlatAppearance.BorderSize = 0;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(824, 39);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(188, 29);
            this.btnExportExcel.TabIndex = 5;
            this.btnExportExcel.Text = "Xuất báo cáo Excel (.xlsx)";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(16, 94);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitMain.Panel1.Controls.Add(this.tlpCharts);
            this.splitMain.Panel2.Controls.Add(this.tabDetails);
            this.splitMain.Size = new System.Drawing.Size(1028, 550);
            this.splitMain.SplitterDistance = 266;
            this.splitMain.TabIndex = 1;
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpCharts.Controls.Add(this.pnlBarChart, 0, 0);
            this.tlpCharts.Controls.Add(this.pnlPieChart, 1, 0);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCharts.Location = new System.Drawing.Point(0, 0);
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCharts.Size = new System.Drawing.Size(1028, 266);
            this.tlpCharts.TabIndex = 0;
            this.tlpCharts.Resize += new System.EventHandler(this.tlpCharts_Resize);
            // 
            // pnlBarChart
            // 
            this.pnlBarChart.BackColor = System.Drawing.Color.White;
            this.pnlBarChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarChart.Location = new System.Drawing.Point(4, 12);
            this.pnlBarChart.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBarChart.Name = "pnlBarChart";
            this.pnlBarChart.Size = new System.Drawing.Size(588, 250);
            this.pnlBarChart.TabIndex = 0;
            this.pnlBarChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBarChart_Paint);
            // 
            // pnlPieChart
            // 
            this.pnlPieChart.BackColor = System.Drawing.Color.White;
            this.pnlPieChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPieChart.Location = new System.Drawing.Point(600, 12);
            this.pnlPieChart.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPieChart.Name = "pnlPieChart";
            this.pnlPieChart.Size = new System.Drawing.Size(424, 250);
            this.pnlPieChart.TabIndex = 1;
            this.pnlPieChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPieChart_Paint);
            // 
            // tabDetails
            // 
            this.tabDetails.Controls.Add(this.tabSubjectStats);
            this.tabDetails.Controls.Add(this.tabProctorStats);
            this.tabDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabDetails.Location = new System.Drawing.Point(0, 0);
            this.tabDetails.Name = "tabDetails";
            this.tabDetails.SelectedIndex = 0;
            this.tabDetails.Size = new System.Drawing.Size(1028, 280);
            this.tabDetails.TabIndex = 0;
            // 
            // tabSubjectStats
            // 
            this.tabSubjectStats.Controls.Add(this.dgvSubjects);
            this.tabSubjectStats.Location = new System.Drawing.Point(4, 26);
            this.tabSubjectStats.Name = "tabSubjectStats";
            this.tabSubjectStats.Padding = new System.Windows.Forms.Padding(4);
            this.tabSubjectStats.Size = new System.Drawing.Size(1020, 250);
            this.tabSubjectStats.TabIndex = 0;
            this.tabSubjectStats.Text = "Thống kê Đậu/Rớt theo Môn học";
            this.tabSubjectStats.UseVisualStyleBackColor = true;
            // 
            // dgvSubjects
            // 
            this.dgvSubjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSubjects.Location = new System.Drawing.Point(4, 4);
            this.dgvSubjects.Name = "dgvSubjects";
            this.dgvSubjects.Size = new System.Drawing.Size(1012, 242);
            this.dgvSubjects.TabIndex = 0;
            // 
            // tabProctorStats
            // 
            this.tabProctorStats.Controls.Add(this.dgvProctors);
            this.tabProctorStats.Location = new System.Drawing.Point(4, 26);
            this.tabProctorStats.Name = "tabProctorStats";
            this.tabProctorStats.Padding = new System.Windows.Forms.Padding(4);
            this.tabProctorStats.Size = new System.Drawing.Size(1020, 250);
            this.tabProctorStats.TabIndex = 1;
            this.tabProctorStats.Text = "Thống kê khối lượng coi thi Giám thị";
            this.tabProctorStats.UseVisualStyleBackColor = true;
            // 
            // dgvProctors
            // 
            this.dgvProctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProctors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProctors.Location = new System.Drawing.Point(4, 4);
            this.dgvProctors.Name = "dgvProctors";
            this.dgvProctors.Size = new System.Drawing.Size(1012, 242);
            this.dgvProctors.TabIndex = 0;
            // 
            // UcReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "UcReports";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1060, 660);
            this.Load += new System.EventHandler(this.UcReports_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.tlpCharts.ResumeLayout(false);
            this.tabDetails.ResumeLayout(false);
            this.tabSubjectStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).EndInit();
            this.tabProctorStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProctors)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cboPeriod;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.ComboBox cboClass;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private System.Windows.Forms.Panel pnlBarChart;
        private System.Windows.Forms.Panel pnlPieChart;
        private System.Windows.Forms.TabControl tabDetails;
        private System.Windows.Forms.TabPage tabSubjectStats;
        private System.Windows.Forms.DataGridView dgvSubjects;
        private System.Windows.Forms.TabPage tabProctorStats;
        private System.Windows.Forms.DataGridView dgvProctors;
    }
}
