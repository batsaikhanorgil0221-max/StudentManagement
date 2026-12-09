
namespace StudentManagement
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.IblTitle = new System.Windows.Forms.Label();
            this.IblUsername = new System.Windows.Forms.Label();
            this.IblPassword = new System.Windows.Forms.Label();
            this.IblConfirm = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // IblTitle
            this.IblTitle.AutoSize = true;
            this.IblTitle.Location = new System.Drawing.Point(85, 33);
            this.IblTitle.Name = "IblTitle";
            this.IblTitle.Size = new System.Drawing.Size(160, 20);
            this.IblTitle.TabIndex = 0;
            this.IblTitle.Text = "CREATE ACCOUNT";

            // IblUsername
            this.IblUsername.AutoSize = true;
            this.IblUsername.Location = new System.Drawing.Point(85, 73);
            this.IblUsername.Name = "IblUsername";
            this.IblUsername.Size = new System.Drawing.Size(75, 20);
            this.IblUsername.TabIndex = 1;
            this.IblUsername.Text = "Username";

            // IblPassword
            this.IblPassword.AutoSize = true;
            this.IblPassword.Location = new System.Drawing.Point(85, 135);
            this.IblPassword.Name = "IblPassword";
            this.IblPassword.Size = new System.Drawing.Size(70, 20);
            this.IblPassword.TabIndex = 2;
            this.IblPassword.Text = "Password";

            // IblConfirm
            this.IblConfirm.AutoSize = true;
            this.IblConfirm.Location = new System.Drawing.Point(85, 198);
            this.IblConfirm.Name = "IblConfirm";
            this.IblConfirm.Size = new System.Drawing.Size(127, 20);
            this.IblConfirm.TabIndex = 3;
            this.IblConfirm.Text = "Confirm Password";

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(85, 96);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(220, 27);
            this.txtUsername.TabIndex = 4;

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(85, 158);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(220, 27);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;

            // txtConfirm
            this.txtConfirm.Location = new System.Drawing.Point(85, 221);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(220, 27);
            this.txtConfirm.TabIndex = 6;
            this.txtConfirm.UseSystemPasswordChar = true;

            // btnRegister
            this.btnRegister.Location = new System.Drawing.Point(85, 276);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(100, 35);
            this.btnRegister.TabIndex = 7;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = true;

            // btnBack
            this.btnBack.Location = new System.Drawing.Point(205, 276);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 35);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;

            // RegisterForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 380);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.IblConfirm);
            this.Controls.Add(this.IblPassword);
            this.Controls.Add(this.IblUsername);
            this.Controls.Add(this.IblTitle);
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label IblTitle;
        private System.Windows.Forms.Label IblUsername;
        private System.Windows.Forms.Label IblPassword;
        private System.Windows.Forms.Label IblConfirm;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnBack;
    }
}
