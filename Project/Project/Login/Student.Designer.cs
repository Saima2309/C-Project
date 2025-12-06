
namespace Login
{
    partial class Student
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Student));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.Menupanel = new System.Windows.Forms.Panel();
            this.deleteLa = new System.Windows.Forms.Label();
            this.logoutLa = new System.Windows.Forms.Label();
            this.ResultLa = new System.Windows.Forms.Label();
            this.takequizLa = new System.Windows.Forms.Label();
            this.infoPanel = new System.Windows.Forms.Panel();
            this.InfoLa = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.studentdgv = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BackPa = new System.Windows.Forms.Panel();
            this.Menupanel.SuspendLayout();
            this.infoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentdgv)).BeginInit();
            this.SuspendLayout();
            // 
            // Menupanel
            // 
            this.Menupanel.BackColor = System.Drawing.SystemColors.GrayText;
            this.Menupanel.Controls.Add(this.deleteLa);
            this.Menupanel.Controls.Add(this.logoutLa);
            this.Menupanel.Controls.Add(this.ResultLa);
            this.Menupanel.Controls.Add(this.takequizLa);
            this.Menupanel.Location = new System.Drawing.Point(79, 265);
            this.Menupanel.Name = "Menupanel";
            this.Menupanel.Size = new System.Drawing.Size(590, 414);
            this.Menupanel.TabIndex = 0;
            // 
            // deleteLa
            // 
            this.deleteLa.AutoSize = true;
            this.deleteLa.Font = new System.Drawing.Font("Modern No. 20", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteLa.Location = new System.Drawing.Point(160, 287);
            this.deleteLa.Name = "deleteLa";
            this.deleteLa.Size = new System.Drawing.Size(329, 31);
            this.deleteLa.TabIndex = 3;
            this.deleteLa.Text = "📙Delete Account           ";
            this.deleteLa.Click += new System.EventHandler(this.deleteLa_Click);
            this.deleteLa.MouseLeave += new System.EventHandler(this.deleteLa_MouseLeave);
            this.deleteLa.MouseHover += new System.EventHandler(this.deleteLa_MouseHover);
            // 
            // logoutLa
            // 
            this.logoutLa.AutoSize = true;
            this.logoutLa.Font = new System.Drawing.Font("Modern No. 20", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoutLa.Location = new System.Drawing.Point(218, 220);
            this.logoutLa.Name = "logoutLa";
            this.logoutLa.Size = new System.Drawing.Size(215, 31);
            this.logoutLa.TabIndex = 2;
            this.logoutLa.Text = "📙Logout          ";
            this.logoutLa.Click += new System.EventHandler(this.logoutLa_Click);
            this.logoutLa.MouseLeave += new System.EventHandler(this.logoutLa_MouseLeave);
            this.logoutLa.MouseHover += new System.EventHandler(this.logoutLa_MouseHover);
            // 
            // ResultLa
            // 
            this.ResultLa.AutoSize = true;
            this.ResultLa.Font = new System.Drawing.Font("Modern No. 20", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResultLa.Location = new System.Drawing.Point(194, 147);
            this.ResultLa.Name = "ResultLa";
            this.ResultLa.Size = new System.Drawing.Size(262, 31);
            this.ResultLa.TabIndex = 1;
            this.ResultLa.Text = "📙See Results         ";
            this.ResultLa.Click += new System.EventHandler(this.ResultLa_Click);
            this.ResultLa.MouseLeave += new System.EventHandler(this.ResultLa_MouseLeave);
            this.ResultLa.MouseHover += new System.EventHandler(this.ResultLa_MouseHover);
            // 
            // takequizLa
            // 
            this.takequizLa.AutoSize = true;
            this.takequizLa.Font = new System.Drawing.Font("Modern No. 20", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.takequizLa.Location = new System.Drawing.Point(205, 66);
            this.takequizLa.Name = "takequizLa";
            this.takequizLa.Size = new System.Drawing.Size(282, 31);
            this.takequizLa.TabIndex = 0;
            this.takequizLa.Text = "📙Take Quiz             ";
            this.takequizLa.MouseLeave += new System.EventHandler(this.takequizLa_MouseLeave);
            this.takequizLa.MouseHover += new System.EventHandler(this.takequizLa_MouseHover);
            // 
            // infoPanel
            // 
            this.infoPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.infoPanel.BackColor = System.Drawing.SystemColors.GrayText;
            this.infoPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.infoPanel.Controls.Add(this.InfoLa);
            this.infoPanel.Controls.Add(this.panel1);
            this.infoPanel.Location = new System.Drawing.Point(725, 12);
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Size = new System.Drawing.Size(358, 309);
            this.infoPanel.TabIndex = 1;
            // 
            // InfoLa
            // 
            this.InfoLa.AutoSize = true;
            this.InfoLa.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InfoLa.Location = new System.Drawing.Point(56, 237);
            this.InfoLa.Name = "InfoLa";
            this.InfoLa.Size = new System.Drawing.Size(92, 31);
            this.InfoLa.TabIndex = 1;
            this.InfoLa.Text = "label2";
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Cursor = System.Windows.Forms.Cursors.No;
            this.panel1.Location = new System.Drawing.Point(62, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(249, 202);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Cursor = System.Windows.Forms.Cursors.No;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 90F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label1.Location = new System.Drawing.Point(36, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(624, 153);
            this.label1.TabIndex = 2;
            this.label1.Text = "Welcome";
            // 
            // studentdgv
            // 
            this.studentdgv.AllowUserToAddRows = false;
            this.studentdgv.AllowUserToDeleteRows = false;
            this.studentdgv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.studentdgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.studentdgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.studentdgv.BackgroundColor = System.Drawing.SystemColors.GrayText;
            this.studentdgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.studentdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.studentdgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            this.studentdgv.GridColor = System.Drawing.SystemColors.GrayText;
            this.studentdgv.Location = new System.Drawing.Point(168, 122);
            this.studentdgv.Name = "studentdgv";
            this.studentdgv.ReadOnly = true;
            this.studentdgv.RowHeadersVisible = false;
            this.studentdgv.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.GrayText;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.studentdgv.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.studentdgv.RowTemplate.Height = 24;
            this.studentdgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.studentdgv.Size = new System.Drawing.Size(786, 502);
            this.studentdgv.TabIndex = 4;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Id";
            this.Column1.HeaderText = "Id";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "Email";
            this.Column2.HeaderText = "Email";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "ResultId";
            this.Column3.HeaderText = "Results";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // BackPa
            // 
            this.BackPa.AccessibleRole = System.Windows.Forms.AccessibleRole.Client;
            this.BackPa.BackColor = System.Drawing.Color.Transparent;
            this.BackPa.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BackPa.BackgroundImage")));
            this.BackPa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BackPa.Cursor = System.Windows.Forms.Cursors.Default;
            this.BackPa.Location = new System.Drawing.Point(12, 12);
            this.BackPa.Name = "BackPa";
            this.BackPa.Size = new System.Drawing.Size(70, 67);
            this.BackPa.TabIndex = 4;
            this.BackPa.Click += new System.EventHandler(this.BackPa_Click);
            // 
            // Student
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1133, 707);
            this.Controls.Add(this.BackPa);
            this.Controls.Add(this.studentdgv);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.infoPanel);
            this.Controls.Add(this.Menupanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Student";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Student_Load);
            this.Menupanel.ResumeLayout(false);
            this.Menupanel.PerformLayout();
            this.infoPanel.ResumeLayout(false);
            this.infoPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentdgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel Menupanel;
        private System.Windows.Forms.Panel infoPanel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label takequizLa;
        private System.Windows.Forms.Label logoutLa;
        private System.Windows.Forms.Label ResultLa;
        private System.Windows.Forms.Label InfoLa;
        private System.Windows.Forms.Label deleteLa;
        private System.Windows.Forms.DataGridView studentdgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Panel BackPa;
    }
}