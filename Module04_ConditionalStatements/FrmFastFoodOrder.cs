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
    public partial class FrmFastFoodOrder : Form
    {
        public FrmFastFoodOrder()
        {
            InitializeComponent();
        }

        private void FrmFastFoodOrder_Load(object sender, EventArgs e)
        {
            lblCashierName.Text = "Murat Yücedağ";
            lblCashierRole.Text = "Kasiyer";
        }

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.Text == "Klasik Hamburger")
            {
                picMenu.ImageLocation = "C:\\Users\\Murat\\Desktop\\burger1.jpg";
            }
            if (cmbMenu.Text == "Tavuk Burger")
            {
                picMenu.ImageLocation = "C:\\Users\\Murat\\Desktop\\burger2.jpg";
            }
            if (cmbMenu.Text == "Vejetaryen Burger")
            {
                picMenu.ImageLocation = "C:\\Users\\Murat\\Desktop\\burger3.jpg";
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double totalPrice = 0;
            double classicBurger = 250, chickenBurger = 220, vegetarianBurger = 200;
            double menuSize = 0;
            double menuPrice = 0;
            double menuTotal = 0;

            switch (cmbMenu.Text)
            {
                case "Klasik Hamburger": menuPrice = classicBurger; break;
                case "Tavuk Burger": menuPrice = chickenBurger; break;
                case "Vejetaryen Burger": menuPrice = vegetarianBurger; break;
            }

            if (rdbRegular.Checked)
            {
                menuSize = 0;
            }
            else if (rdbLarge.Checked)
            {
                menuSize = 40;
            }
            else if (rdbXLarge.Checked)
            {
                menuSize = 70;
            }

            menuTotal = menuPrice + menuSize;
            lblMenuTotal.Text = menuTotal.ToString("C2");

            double extraCheese = 25, extraFries = 35, extraDrink = 30;
            double extrasTotal = 0;

            if (chkCheese.Checked)
            {
                extrasTotal += extraCheese;
            }

            if (chkFries.Checked)
            {
                extrasTotal += extraFries;
            }

            if (chkDrink.Checked)
            {
                extrasTotal += extraDrink;
            }

            lblExtrasTotal.Text = extrasTotal.ToString("C2");

            double deliveryPrice = 50;

            if (cmbOrderType.Text == "Adrese Teslim")
            {
                lblDeliveryFee.Text = deliveryPrice.ToString("C2");
            }

            double subTotal = 0;
            subTotal = menuTotal + extrasTotal + deliveryPrice;
            lblSubtotal.Text = subTotal.ToString("C2");

        }
    }
}