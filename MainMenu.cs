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
    public partial class MainMenu : Form
    {
        string ordb = "Data Source=ORCL;User Id=SCOTT;Password=tiger;";
        OracleConnection conn;

        public MainMenu()
        {
            InitializeComponent();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            conn = new OracleConnection(ordb);
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GET_JOURNALED_DAYS";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_user_id", User.id);
            cmd.Parameters.Add("p_num_of_days", OracleDbType.Int32, ParameterDirection.Output);
            
            cmd.ExecuteNonQuery();

            Label_NumOfDays.Text = cmd.Parameters["p_num_of_days"].Value.ToString();
        }

        private void Button_ToggleDarkmode_Click(object sender, EventArgs e)
        {
            Theme.ToggleTheme(this);
        }

        private void MainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Theme.SavePreference();
        }

        private void MainMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Dispose();
            Application.Exit();
        }

        private void Button_Open_CreateD_Click(object sender, EventArgs e)
        {
            CreateDiary createDiaryForm = new CreateDiary();

            this.Hide();
            createDiaryForm.Show();
        }

        private void MainMenu_VisibleChanged(object sender, EventArgs e)
        {
            if (!this.Visible)
                Theme.SavePreference();
        }

        private void Button_Open_SearchD_Click(object sender, EventArgs e)
        {
            SearchDiaries searchDiariesForm = new SearchDiaries();

            this.Hide();
            searchDiariesForm.Show();
        }

        private void Button_Open_ViewD_Click(object sender, EventArgs e)
        {
            ViewDiaries viewDiariesForm = new ViewDiaries();

            this.Hide();
            viewDiariesForm.Show();
        }

        private void Button_Open_ManageD_Click(object sender, EventArgs e)
        {
            ManageDiaries manageDiariesForm = new ManageDiaries();
            
            this.Hide();
            manageDiariesForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MoodReport moodReportForm = new MoodReport();

            this.Hide();
            moodReportForm.Show();
        }
    }
}
