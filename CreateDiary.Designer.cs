
namespace Personal_Diary_Application
{
    partial class CreateDiary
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
            this.Button_Back = new System.Windows.Forms.Button();
            this.TB_Title = new System.Windows.Forms.TextBox();
            this.CB_Mood = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Button_CreateD = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.TB_Content = new System.Windows.Forms.TextBox();
            this.Label_Error = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Button_Back
            // 
            this.Button_Back.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Back.Location = new System.Drawing.Point(12, 12);
            this.Button_Back.Name = "Button_Back";
            this.Button_Back.Size = new System.Drawing.Size(75, 50);
            this.Button_Back.TabIndex = 21;
            this.Button_Back.Text = "Back";
            this.Button_Back.UseVisualStyleBackColor = true;
            this.Button_Back.Click += new System.EventHandler(this.Button_Back_Click);
            // 
            // TB_Title
            // 
            this.TB_Title.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Title.Location = new System.Drawing.Point(213, 44);
            this.TB_Title.Name = "TB_Title";
            this.TB_Title.Size = new System.Drawing.Size(644, 40);
            this.TB_Title.TabIndex = 22;
            // 
            // CB_Mood
            // 
            this.CB_Mood.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Mood.FormattingEnabled = true;
            this.CB_Mood.Location = new System.Drawing.Point(900, 43);
            this.CB_Mood.Name = "CB_Mood";
            this.CB_Mood.Size = new System.Drawing.Size(350, 41);
            this.CB_Mood.TabIndex = 23;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(208, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 29);
            this.label1.TabIndex = 24;
            this.label1.Text = "Title:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(895, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 29);
            this.label2.TabIndex = 25;
            this.label2.Text = "Mood";
            // 
            // Button_CreateD
            // 
            this.Button_CreateD.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_CreateD.Location = new System.Drawing.Point(1102, 611);
            this.Button_CreateD.Name = "Button_CreateD";
            this.Button_CreateD.Size = new System.Drawing.Size(148, 50);
            this.Button_CreateD.TabIndex = 27;
            this.Button_CreateD.Text = "Create";
            this.Button_CreateD.UseVisualStyleBackColor = true;
            this.Button_CreateD.Click += new System.EventHandler(this.Button_CreateD_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 29);
            this.label3.TabIndex = 28;
            this.label3.Text = "Content:";
            // 
            // TB_Content
            // 
            this.TB_Content.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Content.Location = new System.Drawing.Point(17, 125);
            this.TB_Content.Multiline = true;
            this.TB_Content.Name = "TB_Content";
            this.TB_Content.Size = new System.Drawing.Size(1233, 468);
            this.TB_Content.TabIndex = 29;
            // 
            // Label_Error
            // 
            this.Label_Error.AutoSize = true;
            this.Label_Error.Font = new System.Drawing.Font("Inter", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Error.ForeColor = System.Drawing.Color.Red;
            this.Label_Error.Location = new System.Drawing.Point(13, 626);
            this.Label_Error.Name = "Label_Error";
            this.Label_Error.Size = new System.Drawing.Size(58, 23);
            this.Label_Error.TabIndex = 30;
            this.Label_Error.Text = "Error:";
            this.Label_Error.Visible = false;
            // 
            // CreateDiary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.Label_Error);
            this.Controls.Add(this.TB_Content);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Button_CreateD);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CB_Mood);
            this.Controls.Add(this.TB_Title);
            this.Controls.Add(this.Button_Back);
            this.Name = "CreateDiary";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Diary";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CreateDiary_FormClosed);
            this.Load += new System.EventHandler(this.CreateDiary_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Button_Back;
        private System.Windows.Forms.TextBox TB_Title;
        private System.Windows.Forms.ComboBox CB_Mood;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Button_CreateD;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TB_Content;
        private System.Windows.Forms.Label Label_Error;
    }
}