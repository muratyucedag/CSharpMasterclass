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
    public partial class FrmDesicionStructuresDemo : Form
    {
        public FrmDesicionStructuresDemo()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sayi = int.Parse(textBox1.Text);
            if (sayi > 0)
            {
                label1.Text = "Pozitif Sayı";
            }
            else
            {
                label1.Text = "Negatif Sayı";
            }
        }
    }
}
//if the weather is rainy--> you take umbrella.