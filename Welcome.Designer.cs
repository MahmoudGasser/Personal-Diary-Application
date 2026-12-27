
namespace Personal_Diary_Application
{
    partial class Welcome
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
            this.label1 = new System.Windows.Forms.Label();
            this.Button_Open_Login = new System.Windows.Forms.Button();
            this.Button_Open_Register = new System.Windows.Forms.Button();
            this.Label_Login = new System.Windows.Forms.Label();
            this.Label_Register = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(132, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(554, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome To Personal Diary Application";
            // 
            // Button_Open_Login
            // 
            this.Button_Open_Login.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Open_Login.Location = new System.Drawing.Point(138, 176);
            this.Button_Open_Login.Name = "Button_Open_Login";
            this.Button_Open_Login.Size = new System.Drawing.Size(256, 150);
            this.Button_Open_Login.TabIndex = 1;
            this.Button_Open_Login.Text = "Login";
            this.Button_Open_Login.UseVisualStyleBackColor = true;
            this.Button_Open_Login.Click += new System.EventHandler(this.Button_Open_Login_Click);
            // 
            // Button_Open_Register
            // 
            this.Button_Open_Register.Font = new System.Drawing.Font("Inter", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Open_Register.Location = new System.Drawing.Point(430, 176);
            this.Button_Open_Register.Name = "Button_Open_Register";
            this.Button_Open_Register.Size = new System.Drawing.Size(256, 150);
            this.Button_Open_Register.TabIndex = 2;
            this.Button_Open_Register.Text = "Register";
            this.Button_Open_Register.UseVisualStyleBackColor = true;
            this.Button_Open_Register.Click += new System.EventHandler(this.Button_Open_Register_Click);
            // 
            // Label_Login
            // 
            this.Label_Login.AutoSize = true;
            this.Label_Login.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Login.Location = new System.Drawing.Point(157, 144);
            this.Label_Login.Name = "Label_Login";
            this.Label_Login.Size = new System.Drawing.Size(224, 29);
            this.Label_Login.TabIndex = 3;
            this.Label_Login.Text = "Have an account ?";
            // 
            // Label_Register
            // 
            this.Label_Register.AutoSize = true;
            this.Label_Register.Font = new System.Drawing.Font("Inter", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Register.Location = new System.Drawing.Point(486, 144);
            this.Label_Register.Name = "Label_Register";
            this.Label_Register.Size = new System.Drawing.Size(145, 29);
            this.Label_Register.TabIndex = 4;
            this.Label_Register.Text = "New User ?";
            // 
            // Welcome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Label_Register);
            this.Controls.Add(this.Label_Login);
            this.Controls.Add(this.Button_Open_Register);
            this.Controls.Add(this.Button_Open_Login);
            this.Controls.Add(this.label1);
            this.Name = "Welcome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Welcome";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Welcome_FormClosed);
            this.Load += new System.EventHandler(this.Welcome_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Button_Open_Login;
        private System.Windows.Forms.Button Button_Open_Register;
        private System.Windows.Forms.Label Label_Login;
        private System.Windows.Forms.Label Label_Register;
    }
}