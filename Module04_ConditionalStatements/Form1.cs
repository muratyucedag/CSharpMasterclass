using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module04_ConditionalStatements
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int exam1 = Convert.ToInt16(textBox1.Text);
            int exam2 = Convert.ToInt16(textBox2.Text);
            int exam3 = Convert.ToInt16(textBox3.Text);

            double avg = (exam1 + exam2 + exam3) / 3.0;
            label1.Text = "Ortalama: " + avg.ToString("F2");

            if (avg >= 85)
            {
                label2.Text = "Çok başarılı";
            }

            else if (avg >= 70)
            {
                label2.Text = "Başarılı";
            }

            else if (avg >= 50)
            {
                label2.Text = "Ortalama Başarı";
            }

            else if (avg >= 30)
            {
                label2.Text = "Zayıf";
            }
            else if (avg >= 0)
            {
                label2.Text = "Çok Zayıf";
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                label3.Text = "Checkbox 1 Seçili";
            }
            else
            {
                label3.Text = "Checkbox 1 Pasif Kaldı";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int total = 0;
            int breakfast = 0, spa = 0, transfer = 0;
            if (radioButton1.Checked == true)
            {
                breakfast = 350;
            }
            if (radioButton2.Checked == true)
            {
                transfer = 600;
            }
            if (radioButton3.Checked == true)
            {
                spa = 750;
            }

            total = breakfast + transfer + spa;
            label4.Text = total.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string city = textBox4.Text;

            switch (city)
            {
                case "istanbul": label5.Text = "Hava 6 Derece ve Yağmurlu"; break;
                case "adana": label5.Text = "Hava 15 Derece ve Açık"; break;
                case "bursa": label5.Text = "Hava 8 Derece ve Sisli"; break;
                case "ankara": label5.Text = "Hava 4 Derece ve Karlı"; break;
                case "trabzon": label5.Text = "Hava 10 Derece ve Sağanak"; break;
                default: label5.Text = "şehir bulunamadı"; break;
            }
        }
    }
}
