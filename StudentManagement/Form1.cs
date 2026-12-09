
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StudentManagement
{
    public partial class Form1 : Form
    {
        private int selectedId = 0;

        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnLogout.Click += btnLogout_Click;

            dgvStudents.CellClick += dgvStudents_CellClick;
        }

        // Цонх нээгдэх үед
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Эрэгтэй");
            cmbGender.Items.Add("Эмэгтэй");

            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.MultiSelect = false;

            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            LoadStudents();
        }

        // MySQL-ээс оюутны мэдээлэл авах
        private void LoadStudents(string search = "")
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT id, student_code,
                                    full_name, phone, email,
                                    gender, course
                                    FROM students
                                    WHERE student_code LIKE @search
                                    OR full_name LIKE @search
                                    ORDER BY id DESC";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@search", "%" + search + "%");

                        MySqlDataAdapter adapter =
                            new MySqlDataAdapter(cmd);

                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvStudents.DataSource = table;
                    }
                }

                dgvStudents.Columns["id"].Visible = false;

                dgvStudents.Columns["student_code"].HeaderText =
                    "Оюутны код";

                dgvStudents.Columns["full_name"].HeaderText =
                    "Овог нэр";

                dgvStudents.Columns["phone"].HeaderText =
                    "Утас";

                dgvStudents.Columns["email"].HeaderText =
                    "И-мэйл";

                dgvStudents.Columns["gender"].HeaderText =
                    "Хүйс";

                dgvStudents.Columns["course"].HeaderText =
                    "Мэргэжил";

                dgvStudents.ClearSelection();
                selectedId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Мэдээлэл авахад алдаа: " + ex.Message);
            }
        }

        // Оруулах мэдээллийг шалгах
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentCode.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show(
                    "Оюутны код болон овог нэрийг оруулна уу!");

                return false;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Хүйсээ сонгоно уу!");
                return false;
            }

            return true;
        }

        // SQL параметрүүд
        private void AddParameters(MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue(
                "@code", txtStudentCode.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@name", txtFullName.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@phone", txtPhone.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@email", txtEmail.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@gender", cmbGender.Text);

            cmd.Parameters.AddWithValue(
                "@course", txtCourse.Text.Trim());
        }

        // Оюутан бүртгэх
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO students
                        (student_code, full_name, phone,
                         email, gender, course)
                        VALUES
                        (@code, @name, @phone,
                         @email, @gender, @course)";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        AddParameters(cmd);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Оюутан амжилттай бүртгэгдлээ!");

                ClearFields();
                LoadStudents();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show(
                        "Энэ оюутны код бүртгэлтэй байна!");
                }
                else
                {
                    MessageBox.Show("MySQL алдаа: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        // Хүснэгтээс оюутан сонгох
        private void dgvStudents_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvStudents.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(
                row.Cells["id"].Value);

            txtStudentCode.Text = Convert.ToString(
                row.Cells["student_code"].Value);

            txtFullName.Text = Convert.ToString(
                row.Cells["full_name"].Value);

            txtPhone.Text = Convert.ToString(
                row.Cells["phone"].Value);

            txtEmail.Text = Convert.ToString(
                row.Cells["email"].Value);

            cmbGender.SelectedIndex =
                cmbGender.FindStringExact(
                    Convert.ToString(row.Cells["gender"].Value));

            txtCourse.Text = Convert.ToString(
                row.Cells["course"].Value);
        }

        // Оюутны мэдээлэл засах
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show(
                    "Засах оюутнаа хүснэгтээс сонгоно уу!");

                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE students SET
                        student_code = @code,
                        full_name = @name,
                        phone = @phone,
                        email = @email,
                        gender = @gender,
                        course = @course
                        WHERE id = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        AddParameters(cmd);

                        cmd.Parameters.AddWithValue(
                            "@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Мэдээлэл амжилттай шинэчлэгдлээ!");

                ClearFields();
                LoadStudents();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    MessageBox.Show("Оюутны код давхардсан байна!");
                else
                    MessageBox.Show("Алдаа: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        // Оюутан устгах
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show(
                    "Устгах оюутнаа сонгоно уу!");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Сонгосон оюутныг устгах уу?",
                "Баталгаажуулах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    string query =
                        "DELETE FROM students WHERE id = @id";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Оюутны мэдээлэл устгагдлаа!");

                ClearFields();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        // Оюутан хайх
        private void btnSearch_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadStudents(txtSearch.Text.Trim());
        }

        // Талбарууд цэвэрлэх
        private void ClearFields()
        {
            selectedId = 0;

            txtStudentCode.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCourse.Clear();

            cmbGender.SelectedIndex = -1;

            dgvStudents.ClearSelection();

            txtStudentCode.Focus();
        }

        // Цэвэрлэх товч
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtSearch.Clear();
            LoadStudents();
        }

        // Login цонх руу буцах
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Системээс гарах уу?",
                "Гарах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Designer-ийн хуучин event
        private void txtPhone_TextChanged(
            object sender, EventArgs e)
        {

        }

        private void label1_Click(
            object sender, EventArgs e)
        {

        }
    }
}
