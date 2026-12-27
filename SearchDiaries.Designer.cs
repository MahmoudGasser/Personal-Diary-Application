
namespace Personal_Diary_Application
{
    partial class SearchDiaries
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
            this.DataGridView_Diaries = new System.Windows.Forms.DataGridView();
            this.Button_Back = new System.Windows.Forms.Button();
            this.Label_Error = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.CB_Mood = new System.Windows.Forms.ComboBox();
            this.TB_Title = new System.Windows.Forms.TextBox();
            this.Button_Search = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.TB_Creation_Date = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Diaries)).BeginInit();
            this.SuspendLayout();
            // 
            // DataGridView_Diaries
            // 
            this.DataGridView_Diaries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Diaries.Location = new System.Drawing.Point(12, 108);
            this.DataGridView_Diaries.Name = "DataGridView_Diaries";
            this.DataGridView_Diaries.RowHeadersWidth = 51;
            this.DataGridView_Diaries.RowTemplate.Height = 24;
            this.DataGridView_Diaries.Size = new System.Drawing.Size(1238, 484);
            this.DataGridView_Diaries.TabIndex = 25;
            // 
            // Button_Back
            // 
            this.Button_Back.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Back.Location = new System.Drawing.Point(12, 12);
            this.Button_Back.Name = "Button_Back";
            this.Button_Back.Size = new System.Drawing.Size(75, 50);
            this.Button_Back.TabIndex = 24;
            this.Button_Back.Text = "Back";
            this.Button_Back.UseVisualStyleBackColor = true;
            this.Button_Back.Click += new System.EventHandler(this.Button_Back_Click);
            // 
            // Label_Error
            // 
            this.Label_Error.AutoSize = true;
            this.Label_Error.Font = new System.Drawing.Font("Inter", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Error.ForeColor = System.Drawing.Color.Red;
            this.Label_Error.Location = new System.Drawing.Point(8, 623);
            this.Label_Error.Name = "Label_Error";
            this.Label_Error.Size = new System.Drawing.Size(58, 23);
            this.Label_Error.TabIndex = 32;
            this.Label_Error.Text = "Error:";
            this.Label_Error.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(963, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 29);
            this.label2.TabIndex = 37;
            this.label2.Text = "Mood";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(266, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 29);
            this.label1.TabIndex = 36;
            this.label1.Text = "Title";
            // 
            // CB_Mood
            // 
            this.CB_Mood.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Mood.FormattingEnabled = true;
            this.CB_Mood.Location = new System.Drawing.Point(968, 52);
            this.CB_Mood.Name = "CB_Mood";
            this.CB_Mood.Size = new System.Drawing.Size(177, 41);
            this.CB_Mood.TabIndex = 35;
            // 
            // TB_Title
            // 
            this.TB_Title.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Title.Location = new System.Drawing.Point(271, 52);
            this.TB_Title.Name = "TB_Title";
            this.TB_Title.Size = new System.Drawing.Size(395, 40);
            this.TB_Title.TabIndex = 34;
            // 
            // Button_Search
            // 
            this.Button_Search.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Search.Location = new System.Drawing.Point(1151, 52);
            this.Button_Search.Name = "Button_Search";
            this.Button_Search.Size = new System.Drawing.Size(99, 41);
            this.Button_Search.TabIndex = 38;
            this.Button_Search.Text = "Search";
            this.Button_Search.UseVisualStyleBackColor = true;
            this.Button_Search.Click += new System.EventHandler(this.Button_Search_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(683, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 29);
            this.label3.TabIndex = 40;
            this.label3.Text = "Creation_Date";
            // 
            // TB_Creation_Date
            // 
            this.TB_Creation_Date.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Creation_Date.Location = new System.Drawing.Point(688, 52);
            this.TB_Creation_Date.Name = "TB_Creation_Date";
            this.TB_Creation_Date.Size = new System.Drawing.Size(258, 40);
            this.TB_Creation_Date.TabIndex = 39;
            // 
            // SearchDiaries
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TB_Creation_Date);
            this.Controls.Add(this.Button_Search);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CB_Mood);
            this.Controls.Add(this.TB_Title);
            this.Controls.Add(this.Label_Error);
            this.Controls.Add(this.DataGridView_Diaries);
            this.Controls.Add(this.Button_Back);
            this.Name = "SearchDiaries";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Search Diaries";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SearchDiaries_FormClosed);
            this.Load += new System.EventHandler(this.SearchDiaries_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Diaries)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DataGridView_Diaries;
        private System.Windows.Forms.Button Button_Back;
        private System.Windows.Forms.Label Label_Error;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CB_Mood;
        private System.Windows.Forms.TextBox TB_Title;
        private System.Windows.Forms.Button Button_Search;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TB_Creation_Date;
    }
}