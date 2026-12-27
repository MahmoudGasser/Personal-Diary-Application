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
    public partial class ViewDiaries : Form
    {
        OracleDataAdapter adapter;
        OracleCommandBuilder builder;
        DataSet ds;
        public ViewDiaries()
        {
            InitializeComponent();
        }

        private void ViewDiaries_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            string constr= "Data Source=ORCL;User Id=SCOTT;Password=tiger;";
            string cmdstr = "select diary_id,user_id,title,diary_content,creation_date,edit_date,mood from diary where user_id=:id";
            adapter=new OracleDataAdapter(cmdstr, constr);
            adapter.SelectCommand.Parameters.Add("id", User.id);
            ds =new DataSet();
            adapter.Fill(ds);
            DataGridView_Diaries.DataSource= ds.Tables[0];
        }

        private void ViewDiaries_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Button_Back_Click(object sender, EventArgs e)
        {
            MainMenu mainMenuForm = new MainMenu();

            this.Hide();
            mainMenuForm.Show();
        }

        private void saveEditButton_Click(object sender, EventArgs e)
        {
            builder = new OracleCommandBuilder(adapter);
            try
            {
                adapter.Update(ds.Tables[0]);
                MessageBox.Show("Saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Check your data, then press save again.");
            }

        }
    }
}
