using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Collections;

namespace Personal_Diary_Application
{
    public partial class Register : Form
    {
        string ordb = "Data Source=ORCL;User Id=SCOTT;Password=tiger;";
        OracleConnection conn;

        public Register()
        {
            InitializeComponent();
        }

        private void Button_Back_Click(object sender, EventArgs e)
        {
            Welcome welcomeForm = new Welcome();

            welcomeForm.Show();
            this.Hide();
        }

        private void Register_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Dispose();
            Application.Exit();
        }

        private void Button_Register_Click(object sender, EventArgs e)
        {
            OracleCommand cmdCheking = new OracleCommand();
            cmdCheking.Connection = conn;
            cmdCheking.CommandText = "select email from users";
            cmdCheking.CommandType = CommandType.Text;

            OracleDataReader dataReader = cmdCheking.ExecuteReader();
            
            List<string> emails = new List<string>();
            while (dataReader.Read())
            {
                emails.Add(dataReader[0].ToString());
            }

            if (string.IsNullOrWhiteSpace(TB_FName.Text) || string.IsNullOrWhiteSpace(TB_LName.Text) ||
                string.IsNullOrWhiteSpace(TB_Email.Text) || string.IsNullOrWhiteSpace(TB_Notify.Text) ||
                string.IsNullOrWhiteSpace(TB_Password.Text))
            {
                Label_Error.Text = "Fill the empty data, and press the button again.";
                Label_Error.Visible = true;
            }
            else
            {
                int flag = 0;
                foreach (string item in emails)
                {
                    if (item == TB_Email.Text)
                    {
                        Label_Error.Text = "Email is allready exist, please enter another emial, and press the button again.";
                        Label_Error.Visible = true;
                        flag = 1;
                    }
                }
                if (flag == 0)
                {
                    //everything okay and we can register now
                    User.firstName = TB_FName.Text;
                    User.lastName = TB_LName.Text;
                    User.email = TB_Email.Text;
                    User.notifyTime = int.Parse(TB_Notify.Text);

                    OracleCommand cmdReg = new OracleCommand();
                    cmdReg.Connection = conn;
                    cmdReg.CommandText = "insert into users values (users_id_counter.nextval, :fname, :lname, :email, :pass, :notify, SYSDATE, SYSDATE)";
                    cmdReg.CommandType = CommandType.Text;

                    cmdReg.Parameters.Add("fname", User.firstName);
                    cmdReg.Parameters.Add("lname", User.lastName);
                    cmdReg.Parameters.Add("mail", User.email);
                    cmdReg.Parameters.Add("pass", TB_Password.Text);
                    cmdReg.Parameters.Add("notify", User.notifyTime);

                    int checker = cmdReg.ExecuteNonQuery();
                    if (checker != -1)
                    {
                        MessageBox.Show("Registered Successfully");

                        MainMenu mainForm = new MainMenu();

                        this.Hide();
                        mainForm.Show();
                    }
                }
            }
        }

        private void Register_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            conn = new OracleConnection(ordb);
            conn.Open();
        }

        private void Register_FormClosing(object sender, FormClosingEventArgs e)
        {
            conn.Dispose();
        }
    }
}
