using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module01_BasicControls
{
    public partial class FrmPassengerRegistration : Form
    {
        public FrmPassengerRegistration()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kayıt İşlemi Başarılı");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Yeni kayıt işlemi yakında eklenecektir","Yeni Kullanıcı Kaydı",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}
