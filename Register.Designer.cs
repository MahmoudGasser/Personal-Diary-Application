
namespace Personal_Diary_Application
{
    partial class Register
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
            this.Label_Error = new System.Windows.Forms.Label();
            this.Button_Register = new System.Windows.Forms.Button();
            this.Label_Password = new System.Windows.Forms.Label();
            this.TB_Password = new System.Windows.Forms.TextBox();
            this.Label_Email = new System.Windows.Forms.Label();
            this.TB_Email = new System.Windows.Forms.TextBox();
            this.TB_FName = new System.Windows.Forms.TextBox();
            this.Label_FName = new System.Windows.Forms.Label();
            this.TB_LName = new System.Windows.Forms.TextBox();
            this.Label_LName = new System.Windows.Forms.Label();
            this.Label_Notify = new System.Windows.Forms.Label();
            this.TB_Notify = new System.Windows.Forms.TextBox();
            this.Button_Back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Label_Title
            // 
            this.Label_Title.AutoSize = true;
            this.Label_Title.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Title.Location = new System.Drawing.Point(327, 9);
            this.Label_Title.Name = "Label_Title";
            this.Label_Title.Size = new System.Drawing.Size(131, 34);
            this.Label_Title.TabIndex = 1;
            this.Label_Title.Text = "Register";
            // 
            // Label_Error
            // 
            this.Label_Error.AutoSize = true;
            this.Label_Error.Font = new System.Drawing.Font("Inter", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Error.ForeColor = System.Drawing.Color.Red;
            this.Label_Error.Location = new System.Drawing.Point(60, 388);
            this.Label_Error.Name = "Label_Error";
            this.Label_Error.Size = new System.Drawing.Size(58, 23);
            this.Label_Error.TabIndex = 12;
            this.Label_Error.Text = "Error:";
            this.Label_Error.Visible = false;
            // 
            // Button_Register
            // 
            this.Button_Register.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Register.Location = new System.Drawing.Point(638, 388);
            this.Button_Register.Name = "Button_Register";
            this.Button_Register.Size = new System.Drawing.Size(150, 50);
            this.Button_Register.TabIndex = 11;
            this.Button_Register.Text = "Register";
            this.Button_Register.UseVisualStyleBackColor = true;
            this.Button_Register.Click += new System.EventHandler(this.Button_Register_Click);
            // 
            // Label_Password
            // 
            this.Label_Password.AutoSize = true;
            this.Label_Password.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Password.Location = new System.Drawing.Point(60, 279);
            this.Label_Password.Name = "Label_Password";
            this.Label_Password.Size = new System.Drawing.Size(107, 24);
            this.Label_Password.TabIndex = 10;
            this.Label_Password.Text = "Password:";
            // 
            // TB_Password
            // 
            this.TB_Password.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Password.Location = new System.Drawing.Point(64, 306);
            this.TB_Password.Name = "TB_Password";
            this.TB_Password.PasswordChar = '*';
            this.TB_Password.Size = new System.Drawing.Size(282, 35);
            this.TB_Password.TabIndex = 9;
            // 
            // Label_Email
            // 
            this.Label_Email.AutoSize = true;
            this.Label_Email.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Email.Location = new System.Drawing.Point(60, 180);
            this.Label_Email.Name = "Label_Email";
            this.Label_Email.Size = new System.Drawing.Size(75, 24);
            this.Label_Email.TabIndex = 8;
            this.Label_Email.Text = "E-mail:";
            // 
            // TB_Email
            // 
            this.TB_Email.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Email.Location = new System.Drawing.Point(64, 207);
            this.TB_Email.Name = "TB_Email";
            this.TB_Email.Size = new System.Drawing.Size(671, 35);
            this.TB_Email.TabIndex = 7;
            // 
            // TB_FName
            // 
            this.TB_FName.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_FName.Location = new System.Drawing.Point(64, 113);
            this.TB_FName.Name = "TB_FName";
            this.TB_FName.Size = new System.Drawing.Size(282, 35);
            this.TB_FName.TabIndex = 13;
            // 
            // Label_FName
            // 
            this.Label_FName.AutoSize = true;
            this.Label_FName.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_FName.Location = new System.Drawing.Point(60, 86);
            this.Label_FName.Name = "Label_FName";
            this.Label_FName.Size = new System.Drawing.Size(112, 24);
            this.Label_FName.TabIndex = 14;
            this.Label_FName.Text = "First Name";
            // 
            // TB_LName
            // 
            this.TB_LName.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_LName.Location = new System.Drawing.Point(400, 113);
            this.TB_LName.Name = "TB_LName";
            this.TB_LName.Size = new System.Drawing.Size(335, 35);
            this.TB_LName.TabIndex = 15;
            // 
            // Label_LName
            // 
            this.Label_LName.AutoSize = true;
            this.Label_LName.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_LName.Location = new System.Drawing.Point(396, 86);
            this.Label_LName.Name = "Label_LName";
            this.Label_LName.Size = new System.Drawing.Size(110, 24);
            this.Label_LName.TabIndex = 16;
            this.Label_LName.Text = "Last Name";
            // 
            // Label_Notify
            // 
            this.Label_Notify.AutoSize = true;
            this.Label_Notify.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Notify.Location = new System.Drawing.Point(396, 279);
            this.Label_Notify.Name = "Label_Notify";
            this.Label_Notify.Size = new System.Drawing.Size(120, 24);
            this.Label_Notify.TabIndex = 18;
            this.Label_Notify.Text = "Notify Time";
            // 
            // TB_Notify
            // 
            this.TB_Notify.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Notify.Location = new System.Drawing.Point(400, 306);
            this.TB_Notify.MaxLength = 2;
            this.TB_Notify.Name = "TB_Notify";
            this.TB_Notify.Size = new System.Drawing.Size(335, 35);
            this.TB_Notify.TabIndex = 17;
            // 
            // Button_Back
            // 
            this.Button_Back.Font = new System.Drawing.Font("Inter", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Back.Location = new System.Drawing.Point(12, 12);
            this.Button_Back.Name = "Button_Back";
            this.Button_Back.Size = new System.Drawing.Size(75, 50);
            this.Button_Back.TabIndex = 19;
            this.Button_Back.Text = "Back";
            this.Button_Back.UseVisualStyleBackColor = true;
            this.Button_Back.Click += new System.EventHandler(this.Button_Back_Click);
            // 
            // Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_Back);
            this.Controls.Add(this.Label_Notify);
            this.Controls.Add(this.TB_Notify);
            this.Controls.Add(this.Label_LName);
            this.Controls.Add(this.TB_LName);
            this.Controls.Add(this.Label_FName);
            this.Controls.Add(this.TB_FName);
            this.Controls.Add(this.Label_Error);
            this.Controls.Add(this.Button_Register);
            this.Controls.Add(this.Label_Password);
            this.Controls.Add(this.TB_Password);
            this.Controls.Add(this.Label_Email);
            this.Controls.Add(this.TB_Email);
            this.Controls.Add(this.Label_Title);
            this.Name = "Register";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Register_FormClosed);
            this.Load += new System.EventHandler(this.Register_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Label_Title;
        private System.Windows.Forms.Label Label_Error;
        private System.Windows.Forms.Button Button_Register;
        private System.Windows.Forms.Label Label_Password;
        private System.Windows.Forms.TextBox TB_Password;
        private System.Windows.Forms.Label Label_Email;
        private System.Windows.Forms.TextBox TB_Email;
        private System.Windows.Forms.TextBox TB_FName;
        private System.Windows.Forms.Label Label_FName;
        private System.Windows.Forms.TextBox TB_LName;
        private System.Windows.Forms.Label Label_LName;
        private System.Windows.Forms.Label Label_Notify;
        private System.Windows.Forms.TextBox TB_Notify;
        private System.Windows.Forms.Button Button_Back;
    }
}