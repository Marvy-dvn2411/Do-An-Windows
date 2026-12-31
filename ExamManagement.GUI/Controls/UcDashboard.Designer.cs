namespace ExamManagement.GUI.Controls
{
    partial class UcDashboard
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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.card1 = new System.Windows.Forms.Panel();
            this.lblValStudents = new System.Windows.Forms.Label();
            this.lblTitleStudents = new System.Windows.Forms.Label();
            this.card2 = new System.Windows.Forms.Panel();
            this.lblValLecturers = new System.Windows.Forms.Label();
            this.lblTitleLecturers = new System.Windows.Forms.Label();
            this.card3 = new System.Windows.Forms.Panel();
            this.lblValSubjectsRooms = new System.Windows.Forms.Label();
            this.lblTitleSubjects = new System.Windows.Forms.Label();
            this.card4 = new System.Windows.Forms.Panel();
            this.lblValQuestionsPapers = new System.Windows.Forms.Label();
            this.lblTitleQuestions = new System.Windows.Forms.Label();
            this.card5 = new System.Windows.Forms.Panel();
            this.lblValSessions = new System.Windows.Forms.Label();
            this.lblTitleSessions = new System.Windows.Forms.Label();
            this.card6 = new System.Windows.Forms.Panel();
            this.lblValPassRate = new System.Windows.Forms.Label();
            this.lblTitlePassRate = new System.Windows.Forms.Label();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBarChart = new System.Windows.Forms.Panel();
            this.pnlPieChart = new System.Windows.Forms.Panel();
            this.pnlTopBar.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.card1.SuspendLayout();
            this.card2.SuspendLayout();
            this.card3.SuspendLayout();
            this.card4.SuspendLayout();
            this.card5.SuspendLayout();
            this.card6.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.btnRefresh);
            this.pnlTopBar.Controls.Add(this.lblHeader);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(16, 16);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1028, 44);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblHeader.Location = new System.Drawing.Point(0, 6);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(320, 25);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "TỔNG QUAN HỆ THỐNG THI CỬ";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(916, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // tlpKpi
            // 
            this.tlpKpi.ColumnCount = 3;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpKpi.Controls.Add(this.card1, 0, 0);
            this.tlpKpi.Controls.Add(this.card2, 1, 0);
            this.tlpKpi.Controls.Add(this.card3, 2, 0);
            this.tlpKpi.Controls.Add(this.card4, 0, 1);
            this.tlpKpi.Controls.Add(this.card5, 1, 1);
            this.tlpKpi.Controls.Add(this.card6, 2, 1);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Location = new System.Drawing.Point(16, 60);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 2;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpKpi.Size = new System.Drawing.Size(1028, 196);
            this.tlpKpi.TabIndex = 1;
            // 
            // card1
            // 
            this.card1.BackColor = System.Drawing.Color.White;
            this.card1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card1.Controls.Add(this.lblValStudents);
            this.card1.Controls.Add(this.lblTitleStudents);
            this.card1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card1.Location = new System.Drawing.Point(4, 4);
            this.card1.Margin = new System.Windows.Forms.Padding(4);
            this.card1.Name = "card1";
            this.card1.Padding = new System.Windows.Forms.Padding(14);
            this.card1.Size = new System.Drawing.Size(334, 90);
            this.card1.TabIndex = 0;
            // 
            // lblTitleStudents
            // 
            this.lblTitleStudents.AutoSize = true;
            this.lblTitleStudents.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleStudents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleStudents.Location = new System.Drawing.Point(14, 12);
            this.lblTitleStudents.Name = "lblTitleStudents";
            this.lblTitleStudents.Size = new System.Drawing.Size(112, 17);
            this.lblTitleStudents.TabIndex = 0;
            this.lblTitleStudents.Text = "TỔNG SINH VIÊN";
            // 
            // lblValStudents
            // 
            this.lblValStudents.AutoSize = true;
            this.lblValStudents.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblValStudents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblValStudents.Location = new System.Drawing.Point(14, 38);
            this.lblValStudents.Name = "lblValStudents";
            this.lblValStudents.Size = new System.Drawing.Size(33, 37);
            this.lblValStudents.TabIndex = 1;
            this.lblValStudents.Text = "0";
            // 
            // card2
            // 
            this.card2.BackColor = System.Drawing.Color.White;
            this.card2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card2.Controls.Add(this.lblValLecturers);
            this.card2.Controls.Add(this.lblTitleLecturers);
            this.card2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card2.Location = new System.Drawing.Point(346, 4);
            this.card2.Margin = new System.Windows.Forms.Padding(4);
            this.card2.Name = "card2";
            this.card2.Padding = new System.Windows.Forms.Padding(14);
            this.card2.Size = new System.Drawing.Size(334, 90);
            this.card2.TabIndex = 1;
            // 
            // lblTitleLecturers
            // 
            this.lblTitleLecturers.AutoSize = true;
            this.lblTitleLecturers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleLecturers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleLecturers.Location = new System.Drawing.Point(14, 12);
            this.lblTitleLecturers.Name = "lblTitleLecturers";
            this.lblTitleLecturers.Size = new System.Drawing.Size(173, 17);
            this.lblTitleLecturers.TabIndex = 0;
            this.lblTitleLecturers.Text = "GIẢNG VIÊN / GIÁM THỊ";
            // 
            // lblValLecturers
            // 
            this.lblValLecturers.AutoSize = true;
            this.lblValLecturers.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblValLecturers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.lblValLecturers.Location = new System.Drawing.Point(14, 38);
            this.lblValLecturers.Name = "lblValLecturers";
            this.lblValLecturers.Size = new System.Drawing.Size(33, 37);
            this.lblValLecturers.TabIndex = 1;
            this.lblValLecturers.Text = "0";
            // 
            // card3
            // 
            this.card3.BackColor = System.Drawing.Color.White;
            this.card3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card3.Controls.Add(this.lblValSubjectsRooms);
            this.card3.Controls.Add(this.lblTitleSubjects);
            this.card3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card3.Location = new System.Drawing.Point(688, 4);
            this.card3.Margin = new System.Windows.Forms.Padding(4);
            this.card3.Name = "card3";
            this.card3.Padding = new System.Windows.Forms.Padding(14);
            this.card3.Size = new System.Drawing.Size(336, 90);
            this.card3.TabIndex = 2;
            // 
            // lblTitleSubjects
            // 
            this.lblTitleSubjects.AutoSize = true;
            this.lblTitleSubjects.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleSubjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleSubjects.Location = new System.Drawing.Point(14, 12);
            this.lblTitleSubjects.Name = "lblTitleSubjects";
            this.lblTitleSubjects.Size = new System.Drawing.Size(166, 17);
            this.lblTitleSubjects.TabIndex = 0;
            this.lblTitleSubjects.Text = "MÔN HỌC & PHÒNG THI";
            // 
            // lblValSubjectsRooms
            // 
            this.lblValSubjectsRooms.AutoSize = true;
            this.lblValSubjectsRooms.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblValSubjectsRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblValSubjectsRooms.Location = new System.Drawing.Point(14, 42);
            this.lblValSubjectsRooms.Name = "lblValSubjectsRooms";
            this.lblValSubjectsRooms.Size = new System.Drawing.Size(145, 30);
            this.lblValSubjectsRooms.TabIndex = 1;
            this.lblValSubjectsRooms.Text = "0 môn / 0 phòng";
            // 
            // card4
            // 
            this.card4.BackColor = System.Drawing.Color.White;
            this.card4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card4.Controls.Add(this.lblValQuestionsPapers);
            this.card4.Controls.Add(this.lblTitleQuestions);
            this.card4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card4.Location = new System.Drawing.Point(4, 102);
            this.card4.Margin = new System.Windows.Forms.Padding(4);
            this.card4.Name = "card4";
            this.card4.Padding = new System.Windows.Forms.Padding(14);
            this.card4.Size = new System.Drawing.Size(334, 90);
            this.card4.TabIndex = 3;
            // 
            // lblTitleQuestions
            // 
            this.lblTitleQuestions.AutoSize = true;
            this.lblTitleQuestions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleQuestions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleQuestions.Location = new System.Drawing.Point(14, 12);
            this.lblTitleQuestions.Name = "lblTitleQuestions";
            this.lblTitleQuestions.Size = new System.Drawing.Size(196, 17);
            this.lblTitleQuestions.TabIndex = 0;
            this.lblTitleQuestions.Text = "NGÂN HÀNG CÂU HỎI & ĐỀ THI";
            // 
            // lblValQuestionsPapers
            // 
            this.lblValQuestionsPapers.AutoSize = true;
            this.lblValQuestionsPapers.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblValQuestionsPapers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblValQuestionsPapers.Location = new System.Drawing.Point(14, 42);
            this.lblValQuestionsPapers.Name = "lblValQuestionsPapers";
            this.lblValQuestionsPapers.Size = new System.Drawing.Size(123, 30);
            this.lblValQuestionsPapers.TabIndex = 1;
            this.lblValQuestionsPapers.Text = "0 câu / 0 đề";
            // 
            // card5
            // 
            this.card5.BackColor = System.Drawing.Color.White;
            this.card5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card5.Controls.Add(this.lblValSessions);
            this.card5.Controls.Add(this.lblTitleSessions);
            this.card5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card5.Location = new System.Drawing.Point(346, 102);
            this.card5.Margin = new System.Windows.Forms.Padding(4);
            this.card5.Name = "card5";
            this.card5.Padding = new System.Windows.Forms.Padding(14);
            this.card5.Size = new System.Drawing.Size(334, 90);
            this.card5.TabIndex = 4;
            // 
            // lblTitleSessions
            // 
            this.lblTitleSessions.AutoSize = true;
            this.lblTitleSessions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleSessions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleSessions.Location = new System.Drawing.Point(14, 12);
            this.lblTitleSessions.Name = "lblTitleSessions";
            this.lblTitleSessions.Size = new System.Drawing.Size(116, 17);
            this.lblTitleSessions.TabIndex = 0;
            this.lblTitleSessions.Text = "CA THI ĐÃ XẾP";
            // 
            // lblValSessions
            // 
            this.lblValSessions.AutoSize = true;
            this.lblValSessions.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblValSessions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblValSessions.Location = new System.Drawing.Point(14, 42);
            this.lblValSessions.Name = "lblValSessions";
            this.lblValSessions.Size = new System.Drawing.Size(134, 30);
            this.lblValSessions.TabIndex = 1;
            this.lblValSessions.Text = "0 ca (0 sắp tới)";
            // 
            // card6
            // 
            this.card6.BackColor = System.Drawing.Color.White;
            this.card6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card6.Controls.Add(this.lblValPassRate);
            this.card6.Controls.Add(this.lblTitlePassRate);
            this.card6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card6.Location = new System.Drawing.Point(688, 102);
            this.card6.Margin = new System.Windows.Forms.Padding(4);
            this.card6.Name = "card6";
            this.card6.Padding = new System.Windows.Forms.Padding(14);
            this.card6.Size = new System.Drawing.Size(336, 90);
            this.card6.TabIndex = 5;
            // 
            // lblTitlePassRate
            // 
            this.lblTitlePassRate.AutoSize = true;
            this.lblTitlePassRate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitlePassRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitlePassRate.Location = new System.Drawing.Point(14, 12);
            this.lblTitlePassRate.Name = "lblTitlePassRate";
            this.lblTitlePassRate.Size = new System.Drawing.Size(167, 17);
            this.lblTitlePassRate.TabIndex = 0;
            this.lblTitlePassRate.Text = "TỶ LỆ ĐẬU & ĐIỂM TB";
            // 
            // lblValPassRate
            // 
            this.lblValPassRate.AutoSize = true;
            this.lblValPassRate.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblValPassRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblValPassRate.Location = new System.Drawing.Point(14, 42);
            this.lblValPassRate.Name = "lblValPassRate";
            this.lblValPassRate.Size = new System.Drawing.Size(156, 30);
            this.lblValPassRate.TabIndex = 1;
            this.lblValPassRate.Text = "0% (TB: 0.00)";
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpCharts.Controls.Add(this.pnlBarChart, 0, 0);
            this.tlpCharts.Controls.Add(this.pnlPieChart, 1, 0);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCharts.Location = new System.Drawing.Point(16, 256);
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCharts.Size = new System.Drawing.Size(1028, 388);
            this.tlpCharts.TabIndex = 2;
            this.tlpCharts.Resize += new System.EventHandler(this.pnlCharts_Resize);
            // 
            // pnlBarChart
            // 
            this.pnlBarChart.BackColor = System.Drawing.Color.White;
            this.pnlBarChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarChart.Location = new System.Drawing.Point(4, 16);
            this.pnlBarChart.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBarChart.Name = "pnlBarChart";
            this.pnlBarChart.Size = new System.Drawing.Size(588, 368);
            this.pnlBarChart.TabIndex = 0;
            this.pnlBarChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBarChart_Paint);
            // 
            // pnlPieChart
            // 
            this.pnlPieChart.BackColor = System.Drawing.Color.White;
            this.pnlPieChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPieChart.Location = new System.Drawing.Point(600, 16);
            this.pnlPieChart.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPieChart.Name = "pnlPieChart";
            this.pnlPieChart.Size = new System.Drawing.Size(424, 368);
            this.pnlPieChart.TabIndex = 1;
            this.pnlPieChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPieChart_Paint);
            // 
            // UcDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tlpCharts);
            this.Controls.Add(this.tlpKpi);
            this.Controls.Add(this.pnlTopBar);
            this.Name = "UcDashboard";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1060, 660);
            this.Load += new System.EventHandler(this.UcDashboard_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.tlpKpi.ResumeLayout(false);
            this.card1.ResumeLayout(false);
            this.card1.PerformLayout();
            this.card2.ResumeLayout(false);
            this.card2.PerformLayout();
            this.card3.ResumeLayout(false);
            this.card3.PerformLayout();
            this.card4.ResumeLayout(false);
            this.card4.PerformLayout();
            this.card5.ResumeLayout(false);
            this.card5.PerformLayout();
            this.card6.ResumeLayout(false);
            this.card6.PerformLayout();
            this.tlpCharts.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private System.Windows.Forms.Panel card1;
        private System.Windows.Forms.Label lblTitleStudents;
        private System.Windows.Forms.Label lblValStudents;
        private System.Windows.Forms.Panel card2;
        private System.Windows.Forms.Label lblTitleLecturers;
        private System.Windows.Forms.Label lblValLecturers;
        private System.Windows.Forms.Panel card3;
        private System.Windows.Forms.Label lblTitleSubjects;
        private System.Windows.Forms.Label lblValSubjectsRooms;
        private System.Windows.Forms.Panel card4;
        private System.Windows.Forms.Label lblTitleQuestions;
        private System.Windows.Forms.Label lblValQuestionsPapers;
        private System.Windows.Forms.Panel card5;
        private System.Windows.Forms.Label lblTitleSessions;
        private System.Windows.Forms.Label lblValSessions;
        private System.Windows.Forms.Panel card6;
        private System.Windows.Forms.Label lblTitlePassRate;
        private System.Windows.Forms.Label lblValPassRate;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private System.Windows.Forms.Panel pnlBarChart;
        private System.Windows.Forms.Panel pnlPieChart;
    }
}
