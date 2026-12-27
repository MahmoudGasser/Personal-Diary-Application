
namespace Personal_Diary_Application
{
    partial class MainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Label_Title = new System.Windows.Forms.Label();
            this.Button_Open_CreateD = new System.Windows.Forms.Button();
            this.Button_Open_ViewD = new System.Windows.Forms.Button();
            this.Button_Open_ManageD = new System.Windows.Forms.Button();
            this.Label_JournaledDays_Title = new System.Windows.Forms.Label();
            this.Label_NumOfDays = new System.Windows.Forms.Label();
            this.Button_Open_SearchD = new System.Windows.Forms.Button();
            this.Button_ToggleDarkmode = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Label_Title
            // 
            this.Label_Title.AutoSize = true;
            this.Label_Title.Font = new System.Drawing.Font("Inter", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Title.Location = new System.Drawing.Point(236, 9);
            this.Label_Title.Name = "Label_Title";
            this.Label_Title.Size = new System.Drawing.Size(808, 72);
            this.Label_Title.TabIndex = 0;
            this.Label_Title.Text = "Personal Diary Application";
            // 
            // Button_Open_CreateD
            // 
            this.Button_Open_CreateD.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Open_CreateD.Location = new System.Drawing.Point(12, 110);
            this.Button_Open_CreateD.Name = "Button_Open_CreateD";
            this.Button_Open_CreateD.Size = new System.Drawing.Size(388, 149);
            this.Button_Open_CreateD.TabIndex = 1;
            this.Button_Open_CreateD.Text = "Create Diary";
            this.Button_Open_CreateD.UseVisualStyleBackColor = true;
            this.Button_Open_CreateD.Click += new System.EventHandler(this.Button_Open_CreateD_Click);
            // 
            // Button_Open_ViewD
            // 
            this.Button_Open_ViewD.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Open_ViewD.Location = new System.Drawing.Point(435, 110);
            this.Button_Open_ViewD.Name = "Button_Open_ViewD";
            this.Button_Open_ViewD.Size = new System.Drawing.Size(388, 149);
            this.Button_Open_ViewD.TabIndex = 2;
            this.Button_Open_ViewD.Text = "View All Diaries";
            this.Button_Open_ViewD.UseVisualStyleBackColor = true;
            this.Button_Open_ViewD.Click += new System.EventHandler(this.Button_Open_ViewD_Click);
            // 
            // Button_Open_ManageD
            // 
            this.Button_Open_ManageD.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Open_ManageD.Location = new System.Drawing.Point(862, 110);
            this.Button_Open_ManageD.Name = "Button_Open_ManageD";
            this.Button_Open_ManageD.Size = new System.Drawing.Size(388, 149);
            this.Button_Open_ManageD.TabIndex = 3;
            this.Button_Open_ManageD.Text = "Manage Diaries";
            this.Button_Open_ManageD.UseVisualStyleBackColor = true;
            this.Button_Open_ManageD.Click += new System.EventHandler(this.Button_Open_ManageD_Click);
            // 
            // Label_JournaledDays_Title
            // 
            this.Label_JournaledDays_Title.AutoSize = true;
            this.Label_JournaledDays_Title.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_JournaledDays_Title.Location = new System.Drawing.Point(12, 630);
            this.Label_JournaledDays_Title.Name = "Label_JournaledDays_Title";
            this.Label_JournaledDays_Title.Size = new System.Drawing.Size(398, 34);
            this.Label_JournaledDays_Title.TabIndex = 4;
            this.Label_JournaledDays_Title.Text = "Number Of Journaled Days: ";
            // 
            // Label_NumOfDays
            // 
            this.Label_NumOfDays.AutoSize = true;
            this.Label_NumOfDays.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_NumOfDays.Location = new System.Drawing.Point(405, 630);
            this.Label_NumOfDays.Name = "Label_NumOfDays";
            this.Label_NumOfDays.Size = new System.Drawing.Size(34, 34);
            this.Label_NumOfDays.TabIndex = 5;
            this.Label_NumOfDays.Text = "0";
            // 
            // Button_Open_SearchD
            // 
            this.Button_Open_SearchD.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Open_SearchD.Location = new System.Drawing.Point(12, 297);
            this.Button_Open_SearchD.Name = "Button_Open_SearchD";
            this.Button_Open_SearchD.Size = new System.Drawing.Size(388, 149);
            this.Button_Open_SearchD.TabIndex = 6;
            this.Button_Open_SearchD.Text = "Search Diaries";
            this.Button_Open_SearchD.UseVisualStyleBackColor = true;
            this.Button_Open_SearchD.Click += new System.EventHandler(this.Button_Open_SearchD_Click);
            // 
            // Button_ToggleDarkmode
            // 
            this.Button_ToggleDarkmode.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_ToggleDarkmode.Location = new System.Drawing.Point(862, 297);
            this.Button_ToggleDarkmode.Name = "Button_ToggleDarkmode";
            this.Button_ToggleDarkmode.Size = new System.Drawing.Size(388, 149);
            this.Button_ToggleDarkmode.TabIndex = 7;
            this.Button_ToggleDarkmode.Text = "Toggle Darkmode";
            this.Button_ToggleDarkmode.UseVisualStyleBackColor = true;
            this.Button_ToggleDarkmode.Click += new System.EventHandler(this.Button_ToggleDarkmode_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(435, 297);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(388, 149);
            this.button1.TabIndex = 8;
            this.button1.Text = "Mood Report";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Button_ToggleDarkmode);
            this.Controls.Add(this.Button_Open_SearchD);
            this.Controls.Add(this.Label_NumOfDays);
            this.Controls.Add(this.Label_JournaledDays_Title);
            this.Controls.Add(this.Button_Open_ManageD);
            this.Controls.Add(this.Button_Open_ViewD);
            this.Controls.Add(this.Button_Open_CreateD);
            this.Controls.Add(this.Label_Title);
            this.Name = "MainMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Menu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainMenu_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainMenu_FormClosed);
            this.Load += new System.EventHandler(this.MainMenu_Load);
            this.VisibleChanged += new System.EventHandler(this.MainMenu_VisibleChanged);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Label_Title;
        private System.Windows.Forms.Button Button_Open_CreateD;
        private System.Windows.Forms.Button Button_Open_ViewD;
        private System.Windows.Forms.Button Button_Open_ManageD;
        private System.Windows.Forms.Label Label_JournaledDays_Title;
        private System.Windows.Forms.Label Label_NumOfDays;
        private System.Windows.Forms.Button Button_Open_SearchD;
        private System.Windows.Forms.Button Button_ToggleDarkmode;
        private System.Windows.Forms.Button button1;
    }
}