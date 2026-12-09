
using System;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace StudentManagement
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void IblPassword_Click(object sender, EventArgs e)
        {

        }

        // Register цонх нээх
        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterForm register = new RegisterForm())
            {
                register.ShowDialog();
            }
        }

        // Нэвтрэх
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Нэр болон нууц үгээ оруулна уу!");
                return;
            }

            string passwordHash = Convert.ToBase64String(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(password)));

            try
            {
                bool success;

                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT COUNT(*) FROM users
                                     WHERE username = @username
                                     AND password_hash = @password";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", passwordHash);

                        success = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }

                if (success)
                {
                    MessageBox.Show("Амжилттай нэвтэрлээ!");

                    this.Hide();

                    using (Form1 main = new Form1())
                    {
                        main.ShowDialog();
                    }

                    this.Show();
                    txtPassword.Clear();
                }
                else
                {
                    MessageBox.Show("Нэр эсвэл нууц үг буруу байна!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }
    }
}
