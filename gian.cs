using System;
using System.Windows.Forms;

namespace GradeCalculatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            {
                try
                {
                     quiz1 = Convert.ToDouble(txtQuiz1.Text);
                    double quiz2 = Convert.ToDouble(txtQuiz2.Text);
                    double quiz3 = Convert.ToDouble(txtQuiz3.Text);

                    double average = (quiz1 + quiz2 + quiz3) / 3;

                    string grade;
                    if (average >= 90) grade = "A";
                    else if (average >= 80) grade = "B";
                    else if (average >= 70) grade = "C";
                    else if (average >= 60) grade = "D";
                    else grade = "F";

                    MessageBox.Show("Average: {average:F2}\nGrade: {grade}", "Results");
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter valid numeric scores.", "Input Error");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred: {ex.Message}", "Error");
                }
            }
        }
    }
}