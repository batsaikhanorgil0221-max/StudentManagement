
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagement
{
    partial class Form1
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
            lblTitle = new Label();
            lblCode = new Label();
            txtStudentCode = new TextBox();
            lblName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblCourse = new Label();
            txtCourse = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvStudents = new DataGridView();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(75, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(138, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ОЮУТНЫ БҮРТГЭЛ";
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Location = new Point(75, 86);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(93, 20);
            lblCode.TabIndex = 1;
            lblCode.Text = "Оюутны код";
            // 
            // txtStudentCode
            // 
            txtStudentCode.Location = new Point(75, 109);
            txtStudentCode.Name = "txtStudentCode";
            txtStudentCode.Size = new Size(125, 27);
            txtStudentCode.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(75, 139);
            lblName.Name = "lblName";
            lblName.Size = new Size(72, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Овог нэр";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(75, 162);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(125, 27);
            txtFullName.TabIndex = 4;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(75, 192);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(39, 20);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Утас";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(75, 215);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(125, 27);
            txtPhone.TabIndex = 6;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(75, 245);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(61, 20);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "И-мэйл";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(75, 268);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 8;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(75, 298);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(41, 20);
            lblGender.TabIndex = 9;
            lblGender.Text = "Хүйс";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(75, 321);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(151, 28);
            cmbGender.TabIndex = 10;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(75, 352);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(79, 20);
            lblCourse.TabIndex = 12;
            lblCourse.Text = "Мэргэжил";
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(75, 375);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(125, 27);
            txtCourse.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(75, 425);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Бүртгэх";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(189, 425);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Засах";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(75, 469);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(189, 469);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 17;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(389, 109);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(276, 27);
            txtSearch.TabIndex = 18;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(744, 109);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(61, 29);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "Хайх";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(389, 144);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(458, 319);
            dgvStudents.TabIndex = 20;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(571, 469);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 21;
            btnLogout.Text = "Гарах";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1082, 603);
            Controls.Add(btnLogout);
            Controls.Add(dgvStudents);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtCourse);
            Controls.Add(lblCourse);
            Controls.Add(cmbGender);
            Controls.Add(lblGender);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtFullName);
            Controls.Add(lblName);
            Controls.Add(txtStudentCode);
            Controls.Add(lblCode);
            Controls.Add(lblTitle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCode;
        private TextBox txtStudentCode;
        private Label lblName;
        private TextBox txtFullName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblCourse;
        private TextBox txtCourse;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvStudents;
        private Button btnLogout;
    }
}
