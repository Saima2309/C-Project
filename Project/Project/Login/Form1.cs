using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SqlClient;
using System.ComponentModel;

namespace Login
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void loginbtn_MouseHover(object sender, EventArgs e)
        {
            this.loginbtn.BackColor = System.Drawing.Color.LightCoral;
        }

        private void loginbtn_MouseLeave(object sender, EventArgs e)
        {
            this.loginbtn.BackColor = System.Drawing.Color.IndianRed;
        }

        private void exitbtn_MouseHover(object sender, EventArgs e)
        {
            this.exitbtn.BackColor = System.Drawing.Color.LightCoral;

        }

        private void exitbtn_MouseLeave(object sender, EventArgs e)
        {
            this.exitbtn.BackColor = System.Drawing.Color.Wheat;

        }

        private void passChkbox_CheckedChanged_1(object sender, EventArgs e)
        {
            if (passChkbox.CheckState == CheckState.Checked)
            {
                passtxt.UseSystemPasswordChar = false;
            }
            else
            {
                passtxt.UseSystemPasswordChar = true;
            }
        }

        private void loginbtn_Click_1(object sender, EventArgs e)
        {
            string email = emailtxt.Text;
            string user = usertxt.Text;
            string pass = passtxt.Text;
            Teacher teacher = new Teacher();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please provide All the Informations!");
                return;
            }


                string query = "select * from Teacher where Email = '" + email + "'and [Password] = '" + pass + "'";

                    DataTable result = DataAccess.GetData(query);

                    if (result == null)
                    {
                    return;
                    };
            
            if(result.Rows.Count != 1) 
            {
                wronglabel.Visible = true;
                return;
            }
                    wronglabel.Visible = false;
                    MessageBox.Show("Sucessfully Logged In ");
                    this.Hide();
                    teacher.Show();


                }
                
        private void exitbtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void signbtn_Click_1(object sender, EventArgs e)
        {
            string email = emailtxt2.Text;
            string user = usertxt.Text;
            string pass = passtxt2.Text;
            
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please provide All the Informations!");
                return;
            }

                string query = "insert into Student(Email,[Password]) values ('" + email + "','" + pass + "')";

                    var result = DataAccess.ExecuteData(query);

                    if (result == false)
                    {
                        MessageBox.Show("Something Went Wrong!");
                        return;
                    };

                    MessageBox.Show("Sucessfully Signed In ");
                    MessageBox.Show(" You Can Login Now ");
                      
            }
        

        private void passChkbox2_CheckedChanged(object sender, EventArgs e)
        {
            if (passChkbox2.CheckState == CheckState.Checked)
            {
                passtxt2.UseSystemPasswordChar = false;
            }
            else
            {
                passtxt2.UseSystemPasswordChar = true;
            }
        }

        private void LogIn_Load(object sender, EventArgs e)
        {
            Teacherpanel.Visible = false;
            Studentpanel.Visible = false;
            wronglabel.Visible = false;
            wronglabel2.Visible = false;
        }

        private void usertxt_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(usertxt.SelectedIndex == 0)
            {
                Teacherpanel.Visible = true;
                Studentpanel.Visible = false;
            }
            else if(usertxt.SelectedIndex == 1)
            {
                Studentpanel.Visible = true;
                Teacherpanel.Visible = false;
            }
        }

        private void loginbtn2_Click(object sender, EventArgs e)
        {
            string email = emailtxt2.Text;
            string user = usertxt.Text;
            string pass = passtxt2.Text;
            Student student = new Student(email);

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please provide All the Informations!");
                return;
            }
                string query = "select * from Student where Email = '"+email+"'and [Password] = '"+pass+"'";

                DataTable result = DataAccess.GetData(query);

                if (result == null)
                {
                    return;
                };
            
            if (result.Rows.Count != 1)
            {
                wronglabel2.Visible = true;
                return;
            }

                wronglabel2.Visible = false;
                MessageBox.Show("Sucessfully Logged In ");
                this.Hide();
                student.Show();

        }

        private void loginbtn2_MouseHover(object sender, EventArgs e)
        {
            this.loginbtn2.BackColor = System.Drawing.Color.LightCoral;
        }

        private void loginbtn2_MouseLeave(object sender, EventArgs e)
        {
            this.loginbtn2.BackColor = System.Drawing.Color.IndianRed;
        }

    }
    }

   
    

