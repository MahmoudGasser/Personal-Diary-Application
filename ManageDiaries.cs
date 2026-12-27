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
    public partial class ManageDiaries : Form
    {
        string ordb = "Data source=orcl;User Id=scott;Password=tiger;";
        OracleConnection conn;
        public List<Diary> Diarylists = new List<Diary>();
        public ManageDiaries()
        {
            InitializeComponent();
        }

        private void ManageDiaries_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            conn = new OracleConnection(ordb);
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "Select * from diary where user_id =:id";
            cmd.Parameters.Add("id", User.id);
            cmd.CommandType = CommandType.Text;

            OracleDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Diary diary = new Diary();
                diary.id = Convert.ToInt32(dr[0]);
                diary.title = dr[2].ToString();
                diary.content = dr[3].ToString();
                diary.mood = dr[6].ToString();
                string total = diary.id + " " + diary.title;
                CB_DiaryID.Items.Add(total);
                Diarylists.Add(diary);
            }

        }

        private void ManageDiaries_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Dispose();
            Application.Exit();
        }

        private void Button_Back_Click(object sender, EventArgs e)
        {
            MainMenu mainMenuForm = new MainMenu();

            this.Hide();
            mainMenuForm.Show();
        }

        private void Button_Open_EditD_Click(object sender, EventArgs e)
        {
            EditDiary editDiaryForm = new EditDiary(Diarylists[CB_DiaryID.SelectedIndex]);

            this.Hide();
            editDiaryForm.Show();
        }

        private void Button_DeleteD_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "Delete from Diary where Diary_id = :id";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("id", Diarylists[CB_DiaryID.SelectedIndex].id);
            int r = cmd.ExecuteNonQuery();

            if (r != -1)
            {
                CB_DiaryID.Items.RemoveAt(CB_DiaryID.SelectedIndex);

                MessageBox.Show("Delete Successful");
            }
        }
    }
}
