
namespace Personal_Diary_Application
{
    partial class ViewDiaries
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
            this.DataGridView_Diaries = new System.Windows.Forms.DataGridView();
            this.Label_Error = new System.Windows.Forms.Label();
            this.saveEditButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Diaries)).BeginInit();
            this.SuspendLayout();
            // 
            // Button_Back
            // 
            this.Button_Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Back.Location = new System.Drawing.Point(12, 12);
            this.Button_Back.Name = "Button_Back";
            this.Button_Back.Size = new System.Drawing.Size(111, 50);
            this.Button_Back.TabIndex = 22;
            this.Button_Back.Text = "Back";
            this.Button_Back.UseVisualStyleBackColor = true;
            this.Button_Back.Click += new System.EventHandler(this.Button_Back_Click);
            // 
            // DataGridView_Diaries
            // 
            this.DataGridView_Diaries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Diaries.Location = new System.Drawing.Point(12, 78);
            this.DataGridView_Diaries.Name = "DataGridView_Diaries";
            this.DataGridView_Diaries.RowHeadersWidth = 51;
            this.DataGridView_Diaries.RowTemplate.Height = 24;
            this.DataGridView_Diaries.Size = new System.Drawing.Size(1238, 583);
            this.DataGridView_Diaries.TabIndex = 23;
            // 
            // Label_Error
            // 
            this.Label_Error.AutoSize = true;
            this.Label_Error.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Error.ForeColor = System.Drawing.Color.Red;
            this.Label_Error.Location = new System.Drawing.Point(129, 27);
            this.Label_Error.Name = "Label_Error";
            this.Label_Error.Size = new System.Drawing.Size(55, 22);
            this.Label_Error.TabIndex = 31;
            this.Label_Error.Text = "Error:";
            this.Label_Error.Visible = false;
            // 
            // saveEditButton
            // 
            this.saveEditButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveEditButton.Location = new System.Drawing.Point(1047, 12);
            this.saveEditButton.Name = "saveEditButton";
            this.saveEditButton.Size = new System.Drawing.Size(111, 50);
            this.saveEditButton.TabIndex = 32;
            this.saveEditButton.Text = "Save";
            this.saveEditButton.UseVisualStyleBackColor = true;
            this.saveEditButton.Click += new System.EventHandler(this.saveEditButton_Click);
            // 
            // ViewDiaries
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.saveEditButton);
            this.Controls.Add(this.Label_Error);
            this.Controls.Add(this.DataGridView_Diaries);
            this.Controls.Add(this.Button_Back);
            this.Name = "ViewDiaries";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Diaries";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ViewDiaries_FormClosed);
            this.Load += new System.EventHandler(this.ViewDiaries_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Diaries)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Button_Back;
        private System.Windows.Forms.DataGridView DataGridView_Diaries;
        private System.Windows.Forms.Label Label_Error;
        private System.Windows.Forms.Button saveEditButton;
    }
}