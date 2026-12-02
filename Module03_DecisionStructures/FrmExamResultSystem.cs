using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module03_DecisionStructures
{
    public partial class FrmExamResultSystem : Form
    {
        public FrmExamResultSystem()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int exam1, exam2, exam3;
            string studentName;
            int average;

            exam1 = int.Parse(txtExam1.Text);
            exam2 = int.Parse(txtExam2.Text);
            exam3 = int.Parse(txtFinalExam.Text);

            studentName = txtStudentName.Text;

            average = (exam1 + exam2 + exam3) / 3;
            lblAverage.Text = average.ToString();

            //if (average >= 50)
            //{
            //    lblStatus.Text = "Geçti";
            //}
            //else
            //{
            //    lblStatus.Text = "Kaldı";
            //}

            if (average >= 90)
            {
                lblLetterGrade.Text = "AA";
                lblStatus.Text = "Geçti";
            }
            else if (average >= 85)
            {
                lblLetterGrade.Text = "BA";
                lblStatus.Text = "Geçti";
            }

            else if (average >= 75)
            {
                lblLetterGrade.Text = "BB";
                lblStatus.Text = "Geçti";
            }

            else if (average >= 60)
            {
                lblLetterGrade.Text = "CB";
                lblStatus.Text = "Geçti";
            }

            else if (average >= 55)
            {
                lblLetterGrade.Text = "CC";
                lblStatus.Text = "Geçti";
            }

            else if (average >= 52)
            {
                lblLetterGrade.Text = "DC";
                lblStatus.Text = "Geçti";
            }

            else if (average >= 50)
            {
                lblLetterGrade.Text = "DD";
                lblStatus.Text = "Geçti";
            }
            else
            {
                lblLetterGrade.Text = "FF";
                lblStatus.Text = "Kaldı";
            }
        }

        private void btnShowSummary_Click(object sender, EventArgs e)
        {
            int gun = int.Parse(txtFinalExam.Text);

            switch (gun)
            {
                case 1: lblStatus.Text = "Pazartesi";break;
                case 2: lblStatus.Text = "Salı";break;
                case 3: lblStatus.Text = "Çarşamba";break;
                case 4: lblStatus.Text = "Perşembe";break;
                case 5: lblStatus.Text = "Cuma";break;
                case 6: lblStatus.Text = "Cumartesi";break;
                case 7: lblStatus.Text = "Pazar";break;
                default: lblStatus.Text = "Hatalı Gün Girişi";break;
            }
        }
    }
}
