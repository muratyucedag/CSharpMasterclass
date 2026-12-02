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
    public partial class FrmFastFoodOrder : Form
    {
        public FrmFastFoodOrder()
        {
            InitializeComponent();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region Kategori_Seçimi

            if (cmbCategory.Text == "Burger")
            {
                cmbMenu.Items.Clear();
                cmbMenu.Items.Add("Classic Burger");
                cmbMenu.Items.Add("Cheese Burger");
                cmbMenu.Items.Add("Double Burger");
            }

            if (cmbCategory.Text == "Tavuk")
            {
                cmbMenu.Items.Clear();
                cmbMenu.Items.Add("Chicken Burger");
                cmbMenu.Items.Add("Crispy Chicken");
            }

            if (cmbCategory.Text == "Vejetaryen")
            {
                cmbMenu.Items.Clear();
                cmbMenu.Items.Add("Veggie Burger");
            }

            if (cmbCategory.Text == "Tümü")
            {
                cmbMenu.Items.Clear();
                cmbMenu.Items.Add("Classic Burger");
                cmbMenu.Items.Add("Cheese Burger");
                cmbMenu.Items.Add("Double Burger");
                cmbMenu.Items.Add("Chicken Burger");
                cmbMenu.Items.Add("Crispy Chicken");
                cmbMenu.Items.Add("Veggie Burger");
            }

            #endregion





        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            #region Değişkenler

            decimal classicBurgerPrice = 240;
            decimal cheeseBurgerPrice = 270;
            decimal doubleBurgerPrice = 330;
            decimal chickenBurgerPrice = 210;
            decimal crispyChickenPrice = 220;
            decimal veggieBurgerPrice = 230;

            decimal sizePrice = 0;
            decimal extraPrice = 0;
            decimal burgerPrice = 0;

            #endregion

            #region Burger_Seçimi

            if (cmbMenu.Text == "Classic Burger")
            {
                burgerPrice = classicBurgerPrice;
            }
            else if (cmbMenu.Text == "Cheese Burger")
            {
                burgerPrice = cheeseBurgerPrice;
            }
            else if (cmbMenu.Text == "Double Burger")
            {
                burgerPrice = doubleBurgerPrice;
            }
            else if (cmbMenu.Text == "Chicken Burger")
            {
                burgerPrice = chickenBurgerPrice;
            }
            else if (cmbMenu.Text == "Crispy Chicken")
            {
                burgerPrice = crispyChickenPrice;
            }
            else if (cmbMenu.Text == "Veggie Burger")
            {
                burgerPrice = veggieBurgerPrice;
            }
            else
            {
                MessageBox.Show("Lütfen bir hamburger seçiniz.");
                return;
            }

            #endregion

            #region Menü_Boyut_Seçimi

            string menuSize = cmbMenuSize.Text;

            switch (menuSize)
            {
                case "Küçük": sizePrice = 0; break;
                case "Orta": sizePrice = 30; break;
                case "Büyük": sizePrice = 50; break;
            }

            #endregion

            #region Ekstra_Seçimi

            if (chkExtraFries.Checked)
            {
                extraPrice += 45;
            }

            if (chkOnionRings.Checked)
            {
                extraPrice += 50;
            }

            if (chkExtraDrink.Checked)
            {
                extraPrice += 35;
            }

            if (chkDessert.Checked)
            {
                extraPrice += 65;
            }

            if (chkExtraSauce.Checked)
            {
                extraPrice += 15;
            }

            #endregion

            #region Teslimat

            decimal deliveryPrice = 0;
            decimal distance = nudDistance.Value;

            if (rdbDelivery.Checked)
            {
                if (distance <= 3)
                {
                    deliveryPrice = 30;
                }
                else if (distance <= 8)
                {
                    deliveryPrice = 60;
                }
                else
                {
                    MessageBox.Show("Teslimat bölgesi dışındasınız!");
                    return;
                }
            }

            else
            {
                deliveryPrice = 0;
            }

            lblDeliveryFee.Text = deliveryPrice.ToString("N2") + " TL";

            #endregion

            #region Sipariş_Saati

            int orderHour = Convert.ToInt32(nudOrderHour.Value);

            if (orderHour >= 10 && orderHour < 23)
            {
                lblOrderStatus.Text = "Restoran Açık";
                lblOrderStatus.ForeColor = Color.Green;
            }
            else
            {
                lblOrderStatus.Text = "Restoran Kapalı";
                lblOrderStatus.ForeColor = Color.Red;

                MessageBox.Show("Restoranımız 10.00 - 23.00 saatleri arasında hizmet vermektedir.");
                return;
            }

            #endregion

            #region Öncelikli_Hazırlık

            decimal priorityPrice = 0;

            if (chkPriority.Checked)
            {
                priorityPrice = 25;
            }

            #endregion

            #region Fatura_Talebi

            string invoiceStatus;

            if (chkInvoice.Checked)
            {
                invoiceStatus = "Fatura Talep Edildi";
            }
            else
            {
                invoiceStatus = "Fatura Talep Edilmedi";
            }

            #endregion

            #region Kampanya_Değişkenleri

            decimal studentDiscount = 0;
            decimal loyaltyDiscount = 0;
            decimal weekendDiscount = 0;

            decimal discountRate = 0;
            string campaignName = "Kampanya Yok";

            #endregion

            #region Öğrenci_İndirimi

            decimal customerAge = nudCustomerAge.Value;

            if (chkStudent.Checked && customerAge >= 18 && customerAge <= 26)
            {
                studentDiscount = 10;
            }

            #endregion

            #region Sadakat_Kartı_İndirimi

            if (chkLoyaltyCard.Checked)
            {
                switch (cmbLoyaltyLevel.Text)
                {
                    case "Standart": loyaltyDiscount = 5; break;
                    case "Silver": loyaltyDiscount = 10; break;
                    case "Gold": loyaltyDiscount = 15; break;
                }
            }

            #endregion

            #region Hafta_Sonu_Kampanyası

            if (chkWeekend.Checked && nudQuantity.Value >= 2)
            {
                weekendDiscount = 8;
            }

            #endregion

           


            #region Hesaplama

            decimal quantity = nudQuantity.Value;

            decimal totalMenuPrice = (burgerPrice + sizePrice) * quantity;

            decimal totalExtraPrice = extraPrice * quantity;

            decimal subTotal = totalMenuPrice + totalExtraPrice;

            decimal totalPrice = subTotal + deliveryPrice + priorityPrice;

            lblMenuPrice.Text = totalMenuPrice.ToString("N2") + " TL";
            lblExtrasPrice.Text = totalExtraPrice.ToString("N2") + " TL";
            lblSubtotal.Text = subTotal.ToString("N2") + " TL";
            lblDeliveryFee.Text = deliveryPrice.ToString("N2") + " TL";
            lblTotalPrice.Text = totalPrice.ToString("N2") + " TL";

            #endregion

            #region Ödeme_İşlemleri

            decimal change = 0;
            totalPrice = subTotal;

            if (rdbCash.Checked)
            {
                decimal paidAmount = Convert.ToDecimal(txtPaidAmount.Text);

                if (paidAmount >= totalPrice)
                {
                    change = paidAmount - totalPrice;

                    lblOrderStatus.Text = "Ödeme Başarılı";
                    lblOrderStatus.ForeColor = Color.Green;
                }
                else
                {
                    lblOrderStatus.Text = "Yetersiz Ödeme";
                    lblOrderStatus.ForeColor = Color.Red;
                }
            }

            else if (rdbCard.Checked || rdbMealCard.Checked)
            {
                change = 0;

                lblOrderStatus.Text = "Kartlı Ödeme Seçildi";
                lblOrderStatus.ForeColor = Color.Green;
            }

            lblChange.Text = change.ToString("N2") + " TL";
            lblTotalPrice.Text = totalPrice.ToString("N2") + " TL";

            #endregion


        }
        private void chkExtraFries_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbCash_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCash.Checked)
            {
                txtPaidAmount.Enabled = true;
            }
            else
            {
                txtPaidAmount.Enabled = false;
                txtPaidAmount.Text = "0";
            }
        }

        private void FrmFastFoodOrder_Load(object sender, EventArgs e)
        {
            txtPaidAmount.Enabled = false;
        }
    }
}
/*
 Classic Burger
Cheese Burger
Double Burger
Crispy Chicken
Veggie Burger
 */