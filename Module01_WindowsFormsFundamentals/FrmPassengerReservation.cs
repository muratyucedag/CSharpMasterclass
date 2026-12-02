using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module01_WindowsFormsFundamentals
{
    public partial class FrmPassengerReservation : Form
    {
        public FrmPassengerReservation()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("İşleminiz iptal edilmiştir", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCreateReservation_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Yolcu Adı: " + txtPassengerName.Text + " Yolcu Soyadı: " + txtPassengerSurname.Text + " TC Kimlik Numarası: " + mskPassengerTCIdentityNumber.Text + " Telefon: " + mskPassengerPhone.Text + " Açıklama: " + rchDescription.Text, "Yolcu Bilgileri", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

        }
    }
}
