using System;
using System.Windows.Forms;

namespace Module01_WindowsFormsFundamentals
{
    public partial class FrmFlightRegistiration : Form
    {
        public FrmFlightRegistiration()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtFlightCode.Text = "PC1246";
            txtGateNumber.Text = "A306";
        }
    }
}
//btn-txt-cmb-drp--> btnFlightCreate --> txtUsername --> txtSurname
//camelCase--> a...B..B...C
//btnList-->btnCreate-->btnRemove
//