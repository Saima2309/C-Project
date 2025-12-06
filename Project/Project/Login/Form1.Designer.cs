
namespace Login
{
    partial class LogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Studentpanel = new System.Windows.Forms.Panel();
            this.loginbtn2 = new System.Windows.Forms.Button();
            this.signbtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.wronglabel2 = new System.Windows.Forms.Label();
            this.passChkbox2 = new System.Windows.Forms.CheckBox();
            this.passtxt2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.emailtxt2 = new System.Windows.Forms.TextBox();
            this.Teacherpanel = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.wronglabel = new System.Windows.Forms.Label();
            this.passChkbox = new System.Windows.Forms.CheckBox();
            this.passtxt = new System.Windows.Forms.TextBox();
            this.pass = new System.Windows.Forms.Label();
            this.emaillabel = new System.Windows.Forms.Label();
            this.emailtxt = new System.Windows.Forms.TextBox();
            this.loginbtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.usertxt = new System.Windows.Forms.ComboBox();
            this.exitbtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.Studentpanel.SuspendLayout();
            this.Teacherpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Cursor = System.Windows.Forms.Cursors.No;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.Peru;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.Studentpanel);
            this.panel1.Controls.Add(this.Teacherpanel);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.usertxt);
            this.panel1.Name = "panel1";
            // 
            // Studentpanel
            // 
            this.Studentpanel.BackColor = System.Drawing.Color.Peru;
            this.Studentpanel.Controls.Add(this.loginbtn2);
            this.Studentpanel.Controls.Add(this.signbtn);
            this.Studentpanel.Controls.Add(this.label3);
            this.Studentpanel.Controls.Add(this.wronglabel2);
            this.Studentpanel.Controls.Add(this.passChkbox2);
            this.Studentpanel.Controls.Add(this.passtxt2);
            this.Studentpanel.Controls.Add(this.label6);
            this.Studentpanel.Controls.Add(this.label7);
            this.Studentpanel.Controls.Add(this.emailtxt2);
            resources.ApplyResources(this.Studentpanel, "Studentpanel");
            this.Studentpanel.Name = "Studentpanel";
            // 
            // loginbtn2
            // 
            resources.ApplyResources(this.loginbtn2, "loginbtn2");
            this.loginbtn2.BackColor = System.Drawing.Color.IndianRed;
            this.loginbtn2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.loginbtn2.Name = "loginbtn2";
            this.loginbtn2.UseVisualStyleBackColor = false;
            this.loginbtn2.Click += new System.EventHandler(this.loginbtn2_Click);
            this.loginbtn2.MouseLeave += new System.EventHandler(this.loginbtn2_MouseLeave);
            this.loginbtn2.MouseHover += new System.EventHandler(this.loginbtn2_MouseHover);
            // 
            // signbtn
            // 
            resources.ApplyResources(this.signbtn, "signbtn");
            this.signbtn.BackColor = System.Drawing.Color.IndianRed;
            this.signbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.signbtn.Name = "signbtn";
            this.signbtn.UseVisualStyleBackColor = false;
            this.signbtn.Click += new System.EventHandler(this.signbtn_Click_1);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Cursor = System.Windows.Forms.Cursors.No;
            this.label3.Name = "label3";
            // 
            // wronglabel2
            // 
            resources.ApplyResources(this.wronglabel2, "wronglabel2");
            this.wronglabel2.Cursor = System.Windows.Forms.Cursors.No;
            this.wronglabel2.ForeColor = System.Drawing.Color.PaleGoldenrod;
            this.wronglabel2.Name = "wronglabel2";
            // 
            // passChkbox2
            // 
            resources.ApplyResources(this.passChkbox2, "passChkbox2");
            this.passChkbox2.Name = "passChkbox2";
            this.passChkbox2.UseVisualStyleBackColor = true;
            this.passChkbox2.CheckedChanged += new System.EventHandler(this.passChkbox2_CheckedChanged);
            // 
            // passtxt2
            // 
            this.passtxt2.AcceptsReturn = true;
            resources.ApplyResources(this.passtxt2, "passtxt2");
            this.passtxt2.BackColor = System.Drawing.SystemColors.Info;
            this.passtxt2.Name = "passtxt2";
            this.passtxt2.UseSystemPasswordChar = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Cursor = System.Windows.Forms.Cursors.No;
            this.label6.Name = "label6";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Cursor = System.Windows.Forms.Cursors.No;
            this.label7.Name = "label7";
            // 
            // emailtxt2
            // 
            this.emailtxt2.AcceptsReturn = true;
            resources.ApplyResources(this.emailtxt2, "emailtxt2");
            this.emailtxt2.BackColor = System.Drawing.SystemColors.Info;
            this.emailtxt2.Name = "emailtxt2";
            // 
            // Teacherpanel
            // 
            this.Teacherpanel.BackColor = System.Drawing.Color.Peru;
            this.Teacherpanel.Controls.Add(this.label2);
            this.Teacherpanel.Controls.Add(this.wronglabel);
            this.Teacherpanel.Controls.Add(this.passChkbox);
            this.Teacherpanel.Controls.Add(this.passtxt);
            this.Teacherpanel.Controls.Add(this.pass);
            this.Teacherpanel.Controls.Add(this.emaillabel);
            this.Teacherpanel.Controls.Add(this.emailtxt);
            this.Teacherpanel.Controls.Add(this.loginbtn);
            resources.ApplyResources(this.Teacherpanel, "Teacherpanel");
            this.Teacherpanel.Name = "Teacherpanel";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Cursor = System.Windows.Forms.Cursors.No;
            this.label2.Name = "label2";
            // 
            // wronglabel
            // 
            resources.ApplyResources(this.wronglabel, "wronglabel");
            this.wronglabel.Cursor = System.Windows.Forms.Cursors.No;
            this.wronglabel.ForeColor = System.Drawing.Color.PaleGoldenrod;
            this.wronglabel.Name = "wronglabel";
            // 
            // passChkbox
            // 
            resources.ApplyResources(this.passChkbox, "passChkbox");
            this.passChkbox.Name = "passChkbox";
            this.passChkbox.UseVisualStyleBackColor = true;
            this.passChkbox.CheckedChanged += new System.EventHandler(this.passChkbox_CheckedChanged_1);
            // 
            // passtxt
            // 
            this.passtxt.AcceptsReturn = true;
            resources.ApplyResources(this.passtxt, "passtxt");
            this.passtxt.BackColor = System.Drawing.SystemColors.Info;
            this.passtxt.Name = "passtxt";
            this.passtxt.UseSystemPasswordChar = true;
            // 
            // pass
            // 
            resources.ApplyResources(this.pass, "pass");
            this.pass.Cursor = System.Windows.Forms.Cursors.No;
            this.pass.Name = "pass";
            // 
            // emaillabel
            // 
            resources.ApplyResources(this.emaillabel, "emaillabel");
            this.emaillabel.Cursor = System.Windows.Forms.Cursors.No;
            this.emaillabel.Name = "emaillabel";
            // 
            // emailtxt
            // 
            this.emailtxt.AcceptsReturn = true;
            resources.ApplyResources(this.emailtxt, "emailtxt");
            this.emailtxt.BackColor = System.Drawing.SystemColors.Info;
            this.emailtxt.Name = "emailtxt";
            // 
            // loginbtn
            // 
            resources.ApplyResources(this.loginbtn, "loginbtn");
            this.loginbtn.BackColor = System.Drawing.Color.IndianRed;
            this.loginbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.loginbtn.Name = "loginbtn";
            this.loginbtn.UseVisualStyleBackColor = false;
            this.loginbtn.Click += new System.EventHandler(this.loginbtn_Click_1);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Cursor = System.Windows.Forms.Cursors.No;
            this.label4.Name = "label4";
            // 
            // usertxt
            // 
            this.usertxt.AllowDrop = true;
            resources.ApplyResources(this.usertxt, "usertxt");
            this.usertxt.BackColor = System.Drawing.SystemColors.Info;
            this.usertxt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.usertxt.FormattingEnabled = true;
            this.usertxt.Items.AddRange(new object[] {
            resources.GetString("usertxt.Items"),
            resources.GetString("usertxt.Items1")});
            this.usertxt.Name = "usertxt";
            this.usertxt.SelectedIndexChanged += new System.EventHandler(this.usertxt_SelectedIndexChanged);
            // 
            // exitbtn
            // 
            resources.ApplyResources(this.exitbtn, "exitbtn");
            this.exitbtn.BackColor = System.Drawing.Color.Wheat;
            this.exitbtn.Name = "exitbtn";
            this.exitbtn.UseVisualStyleBackColor = false;
            this.exitbtn.Click += new System.EventHandler(this.exitbtn_Click);
            this.exitbtn.MouseLeave += new System.EventHandler(this.exitbtn_MouseLeave);
            this.exitbtn.MouseHover += new System.EventHandler(this.exitbtn_MouseHover);
            // 
            // LogIn
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.exitbtn);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Name = "LogIn";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.LogIn_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.Studentpanel.ResumeLayout(false);
            this.Studentpanel.PerformLayout();
            this.Teacherpanel.ResumeLayout(false);
            this.Teacherpanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox usertxt;
        private System.Windows.Forms.Button exitbtn;
        private System.Windows.Forms.Panel Teacherpanel;
        private System.Windows.Forms.Label wronglabel;
        private System.Windows.Forms.CheckBox passChkbox;
        private System.Windows.Forms.TextBox passtxt;
        private System.Windows.Forms.Label pass;
        private System.Windows.Forms.Label emaillabel;
        private System.Windows.Forms.TextBox emailtxt;
        private System.Windows.Forms.Button loginbtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel Studentpanel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label wronglabel2;
        private System.Windows.Forms.CheckBox passChkbox2;
        private System.Windows.Forms.TextBox passtxt2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox emailtxt2;
        private System.Windows.Forms.Button signbtn;
        private System.Windows.Forms.Button loginbtn2;
    }
}

