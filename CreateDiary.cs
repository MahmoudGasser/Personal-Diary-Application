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
    public partial class CreateDiary : Form
    {
        string ordb = "Data source=orcl;User Id=scott;Password=tiger;";
        OracleConnection conn;

        public CreateDiary()
        {
            InitializeComponent();
        }

        private void Button_Back_Click(object sender, EventArgs e)
        {
            MainMenu mainMenuForm = new MainMenu();

            this.Hide();
            mainMenuForm.Show();
        }

        private void CreateDiary_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            conn = new OracleConnection(ordb);
            conn.Open();

            foreach (string s in Diary.Moodslist)
            {
                CB_Mood.Items.Add(s);
            }
        }

        private void CreateDiary_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Dispose();
            Application.Exit();
        }

        private void Button_CreateD_Click(object sender, EventArgs e)
        {
            if (Label_Error.Visible == true)
                Label_Error.Visible = false;

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "INSERT INTO diary VALUES (DIARY_ID_COUNTER.NEXTVAL, :User_ID, :Title, :Diary_Content, SYSDATE, SYSDATE, :Mood)";            //edit Date to be solved
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("User_ID", User.id);
            cmd.Parameters.Add("Title", TB_Title.Text);
            cmd.Parameters.Add("Diary_Content", TB_Content.Text);
            cmd.Parameters.Add("Mood", CB_Mood.SelectedItem.ToString());

            int r = cmd.ExecuteNonQuery();

            if (r != -1)
            {
                MessageBox.Show("Created Successfully");
            }
            else
            {
                Label_Error.Text = "Creation Failed!";
                Label_Error.Visible = true;
            }
        }
    }
}
