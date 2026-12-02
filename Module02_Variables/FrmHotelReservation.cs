using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module02_Variables
{
    public partial class FrmHotelReservation : Form
    {
        public FrmHotelReservation()
        {
            InitializeComponent();
        }

        string gender;
        private void btnPrint_Click(object sender, EventArgs e)
        {
            #region Guest_Information

            string name, surname, idNumber, phone, email, guestType, registerCode;

            name = txtName.Text;
            surname = txtSurname.Text;
            idNumber = mskIdentityNumber.Text;
            phone = mskPhone.Text;
            email = txtEmail.Text;
            guestType = cmbGuestType.Text;
            registerCode = txtRegisterCode.Text;

            #endregion

            #region Room_Information

            string roomType;
            char roomBlock;
            int roomNumber, dayNightCount, guestCount;
            string checkInDate, checkOutDate;
            roomType = cmbRoomType.Text;
            roomBlock = Convert.ToChar(mskRoomBlock.Text);
            roomNumber = Convert.ToInt32(mskRoomNumber.Text);
            dayNightCount = int.Parse(nudDayNightCount.Value.ToString());
            guestCount = int.Parse(nudGuestCount.Value.ToString());
            checkInDate = dtpCheckInDate.Text;
            checkOutDate = dtpCheckOutDate.Text;

            #endregion

            #region Messagebox_ReservationDetail

            string summary = "GRAND HORIZON HOTEL\n";
            summary += "★ ★ ★ ★ ★\n";
            summary += "══════════════════════════════\n";
            summary += "REZERVASYON ÖZETİ\n";
            summary += "══════════════════════════════\n\n";

            summary += "MİSAFİR BİLGİLERİ\n";
            summary += "──────────────────────────────\n";
            summary += "Misafir Adı Soyadı: " + name + " " + surname + "\n";
            summary += "TC Kimlik No: " + idNumber + "\n";
            summary += "Telefon: " + phone + "\n";
            summary += "Email Adresi: " + email + "\n";
            summary += "Cinsiyet: " + gender + "\n";
            summary += "Misafir Türü: " + guestType + "\n";
            summary += "Kayıt Kodu: " + registerCode + "\n";

            summary += "KONAKLAMA BİLGİLERİ\n";
            summary += "──────────────────────────────\n";
            summary += "Oda Tipi: " + roomType + "\n";
            summary += "Oda Numarası: " + roomNumber + "\n";
            summary += "Oda Bloğu: " + roomBlock + "\n";
            summary += "Konaklama Süresi: " + dayNightCount + " Gece \n";
            summary += "Misafir Sayısı: " + guestCount + "\n";
            summary += "Giriş Tarihi: " + checkInDate + "\n";
            summary += "Çıkış Tarihi: " + checkOutDate + "\n\n";


            MessageBox.Show(summary, "Grand Horizon Hotel | Rezervasyon Özeti", MessageBoxButtons.OK, MessageBoxIcon.Information);

            #endregion


        }

        private void FrmHotelReservation_Load(object sender, EventArgs e)
        {
            txtPerPriceNight.Text = "1500";
            txtPerPriceNight.Enabled = false;
        }

        private void rdbMale_CheckedChanged(object sender, EventArgs e)
        {
            gender = "Erkek";
        }

        private void rdbFemale_CheckedChanged(object sender, EventArgs e)
        {
            gender = "Kadın";
        }

        private void nudDayNightCount_ValueChanged(object sender, EventArgs e)
        {
            decimal nightCount = nudDayNightCount.Value;
            decimal price = 1500;
            decimal totalPrice = nightCount * price;
            txtPerPriceNight.Text = totalPrice.ToString();
        }
        //3000 TL
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal roomPrice = Convert.ToDecimal(txtPerPriceNight.Text);
            decimal discountRate = Convert.ToDecimal(txtDiscountRate.Text);
            decimal taxRate = Convert.ToDecimal(txtTaxRate.Text);

            decimal discountAmount = roomPrice * discountRate / 100;
            decimal discountedPrice = roomPrice - discountAmount;

            decimal taxAmount = discountedPrice * taxRate / 100;
            decimal totalPrice = discountedPrice + taxAmount;

            decimal subTotal = roomPrice + 750;

            lblRoomPrice.Text = Convert.ToDecimal(txtPerPriceNight.Text).ToString("N2") + " TL";
            lblExtraServicePrice.Text = "750.00 ₺";
            lblSubTotalPrice.Text = subTotal.ToString("N2") + " TL";
            lblDiscountPrice.Text = discountedPrice.ToString("N2") + " TL";
            lblTaxPrice.Text = taxAmount.ToString("N2") + " TL";

            //lblTotalPrice.Text = totalPrice + " ₺";

            // lblDiscountAmount.Text = discountAmount.ToString("N2") + " TL";
            //  lblTaxAmount.Text = taxAmount.ToString("N2") + " TL";
            lblTotalPrice.Text = totalPrice.ToString("N2") + " TL";
        }
    }
}
/*
 string summary = "GRAND HORIZON HOTEL\n";
summary += "★ ★ ★ ★ ★\n";
summary += "══════════════════════════════\n";
summary += "REZERVASYON ÖZETİ\n";
summary += "══════════════════════════════\n\n";

summary += "MİSAFİR BİLGİLERİ\n";
summary += "──────────────────────────────\n";
summary += "Misafir Adı Soyadı: Ahmet Yılmaz\n";
summary += "Misafir Tipi: Bireysel\n";
summary += "Üyelik Kodu: A\n\n";

summary += "KONAKLAMA BİLGİLERİ\n";
summary += "──────────────────────────────\n";
summary += "Oda Tipi: Deluxe\n";
summary += "Oda Numarası: 204\n";
summary += "Oda Bloğu: B\n";
summary += "Konaklama Süresi: 4 Gece\n";
summary += "Misafir Sayısı: 2\n\n";

summary += "ÖDEME BİLGİLERİ\n";
summary += "──────────────────────────────\n";
summary += "Oda Ücreti: 6.000 TL\n";
summary += "Ek Hizmetler: 1.250 TL\n";
summary += "Ara Toplam: 7.250 TL\n";
summary += "İndirim Tutarı: 725 TL\n";
summary += "KDV Tutarı: 652,50 TL\n\n";

summary += "══════════════════════════════\n";
summary += "TOPLAM TUTAR: 7.177,50 TL\n";
summary += "══════════════════════════════\n\n";

summary += "Bizi tercih ettiğiniz için teşekkür ederiz.";

MessageBox.Show(summary,
    "Grand Horizon Hotel | Rezervasyon Özeti",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
 */