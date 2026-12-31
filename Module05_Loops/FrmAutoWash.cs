using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module05_Loops
{
    public partial class FrmAutoWash : Form
    {
        public FrmAutoWash()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            lblCurrentStage.Text = "Yıkama Başlatıldı";
            timerWash.Start();
            timerElapsedTime.Start();

            double washPrice = 0;
            double extraPrice = 0;
            double totalPrice = 0;

            if (rdbBasic.Checked)
            {
                washPrice = 250;
            }

            if (rdbPremium.Checked)
            {
                washPrice = 400;
            }

            if (rdbDeluxe.Checked)
            {
                washPrice = 600;
            }

            if (chkInteriorCleaning.Checked)
            {
                extraPrice += 100;
            }

            if (chkTireShine.Checked)
            {
                extraPrice += 50;
            }

            if (chkMember.Checked)
            {
                extraPrice -= 30;
            }
            totalPrice = extraPrice + washPrice;
            lblWashPrice.Text = totalPrice.ToString("C2");

        }

        private void timerWash_Tick(object sender, EventArgs e)
        {
            if (prgPreWash.Value < 100)
            {
                prgPreWash.Value += 1;
                lblPreWashPercent.Text = "%" + prgPreWash.Value.ToString();
            }

            else if (prgFoam.Value < 100)
            {
                prgFoam.Value += 10;
                lblFoamPercent.Text = "%" + prgFoam.Value.ToString();
            }

            else if (prgBrush.Value < 100)
            {
                prgBrush.Value += 20;
                lblBrushPercent.Text = "%" + prgBrush.Value.ToString();
            }

            else if (prgRinse.Value < 100)
            {
                prgRinse.Value += 5;
                lblRinsePercent.Text = "%" + prgRinse.Value.ToString();
            }

            else if (prgPolish.Value < 100)
            {
                prgPolish.Value += 20;
                lblPolishPercent.Text = "%" + prgPolish.Value.ToString();
            }

            else if (prgDry.Value < 100)
            {
                prgDry.Value += 10;
                lblDryPercent.Text = "%" + prgDry.Value.ToString();
            }


            else
            {
                timerWash.Stop();
                timerElapsedTime.Stop();
            }

            int overallProgress;

            overallProgress = (prgPreWash.Value +
                               prgFoam.Value +
                               prgBrush.Value +
                               prgRinse.Value +
                               prgPolish.Value +
                               prgDry.Value) / 6;

            prgOverall.Value = overallProgress;
            lblOverallPercent.Text = "%" + overallProgress.ToString();
        }
        int second = 0;
        int minute = 0;
        private void timerElapsedTime_Tick(object sender, EventArgs e)
        {
            second++;

            if (second == 60)
            {
                minute++;
                second = 0;
            }

            lblElapsedTime.Text = minute.ToString("D2") + ":" + second.ToString("D2");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            timerElapsedTime.Stop();
            second = 0;
            minute = 0;
            lblElapsedTime.Text = "00:00";
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            timerWash.Stop();
            timerElapsedTime.Stop();
            lblCurrentStage.Text = "Yıkama Duraklatıldı";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerWash.Stop();
            timerElapsedTime.Stop();

            prgPreWash.Value = 0;
            prgFoam.Value = 0;
            prgBrush.Value = 0;
            prgRinse.Value = 0;
            prgPolish.Value = 0;
            prgDry.Value = 0;
            prgOverall.Value = 0;

            lblPreWashPercent.Text = "%0";
            lblFoamPercent.Text = "%0";
            lblBrushPercent.Text = "%0";
            lblRinsePercent.Text = "%0";
            lblPolishPercent.Text = "%0";
            lblDryPercent.Text = "%0";
            lblOverallPercent.Text = "%0";

            second = 0;
            minute = 0;

            lblElapsedTime.Text = "00:00";
            lblCurrentStage.Text = "Yıkama İptal Edildi";
        }
    }
}
