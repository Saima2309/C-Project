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
    public partial class Teacher : Form
    {

        public Teacher()
        {
            InitializeComponent();
        }



        private void addLa_MouseHover(object sender, EventArgs e)
        {
            this.addLa.ForeColor = System.Drawing.Color.SandyBrown;
        }

        private void addLa_MouseLeave(object sender, EventArgs e)
        {
            this.addLa.ForeColor = System.Drawing.Color.Black;
        }

        private void upLa_MouseHover(object sender, EventArgs e)
        {
            this.UpdateLabel.ForeColor = System.Drawing.Color.SandyBrown;
        }

        private void upLa_MouseLeave(object sender, EventArgs e)
        {
            this.UpdateLabel.ForeColor = System.Drawing.Color.Black;
        }

        private void viewLa_MouseHover(object sender, EventArgs e)
        {
            this.viewLa.ForeColor = System.Drawing.Color.SandyBrown;
        }

        private void viewLa_MouseLeave(object sender, EventArgs e)
        {
            this.viewLa.ForeColor = System.Drawing.Color.Black;
        }

        private void logLa_MouseHover(object sender, EventArgs e)
        {
            this.logLa.ForeColor = System.Drawing.Color.SandyBrown;
        }

        private void logLa_MouseLeave(object sender, EventArgs e)
        {
            this.logLa.ForeColor = System.Drawing.Color.Black;
        }

        private void Addbtn_MouseHover(object sender, EventArgs e)
        {
            this.Nextbtn.BackColor = System.Drawing.Color.Peru;

        }

        private void Addbtn_MouseLeave(object sender, EventArgs e)
        {
            this.Nextbtn.BackColor = System.Drawing.Color.Sienna;
        }


        private void quesViewLa_MouseHover(object sender, EventArgs e)
        {
            this.quesViewLa.ForeColor = System.Drawing.Color.SandyBrown;

        }

        private void quesViewLa_MouseLeave(object sender, EventArgs e)
        {
            this.quesViewLa.ForeColor = System.Drawing.Color.Black;

        }

        private void Teacher_Load(object sender, EventArgs e)
        {
            AddQuespanel.Visible = false;
            UpdatePanel.Visible = false;
            viewPanel.Visible = false;
            viewtxt.Visible = false;
            quesViewPa.Visible = false;

        }

        private void addLa_Click(object sender, EventArgs e)
        {
            AddQuespanel.Visible = true;
            UpdatePanel.Visible = false;
            viewPanel.Visible = false;
            viewtxt.Visible = false;
            quesViewPa.Visible = false;


        }

        private void SetcmbBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            string set = SetcmbBox.Text;
            string query = "select max([QuizNo.])+1 from Question where QuizSet = '" + set + "'";
            var result = DataAccess.GetData(query);

            if (result == null)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            }

            if (result is DataTable dataTable && dataTable.Rows.Count > 0)
            {
                var maxQuizNo = dataTable.Rows[0][0];
                if (maxQuizNo == DBNull.Value)
                {
                    Quesnumtxt.Text = "1";
                }
                else
                {
                    Quesnumtxt.Text = maxQuizNo.ToString();
                }
            }
            else
            {
                Quesnumtxt.Text = "1";
            }
        
    }

        private void Finishbtn_MouseHover(object sender, EventArgs e)
        {
            this.Finishbtn.BackColor = System.Drawing.Color.Peru;
        }

        private void Finishbtn_MouseLeave(object sender, EventArgs e)
        {
            this.Finishbtn.BackColor = System.Drawing.Color.Sienna;

        }

        private void Resetbtn_MouseHover(object sender, EventArgs e)
        {
            this.Resetbtn.BackColor = System.Drawing.Color.Peru;
        }

        private void Resetbtn_MouseLeave(object sender, EventArgs e)
        {
            this.Resetbtn.BackColor = System.Drawing.Color.Sienna;

        }

        private bool Empty()
        {
            string set = SetcmbBox.Text;
            string num = Quesnumtxt.Text;
            string ques = Quesrtxt.Text;
            string opa = opArtxt.Text;
            string opb = opBrtxt.Text;
            string opc = opCrtxt.Text;
            string opd = opDrtxt.Text;
            string correct = correctrtxt.Text;
            if (string.IsNullOrWhiteSpace(set) || string.IsNullOrWhiteSpace(num) || string.IsNullOrWhiteSpace(ques) || string.IsNullOrWhiteSpace(opa) || string.IsNullOrWhiteSpace(opb) || string.IsNullOrWhiteSpace(opc) || string.IsNullOrWhiteSpace(opd) || string.IsNullOrWhiteSpace(correct))
            {
                return true;
            }
            return false;

        }

        private void UpdateLabel_Click(object sender, EventArgs e)
        {
            UpdatePanel.Visible = true;
            AddQuespanel.Visible = false;
            viewPanel.Visible = false;

            var query = "select * from Question";
            DataTable result = DataAccess.GetData(query);

            if (result == null)
            {
                MessageBox.Show("Something Went Wrong ! Try Again Later.");
                return;
            }

            Updatedgv.AutoGenerateColumns = false;
            Updatedgv.DataSource = result;
            Updatedgv.Refresh();
            Updatedgv.ClearSelection();
            viewtxt.Visible = false;
            quesViewPa.Visible = false;


        }

        private void Updatedgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string quesId = Updatedgv.Rows[e.RowIndex].Cells[0].Value.ToString();

                this.SingleRow(quesId);
            }

        }

        private void SingleRow(String Id)
        {
            var query = "select * from Question where id = " + Id + "";
            var result = DataAccess.GetData(query);

            if (result == null)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            }

            quesIdtxt2.Text = result.Rows[0]["Id"].ToString();
            setcmbtxt2.Text = result.Rows[0]["QuizSet"].ToString();
            quesnumtxt2.Text = result.Rows[0]["QuizNo."].ToString();
            questxt2.Text = result.Rows[0]["QuesText"].ToString();
            opAtxt2.Text = result.Rows[0]["OpA"].ToString();
            opBtxt2.Text = result.Rows[0]["OpB"].ToString();
            opCtxt2.Text = result.Rows[0]["OpC"].ToString();
            opDtxt2.Text = result.Rows[0]["OpD"].ToString();
            correctAnstxt2.Text = result.Rows[0]["CorrectAns"].ToString();

        }
        private void viewLa_Click(object sender, EventArgs e)
        {
            viewPanel.Visible = true;
            viewtxt.Visible = true;
            UpdatePanel.Visible = false;
            AddQuespanel.Visible = false;
            quesViewPa.Visible = false;



            string query = "Select * from Student";
            var result = DataAccess.GetData(query);

            if (result == null)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            };

            viewdgv.AutoGenerateColumns = false;
            viewdgv.DataSource = result;
            viewdgv.Refresh();
            viewdgv.ClearSelection();

        }

        private void quesViewLa_Click(object sender, EventArgs e)
        {
            quesViewPa.Visible = true;
            UpdatePanel.Visible = false;
            AddQuespanel.Visible = false;
            viewPanel.Visible = false;
            viewtxt.Visible = false;

            var query = "Select Id,QuizSet,[QuizNo.],QuesText,CorrectAns from Question";
            var result = DataAccess.GetData(query);


            if (result == null)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            };

            quesViewdgv.AutoGenerateColumns = false;
            quesViewdgv.DataSource = result;
            quesViewdgv.Refresh();
            quesViewdgv.ClearSelection();

        }

        private void setcmbtxt3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string set = setcmbtxt3.Text;

            var query = "Select Id,QuizSet,[QuizNo.],QuesText,CorrectAns from Question where QuizSet = '" + set + "'";
            var result = DataAccess.GetData(query);


            if (result == null)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            };


            quesViewdgv.AutoGenerateColumns = false;
            quesViewdgv.DataSource = result;
            quesViewdgv.Refresh();
            quesViewdgv.ClearSelection();
        }

        private void Resetbtn_Click(object sender, EventArgs e)
        {
            this.Reset();
        }

        private void Reset()
        {
            QuesIdtxt.Text = "";
            SetcmbBox.Text = "";
            Quesrtxt.Text = "";
            opArtxt.Text = "";
            opBrtxt.Text = "";
            opCrtxt.Text = "";
            opDrtxt.Text = "";
            correctrtxt.Text = "";
        }

        private void Finishbtn_Click(object sender, EventArgs e)
        {
            AddQuespanel.Visible = false;
            UpdatePanel.Visible = false;
            viewPanel.Visible = false;
        }

        private void Nextbtn_Click(object sender, EventArgs e)
        {
            if (this.Empty() == true)
            {
                MessageBox.Show("Please provide All the Informations!");
            }

            else if (this.Empty() == false)
            {
                this.SaveData();
                QuesIdtxt.Text = "";
                SetcmbBox.Text = "";
                int questionNumber = int.Parse(Quesnumtxt.Text);
                questionNumber++;
                Quesnumtxt.Text = questionNumber.ToString();
                Quesrtxt.Text = "";
                opArtxt.Text = "";
                opBrtxt.Text = "";
                opCrtxt.Text = "";
                opDrtxt.Text = "";
                correctrtxt.Text = "";

            }
        }
        private void SaveData()
        {
            string quesId = QuesIdtxt.Text;
            string set = SetcmbBox.Text;
            string num = Quesnumtxt.Text;
            string ques = Quesrtxt.Text;
            string opa = opArtxt.Text;
            string opb = opBrtxt.Text;
            string opc = opCrtxt.Text;
            string opd = opDrtxt.Text;
            string correct = correctrtxt.Text;

            if (QuesIdtxt.Text == "")
            {
                var query = "Insert into Question (QuizSet, [QuizNo.],QuesText,OpA,OpB,OpC,OpD,CorrectAns)  output inserted.Id values ('" + set + "'," + num + ",'" + ques + "','" + opa + "','" + opb + "','" + opc + "','" + opd + "','" + correct + "')";
                var result = DataAccess.GetData(query);
                if (result == null)
                {
                    MessageBox.Show("Something Went Wrong");
                }
            }

            else
            {
                var query = "Update Question set QuizSet = '" + set + "', [QuizNo.] = " + num + ", QuesText = '" + ques + "',OpA = '" + opa + "',OpB = '" + opb + "',OpC = '" + opc + "',OpD = '" + opd + "',CorrectAns = '" + correct + "')";
                var result = DataAccess.ExecuteData(query);

                if (result == false)
                {
                    MessageBox.Show("Something Went Wrong!");
                    return;
                }

                MessageBox.Show("Success");

            }
        }

        private void logLa_Click(object sender, EventArgs e)
        {
            var user = MessageBox.Show("Are You Sure?", "Conformation", MessageBoxButtons.YesNo);
            if (user == DialogResult.Yes)
            {
                this.Hide();
                LogIn Form1 = new LogIn();
                Form1.Show();
            }
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            var user = MessageBox.Show("Are You Sure ? ", "Conformation", MessageBoxButtons.YesNo);
            if (user == DialogResult.Yes)
            {
                this.DeleteData();
                return;
            };
        }

        private void DeleteData()
        {
            string quesId = quesIdtxt2.Text;

            if (quesId == "")
            {
                MessageBox.Show("Select a Row First");
                return;
            };

            var query = "delete from Question where id = " + quesId + "";
            var result = DataAccess.ExecuteData(query);

            if (result == false)
            {
                MessageBox.Show("Something Went Wrong !");
                return;
            }
            MessageBox.Show("Selected Question was Deleted ");

            var query1 = "select * from Question";
            var result1 = DataAccess.GetData(query1);

            if (result1 == null)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            }

            Updatedgv.AutoGenerateColumns = false;
            Updatedgv.DataSource = result1;
            Updatedgv.Refresh();
            Updatedgv.ClearSelection();

            quesIdtxt2.Text = "";
            quesnumtxt2.Text = "";
            setcmbtxt2.Text = "";
            questxt2.Text = "";
            opAtxt2.Text = "";
            opBtxt2.Text = "";
            opCtxt2.Text = "";
            opDtxt2.Text = "";
            correctAnstxt2.Text = "";


        }
        private void Updatebtn_Click(object sender, EventArgs e)
        {
            this.SaveData2();
        }

        private void SaveData2()
        {
            string quesId = quesIdtxt2.Text;
            string set = setcmbtxt2.Text;
            string num = quesnumtxt2.Text;
            string ques = questxt2.Text;
            string opa = opAtxt2.Text;
            string opb = opBtxt2.Text;
            string opc = opCtxt2.Text;
            string opd = opDtxt2.Text;
            string correct = correctAnstxt2.Text;


            var query = "Update Question set QuizSet = '" + set + "', [QuizNo.] = " + num + ", QuesText = '" + ques + "',OpA = '" + opa + "',OpB = '" + opb + "',OpC = '" + opc + "',OpD = '" + opd + "',CorrectAns = '" + correct + "' where id = " + quesId + "";
            var result = DataAccess.ExecuteData(query);

            MessageBox.Show("Question Updated");

            if (result == false)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            }

            var query1 = "select * from Question";
            var result1 = DataAccess.GetData(query1);

            Updatedgv.AutoGenerateColumns = false;
            Updatedgv.DataSource = result1;
            Updatedgv.Refresh();
            Updatedgv.ClearSelection();

            quesIdtxt2.Text = "";
            quesnumtxt2.Text = "";
            setcmbtxt2.Text = "";
            questxt2.Text = "";
            opAtxt2.Text = "";
            opBtxt2.Text = "";
            opCtxt2.Text = "";
            opDtxt2.Text = "";
            correctAnstxt2.Text = "";

            if (result1 == null)
            {
                MessageBox.Show("Something Went Wrong!");
                return;
            }

        }

        
    }
}
   

