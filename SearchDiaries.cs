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
    public partial class SearchDiaries : Form
    {
        string ordb = "Data source=orcl;User Id=scott;Password=tiger;";
        OracleConnection conn;

        public SearchDiaries()
        {
            InitializeComponent();
        }

        private void SearchDiaries_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);

            conn = new OracleConnection(ordb);
            conn.Open();

            foreach (string s in Diary.Moodslist)
            {
                CB_Mood.Items.Add(s);
            }
        }

        private void SearchDiaries_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Button_Back_Click(object sender, EventArgs e)
        {
            MainMenu mainMenuForm = new MainMenu();

            this.Hide();
            mainMenuForm.Show();
        }

        private void Button_Search_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GET_DIARIES_BY_FILTERS";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_user_id", User.id);

            if (string.IsNullOrWhiteSpace(TB_Title.Text))
                cmd.Parameters.Add("p_title", OracleDbType.Varchar2).Value = DBNull.Value;
            else
                cmd.Parameters.Add("p_title", OracleDbType.Varchar2).Value = TB_Title.Text;

            if (DateTime.TryParse(TB_Creation_Date.Text, out DateTime creationDate))
                cmd.Parameters.Add("p_creation_date", OracleDbType.Date).Value = creationDate;
            else
                cmd.Parameters.Add("p_creation_date", OracleDbType.Date).Value = DBNull.Value;

            if (CB_Mood.SelectedItem == null)
                cmd.Parameters.Add("p_mood", OracleDbType.Varchar2).Value = DBNull.Value;
            else
                cmd.Parameters.Add("p_mood", OracleDbType.Varchar2).Value = CB_Mood.SelectedItem.ToString();
            
            cmd.Parameters.Add("p_result_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

            OracleDataReader dr = cmd.ExecuteReader();

            DataTable result = new DataTable();

            result.Load(dr);

            dr.Close();

            DataGridView_Diaries.DataSource = result;
        }
    }
}
