using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module03_Variables
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte sayi1 = 25;
            byte sayi2 = 255;
            byte sonuc = Convert.ToByte(sayi1 + sayi2);
            label1.Text = sonuc.ToString();
        }


        int number = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            number += 3;
            label5.Text = number.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            number -= 8;
            label5.Text = number.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            number *= 5;
            label5.Text = number.ToString();
        }
    }
}
