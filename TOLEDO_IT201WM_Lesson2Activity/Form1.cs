using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace TOLEDO_IT201WM_Lesson2Activity
{
    public partial class Form1 : Form
    {
        private List<Student> _students = new List<Student>();

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                this.programs.Items.Clear();
                string[] programs = new string[] {
                    "Select...",
                    "BS Civil Engineering",
                    "BS Mechanical Engineering",
                    "BS Electrical Engineering",
                    "BS Electronics Engineering",
                    "BS Computer Engineering",
                    "BS Industrial Engineering",
                    "BS Computer Science",
                    "BS Information Technology"
                };
                this.programs.Items.AddRange(programs);
                this.programs.SelectedIndex = 0;
            }
            catch { }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif|All files|*.*";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var img = Image.FromFile(ofd.FileName);
                        pictureBox1.Image = img;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            btnBrowse_Click(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(courseCode.Text))
            {
                dataGridView1.Rows.Add(new object[] {
                    courseCode.Text,
                    courseDesc.Text,
                    unitLecture.Text,
                    unitLab.Text,
                    creditUnits.Text,
                    time1.Text,
                    day1.Text
                });

                courseNumber.Clear();
                courseCode.Clear();
                courseDesc.Clear();
                unitLecture.Clear();
                unitLab.Clear();
                creditUnits.Clear();
                time1.Clear();
                day1.Clear();

                return;
            }

            try
            {
                display_totalTuitionFee.Text = totalTuitionFee.Text;
                display_totalMiscellanousFee.Text = totalMiscellanousFee.Text;
                display_totalNumberOfUnits.Text = totalNumberOfUnits.Text;
                display_totalTuitionAndFee.Text = totalTuitionAndFee.Text;
                display_ciscoLabFee.Text = ciscoLabFee.Text;
                display_examBooklet.Text = examBookletFee.Text;
                display_computerLabFee.Text = laboratoryFee.Text;

                decimal comp = 0m, cisco = 0m, exam = 0m;
                Decimal.TryParse(laboratoryFee.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out comp);
                Decimal.TryParse(ciscoLabFee.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out cisco);
                Decimal.TryParse(examBookletFee.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out exam);
                var totalOther = comp + cisco + exam;
                display_totalOtherSchoolFees.Text = totalOther.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

                MessageBox.Show("Values transferred to display fields.", "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to transfer values: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            studentName.Clear();
            programs.SelectedIndex = 0;
            studentNumber.Clear();
            year.Clear();
            dateEnrolled.Value = DateTime.Today;
            scholar.Clear();
            courseNumber.Clear();
            pictureBox1.Image = null;

            courseCode.Clear();
            courseDesc.Clear();
            unitLecture.Clear();
            unitLab.Clear();
            time1.Clear();
            day1.Clear();
        }

        private class Student
        {
            public string Name { get; set; }
            public string Program { get; set; }
            public string StudentNumber { get; set; }
            public string YearLevel { get; set; }
            public DateTime DateEnrolled { get; set; }
            public string Scholar { get; set; }
            public List<Course> Courses { get; } = new List<Course>();
        }

        private class Course
        {
            public string Code { get; set; }
            public string Desc { get; set; }
            public string UnitLec { get; set; }
            public string UnitLab { get; set; }
            public string CreditUnits { get; set; }
            public string Time { get; set; }
            public string Day { get; set; }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
