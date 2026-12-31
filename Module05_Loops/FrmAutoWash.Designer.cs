using System.Drawing;
using System.Windows.Forms;

namespace Module05_Loops
{
    partial class FrmAutoWash
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblStationTitle = new System.Windows.Forms.Label();
            this.lblStationStatus = new System.Windows.Forms.Label();
            this.lblHeaderDate = new System.Windows.Forms.Label();
            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.mskPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.lblVehicleModel = new System.Windows.Forms.Label();
            this.txtVehicleModel = new System.Windows.Forms.TextBox();
            this.lblEntryDate = new System.Windows.Forms.Label();
            this.dtpEntryDate = new System.Windows.Forms.DateTimePicker();
            this.grpPackages = new System.Windows.Forms.GroupBox();
            this.rdbBasic = new System.Windows.Forms.RadioButton();
            this.lblBasicDetail = new System.Windows.Forms.Label();
            this.rdbPremium = new System.Windows.Forms.RadioButton();
            this.lblPremiumDetail = new System.Windows.Forms.Label();
            this.rdbDeluxe = new System.Windows.Forms.RadioButton();
            this.lblDeluxeDetail = new System.Windows.Forms.Label();
            this.chkInteriorCleaning = new System.Windows.Forms.CheckBox();
            this.chkTireShine = new System.Windows.Forms.CheckBox();
            this.chkMember = new System.Windows.Forms.CheckBox();
            this.pnlPrice = new System.Windows.Forms.Panel();
            this.lblWashPriceTitle = new System.Windows.Forms.Label();
            this.lblWashPrice = new System.Windows.Forms.Label();
            this.grpDaily = new System.Windows.Forms.GroupBox();
            this.lblDailyCountTitle = new System.Windows.Forms.Label();
            this.lblDailyCount = new System.Windows.Forms.Label();
            this.lblDailyRevenueTitle = new System.Windows.Forms.Label();
            this.lblDailyRevenue = new System.Windows.Forms.Label();
            this.lblDailyWaterTitle = new System.Windows.Forms.Label();
            this.lblDailyWater = new System.Windows.Forms.Label();
            this.grpWashProcess = new System.Windows.Forms.GroupBox();
            this.pnlProcessState = new System.Windows.Forms.Panel();
            this.lblCurrentStageTitle = new System.Windows.Forms.Label();
            this.lblCurrentStage = new System.Windows.Forms.Label();
            this.lblElapsedTimeTitle = new System.Windows.Forms.Label();
            this.lblElapsedTime = new System.Windows.Forms.Label();
            this.lblRemainingTimeTitle = new System.Windows.Forms.Label();
            this.lblRemainingTime = new System.Windows.Forms.Label();
            this.lblPreWashTitle = new System.Windows.Forms.Label();
            this.prgPreWash = new System.Windows.Forms.ProgressBar();
            this.lblPreWashPercent = new System.Windows.Forms.Label();
            this.lblFoamTitle = new System.Windows.Forms.Label();
            this.prgFoam = new System.Windows.Forms.ProgressBar();
            this.lblFoamPercent = new System.Windows.Forms.Label();
            this.lblBrushTitle = new System.Windows.Forms.Label();
            this.prgBrush = new System.Windows.Forms.ProgressBar();
            this.lblBrushPercent = new System.Windows.Forms.Label();
            this.lblRinseTitle = new System.Windows.Forms.Label();
            this.prgRinse = new System.Windows.Forms.ProgressBar();
            this.lblRinsePercent = new System.Windows.Forms.Label();
            this.lblPolishTitle = new System.Windows.Forms.Label();
            this.prgPolish = new System.Windows.Forms.ProgressBar();
            this.lblPolishPercent = new System.Windows.Forms.Label();
            this.lblDryTitle = new System.Windows.Forms.Label();
            this.prgDry = new System.Windows.Forms.ProgressBar();
            this.lblDryPercent = new System.Windows.Forms.Label();
            this.pnlOverall = new System.Windows.Forms.Panel();
            this.lblOverallTitle = new System.Windows.Forms.Label();
            this.lblOverallPercent = new System.Windows.Forms.Label();
            this.prgOverall = new System.Windows.Forms.ProgressBar();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpProcessLog = new System.Windows.Forms.GroupBox();
            this.lstProcessLog = new System.Windows.Forms.ListBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpBatch = new System.Windows.Forms.GroupBox();
            this.lblBatchCountTitle = new System.Windows.Forms.Label();
            this.nudBatchCount = new System.Windows.Forms.NumericUpDown();
            this.btnCalculateBatch = new System.Windows.Forms.Button();
            this.lblBatchRevenueTitle = new System.Windows.Forms.Label();
            this.lblBatchRevenue = new System.Windows.Forms.Label();
            this.lstBatchReport = new System.Windows.Forms.ListBox();
            this.grpResources = new System.Windows.Forms.GroupBox();
            this.lblWaterStock = new System.Windows.Forms.Label();
            this.txtWaterStock = new System.Windows.Forms.TextBox();
            this.lblDetergentStock = new System.Windows.Forms.Label();
            this.txtDetergentStock = new System.Windows.Forms.TextBox();
            this.btnCalculateCapacity = new System.Windows.Forms.Button();
            this.lblCapacityTitle = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblRemainingWaterTitle = new System.Windows.Forms.Label();
            this.lblRemainingWater = new System.Windows.Forms.Label();
            this.lblRemainingDetergentTitle = new System.Windows.Forms.Label();
            this.lblRemainingDetergent = new System.Windows.Forms.Label();
            this.grpQuality = new System.Windows.Forms.GroupBox();
            this.lblInitialQuality = new System.Windows.Forms.Label();
            this.nudInitialQuality = new System.Windows.Forms.NumericUpDown();
            this.lblTargetQuality = new System.Windows.Forms.Label();
            this.nudTargetQuality = new System.Windows.Forms.NumericUpDown();
            this.lblQualityIncrement = new System.Windows.Forms.Label();
            this.nudQualityIncrement = new System.Windows.Forms.NumericUpDown();
            this.btnQualityTest = new System.Windows.Forms.Button();
            this.lblQualityTestCountTitle = new System.Windows.Forms.Label();
            this.lblQualityTestCount = new System.Windows.Forms.Label();
            this.lblFinalQualityTitle = new System.Windows.Forms.Label();
            this.lblFinalQuality = new System.Windows.Forms.Label();
            this.timerWash = new System.Windows.Forms.Timer(this.components);
            this.timerElapsedTime = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpCustomer.SuspendLayout();
            this.grpPackages.SuspendLayout();
            this.pnlPrice.SuspendLayout();
            this.grpDaily.SuspendLayout();
            this.grpWashProcess.SuspendLayout();
            this.pnlProcessState.SuspendLayout();
            this.pnlOverall.SuspendLayout();
            this.grpProcessLog.SuspendLayout();
            this.grpBatch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBatchCount)).BeginInit();
            this.grpResources.SuspendLayout();
            this.grpQuality.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInitialQuality)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetQuality)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQualityIncrement)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.pnlHeader.Controls.Add(this.pnlAccent);
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblStationTitle);
            this.pnlHeader.Controls.Add(this.lblStationStatus);
            this.pnlHeader.Controls.Add(this.lblHeaderDate);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2120, 108);
            this.pnlHeader.TabIndex = 0;
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.pnlAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(16, 108);
            this.pnlAccent.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(40, 4);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(900, 60);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "AquaDrive";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(221)))), ((int)(((byte)(239)))));
            this.lblSubtitle.Location = new System.Drawing.Point(44, 64);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1260, 38);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Otomatik Araç Yıkama ve İşlem Takip Sistemi";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStationTitle
            // 
            this.lblStationTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(221)))), ((int)(((byte)(239)))));
            this.lblStationTitle.Location = new System.Drawing.Point(1408, 10);
            this.lblStationTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStationTitle.Name = "lblStationTitle";
            this.lblStationTitle.Size = new System.Drawing.Size(360, 48);
            this.lblStationTitle.TabIndex = 3;
            this.lblStationTitle.Text = "Yıkama istasyonu";
            this.lblStationTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStationStatus
            // 
            this.lblStationStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStationStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(224)))), ((int)(((byte)(182)))));
            this.lblStationStatus.Location = new System.Drawing.Point(1788, 10);
            this.lblStationStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStationStatus.Name = "lblStationStatus";
            this.lblStationStatus.Size = new System.Drawing.Size(300, 48);
            this.lblStationStatus.TabIndex = 4;
            this.lblStationStatus.Text = "Hazır";
            this.lblStationStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderDate
            // 
            this.lblHeaderDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeaderDate.ForeColor = System.Drawing.Color.White;
            this.lblHeaderDate.Location = new System.Drawing.Point(1408, 60);
            this.lblHeaderDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHeaderDate.Name = "lblHeaderDate";
            this.lblHeaderDate.Size = new System.Drawing.Size(680, 40);
            this.lblHeaderDate.TabIndex = 5;
            this.lblHeaderDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpCustomer
            // 
            this.grpCustomer.BackColor = System.Drawing.Color.White;
            this.grpCustomer.Controls.Add(this.lblCustomerName);
            this.grpCustomer.Controls.Add(this.txtCustomerName);
            this.grpCustomer.Controls.Add(this.lblPhone);
            this.grpCustomer.Controls.Add(this.mskPhone);
            this.grpCustomer.Controls.Add(this.lblPlate);
            this.grpCustomer.Controls.Add(this.txtPlate);
            this.grpCustomer.Controls.Add(this.lblVehicleType);
            this.grpCustomer.Controls.Add(this.cmbVehicleType);
            this.grpCustomer.Controls.Add(this.lblVehicleModel);
            this.grpCustomer.Controls.Add(this.txtVehicleModel);
            this.grpCustomer.Controls.Add(this.lblEntryDate);
            this.grpCustomer.Controls.Add(this.dtpEntryDate);
            this.grpCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpCustomer.Location = new System.Drawing.Point(20, 124);
            this.grpCustomer.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpCustomer.Name = "grpCustomer";
            this.grpCustomer.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpCustomer.Size = new System.Drawing.Size(624, 356);
            this.grpCustomer.TabIndex = 1;
            this.grpCustomer.TabStop = false;
            this.grpCustomer.Text = "Müşteri ve Araç Bilgileri";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblCustomerName.Location = new System.Drawing.Point(24, 42);
            this.lblCustomerName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(216, 46);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "Ad Soyad:";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BackColor = System.Drawing.Color.White;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.txtCustomerName.Location = new System.Drawing.Point(246, 42);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(350, 39);
            this.txtCustomerName.TabIndex = 1;
            // 
            // lblPhone
            // 
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblPhone.Location = new System.Drawing.Point(24, 92);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(216, 46);
            this.lblPhone.TabIndex = 2;
            this.lblPhone.Text = "Telefon:";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mskPhone
            // 
            this.mskPhone.BackColor = System.Drawing.Color.White;
            this.mskPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mskPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.mskPhone.Location = new System.Drawing.Point(246, 92);
            this.mskPhone.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.mskPhone.Mask = "(000) 000 00 00";
            this.mskPhone.Name = "mskPhone";
            this.mskPhone.Size = new System.Drawing.Size(350, 39);
            this.mskPhone.TabIndex = 3;
            // 
            // lblPlate
            // 
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblPlate.Location = new System.Drawing.Point(24, 142);
            this.lblPlate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(216, 46);
            this.lblPlate.TabIndex = 4;
            this.lblPlate.Text = "Plaka:";
            this.lblPlate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPlate
            // 
            this.txtPlate.BackColor = System.Drawing.Color.White;
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPlate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.txtPlate.Location = new System.Drawing.Point(246, 142);
            this.txtPlate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtPlate.MaxLength = 12;
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(350, 39);
            this.txtPlate.TabIndex = 5;
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblVehicleType.Location = new System.Drawing.Point(24, 192);
            this.lblVehicleType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(216, 46);
            this.lblVehicleType.TabIndex = 6;
            this.lblVehicleType.Text = "Araç Türü:";
            this.lblVehicleType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.BackColor = System.Drawing.Color.White;
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbVehicleType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Otomobil",
            "SUV",
            "Hafif Ticari"});
            this.cmbVehicleType.Location = new System.Drawing.Point(246, 192);
            this.cmbVehicleType.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(350, 40);
            this.cmbVehicleType.TabIndex = 7;
            // 
            // lblVehicleModel
            // 
            this.lblVehicleModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblVehicleModel.Location = new System.Drawing.Point(24, 242);
            this.lblVehicleModel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVehicleModel.Name = "lblVehicleModel";
            this.lblVehicleModel.Size = new System.Drawing.Size(216, 46);
            this.lblVehicleModel.TabIndex = 8;
            this.lblVehicleModel.Text = "Marka / Model:";
            this.lblVehicleModel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVehicleModel
            // 
            this.txtVehicleModel.BackColor = System.Drawing.Color.White;
            this.txtVehicleModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.txtVehicleModel.Location = new System.Drawing.Point(246, 242);
            this.txtVehicleModel.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVehicleModel.Name = "txtVehicleModel";
            this.txtVehicleModel.Size = new System.Drawing.Size(350, 39);
            this.txtVehicleModel.TabIndex = 9;
            // 
            // lblEntryDate
            // 
            this.lblEntryDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEntryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblEntryDate.Location = new System.Drawing.Point(24, 292);
            this.lblEntryDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEntryDate.Name = "lblEntryDate";
            this.lblEntryDate.Size = new System.Drawing.Size(216, 46);
            this.lblEntryDate.TabIndex = 10;
            this.lblEntryDate.Text = "İşlem Tarihi:";
            this.lblEntryDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpEntryDate
            // 
            this.dtpEntryDate.BackColor = System.Drawing.Color.White;
            this.dtpEntryDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpEntryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.dtpEntryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntryDate.Location = new System.Drawing.Point(246, 292);
            this.dtpEntryDate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dtpEntryDate.Name = "dtpEntryDate";
            this.dtpEntryDate.Size = new System.Drawing.Size(350, 39);
            this.dtpEntryDate.TabIndex = 11;
            // 
            // grpPackages
            // 
            this.grpPackages.BackColor = System.Drawing.Color.White;
            this.grpPackages.Controls.Add(this.rdbBasic);
            this.grpPackages.Controls.Add(this.lblBasicDetail);
            this.grpPackages.Controls.Add(this.rdbPremium);
            this.grpPackages.Controls.Add(this.lblPremiumDetail);
            this.grpPackages.Controls.Add(this.rdbDeluxe);
            this.grpPackages.Controls.Add(this.lblDeluxeDetail);
            this.grpPackages.Controls.Add(this.chkInteriorCleaning);
            this.grpPackages.Controls.Add(this.chkTireShine);
            this.grpPackages.Controls.Add(this.chkMember);
            this.grpPackages.Controls.Add(this.pnlPrice);
            this.grpPackages.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPackages.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpPackages.Location = new System.Drawing.Point(20, 496);
            this.grpPackages.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpPackages.Name = "grpPackages";
            this.grpPackages.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpPackages.Size = new System.Drawing.Size(624, 432);
            this.grpPackages.TabIndex = 2;
            this.grpPackages.TabStop = false;
            this.grpPackages.Text = "Yıkama Paketi ve Ek Hizmetler";
            // 
            // rdbBasic
            // 
            this.rdbBasic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rdbBasic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.rdbBasic.Location = new System.Drawing.Point(24, 40);
            this.rdbBasic.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbBasic.Name = "rdbBasic";
            this.rdbBasic.Size = new System.Drawing.Size(576, 38);
            this.rdbBasic.TabIndex = 0;
            this.rdbBasic.Text = "Basic Wash  •  250 TL";
            this.rdbBasic.UseVisualStyleBackColor = true;
            // 
            // lblBasicDetail
            // 
            this.lblBasicDetail.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBasicDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblBasicDetail.Location = new System.Drawing.Point(64, 78);
            this.lblBasicDetail.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBasicDetail.Name = "lblBasicDetail";
            this.lblBasicDetail.Size = new System.Drawing.Size(536, 28);
            this.lblBasicDetail.TabIndex = 1;
            this.lblBasicDetail.Text = "3 aşama / 30 sn / 60 L su / 1 L deterjan";
            this.lblBasicDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rdbPremium
            // 
            this.rdbPremium.Checked = true;
            this.rdbPremium.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rdbPremium.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.rdbPremium.Location = new System.Drawing.Point(24, 106);
            this.rdbPremium.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbPremium.Name = "rdbPremium";
            this.rdbPremium.Size = new System.Drawing.Size(576, 38);
            this.rdbPremium.TabIndex = 2;
            this.rdbPremium.TabStop = true;
            this.rdbPremium.Text = "Premium Wash  •  400 TL";
            this.rdbPremium.UseVisualStyleBackColor = true;
            // 
            // lblPremiumDetail
            // 
            this.lblPremiumDetail.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPremiumDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblPremiumDetail.Location = new System.Drawing.Point(64, 144);
            this.lblPremiumDetail.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPremiumDetail.Name = "lblPremiumDetail";
            this.lblPremiumDetail.Size = new System.Drawing.Size(536, 28);
            this.lblPremiumDetail.TabIndex = 3;
            this.lblPremiumDetail.Text = "5 aşama / 50 sn / 90 L su / 2 L deterjan";
            this.lblPremiumDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rdbDeluxe
            // 
            this.rdbDeluxe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rdbDeluxe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.rdbDeluxe.Location = new System.Drawing.Point(24, 172);
            this.rdbDeluxe.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbDeluxe.Name = "rdbDeluxe";
            this.rdbDeluxe.Size = new System.Drawing.Size(576, 38);
            this.rdbDeluxe.TabIndex = 4;
            this.rdbDeluxe.Text = "Deluxe Wash  •  600 TL";
            this.rdbDeluxe.UseVisualStyleBackColor = true;
            // 
            // lblDeluxeDetail
            // 
            this.lblDeluxeDetail.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDeluxeDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblDeluxeDetail.Location = new System.Drawing.Point(64, 210);
            this.lblDeluxeDetail.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeluxeDetail.Name = "lblDeluxeDetail";
            this.lblDeluxeDetail.Size = new System.Drawing.Size(536, 28);
            this.lblDeluxeDetail.TabIndex = 5;
            this.lblDeluxeDetail.Text = "6 aşama / 60 sn / 120 L su / 3 L deterjan";
            this.lblDeluxeDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkInteriorCleaning
            // 
            this.chkInteriorCleaning.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkInteriorCleaning.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.chkInteriorCleaning.Location = new System.Drawing.Point(24, 240);
            this.chkInteriorCleaning.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkInteriorCleaning.Name = "chkInteriorCleaning";
            this.chkInteriorCleaning.Size = new System.Drawing.Size(576, 42);
            this.chkInteriorCleaning.TabIndex = 6;
            this.chkInteriorCleaning.Text = "İç temizlik (+100 TL)";
            this.chkInteriorCleaning.UseVisualStyleBackColor = true;
            // 
            // chkTireShine
            // 
            this.chkTireShine.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkTireShine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.chkTireShine.Location = new System.Drawing.Point(24, 284);
            this.chkTireShine.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkTireShine.Name = "chkTireShine";
            this.chkTireShine.Size = new System.Drawing.Size(576, 42);
            this.chkTireShine.TabIndex = 7;
            this.chkTireShine.Text = "Lastik parlatma (+50 TL)";
            this.chkTireShine.UseVisualStyleBackColor = true;
            // 
            // chkMember
            // 
            this.chkMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.chkMember.Location = new System.Drawing.Point(24, 328);
            this.chkMember.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkMember.Name = "chkMember";
            this.chkMember.Size = new System.Drawing.Size(576, 42);
            this.chkMember.TabIndex = 8;
            this.chkMember.Text = "Üye indirimi (%10)";
            this.chkMember.UseVisualStyleBackColor = true;
            // 
            // pnlPrice
            // 
            this.pnlPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.pnlPrice.Controls.Add(this.lblWashPriceTitle);
            this.pnlPrice.Controls.Add(this.lblWashPrice);
            this.pnlPrice.Location = new System.Drawing.Point(24, 376);
            this.pnlPrice.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlPrice.Name = "pnlPrice";
            this.pnlPrice.Size = new System.Drawing.Size(576, 48);
            this.pnlPrice.TabIndex = 9;
            // 
            // lblWashPriceTitle
            // 
            this.lblWashPriceTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWashPriceTitle.ForeColor = System.Drawing.Color.White;
            this.lblWashPriceTitle.Location = new System.Drawing.Point(16, 2);
            this.lblWashPriceTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWashPriceTitle.Name = "lblWashPriceTitle";
            this.lblWashPriceTitle.Size = new System.Drawing.Size(304, 44);
            this.lblWashPriceTitle.TabIndex = 0;
            this.lblWashPriceTitle.Text = "Ödenecek tutar";
            this.lblWashPriceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWashPrice
            // 
            this.lblWashPrice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblWashPrice.ForeColor = System.Drawing.Color.White;
            this.lblWashPrice.Location = new System.Drawing.Point(324, 2);
            this.lblWashPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWashPrice.Name = "lblWashPrice";
            this.lblWashPrice.Size = new System.Drawing.Size(236, 44);
            this.lblWashPrice.TabIndex = 1;
            this.lblWashPrice.Text = "0,00 TL";
            this.lblWashPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpDaily
            // 
            this.grpDaily.BackColor = System.Drawing.Color.White;
            this.grpDaily.Controls.Add(this.lblDailyCountTitle);
            this.grpDaily.Controls.Add(this.lblDailyCount);
            this.grpDaily.Controls.Add(this.lblDailyRevenueTitle);
            this.grpDaily.Controls.Add(this.lblDailyRevenue);
            this.grpDaily.Controls.Add(this.lblDailyWaterTitle);
            this.grpDaily.Controls.Add(this.lblDailyWater);
            this.grpDaily.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpDaily.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpDaily.Location = new System.Drawing.Point(20, 944);
            this.grpDaily.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpDaily.Name = "grpDaily";
            this.grpDaily.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpDaily.Size = new System.Drawing.Size(624, 180);
            this.grpDaily.TabIndex = 3;
            this.grpDaily.TabStop = false;
            this.grpDaily.Text = "Günlük İşlem Özeti";
            // 
            // lblDailyCountTitle
            // 
            this.lblDailyCountTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDailyCountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblDailyCountTitle.Location = new System.Drawing.Point(24, 42);
            this.lblDailyCountTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyCountTitle.Name = "lblDailyCountTitle";
            this.lblDailyCountTitle.Size = new System.Drawing.Size(324, 40);
            this.lblDailyCountTitle.TabIndex = 0;
            this.lblDailyCountTitle.Text = "Yıkanan araç:";
            this.lblDailyCountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDailyCount
            // 
            this.lblDailyCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDailyCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblDailyCount.Location = new System.Drawing.Point(376, 42);
            this.lblDailyCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyCount.Name = "lblDailyCount";
            this.lblDailyCount.Size = new System.Drawing.Size(224, 40);
            this.lblDailyCount.TabIndex = 1;
            this.lblDailyCount.Text = "0";
            this.lblDailyCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDailyRevenueTitle
            // 
            this.lblDailyRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDailyRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblDailyRevenueTitle.Location = new System.Drawing.Point(24, 84);
            this.lblDailyRevenueTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyRevenueTitle.Name = "lblDailyRevenueTitle";
            this.lblDailyRevenueTitle.Size = new System.Drawing.Size(324, 40);
            this.lblDailyRevenueTitle.TabIndex = 2;
            this.lblDailyRevenueTitle.Text = "Toplam gelir:";
            this.lblDailyRevenueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDailyRevenue
            // 
            this.lblDailyRevenue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDailyRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblDailyRevenue.Location = new System.Drawing.Point(376, 84);
            this.lblDailyRevenue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyRevenue.Name = "lblDailyRevenue";
            this.lblDailyRevenue.Size = new System.Drawing.Size(224, 40);
            this.lblDailyRevenue.TabIndex = 3;
            this.lblDailyRevenue.Text = "0,00 TL";
            this.lblDailyRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDailyWaterTitle
            // 
            this.lblDailyWaterTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDailyWaterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblDailyWaterTitle.Location = new System.Drawing.Point(24, 126);
            this.lblDailyWaterTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyWaterTitle.Name = "lblDailyWaterTitle";
            this.lblDailyWaterTitle.Size = new System.Drawing.Size(324, 40);
            this.lblDailyWaterTitle.TabIndex = 4;
            this.lblDailyWaterTitle.Text = "Tüketilen su:";
            this.lblDailyWaterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDailyWater
            // 
            this.lblDailyWater.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDailyWater.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblDailyWater.Location = new System.Drawing.Point(376, 126);
            this.lblDailyWater.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyWater.Name = "lblDailyWater";
            this.lblDailyWater.Size = new System.Drawing.Size(224, 40);
            this.lblDailyWater.TabIndex = 5;
            this.lblDailyWater.Text = "0 L";
            this.lblDailyWater.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpWashProcess
            // 
            this.grpWashProcess.BackColor = System.Drawing.Color.White;
            this.grpWashProcess.Controls.Add(this.pnlProcessState);
            this.grpWashProcess.Controls.Add(this.lblPreWashTitle);
            this.grpWashProcess.Controls.Add(this.prgPreWash);
            this.grpWashProcess.Controls.Add(this.lblPreWashPercent);
            this.grpWashProcess.Controls.Add(this.lblFoamTitle);
            this.grpWashProcess.Controls.Add(this.prgFoam);
            this.grpWashProcess.Controls.Add(this.lblFoamPercent);
            this.grpWashProcess.Controls.Add(this.lblBrushTitle);
            this.grpWashProcess.Controls.Add(this.prgBrush);
            this.grpWashProcess.Controls.Add(this.lblBrushPercent);
            this.grpWashProcess.Controls.Add(this.lblRinseTitle);
            this.grpWashProcess.Controls.Add(this.prgRinse);
            this.grpWashProcess.Controls.Add(this.lblRinsePercent);
            this.grpWashProcess.Controls.Add(this.lblPolishTitle);
            this.grpWashProcess.Controls.Add(this.prgPolish);
            this.grpWashProcess.Controls.Add(this.lblPolishPercent);
            this.grpWashProcess.Controls.Add(this.lblDryTitle);
            this.grpWashProcess.Controls.Add(this.prgDry);
            this.grpWashProcess.Controls.Add(this.lblDryPercent);
            this.grpWashProcess.Controls.Add(this.pnlOverall);
            this.grpWashProcess.Controls.Add(this.btnStart);
            this.grpWashProcess.Controls.Add(this.btnPause);
            this.grpWashProcess.Controls.Add(this.btnStop);
            this.grpWashProcess.Controls.Add(this.btnReset);
            this.grpWashProcess.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpWashProcess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpWashProcess.Location = new System.Drawing.Point(664, 124);
            this.grpWashProcess.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpWashProcess.Name = "grpWashProcess";
            this.grpWashProcess.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpWashProcess.Size = new System.Drawing.Size(752, 712);
            this.grpWashProcess.TabIndex = 4;
            this.grpWashProcess.TabStop = false;
            this.grpWashProcess.Text = "Canlı Yıkama Takibi";
            // 
            // pnlProcessState
            // 
            this.pnlProcessState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(249)))));
            this.pnlProcessState.Controls.Add(this.lblCurrentStageTitle);
            this.pnlProcessState.Controls.Add(this.lblCurrentStage);
            this.pnlProcessState.Controls.Add(this.lblElapsedTimeTitle);
            this.pnlProcessState.Controls.Add(this.lblElapsedTime);
            this.pnlProcessState.Controls.Add(this.lblRemainingTimeTitle);
            this.pnlProcessState.Controls.Add(this.lblRemainingTime);
            this.pnlProcessState.Location = new System.Drawing.Point(24, 42);
            this.pnlProcessState.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlProcessState.Name = "pnlProcessState";
            this.pnlProcessState.Size = new System.Drawing.Size(704, 104);
            this.pnlProcessState.TabIndex = 0;
            // 
            // lblCurrentStageTitle
            // 
            this.lblCurrentStageTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCurrentStageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblCurrentStageTitle.Location = new System.Drawing.Point(16, 6);
            this.lblCurrentStageTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCurrentStageTitle.Name = "lblCurrentStageTitle";
            this.lblCurrentStageTitle.Size = new System.Drawing.Size(200, 44);
            this.lblCurrentStageTitle.TabIndex = 0;
            this.lblCurrentStageTitle.Text = "Aktif aşama:";
            this.lblCurrentStageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCurrentStage
            // 
            this.lblCurrentStage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.lblCurrentStage.Location = new System.Drawing.Point(224, 6);
            this.lblCurrentStage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCurrentStage.Name = "lblCurrentStage";
            this.lblCurrentStage.Size = new System.Drawing.Size(464, 44);
            this.lblCurrentStage.TabIndex = 1;
            this.lblCurrentStage.Text = "Bekleniyor";
            this.lblCurrentStage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblElapsedTimeTitle
            // 
            this.lblElapsedTimeTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblElapsedTimeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblElapsedTimeTitle.Location = new System.Drawing.Point(16, 54);
            this.lblElapsedTimeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblElapsedTimeTitle.Name = "lblElapsedTimeTitle";
            this.lblElapsedTimeTitle.Size = new System.Drawing.Size(162, 44);
            this.lblElapsedTimeTitle.TabIndex = 2;
            this.lblElapsedTimeTitle.Text = "Geçen süre:";
            this.lblElapsedTimeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblElapsedTime
            // 
            this.lblElapsedTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblElapsedTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblElapsedTime.Location = new System.Drawing.Point(182, 54);
            this.lblElapsedTime.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblElapsedTime.Name = "lblElapsedTime";
            this.lblElapsedTime.Size = new System.Drawing.Size(130, 44);
            this.lblElapsedTime.TabIndex = 3;
            this.lblElapsedTime.Text = "00:00";
            this.lblElapsedTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRemainingTimeTitle
            // 
            this.lblRemainingTimeTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRemainingTimeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblRemainingTimeTitle.Location = new System.Drawing.Point(332, 54);
            this.lblRemainingTimeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRemainingTimeTitle.Name = "lblRemainingTimeTitle";
            this.lblRemainingTimeTitle.Size = new System.Drawing.Size(188, 44);
            this.lblRemainingTimeTitle.TabIndex = 4;
            this.lblRemainingTimeTitle.Text = "Kalan süre:";
            this.lblRemainingTimeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRemainingTime
            // 
            this.lblRemainingTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRemainingTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblRemainingTime.Location = new System.Drawing.Point(528, 54);
            this.lblRemainingTime.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRemainingTime.Name = "lblRemainingTime";
            this.lblRemainingTime.Size = new System.Drawing.Size(160, 44);
            this.lblRemainingTime.TabIndex = 5;
            this.lblRemainingTime.Text = "00:00";
            this.lblRemainingTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPreWashTitle
            // 
            this.lblPreWashTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPreWashTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblPreWashTitle.Location = new System.Drawing.Point(24, 230);
            this.lblPreWashTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPreWashTitle.Name = "lblPreWashTitle";
            this.lblPreWashTitle.Size = new System.Drawing.Size(212, 46);
            this.lblPreWashTitle.TabIndex = 1;
            this.lblPreWashTitle.Text = "Ön yıkama";
            this.lblPreWashTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgPreWash
            // 
            this.prgPreWash.Location = new System.Drawing.Point(240, 236);
            this.prgPreWash.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgPreWash.Name = "prgPreWash";
            this.prgPreWash.Size = new System.Drawing.Size(380, 34);
            this.prgPreWash.Step = 1;
            this.prgPreWash.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgPreWash.TabIndex = 2;
            this.prgPreWash.TabStop = false;
            // 
            // lblPreWashPercent
            // 
            this.lblPreWashPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreWashPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblPreWashPercent.Location = new System.Drawing.Point(628, 230);
            this.lblPreWashPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPreWashPercent.Name = "lblPreWashPercent";
            this.lblPreWashPercent.Size = new System.Drawing.Size(100, 46);
            this.lblPreWashPercent.TabIndex = 3;
            this.lblPreWashPercent.Text = "%0";
            this.lblPreWashPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFoamTitle
            // 
            this.lblFoamTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFoamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblFoamTitle.Location = new System.Drawing.Point(24, 290);
            this.lblFoamTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFoamTitle.Name = "lblFoamTitle";
            this.lblFoamTitle.Size = new System.Drawing.Size(212, 46);
            this.lblFoamTitle.TabIndex = 4;
            this.lblFoamTitle.Text = "Köpükleme";
            this.lblFoamTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgFoam
            // 
            this.prgFoam.Location = new System.Drawing.Point(240, 296);
            this.prgFoam.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgFoam.Name = "prgFoam";
            this.prgFoam.Size = new System.Drawing.Size(380, 34);
            this.prgFoam.Step = 1;
            this.prgFoam.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgFoam.TabIndex = 5;
            this.prgFoam.TabStop = false;
            // 
            // lblFoamPercent
            // 
            this.lblFoamPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFoamPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblFoamPercent.Location = new System.Drawing.Point(628, 290);
            this.lblFoamPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFoamPercent.Name = "lblFoamPercent";
            this.lblFoamPercent.Size = new System.Drawing.Size(100, 46);
            this.lblFoamPercent.TabIndex = 6;
            this.lblFoamPercent.Text = "%0";
            this.lblFoamPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBrushTitle
            // 
            this.lblBrushTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBrushTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblBrushTitle.Location = new System.Drawing.Point(24, 350);
            this.lblBrushTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrushTitle.Name = "lblBrushTitle";
            this.lblBrushTitle.Size = new System.Drawing.Size(212, 46);
            this.lblBrushTitle.TabIndex = 7;
            this.lblBrushTitle.Text = "Fırçalama";
            this.lblBrushTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgBrush
            // 
            this.prgBrush.Location = new System.Drawing.Point(240, 356);
            this.prgBrush.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgBrush.Name = "prgBrush";
            this.prgBrush.Size = new System.Drawing.Size(380, 34);
            this.prgBrush.Step = 1;
            this.prgBrush.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgBrush.TabIndex = 8;
            this.prgBrush.TabStop = false;
            // 
            // lblBrushPercent
            // 
            this.lblBrushPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrushPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblBrushPercent.Location = new System.Drawing.Point(628, 350);
            this.lblBrushPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrushPercent.Name = "lblBrushPercent";
            this.lblBrushPercent.Size = new System.Drawing.Size(100, 46);
            this.lblBrushPercent.TabIndex = 9;
            this.lblBrushPercent.Text = "%0";
            this.lblBrushPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRinseTitle
            // 
            this.lblRinseTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRinseTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblRinseTitle.Location = new System.Drawing.Point(24, 410);
            this.lblRinseTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRinseTitle.Name = "lblRinseTitle";
            this.lblRinseTitle.Size = new System.Drawing.Size(212, 46);
            this.lblRinseTitle.TabIndex = 10;
            this.lblRinseTitle.Text = "Durulama";
            this.lblRinseTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgRinse
            // 
            this.prgRinse.Location = new System.Drawing.Point(240, 416);
            this.prgRinse.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgRinse.Name = "prgRinse";
            this.prgRinse.Size = new System.Drawing.Size(380, 34);
            this.prgRinse.Step = 1;
            this.prgRinse.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgRinse.TabIndex = 11;
            this.prgRinse.TabStop = false;
            // 
            // lblRinsePercent
            // 
            this.lblRinsePercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRinsePercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblRinsePercent.Location = new System.Drawing.Point(628, 410);
            this.lblRinsePercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRinsePercent.Name = "lblRinsePercent";
            this.lblRinsePercent.Size = new System.Drawing.Size(100, 46);
            this.lblRinsePercent.TabIndex = 12;
            this.lblRinsePercent.Text = "%0";
            this.lblRinsePercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPolishTitle
            // 
            this.lblPolishTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPolishTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblPolishTitle.Location = new System.Drawing.Point(24, 470);
            this.lblPolishTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPolishTitle.Name = "lblPolishTitle";
            this.lblPolishTitle.Size = new System.Drawing.Size(212, 46);
            this.lblPolishTitle.TabIndex = 13;
            this.lblPolishTitle.Text = "Cilalama";
            this.lblPolishTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgPolish
            // 
            this.prgPolish.Location = new System.Drawing.Point(240, 476);
            this.prgPolish.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgPolish.Name = "prgPolish";
            this.prgPolish.Size = new System.Drawing.Size(380, 34);
            this.prgPolish.Step = 1;
            this.prgPolish.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgPolish.TabIndex = 14;
            this.prgPolish.TabStop = false;
            // 
            // lblPolishPercent
            // 
            this.lblPolishPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPolishPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblPolishPercent.Location = new System.Drawing.Point(628, 470);
            this.lblPolishPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPolishPercent.Name = "lblPolishPercent";
            this.lblPolishPercent.Size = new System.Drawing.Size(100, 46);
            this.lblPolishPercent.TabIndex = 15;
            this.lblPolishPercent.Text = "%0";
            this.lblPolishPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDryTitle
            // 
            this.lblDryTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblDryTitle.Location = new System.Drawing.Point(24, 530);
            this.lblDryTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDryTitle.Name = "lblDryTitle";
            this.lblDryTitle.Size = new System.Drawing.Size(212, 46);
            this.lblDryTitle.TabIndex = 16;
            this.lblDryTitle.Text = "Kurutma";
            this.lblDryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgDry
            // 
            this.prgDry.Location = new System.Drawing.Point(240, 536);
            this.prgDry.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgDry.Name = "prgDry";
            this.prgDry.Size = new System.Drawing.Size(380, 34);
            this.prgDry.Step = 1;
            this.prgDry.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgDry.TabIndex = 17;
            this.prgDry.TabStop = false;
            // 
            // lblDryPercent
            // 
            this.lblDryPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDryPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblDryPercent.Location = new System.Drawing.Point(628, 530);
            this.lblDryPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDryPercent.Name = "lblDryPercent";
            this.lblDryPercent.Size = new System.Drawing.Size(100, 46);
            this.lblDryPercent.TabIndex = 18;
            this.lblDryPercent.Text = "%0";
            this.lblDryPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlOverall
            // 
            this.pnlOverall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.pnlOverall.Controls.Add(this.lblOverallTitle);
            this.pnlOverall.Controls.Add(this.lblOverallPercent);
            this.pnlOverall.Controls.Add(this.prgOverall);
            this.pnlOverall.Location = new System.Drawing.Point(24, 604);
            this.pnlOverall.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlOverall.Name = "pnlOverall";
            this.pnlOverall.Size = new System.Drawing.Size(704, 88);
            this.pnlOverall.TabIndex = 19;
            // 
            // lblOverallTitle
            // 
            this.lblOverallTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOverallTitle.ForeColor = System.Drawing.Color.White;
            this.lblOverallTitle.Location = new System.Drawing.Point(16, 4);
            this.lblOverallTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOverallTitle.Name = "lblOverallTitle";
            this.lblOverallTitle.Size = new System.Drawing.Size(480, 40);
            this.lblOverallTitle.TabIndex = 0;
            this.lblOverallTitle.Text = "Genel ilerleme";
            this.lblOverallTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOverallPercent
            // 
            this.lblOverallPercent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOverallPercent.ForeColor = System.Drawing.Color.White;
            this.lblOverallPercent.Location = new System.Drawing.Point(500, 4);
            this.lblOverallPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOverallPercent.Name = "lblOverallPercent";
            this.lblOverallPercent.Size = new System.Drawing.Size(188, 40);
            this.lblOverallPercent.TabIndex = 1;
            this.lblOverallPercent.Text = "%0";
            this.lblOverallPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // prgOverall
            // 
            this.prgOverall.Location = new System.Drawing.Point(16, 50);
            this.prgOverall.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgOverall.Name = "prgOverall";
            this.prgOverall.Size = new System.Drawing.Size(672, 28);
            this.prgOverall.Step = 1;
            this.prgOverall.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgOverall.TabIndex = 2;
            this.prgOverall.TabStop = false;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(86)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(24, 160);
            this.btnStart.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(170, 58);
            this.btnStart.TabIndex = 20;
            this.btnStart.Text = "Başlat";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Location = new System.Drawing.Point(202, 160);
            this.btnPause.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(170, 58);
            this.btnPause.TabIndex = 21;
            this.btnPause.Text = "Duraklat";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(65)))), ((int)(((byte)(64)))));
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(380, 160);
            this.btnStop.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(170, 58);
            this.btnStop.TabIndex = 22;
            this.btnStop.Text = "Durdur";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(558, 160);
            this.btnReset.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(170, 58);
            this.btnReset.TabIndex = 23;
            this.btnReset.Text = "Sıfırla";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpProcessLog
            // 
            this.grpProcessLog.BackColor = System.Drawing.Color.White;
            this.grpProcessLog.Controls.Add(this.lstProcessLog);
            this.grpProcessLog.Controls.Add(this.btnClearLog);
            this.grpProcessLog.Controls.Add(this.btnClose);
            this.grpProcessLog.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpProcessLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpProcessLog.Location = new System.Drawing.Point(664, 852);
            this.grpProcessLog.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpProcessLog.Name = "grpProcessLog";
            this.grpProcessLog.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpProcessLog.Size = new System.Drawing.Size(752, 272);
            this.grpProcessLog.TabIndex = 5;
            this.grpProcessLog.TabStop = false;
            this.grpProcessLog.Text = "İşlem ve Simülasyon Günlüğü";
            // 
            // lstProcessLog
            // 
            this.lstProcessLog.BackColor = System.Drawing.Color.White;
            this.lstProcessLog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstProcessLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lstProcessLog.HorizontalScrollbar = true;
            this.lstProcessLog.IntegralHeight = false;
            this.lstProcessLog.ItemHeight = 32;
            this.lstProcessLog.Location = new System.Drawing.Point(24, 44);
            this.lstProcessLog.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lstProcessLog.Name = "lstProcessLog";
            this.lstProcessLog.Size = new System.Drawing.Size(700, 152);
            this.lstProcessLog.TabIndex = 0;
            // 
            // btnClearLog
            // 
            this.btnClearLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.btnClearLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearLog.FlatAppearance.BorderSize = 0;
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearLog.ForeColor = System.Drawing.Color.White;
            this.btnClearLog.Location = new System.Drawing.Point(24, 210);
            this.btnClearLog.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(284, 50);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "Günlüğü Temizle";
            this.btnClearLog.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(520, 210);
            this.btnClose.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(208, 50);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Çıkış";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // grpBatch
            // 
            this.grpBatch.BackColor = System.Drawing.Color.White;
            this.grpBatch.Controls.Add(this.lblBatchCountTitle);
            this.grpBatch.Controls.Add(this.nudBatchCount);
            this.grpBatch.Controls.Add(this.btnCalculateBatch);
            this.grpBatch.Controls.Add(this.lblBatchRevenueTitle);
            this.grpBatch.Controls.Add(this.lblBatchRevenue);
            this.grpBatch.Controls.Add(this.lstBatchReport);
            this.grpBatch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBatch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpBatch.Location = new System.Drawing.Point(1436, 124);
            this.grpBatch.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpBatch.Name = "grpBatch";
            this.grpBatch.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpBatch.Size = new System.Drawing.Size(664, 296);
            this.grpBatch.TabIndex = 6;
            this.grpBatch.TabStop = false;
            this.grpBatch.Text = "Toplu Yıkama Planı";
            // 
            // lblBatchCountTitle
            // 
            this.lblBatchCountTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBatchCountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblBatchCountTitle.Location = new System.Drawing.Point(24, 42);
            this.lblBatchCountTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBatchCountTitle.Name = "lblBatchCountTitle";
            this.lblBatchCountTitle.Size = new System.Drawing.Size(320, 46);
            this.lblBatchCountTitle.TabIndex = 0;
            this.lblBatchCountTitle.Text = "Planlanan araç adedi:";
            this.lblBatchCountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudBatchCount
            // 
            this.nudBatchCount.BackColor = System.Drawing.Color.White;
            this.nudBatchCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudBatchCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.nudBatchCount.Location = new System.Drawing.Point(352, 42);
            this.nudBatchCount.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudBatchCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBatchCount.Name = "nudBatchCount";
            this.nudBatchCount.Size = new System.Drawing.Size(288, 39);
            this.nudBatchCount.TabIndex = 1;
            this.nudBatchCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudBatchCount.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnCalculateBatch
            // 
            this.btnCalculateBatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnCalculateBatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculateBatch.FlatAppearance.BorderSize = 0;
            this.btnCalculateBatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateBatch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalculateBatch.ForeColor = System.Drawing.Color.White;
            this.btnCalculateBatch.Location = new System.Drawing.Point(24, 94);
            this.btnCalculateBatch.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnCalculateBatch.Name = "btnCalculateBatch";
            this.btnCalculateBatch.Size = new System.Drawing.Size(616, 52);
            this.btnCalculateBatch.TabIndex = 2;
            this.btnCalculateBatch.Text = "Planı Oluştur";
            this.btnCalculateBatch.UseVisualStyleBackColor = false;
            // 
            // lblBatchRevenueTitle
            // 
            this.lblBatchRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBatchRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblBatchRevenueTitle.Location = new System.Drawing.Point(24, 148);
            this.lblBatchRevenueTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBatchRevenueTitle.Name = "lblBatchRevenueTitle";
            this.lblBatchRevenueTitle.Size = new System.Drawing.Size(364, 40);
            this.lblBatchRevenueTitle.TabIndex = 3;
            this.lblBatchRevenueTitle.Text = "Tahmini toplam gelir:";
            this.lblBatchRevenueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBatchRevenue
            // 
            this.lblBatchRevenue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBatchRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblBatchRevenue.Location = new System.Drawing.Point(416, 148);
            this.lblBatchRevenue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBatchRevenue.Name = "lblBatchRevenue";
            this.lblBatchRevenue.Size = new System.Drawing.Size(224, 40);
            this.lblBatchRevenue.TabIndex = 4;
            this.lblBatchRevenue.Text = "0,00 TL";
            this.lblBatchRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lstBatchReport
            // 
            this.lstBatchReport.BackColor = System.Drawing.Color.White;
            this.lstBatchReport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstBatchReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lstBatchReport.HorizontalScrollbar = true;
            this.lstBatchReport.IntegralHeight = false;
            this.lstBatchReport.ItemHeight = 32;
            this.lstBatchReport.Location = new System.Drawing.Point(24, 190);
            this.lstBatchReport.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lstBatchReport.Name = "lstBatchReport";
            this.lstBatchReport.Size = new System.Drawing.Size(612, 86);
            this.lstBatchReport.TabIndex = 5;
            // 
            // grpResources
            // 
            this.grpResources.BackColor = System.Drawing.Color.White;
            this.grpResources.Controls.Add(this.lblWaterStock);
            this.grpResources.Controls.Add(this.txtWaterStock);
            this.grpResources.Controls.Add(this.lblDetergentStock);
            this.grpResources.Controls.Add(this.txtDetergentStock);
            this.grpResources.Controls.Add(this.btnCalculateCapacity);
            this.grpResources.Controls.Add(this.lblCapacityTitle);
            this.grpResources.Controls.Add(this.lblCapacity);
            this.grpResources.Controls.Add(this.lblRemainingWaterTitle);
            this.grpResources.Controls.Add(this.lblRemainingWater);
            this.grpResources.Controls.Add(this.lblRemainingDetergentTitle);
            this.grpResources.Controls.Add(this.lblRemainingDetergent);
            this.grpResources.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpResources.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpResources.Location = new System.Drawing.Point(1436, 436);
            this.grpResources.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpResources.Name = "grpResources";
            this.grpResources.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpResources.Size = new System.Drawing.Size(664, 336);
            this.grpResources.TabIndex = 7;
            this.grpResources.TabStop = false;
            this.grpResources.Text = "Su ve Deterjan Kapasitesi";
            // 
            // lblWaterStock
            // 
            this.lblWaterStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWaterStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblWaterStock.Location = new System.Drawing.Point(24, 42);
            this.lblWaterStock.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWaterStock.Name = "lblWaterStock";
            this.lblWaterStock.Size = new System.Drawing.Size(320, 46);
            this.lblWaterStock.TabIndex = 0;
            this.lblWaterStock.Text = "Mevcut su (L):";
            this.lblWaterStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtWaterStock
            // 
            this.txtWaterStock.BackColor = System.Drawing.Color.White;
            this.txtWaterStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtWaterStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.txtWaterStock.Location = new System.Drawing.Point(352, 42);
            this.txtWaterStock.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtWaterStock.Name = "txtWaterStock";
            this.txtWaterStock.Size = new System.Drawing.Size(284, 39);
            this.txtWaterStock.TabIndex = 1;
            this.txtWaterStock.Text = "1000";
            // 
            // lblDetergentStock
            // 
            this.lblDetergentStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetergentStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblDetergentStock.Location = new System.Drawing.Point(24, 92);
            this.lblDetergentStock.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDetergentStock.Name = "lblDetergentStock";
            this.lblDetergentStock.Size = new System.Drawing.Size(320, 46);
            this.lblDetergentStock.TabIndex = 2;
            this.lblDetergentStock.Text = "Mevcut deterjan (L):";
            this.lblDetergentStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDetergentStock
            // 
            this.txtDetergentStock.BackColor = System.Drawing.Color.White;
            this.txtDetergentStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDetergentStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.txtDetergentStock.Location = new System.Drawing.Point(352, 92);
            this.txtDetergentStock.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtDetergentStock.Name = "txtDetergentStock";
            this.txtDetergentStock.Size = new System.Drawing.Size(284, 39);
            this.txtDetergentStock.TabIndex = 3;
            this.txtDetergentStock.Text = "20";
            // 
            // btnCalculateCapacity
            // 
            this.btnCalculateCapacity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnCalculateCapacity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculateCapacity.FlatAppearance.BorderSize = 0;
            this.btnCalculateCapacity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateCapacity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalculateCapacity.ForeColor = System.Drawing.Color.White;
            this.btnCalculateCapacity.Location = new System.Drawing.Point(24, 144);
            this.btnCalculateCapacity.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnCalculateCapacity.Name = "btnCalculateCapacity";
            this.btnCalculateCapacity.Size = new System.Drawing.Size(616, 52);
            this.btnCalculateCapacity.TabIndex = 4;
            this.btnCalculateCapacity.Text = "Yıkanabilecek Araç Sayısını Hesapla";
            this.btnCalculateCapacity.UseVisualStyleBackColor = false;
            // 
            // lblCapacityTitle
            // 
            this.lblCapacityTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCapacityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblCapacityTitle.Location = new System.Drawing.Point(24, 202);
            this.lblCapacityTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCapacityTitle.Name = "lblCapacityTitle";
            this.lblCapacityTitle.Size = new System.Drawing.Size(364, 40);
            this.lblCapacityTitle.TabIndex = 5;
            this.lblCapacityTitle.Text = "Yıkanabilecek araç:";
            this.lblCapacityTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCapacity
            // 
            this.lblCapacity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCapacity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblCapacity.Location = new System.Drawing.Point(416, 202);
            this.lblCapacity.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(224, 40);
            this.lblCapacity.TabIndex = 6;
            this.lblCapacity.Text = "0";
            this.lblCapacity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRemainingWaterTitle
            // 
            this.lblRemainingWaterTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRemainingWaterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblRemainingWaterTitle.Location = new System.Drawing.Point(24, 242);
            this.lblRemainingWaterTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRemainingWaterTitle.Name = "lblRemainingWaterTitle";
            this.lblRemainingWaterTitle.Size = new System.Drawing.Size(364, 40);
            this.lblRemainingWaterTitle.TabIndex = 7;
            this.lblRemainingWaterTitle.Text = "Kalan su:";
            this.lblRemainingWaterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRemainingWater
            // 
            this.lblRemainingWater.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRemainingWater.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblRemainingWater.Location = new System.Drawing.Point(416, 242);
            this.lblRemainingWater.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRemainingWater.Name = "lblRemainingWater";
            this.lblRemainingWater.Size = new System.Drawing.Size(224, 40);
            this.lblRemainingWater.TabIndex = 8;
            this.lblRemainingWater.Text = "0 L";
            this.lblRemainingWater.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRemainingDetergentTitle
            // 
            this.lblRemainingDetergentTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRemainingDetergentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblRemainingDetergentTitle.Location = new System.Drawing.Point(24, 282);
            this.lblRemainingDetergentTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRemainingDetergentTitle.Name = "lblRemainingDetergentTitle";
            this.lblRemainingDetergentTitle.Size = new System.Drawing.Size(364, 40);
            this.lblRemainingDetergentTitle.TabIndex = 9;
            this.lblRemainingDetergentTitle.Text = "Kalan deterjan:";
            this.lblRemainingDetergentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRemainingDetergent
            // 
            this.lblRemainingDetergent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRemainingDetergent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblRemainingDetergent.Location = new System.Drawing.Point(416, 282);
            this.lblRemainingDetergent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRemainingDetergent.Name = "lblRemainingDetergent";
            this.lblRemainingDetergent.Size = new System.Drawing.Size(224, 40);
            this.lblRemainingDetergent.TabIndex = 10;
            this.lblRemainingDetergent.Text = "0 L";
            this.lblRemainingDetergent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpQuality
            // 
            this.grpQuality.BackColor = System.Drawing.Color.White;
            this.grpQuality.Controls.Add(this.lblInitialQuality);
            this.grpQuality.Controls.Add(this.nudInitialQuality);
            this.grpQuality.Controls.Add(this.lblTargetQuality);
            this.grpQuality.Controls.Add(this.nudTargetQuality);
            this.grpQuality.Controls.Add(this.lblQualityIncrement);
            this.grpQuality.Controls.Add(this.nudQualityIncrement);
            this.grpQuality.Controls.Add(this.btnQualityTest);
            this.grpQuality.Controls.Add(this.lblQualityTestCountTitle);
            this.grpQuality.Controls.Add(this.lblQualityTestCount);
            this.grpQuality.Controls.Add(this.lblFinalQualityTitle);
            this.grpQuality.Controls.Add(this.lblFinalQuality);
            this.grpQuality.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(42)))), ((int)(((byte)(67)))));
            this.grpQuality.Location = new System.Drawing.Point(1436, 788);
            this.grpQuality.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpQuality.Name = "grpQuality";
            this.grpQuality.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpQuality.Size = new System.Drawing.Size(664, 336);
            this.grpQuality.TabIndex = 8;
            this.grpQuality.TabStop = false;
            this.grpQuality.Text = "Kalite Kontrol Simülasyonu";
            // 
            // lblInitialQuality
            // 
            this.lblInitialQuality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInitialQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblInitialQuality.Location = new System.Drawing.Point(24, 40);
            this.lblInitialQuality.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblInitialQuality.Name = "lblInitialQuality";
            this.lblInitialQuality.Size = new System.Drawing.Size(320, 46);
            this.lblInitialQuality.TabIndex = 0;
            this.lblInitialQuality.Text = "Başlangıç puanı:";
            this.lblInitialQuality.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudInitialQuality
            // 
            this.nudInitialQuality.BackColor = System.Drawing.Color.White;
            this.nudInitialQuality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudInitialQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.nudInitialQuality.Location = new System.Drawing.Point(352, 40);
            this.nudInitialQuality.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudInitialQuality.Name = "nudInitialQuality";
            this.nudInitialQuality.Size = new System.Drawing.Size(288, 39);
            this.nudInitialQuality.TabIndex = 1;
            this.nudInitialQuality.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudInitialQuality.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // lblTargetQuality
            // 
            this.lblTargetQuality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTargetQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblTargetQuality.Location = new System.Drawing.Point(24, 90);
            this.lblTargetQuality.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTargetQuality.Name = "lblTargetQuality";
            this.lblTargetQuality.Size = new System.Drawing.Size(320, 46);
            this.lblTargetQuality.TabIndex = 2;
            this.lblTargetQuality.Text = "Hedef puan:";
            this.lblTargetQuality.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudTargetQuality
            // 
            this.nudTargetQuality.BackColor = System.Drawing.Color.White;
            this.nudTargetQuality.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudTargetQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.nudTargetQuality.Location = new System.Drawing.Point(352, 90);
            this.nudTargetQuality.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudTargetQuality.Name = "nudTargetQuality";
            this.nudTargetQuality.Size = new System.Drawing.Size(288, 39);
            this.nudTargetQuality.TabIndex = 3;
            this.nudTargetQuality.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudTargetQuality.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            // 
            // lblQualityIncrement
            // 
            this.lblQualityIncrement.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQualityIncrement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblQualityIncrement.Location = new System.Drawing.Point(24, 140);
            this.lblQualityIncrement.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblQualityIncrement.Name = "lblQualityIncrement";
            this.lblQualityIncrement.Size = new System.Drawing.Size(320, 46);
            this.lblQualityIncrement.TabIndex = 4;
            this.lblQualityIncrement.Text = "Test başına artış:";
            this.lblQualityIncrement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudQualityIncrement
            // 
            this.nudQualityIncrement.BackColor = System.Drawing.Color.White;
            this.nudQualityIncrement.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudQualityIncrement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.nudQualityIncrement.Location = new System.Drawing.Point(352, 140);
            this.nudQualityIncrement.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudQualityIncrement.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQualityIncrement.Name = "nudQualityIncrement";
            this.nudQualityIncrement.Size = new System.Drawing.Size(288, 39);
            this.nudQualityIncrement.TabIndex = 5;
            this.nudQualityIncrement.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudQualityIncrement.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnQualityTest
            // 
            this.btnQualityTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnQualityTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQualityTest.FlatAppearance.BorderSize = 0;
            this.btnQualityTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQualityTest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQualityTest.ForeColor = System.Drawing.Color.White;
            this.btnQualityTest.Location = new System.Drawing.Point(24, 192);
            this.btnQualityTest.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnQualityTest.Name = "btnQualityTest";
            this.btnQualityTest.Size = new System.Drawing.Size(616, 50);
            this.btnQualityTest.TabIndex = 6;
            this.btnQualityTest.Text = "Kalite Testini Çalıştır";
            this.btnQualityTest.UseVisualStyleBackColor = false;
            // 
            // lblQualityTestCountTitle
            // 
            this.lblQualityTestCountTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQualityTestCountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblQualityTestCountTitle.Location = new System.Drawing.Point(24, 244);
            this.lblQualityTestCountTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblQualityTestCountTitle.Name = "lblQualityTestCountTitle";
            this.lblQualityTestCountTitle.Size = new System.Drawing.Size(364, 40);
            this.lblQualityTestCountTitle.TabIndex = 7;
            this.lblQualityTestCountTitle.Text = "Test sayısı:";
            this.lblQualityTestCountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQualityTestCount
            // 
            this.lblQualityTestCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQualityTestCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblQualityTestCount.Location = new System.Drawing.Point(416, 244);
            this.lblQualityTestCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblQualityTestCount.Name = "lblQualityTestCount";
            this.lblQualityTestCount.Size = new System.Drawing.Size(224, 40);
            this.lblQualityTestCount.TabIndex = 8;
            this.lblQualityTestCount.Text = "0";
            this.lblQualityTestCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFinalQualityTitle
            // 
            this.lblFinalQualityTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFinalQualityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(104)))), ((int)(((byte)(122)))));
            this.lblFinalQualityTitle.Location = new System.Drawing.Point(24, 284);
            this.lblFinalQualityTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFinalQualityTitle.Name = "lblFinalQualityTitle";
            this.lblFinalQualityTitle.Size = new System.Drawing.Size(364, 40);
            this.lblFinalQualityTitle.TabIndex = 9;
            this.lblFinalQualityTitle.Text = "Son kalite puanı:";
            this.lblFinalQualityTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFinalQuality
            // 
            this.lblFinalQuality.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFinalQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblFinalQuality.Location = new System.Drawing.Point(416, 284);
            this.lblFinalQuality.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFinalQuality.Name = "lblFinalQuality";
            this.lblFinalQuality.Size = new System.Drawing.Size(224, 40);
            this.lblFinalQuality.TabIndex = 10;
            this.lblFinalQuality.Text = "0";
            this.lblFinalQuality.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerWash
            // 
            this.timerWash.Tick += new System.EventHandler(this.timerWash_Tick);
            // 
            // timerElapsedTime
            // 
            this.timerElapsedTime.Interval = 1000;
            this.timerElapsedTime.Tick += new System.EventHandler(this.timerElapsedTime_Tick);
            // 
            // FrmAutoWash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(2120, 1144);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpCustomer);
            this.Controls.Add(this.grpPackages);
            this.Controls.Add(this.grpDaily);
            this.Controls.Add(this.grpWashProcess);
            this.Controls.Add(this.grpProcessLog);
            this.Controls.Add(this.grpBatch);
            this.Controls.Add(this.grpResources);
            this.Controls.Add(this.grpQuality);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "FrmAutoWash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AquaDrive | Otomatik Araç Yıkama Sistemi";
            this.pnlHeader.ResumeLayout(false);
            this.grpCustomer.ResumeLayout(false);
            this.grpCustomer.PerformLayout();
            this.grpPackages.ResumeLayout(false);
            this.pnlPrice.ResumeLayout(false);
            this.grpDaily.ResumeLayout(false);
            this.grpWashProcess.ResumeLayout(false);
            this.pnlProcessState.ResumeLayout(false);
            this.pnlOverall.ResumeLayout(false);
            this.grpProcessLog.ResumeLayout(false);
            this.grpBatch.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudBatchCount)).EndInit();
            this.grpResources.ResumeLayout(false);
            this.grpResources.PerformLayout();
            this.grpQuality.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudInitialQuality)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTargetQuality)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQualityIncrement)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlAccent;
        private Label lblBrand;
        private Label lblSubtitle;
        private Label lblStationTitle;
        private Label lblStationStatus;
        private Label lblHeaderDate;
        private GroupBox grpCustomer;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblPhone;
        private MaskedTextBox mskPhone;
        private Label lblPlate;
        private TextBox txtPlate;
        private Label lblVehicleType;
        private ComboBox cmbVehicleType;
        private Label lblVehicleModel;
        private TextBox txtVehicleModel;
        private Label lblEntryDate;
        private DateTimePicker dtpEntryDate;
        private GroupBox grpPackages;
        private RadioButton rdbBasic;
        private Label lblBasicDetail;
        private RadioButton rdbPremium;
        private Label lblPremiumDetail;
        private RadioButton rdbDeluxe;
        private Label lblDeluxeDetail;
        private CheckBox chkInteriorCleaning;
        private CheckBox chkTireShine;
        private CheckBox chkMember;
        private Panel pnlPrice;
        private Label lblWashPriceTitle;
        private Label lblWashPrice;
        private GroupBox grpDaily;
        private Label lblDailyCountTitle;
        private Label lblDailyCount;
        private Label lblDailyRevenueTitle;
        private Label lblDailyRevenue;
        private Label lblDailyWaterTitle;
        private Label lblDailyWater;
        private GroupBox grpWashProcess;
        private Panel pnlProcessState;
        private Label lblCurrentStageTitle;
        private Label lblCurrentStage;
        private Label lblElapsedTimeTitle;
        private Label lblElapsedTime;
        private Label lblRemainingTimeTitle;
        private Label lblRemainingTime;
        private Label lblPreWashTitle;
        private ProgressBar prgPreWash;
        private Label lblPreWashPercent;
        private Label lblFoamTitle;
        private ProgressBar prgFoam;
        private Label lblFoamPercent;
        private Label lblBrushTitle;
        private ProgressBar prgBrush;
        private Label lblBrushPercent;
        private Label lblRinseTitle;
        private ProgressBar prgRinse;
        private Label lblRinsePercent;
        private Label lblPolishTitle;
        private ProgressBar prgPolish;
        private Label lblPolishPercent;
        private Label lblDryTitle;
        private ProgressBar prgDry;
        private Label lblDryPercent;
        private Panel pnlOverall;
        private Label lblOverallTitle;
        private Label lblOverallPercent;
        private ProgressBar prgOverall;
        private Button btnStart;
        private Button btnPause;
        private Button btnStop;
        private Button btnReset;
        private GroupBox grpProcessLog;
        private ListBox lstProcessLog;
        private Button btnClearLog;
        private Button btnClose;
        private GroupBox grpBatch;
        private Label lblBatchCountTitle;
        private NumericUpDown nudBatchCount;
        private Button btnCalculateBatch;
        private Label lblBatchRevenueTitle;
        private Label lblBatchRevenue;
        private ListBox lstBatchReport;
        private GroupBox grpResources;
        private Label lblWaterStock;
        private TextBox txtWaterStock;
        private Label lblDetergentStock;
        private TextBox txtDetergentStock;
        private Button btnCalculateCapacity;
        private Label lblCapacityTitle;
        private Label lblCapacity;
        private Label lblRemainingWaterTitle;
        private Label lblRemainingWater;
        private Label lblRemainingDetergentTitle;
        private Label lblRemainingDetergent;
        private GroupBox grpQuality;
        private Label lblInitialQuality;
        private NumericUpDown nudInitialQuality;
        private Label lblTargetQuality;
        private NumericUpDown nudTargetQuality;
        private Label lblQualityIncrement;
        private NumericUpDown nudQualityIncrement;
        private Button btnQualityTest;
        private Label lblQualityTestCountTitle;
        private Label lblQualityTestCount;
        private Label lblFinalQualityTitle;
        private Label lblFinalQuality;
        private System.Windows.Forms.Timer timerWash;
        private System.Windows.Forms.Timer timerElapsedTime;
    }
}
