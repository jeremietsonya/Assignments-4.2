using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Assignments_4._2
{
    public class TeacherForm : Form
    {
        private BindingList<Student> students = new BindingList<Student>();
        private DataGridView dgvStudents;
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtGpa;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnImport;
        private Button btnExport;
        private const string HighestFile = "highest_student.txt";

        public TeacherForm()
        {
            Text = "Teacher - Student Management";
            Width = 600;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;

            dgvStudents = new DataGridView { Left = 10, Top = 10, Width = 350, Height = 300, ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };

            var lblId = new Label { Text = "Student Id:", Left = 380, Top = 10, Width = 80 };
            txtId = new TextBox { Left = 380, Top = 30, Width = 180 };

            var lblName = new Label { Text = "Name:", Left = 380, Top = 65, Width = 80 };
            txtName = new TextBox { Left = 380, Top = 85, Width = 180 };

            var lblGpa = new Label { Text = "GPA:", Left = 380, Top = 120, Width = 80 };
            txtGpa = new TextBox { Left = 380, Top = 140, Width = 180 };

            btnAdd = new Button { Text = "Add Student", Left = 380, Top = 180, Width = 180 };
            btnAdd.Click += BtnAdd_Click;

            btnDelete = new Button { Text = "Delete Selected", Left = 380, Top = 220, Width = 180 };
            btnDelete.Click += BtnDelete_Click;

            btnImport = new Button { Text = "Import CSV...", Left = 380, Top = 260, Width = 180 };
            btnImport.Click += BtnImport_Click;

            btnExport = new Button { Text = "Export CSV...", Left = 380, Top = 300, Width = 180 };
            btnExport.Click += BtnExport_Click;

            Controls.Add(dgvStudents);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblGpa);
            Controls.Add(txtGpa);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnImport);
            Controls.Add(btnExport);

            Load += TeacherForm_Load;
            FormClosing += TeacherForm_FormClosing;
        }

        private void TeacherForm_Load(object? sender, EventArgs e)
        {
            // bind DataGridView
            dgvStudents.DataSource = students;
            RefreshStudentList();
        }

        private void TeacherForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Ensure highest student is saved when closing
            SaveHighestStudentToFile();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var id = txtId.Text.Trim();
            var name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter Student Id and Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtGpa.Text.Trim(), out var gpa) || gpa < 0 || gpa > 4.0)
            {
                MessageBox.Show("Please enter a valid GPA between 0.0 and 4.0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = students.FirstOrDefault(s => s.StudentId.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                MessageBox.Show("A student with the same Id already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var student = new Student { StudentId = id, Name = name, GPA = gpa };
            students.Add(student);
            SaveHighestStudentToFile();

            txtId.Clear();
            txtName.Clear();
            txtGpa.Clear();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvStudents.SelectedRows[0];
            if (row.DataBoundItem is Student toRemove)
            {
                var confirm = MessageBox.Show($"Delete student {toRemove.Name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    students.Remove(toRemove);
                    SaveHighestStudentToFile();
                }
            }
        }

        private void RefreshStudentList()
        {
            // ensure grid refresh
            dgvStudents.Refresh();
        }

        private void SaveHighestStudentToFile()
        {
            if (students.Count == 0)
            {
                // remove file if exists
                try { if (File.Exists(HighestFile)) File.Delete(HighestFile); } catch { }
                return;
            }

            var top = students.OrderByDescending(s => s.GPA).First();
            try
            {
                File.WriteAllText(HighestFile, $"Student Id: {top.StudentId}{Environment.NewLine}Name: {top.Name}{Environment.NewLine}GPA: {top.GPA:F2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to write highest student file: {ex.Message}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // JSON persistence removed per user request. Data is kept in-memory and can be imported/exported via CSV.

        private void BtnImport_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*" };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var lines = File.ReadAllLines(ofd.FileName);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    // expected: id,name,gpa
                    var parts = line.Split(',');
                    if (parts.Length < 3) continue;
                    var id = parts[0].Trim();
                    var name = parts[1].Trim();
                    if (!double.TryParse(parts[2].Trim(), out var gpa)) continue;
                    if (students.Any(s => s.StudentId.Equals(id, StringComparison.OrdinalIgnoreCase))) continue;
                    students.Add(new Student { StudentId = id, Name = name, GPA = gpa });
                }
                SaveHighestStudentToFile();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to import CSV: {ex.Message}", "Import Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*", FileName = "students.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                foreach (var s in students)
                {
                    sb.AppendLine($"{s.StudentId},{s.Name},{s.GPA:F2}");
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export CSV: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
