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
    public partial class FrmFastFoodLogin : Form
    {
        public FrmFastFoodLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cmbRole.Text == "Kasiyer")
            {
                if (txtUsername.Text == "aysegul" && txtPassword.Text == "1234")
                {
                    FrmFastFoodOrder frmFastFoodOrder = new FrmFastFoodOrder();
                    frmFastFoodOrder.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre");
                }
            }

            if (cmbRole.Text == "Müdür")
            {
                if (txtUsername.Text == "admin01" && txtPassword.Text == "123aA*")
                {
                    FrmFastFoodOrder frmFastFoodOrder = new FrmFastFoodOrder();
                    frmFastFoodOrder.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre");
                }
            }

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }
    }
}