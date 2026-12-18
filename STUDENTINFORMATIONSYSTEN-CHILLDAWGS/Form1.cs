using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace STUDENTINFORMATIONSYSTEN_CHILLDAWGS
{
    public class Student
    {
        public string FullName { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public string YearLevel { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public string Sex { get; set; } = string.Empty;
    }

    public partial class Form1 : Form
    {
        private readonly BindingList<Student> _students = new BindingList<Student>();
        private int _selectedIndex = -1;

        public Form1()
        {
            InitializeComponent();

            
            if (comboBoxSex.Items.Count == 0)
            {
                comboBoxSex.Items.AddRange(new string[] { "Male", "Female", "Other" });
            }
            comboBoxSex.DropDownStyle = ComboBoxStyle.DropDownList;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = _students;

            dataGridView1.Columns["FullName"]!.HeaderText = "FULLNAME";
            dataGridView1.Columns["Course"]!.HeaderText = "COURSE";
            dataGridView1.Columns["YearLevel"]!.HeaderText = "YEARLEVEL";
            dataGridView1.Columns["StudentNumber"]!.HeaderText = "STUDENTNUMBER";
            dataGridView1.Columns["Sex"]!.HeaderText = "SEX";

            
            buttonAdd.Click += buttonAdd_Click;
            buttonUpdate.Click += buttonUpdate_Click;
            buttonRemove.Click += buttonRemove_Click;
            buttonClear.Click += buttonClear_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void buttonAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string studentNo = textBoxStudentNumber.Text.Trim();
            if (_students.Any(s => s.StudentNumber.Equals(studentNo, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A student with this Student Number already exists.", "Duplicate Entry",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _students.Add(new Student
            {
                FullName = textBoxFullName.Text.Trim(),
                Course = textBoxCourse.Text.Trim(),
                YearLevel = textBoxYearLevel.Text.Trim(),
                StudentNumber = studentNo,
                Sex = comboBoxSex.SelectedItem!.ToString()!
            });

            MessageBox.Show("Student created successfully!", "CREATE",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        
        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _students.Count) return;

            _selectedIndex = e.RowIndex;
            Student s = _students[e.RowIndex];

            textBoxFullName.Text = s.FullName;
            textBoxCourse.Text = s.Course;
            textBoxYearLevel.Text = s.YearLevel;
            textBoxStudentNumber.Text = s.StudentNumber;
            comboBoxSex.SelectedItem = s.Sex;
        }

        private void buttonUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedIndex < 0 || _selectedIndex >= _students.Count)
            {
                MessageBox.Show("Please select a student row to update.", "No Row Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            Student s = _students[_selectedIndex];
            s.FullName = textBoxFullName.Text.Trim();
            s.Course = textBoxCourse.Text.Trim();
            s.YearLevel = textBoxYearLevel.Text.Trim();
            s.StudentNumber = textBoxStudentNumber.Text.Trim();
            s.Sex = comboBoxSex.SelectedItem!.ToString()!;

            _students.ResetItem(_selectedIndex);

            MessageBox.Show("Student updated successfully!", "UPDATE",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        
        private void buttonRemove_Click(object? sender, EventArgs e)
        {
            if (_selectedIndex < 0 || _selectedIndex >= _students.Count)
            {
                MessageBox.Show("Please select a student row to delete.", "No Row Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete student '{_students[_selectedIndex].FullName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                _students.RemoveAt(_selectedIndex);
                ClearFields();
            }
        }

        
        private void buttonClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        
        private void ClearFields()
        {
            textBoxFullName.Clear();
            textBoxCourse.Clear();
            textBoxYearLevel.Clear();
            textBoxStudentNumber.Clear();
            comboBoxSex.SelectedIndex = -1;
            _selectedIndex = -1;
            dataGridView1.ClearSelection();
            textBoxFullName.Focus();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(textBoxFullName.Text) ||
                string.IsNullOrWhiteSpace(textBoxCourse.Text) ||
                string.IsNullOrWhiteSpace(textBoxYearLevel.Text) ||
                string.IsNullOrWhiteSpace(textBoxStudentNumber.Text) ||
                comboBoxSex.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}