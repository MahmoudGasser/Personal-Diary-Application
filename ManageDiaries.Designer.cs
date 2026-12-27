
namespace Personal_Diary_Application
{
    partial class ManageDiaries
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
            this.CB_DiaryID = new System.Windows.Forms.ComboBox();
            this.Button_Back = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Button_DeleteD = new System.Windows.Forms.Button();
            this.Button_Open_EditD = new System.Windows.Forms.Button();
            this.Label_Error = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // CB_DiaryID
            // 
            this.CB_DiaryID.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_DiaryID.FormattingEnabled = true;
            this.CB_DiaryID.Location = new System.Drawing.Point(12, 154);
            this.CB_DiaryID.Name = "CB_DiaryID";
            this.CB_DiaryID.Size = new System.Drawing.Size(782, 41);
            this.CB_DiaryID.TabIndex = 0;
            // 
            // Button_Back
            // 
            this.Button_Back.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Back.Location = new System.Drawing.Point(12, 12);
            this.Button_Back.Name = "Button_Back";
            this.Button_Back.Size = new System.Drawing.Size(75, 50);
            this.Button_Back.TabIndex = 22;
            this.Button_Back.Text = "Back";
            this.Button_Back.UseVisualStyleBackColor = true;
            this.Button_Back.Click += new System.EventHandler(this.Button_Back_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 29);
            this.label1.TabIndex = 25;
            this.label1.Text = "Diary id:";
            // 
            // Button_DeleteD
            // 
            this.Button_DeleteD.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_DeleteD.Location = new System.Drawing.Point(12, 248);
            this.Button_DeleteD.Name = "Button_DeleteD";
            this.Button_DeleteD.Size = new System.Drawing.Size(179, 71);
            this.Button_DeleteD.TabIndex = 28;
            this.Button_DeleteD.Text = "Delete";
            this.Button_DeleteD.UseVisualStyleBackColor = true;
            // 
            // Button_Open_EditD
            // 
            this.Button_Open_EditD.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Open_EditD.Location = new System.Drawing.Point(230, 248);
            this.Button_Open_EditD.Name = "Button_Open_EditD";
            this.Button_Open_EditD.Size = new System.Drawing.Size(179, 71);
            this.Button_Open_EditD.TabIndex = 29;
            this.Button_Open_EditD.Text = "Edit";
            this.Button_Open_EditD.UseVisualStyleBackColor = true;
            this.Button_Open_EditD.Click += new System.EventHandler(this.Button_Open_EditD_Click);
            // 
            // Label_Error
            // 
            this.Label_Error.AutoSize = true;
            this.Label_Error.Font = new System.Drawing.Font("Inter", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Error.ForeColor = System.Drawing.Color.Red;
            this.Label_Error.Location = new System.Drawing.Point(19, 579);
            this.Label_Error.Name = "Label_Error";
            this.Label_Error.Size = new System.Drawing.Size(58, 23);
            this.Label_Error.TabIndex = 31;
            this.Label_Error.Text = "Error:";
            this.Label_Error.Visible = false;
            // 
            // ManageDiaries
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.Label_Error);
            this.Controls.Add(this.Button_Open_EditD);
            this.Controls.Add(this.Button_DeleteD);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Button_Back);
            this.Controls.Add(this.CB_DiaryID);
            this.Name = "ManageDiaries";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Diaries";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ManageDiaries_FormClosed);
            this.Load += new System.EventHandler(this.ManageDiaries_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CB_DiaryID;
        private System.Windows.Forms.Button Button_Back;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Button_DeleteD;
        private System.Windows.Forms.Button Button_Open_EditD;
        private System.Windows.Forms.Label Label_Error;
    }
}