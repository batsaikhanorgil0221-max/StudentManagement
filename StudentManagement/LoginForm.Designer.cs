namespace StudentManagement
{
    partial class LoginForm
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
            IblTitle = new Label();
            IblUsername = new Label();
            IblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            SuspendLayout();
            // 
            // IblTitle
            // 
            IblTitle.AutoSize = true;
            IblTitle.Location = new Point(173, 18);
            IblTitle.Name = "IblTitle";
            IblTitle.Size = new Size(179, 20);
            IblTitle.TabIndex = 0;
            IblTitle.Text = "STUDENT MANAGEMENT";
            // 
            // IblUsername
            // 
            IblUsername.AutoSize = true;
            IblUsername.Location = new Point(51, 66);
            IblUsername.Name = "IblUsername";
            IblUsername.Size = new Size(75, 20);
            IblUsername.TabIndex = 1;
            IblUsername.Text = "Username";
            // 
            // IblPassword
            // 
            IblPassword.AutoSize = true;
            IblPassword.Location = new Point(56, 135);
            IblPassword.Name = "IblPassword";
            IblPassword.Size = new Size(70, 20);
            IblPassword.TabIndex = 1;
            IblPassword.Text = "Password";
            IblPassword.Click += IblPassword_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(51, 89);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(250, 27);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(51, 158);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(250, 27);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(145, 204);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(250, 47);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(301, 267);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 29);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 353);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(IblPassword);
            Controls.Add(IblUsername);
            Controls.Add(IblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management - Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IblTitle;
        private Label IblUsername;
        private Label IblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
    }
}