using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class Student : Form
    {
        public Student(string email)
        {
            InitializeComponent();
            this.email = email;
        }

        private void takequizLa_MouseHover(object sender, EventArgs e)
        {
            this.takequizLa.ForeColor = System.Drawing.SystemColors.ButtonHighlight;

        }

        private void takequizLa_MouseLeave(object sender, EventArgs e)
        {
            this.takequizLa.ForeColor = System.Drawing.SystemColors.ControlText;
        }

        private void ResultLa_MouseHover(object sender, EventArgs e)
        {
            this.ResultLa.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        }

        private void ResultLa_MouseLeave(object sender, EventArgs e)
        {
            this.ResultLa.ForeColor = System.Drawing.SystemColors.ControlText;
        }

        private void logoutLa_MouseHover(object sender, EventArgs e)
        {
            this.logoutLa.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        }

        private void logoutLa_MouseLeave(object sender, EventArgs e)
        {
            this.logoutLa.ForeColor = System.Drawing.SystemColors.ControlText;
        }

        private string email;
        private void Student_Load(object sender, EventArgs e)
        {
            InfoLa.Text = email;
            studentdgv.Visible = false;
            BackPa.Visible = false;
        }

        private void ResultLa_Click(object sender, EventArgs e)
        {

            Menupanel.Visible = false;
            infoPanel.Visible = false;
            label1.Visible = false;

            string email = InfoLa.Text;

            var query = "select * from Student where Email = '" + email + "'";
            var result = DataAccess.GetData(query);

            if (result == null)
            {
                MessageBox.Show("Something Went Wrong !");
                return;
            }

            studentdgv.AutoGenerateColumns = false;
            studentdgv.Visible = true;
            BackPa.Visible = true;
            studentdgv.DataSource = result;
            studentdgv.Refresh();
            studentdgv.ClearSelection();

        }

        private void logoutLa_Click(object sender, EventArgs e)
        {
            LogIn Form1 = new LogIn();
            var user = MessageBox.Show("Are You Sure?", "Conformation", MessageBoxButtons.YesNo);
            if (user == DialogResult.Yes)
            {
                this.Hide();
                Form1.Show();
            }

        }

        private void deleteLa_MouseHover(object sender, EventArgs e)
        {
            this.deleteLa.ForeColor = System.Drawing.SystemColors.ButtonHighlight;

        }

        private void deleteLa_MouseLeave(object sender, EventArgs e)
        {
            this.deleteLa.ForeColor = System.Drawing.SystemColors.ControlText;

        }

        private void deleteLa_Click(object sender, EventArgs e)
        {
            string email = InfoLa.Text;

            var query = "delete from Student where Email = '" + email + "'";
            var result = DataAccess.ExecuteData(query);

            if (result == false)
            {
                MessageBox.Show("Something Went Wrong !");
                return;
            }

            var user = MessageBox.Show("Are You Sure?", "Conformation", MessageBoxButtons.YesNo);
            if (user == DialogResult.Yes)
            {
               MessageBox.Show("Your Account is Deleted ");

                LogIn Form1 = new LogIn();
                this.Hide();
                Form1.Show();
            }
        
        }

        private void BackPa_Click(object sender, EventArgs e)
        {
            Menupanel.Visible = true;
            infoPanel.Visible = true;
            label1.Visible = true;
            studentdgv.Visible = false;
            BackPa.Visible = false;
        }
    }
}
