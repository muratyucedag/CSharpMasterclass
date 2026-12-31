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
    public partial class FrmCarRental : Form
    {
        public FrmCarRental()
        {
            InitializeComponent();
        }

        string customerType;
        private void btnShowSummary_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text;
            string phone = mskPhoneNumber.Text;
            string reservationNumber = txtReservationNumber.Text;

            string brand = cmbBrand.Text;
            string model = cmbModel.Text;
            string plateNumber = mskPlate.Text;
            string fuelType = cmbFuelType.Text;

            char segment = Convert.ToChar(txtSegment.Text);
            int modelYear = Convert.ToInt16(txtModelYear.Text);
            byte seatCount = Convert.ToByte(txtSeatCount.Text);

            string rentalDate = dtpRentalDate.Text;
            string returnDate = dtpReturnDate.Text;
            int rentalDays = Convert.ToInt16(txtRentalDays.Text);
            double dailyPrice = Convert.ToDouble(txtDailyPrice.Text);
            double dailyInsurance = Convert.ToDouble(txtDailyInsurance.Text);
            byte discountRate = Convert.ToByte(txtDiscountRate.Text);

            MessageBox.Show("***** Müşteri Bilgileri ***** \n\n"
                            + "Müşteri Adı: " + customerName + "\n"
                            + "Telefon: " + phone + "\n"
                            + "Rezervasyon Numarası: " + reservationNumber + "\n"
                            + "Müşteri Türü: " + customerType + "\n\n"

                            + "***** Araç Bilgileri *****" + "\n\n"
                            + "Marka: " + brand + " Model: " + model + "Yakıt: " + fuelType + "\n"
                            + "Plaka: " + plateNumber + "\n\n"
                            + "Segment: " + segment + "\n"
                            + "Model Yılı: " + modelYear + "\n"
                            + "Koltuk Sayısı: " + seatCount + "\n"

                            + "***** Kiralama Bilgileri *****" + "\n\n"
                            + "Alış Tarihi: " + rentalDate + "\n"
                            + "İade Tarihi: " + returnDate + "\n"
                            + "Kiralama Süresi (Gün): " + rentalDays + "\n"
                            + "Günlük Kiralama Bedeli: " + dailyPrice + "\n"
                            + "Sigorta Tutarı: " + dailyInsurance + "\n"
                            + "İndirim Oranı: " + discountRate + "\n"


                            , "Nova Drive Araç Kiralama Sistemi");
        }

        private void rdbIndividual_CheckedChanged(object sender, EventArgs e)
        {
            customerType = "Bireysel";
        }

        private void rdbCorporate_CheckedChanged(object sender, EventArgs e)
        {
            customerType = "Kurumsal";
        }

        private void chkPaymentCompleted_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkVehicleReturned_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomerName.Clear();
            txtDailyInsurance.Clear();
            txtDiscountRate.Clear();
            txtEndMileage.Clear();
            txtFuelConsumption.Clear();
            txtFuelLevel.Clear();
            txtFuelPrice.Clear();
            txtModelYear.Clear();
            txtRentalDays.Clear();
            txtReservationNumber.Clear();
            txtSeatCount.Clear();
            txtSegment.Clear();
            txtStartMileage.Clear();
            mskPhoneNumber.Clear();
            mskPlate.Clear();
            cmbBrand.Text = "";
            cmbFuelType.Text = "";
            cmbModel.Text = "";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double rentalTotal;
            double dailyPrice, rentalDays;
            double dailyInsurancePrice;
            double totalInsurancePrice;
            double subTotal;
            double discountRate;
            double discountAmount;
            double discountedTotal;
            double taxAmount;
            double grandTotal;

            dailyPrice = Convert.ToDouble(txtDailyPrice.Text);
            rentalDays = Convert.ToDouble(txtRentalDays.Text);
            dailyInsurancePrice = Convert.ToDouble(txtDailyInsurance.Text);
            discountRate = Convert.ToDouble(txtDiscountRate.Text);

            rentalTotal = dailyPrice * rentalDays;
            lblRentalTotal.Text = rentalTotal.ToString("C2");

            totalInsurancePrice = dailyInsurancePrice * rentalDays;
            lblInsuranceTotal.Text = totalInsurancePrice.ToString("C2");

            subTotal = rentalTotal + totalInsurancePrice;
            lblSubtotal.Text = subTotal.ToString("C2");

            discountAmount = subTotal / 100 * discountRate;
            lblDiscountAmount.Text = discountAmount.ToString("C2");

            discountedTotal = subTotal - discountAmount;
            lblDiscountedTotal.Text = discountedTotal.ToString("C2");

            taxAmount = discountedTotal / 100 * 20;
            lblTaxAmount.Text = taxAmount.ToString("C2");

            grandTotal = discountedTotal + taxAmount;
            lblGrandTotal.Text = grandTotal.ToString("C2");
        }
    }
}
//300-%20==>60