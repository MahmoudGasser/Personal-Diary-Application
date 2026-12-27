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

namespace Personal_Diary_Application
{
    public partial class Login : Form
    {
        string ordb = "Data Source=ORCL;User Id=SCOTT;Password=tiger;";
        OracleConnection conn;
        public Login()
        {
            InitializeComponent();
        }
        private void Button_Back_Click(object sender, EventArgs e)
        {
            Welcome welcomeForm = new Welcome();

            welcomeForm.Show();
            this.Hide();
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Dispose();
            Application.Exit();
        }

        private void Button_Login_Click(object sender, EventArgs e)
        {
            if (Label_Error.Visible == true)
                Label_Error.Visible = false;

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "select user_id,first_name,last_name, notify_time from users where email=:mail and User_Password=:pass";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("mail", TB_Email.Text);
            cmd.Parameters.Add("pass", TB_Password.Text);
            OracleDataReader dataReader = cmd.ExecuteReader();


            if (dataReader.Read())
            {
                MessageBox.Show("Login Successfull");
                User.id = Convert.ToInt32(dataReader["user_id"]);
                User.firstName = dataReader["first_name"].ToString();
                User.lastName = dataReader["last_name"].ToString();
                User.email = TB_Email.Text;
                User.notifyTime = Convert.ToInt32(dataReader["notify_time"]);
            }
            else
            {
                Label_Error.Text = "Wrong Credentials!";
                Label_Error.Visible = true;
                return;
            }
            dataReader.Close();

            MainMenu mainForm = new MainMenu();

            this.Hide();
            mainForm.Show();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            conn = new OracleConnection(ordb);
            conn.Open();
        }
    }
}