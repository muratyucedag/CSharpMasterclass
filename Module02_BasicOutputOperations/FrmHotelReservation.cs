using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module02_BasicOutputOperations
{
    public partial class FrmHotelReservation : Form
    {
        public FrmHotelReservation()
        {
            InitializeComponent();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            lblResultGuestName.Text = txtGuestName.Text;
            lblResultRoomType.Text = cmbRoomType.Text;
            lblResultCheckIn.Text = dtpCheckIn.Text;
            lblResultCheckOut.Text = dtpCheckOut.Text;
            lblResultNightCount.Text = txtNightCount.Text;
            lblResultGuestCount.Text = txtGuestCount.Text;
            lblResultNightPrice.Text = "4000.00 ₺";
            lblResultSubtotal.Text = "1000.00 ₺";
            lblResultDiscount.Text = "500.00 ₺";
            lblResultTax.Text = "900.00 ₺";
            txtDiscountRate.Text = "10 %";
            lblTotal.Text = "4500.00 ₺";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sayın " + txtGuestName.Text + " " + dtpCheckIn.Text + "-" + dtpCheckOut.Text + " Tarihli rezervasyon kaydınız başarıyla oluşturulmuştur.", "Kayıt İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDiscountRate.Text = "";
            txtEmail.Text = "";
            txtGuestCount.Text = "";
            txtGuestName.Text = "";
            txtNightCount.Text = "";
            mskIdentityNumber.Text = "";
            mskPhoneNumber.Text = "";
            cmbRoomType.Text = "";
            cmbRoomView.Text = "";
            chkBreakfast.Checked = false;
            chkLateCheckout.Checked = false;
            chkSpa.Checked = false;
            chkTransfer.Checked = false;
            rdbDoubleBed.Checked = false;
            rdbFemale.Checked = false;
            rdbMale.Checked = false;
            rdbSingleBed.Checked = false;
            rtbNotes.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
