using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module04_Loops
{
    public partial class FrmAutoWash : Form
    {
        public FrmAutoWash()
        {
            InitializeComponent();
        }

        private void cmbWashPackage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbWashPackage.Text == "Standart Yıkama")
            {
                nudWashPrice.Value = 300;
            }
            if (cmbWashPackage.Text == "Detaylı Yıkama")
            {
                nudWashPrice.Value = 400;
            }
            if (cmbWashPackage.Text == "Premium Yıkama")
            {
                nudWashPrice.Value = 500;
            }
        }

        private void FrmAutoWash_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dd MMMM yyyy - dddd");
            timerClock.Start();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "" || txtPlate.Text == "")
            {
                MessageBox.Show("Lütfen müşteri adı ve plaka bilgilerini giriniz.");
            }

            else
            {
                lblPlatePreview.Text = txtPlate.Text.ToUpper();

                btnStart.Enabled = true;

                MessageBox.Show("Araç bilgileri başarıyla kaydedildi.");
            }
        }

        int washedCarCount = 0;
        private void btnStart_Click(object sender, EventArgs e)
        {
            timerWash.Start();
            timerElapsedTime.Start();

        }

        private void timerWash_Tick(object sender, EventArgs e)
        {
            if (prgPreWash.Value < 100)
            {
                prgPreWash.Value += 1;
                lblPreWashPercent.Text = "%" + prgPreWash.Value;
                lblWashStatus.Text = "Ön Yıkama Yapılıyor";
            }

            else if (prgFoam.Value < 100)
            {
                prgFoam.Value += 2;
                lblFoamPercent.Text = "%" + prgFoam.Value;
                lblWashStatus.Text = "Köpükleme Yapılıyor";
            }

            else if (prgBrush.Value < 100)
            {
                prgBrush.Value += 5;
                lblBrushPercent.Text = "%" + prgBrush.Value;
                lblWashStatus.Text = "Fırçalama Yapılıyor";
            }

            else if (prgRinse.Value < 100)
            {
                prgRinse.Value += 10;
                lblRinsePercent.Text = "%" + prgRinse.Value;
                lblWashStatus.Text = "Durulama Yapılıyor";
            }

            else if (prgDry.Value < 100)
            {
                prgDry.Value += 20;
                lblDryPercent.Text = "%" + prgDry.Value;
                lblWashStatus.Text = "Kurutma Yapılıyor";
            }

            else
            {
                timerWash.Stop();

                MessageBox.Show("Araç yıkama işlemi tamamlandı.");
                washedCarCount++;
                lblWashedCount.Text = washedCarCount.ToString();
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (btnStop.Text == "Durdur")
            {
                timerWash.Stop();
                btnStop.Text = "Devam Et";
            }
            else if (btnStop.Text == "Devam Et")
            {
                timerWash.Start();
                btnStop.Text = "Durdur";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            timerWash.Stop();
            prgDry.Value = 0;
            prgBrush.Value = 0;
            prgFoam.Value = 0;
            prgOverall.Value = 0;
            prgRinse.Value = 0;
            prgPreWash.Value = 0;
        }
        int minute = 0;
        int second = 0;
        private void timerElapsedTime_Tick(object sender, EventArgs e)
        {
            second++;

            if (second == 60)
            {
                minute++;
                second = 0;
            }

            lblElapsed.Text = minute.ToString("D2") + ":" + second.ToString("D2");
        }
    }
}
/*
 Standart Yıkama
Detaylı Yıkama
Premium Yıkama
 */