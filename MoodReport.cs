using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace Personal_Diary_Application
{
    public partial class MoodReport : Form
    {
        CrystalReport_Mood CR;
        public MoodReport()
        {
            InitializeComponent();
        }

        private void MoodReport_Load(object sender, EventArgs e)
        {
            Theme.LoadTheme(this);
            CR = new CrystalReport_Mood();
        }

        private void MoodReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Button_Back_Click(object sender, EventArgs e)
        {
            MainMenu mainMenuForm = new MainMenu();

            this.Hide();
            mainMenuForm.Show();
        }

        private void Button_GenReport_Click(object sender, EventArgs e)
        {
            CR.SetParameterValue(0, dateTimePicker_Start.Value);
            CR.SetParameterValue(1, dateTimePicker_End.Value);
            CR.SetParameterValue(2, User.id);

            crystalReportViewer1.ReportSource = CR;
        }
    }
}
