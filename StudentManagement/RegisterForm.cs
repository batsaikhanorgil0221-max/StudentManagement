
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentManagement
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            btnRegister.Click += btnRegister_Click;
            btnBack.Click += btnBack_Click;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (username == "" || password == "" || confirm == "")
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Нууц үг таарахгүй байна!");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Нууц үг хамгийн багадаа 8 тэмдэгт байна!");
                return;
            }

            string passwordHash =
                Convert.ToBase64String(
                    System.Security.Cryptography.SHA256.HashData(
                        System.Text.Encoding.UTF8.GetBytes(password)));

            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO users
                                     (username, password_hash)
                                     VALUES (@username, @password)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", passwordHash);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Бүртгэл амжилттай!");

                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirm.Clear();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    MessageBox.Show("Энэ хэрэглэгчийн нэр бүртгэлтэй байна!");
                else
                    MessageBox.Show("MySQL алдаа: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

