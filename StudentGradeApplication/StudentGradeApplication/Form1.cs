using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialization code here
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        { 
            string name = txtName.Text.Trim();
            double[] grades = new double[5];
            TextBox[] gradeBoxes = { txtEnglish, txtMath, txtScience, txtFilipino, txtHistory };

            // Validation
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter the student's name.");
                return;
            }
            for (int i = 0; i < gradeBoxes.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(gradeBoxes[i].Text) || !double.TryParse(gradeBoxes[i].Text, out grades[i]) || grades[i] < 0 || grades[i] > 100)
                {
                    MessageBox.Show($"Please enter a valid grade (0-100) for {gradeBoxes[i].Name.Replace("txt", "")}.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            double average = Math.Round(grades.Average(), 2);
            string result = average >= 75.00 
                ? $"The student passed.\nThe general average of {name} is {average:F2}."
                : $"The student failed.\nThe general average of {name} is {average:F2}.";

            lblResult.Text = result;
        }
    }
}
