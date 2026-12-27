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
    public partial class EditDiary : Form
    {
        Diary diaryData;
        string ordb = "Data source=orcl;User Id=scott;Password=tiger;";
        OracleConnection conn;

        public EditDiary(Diary selectedDiary)
        {
            InitializeComponent();
            this.diaryData = selectedDiary;
        }

        private void EditDiary_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            conn = new OracleConnection(ordb);
            conn.Open();

            foreach (string s in Diary.Moodslist)
            {
                CB_Mood.Items.Add(s);
            }

            TB_Title.Text = diaryData.title;
            TB_Content.Text = diaryData.content;
            CB_Mood.SelectedItem = diaryData.mood;
        }

        private void EditDiary_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Dispose();
            Application.Exit();
        }

        private void Button_Back_Click(object sender, EventArgs e)
        {
            ManageDiaries manageDiariesForm = new ManageDiaries();

            this.Hide();
            manageDiariesForm.Show();
        }

        private void Button_EditD_Click(object sender, EventArgs e)
        {

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "UPDATE Diary SET Title = :Title, Diary_Content = :Diary_Content,Mood = :mood WHERE Diary_id = :id";

            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("Title", TB_Title.Text);
            cmd.Parameters.Add("Diary_Content", TB_Content.Text);
            cmd.Parameters.Add("Mood", CB_Mood.SelectedItem.ToString());
            cmd.Parameters.Add("id", diaryData.id);
            int r = cmd.ExecuteNonQuery();

            if (r != -1)
                MessageBox.Show("Edit Successfully!");
        }
    }
}
