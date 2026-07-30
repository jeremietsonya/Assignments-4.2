using System;
using System.Windows.Forms;

namespace Assignments_4._2
{
    public class LoginForm : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        public LoginForm()
        {
            Text = "Teacher Login";
            Width = 300;
            Height = 180;
            StartPosition = FormStartPosition.CenterScreen;

            var lblUser = new Label { Text = "User Id:", Left = 10, Top = 20, Width = 80 };
            txtUser = new TextBox { Left = 100, Top = 20, Width = 160 };

            var lblPass = new Label { Text = "Password:", Left = 10, Top = 55, Width = 80 };
            txtPass = new TextBox { Left = 100, Top = 55, Width = 160, UseSystemPasswordChar = true };

            btnLogin = new Button { Text = "Login", Left = 100, Top = 95, Width = 80 };
            btnLogin.Click += BtnLogin_Click;

            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            var user = txtUser.Text.Trim();
            var pass = txtPass.Text;

            if (user == "Teacher" && pass == "Admin")
            {
                var teacherForm = new TeacherForm();
                teacherForm.FormClosed += (s, args) => this.Close();
                teacherForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid credentials. Use User Id = Teacher and Password = Admin.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
