namespace Module04_Loops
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
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblClock = new System.Windows.Forms.Label();
            this.pnlCustomer = new System.Windows.Forms.Panel();
            this.lblCustomerTitle = new System.Windows.Forms.Label();
            this.lblCustomerNameCaption = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblPhoneCaption = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblBrandCaption = new System.Windows.Forms.Label();
            this.lblModelCaption = new System.Windows.Forms.Label();
            this.txtVehicleBrand = new System.Windows.Forms.TextBox();
            this.txtVehicleModel = new System.Windows.Forms.TextBox();
            this.lblVehicleTypeCaption = new System.Windows.Forms.Label();
            this.lblPlateCaption = new System.Windows.Forms.Label();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.pnlPlate = new System.Windows.Forms.Panel();
            this.lblPlateCountry = new System.Windows.Forms.Label();
            this.lblPlatePreview = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.pnlSettings = new System.Windows.Forms.Panel();
            this.lblSettingsTitle = new System.Windows.Forms.Label();
            this.lblPackageCaption = new System.Windows.Forms.Label();
            this.cmbWashPackage = new System.Windows.Forms.ComboBox();
            this.lblPriceCaption = new System.Windows.Forms.Label();
            this.lblDurationCaption = new System.Windows.Forms.Label();
            this.nudWashPrice = new System.Windows.Forms.NumericUpDown();
            this.nudWashInterval = new System.Windows.Forms.NumericUpDown();
            this.lblPackageHint = new System.Windows.Forms.Label();
            this.pnlWash = new System.Windows.Forms.Panel();
            this.lblWashTitle = new System.Windows.Forms.Label();
            this.lblWashStatus = new System.Windows.Forms.Label();
            this.lblPreWashCaption = new System.Windows.Forms.Label();
            this.prgPreWash = new System.Windows.Forms.ProgressBar();
            this.lblPreWashPercent = new System.Windows.Forms.Label();
            this.lblFoamCaption = new System.Windows.Forms.Label();
            this.prgFoam = new System.Windows.Forms.ProgressBar();
            this.lblFoamPercent = new System.Windows.Forms.Label();
            this.lblBrushCaption = new System.Windows.Forms.Label();
            this.prgBrush = new System.Windows.Forms.ProgressBar();
            this.lblBrushPercent = new System.Windows.Forms.Label();
            this.lblRinseCaption = new System.Windows.Forms.Label();
            this.prgRinse = new System.Windows.Forms.ProgressBar();
            this.lblRinsePercent = new System.Windows.Forms.Label();
            this.lblDryCaption = new System.Windows.Forms.Label();
            this.prgDry = new System.Windows.Forms.ProgressBar();
            this.lblDryPercent = new System.Windows.Forms.Label();
            this.lblOverallCaption = new System.Windows.Forms.Label();
            this.prgOverall = new System.Windows.Forms.ProgressBar();
            this.lblOverallPercent = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pnlReport = new System.Windows.Forms.Panel();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.lblElapsedCaption = new System.Windows.Forms.Label();
            this.lblElapsed = new System.Windows.Forms.Label();
            this.lblWashedCountCaption = new System.Windows.Forms.Label();
            this.lblWashedCount = new System.Windows.Forms.Label();
            this.lblDailyRevenueCaption = new System.Windows.Forms.Label();
            this.lblDailyRevenue = new System.Windows.Forms.Label();
            this.lstWashHistory = new System.Windows.Forms.ListBox();
            this.lblBatchCaption = new System.Windows.Forms.Label();
            this.nudBatchCount = new System.Windows.Forms.NumericUpDown();
            this.btnBatch = new System.Windows.Forms.Button();
            this.lblBatchResult = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblSystemStatus = new System.Windows.Forms.Label();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.timerWash = new System.Windows.Forms.Timer(this.components);
            this.timerElapsedTime = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.pnlPlate.SuspendLayout();
            this.pnlSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWashPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWashInterval)).BeginInit();
            this.pnlWash.SuspendLayout();
            this.pnlReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBatchCount)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblDate);
            this.pnlHeader.Controls.Add(this.lblClock);
            this.pnlHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2120, 144);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(36, 16);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(960, 64);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "AutoWash";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(216)))), ((int)(((byte)(231)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 82);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1000, 40);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "ARAÇ YIKAMA VE MÜŞTERİ TAKİP SİSTEMİ";
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(233)))), ((int)(((byte)(240)))));
            this.lblDate.Location = new System.Drawing.Point(1376, 24);
            this.lblDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(352, 92);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "--.--.----";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblClock
            // 
            this.lblClock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.lblClock.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblClock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(229)))), ((int)(((byte)(231)))));
            this.lblClock.Location = new System.Drawing.Point(1756, 18);
            this.lblClock.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(328, 102);
            this.lblClock.TabIndex = 3;
            this.lblClock.Text = "00:00:00";
            this.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCustomer.Controls.Add(this.lblCustomerTitle);
            this.pnlCustomer.Controls.Add(this.lblCustomerNameCaption);
            this.pnlCustomer.Controls.Add(this.txtCustomerName);
            this.pnlCustomer.Controls.Add(this.lblPhoneCaption);
            this.pnlCustomer.Controls.Add(this.txtPhone);
            this.pnlCustomer.Controls.Add(this.lblBrandCaption);
            this.pnlCustomer.Controls.Add(this.lblModelCaption);
            this.pnlCustomer.Controls.Add(this.txtVehicleBrand);
            this.pnlCustomer.Controls.Add(this.txtVehicleModel);
            this.pnlCustomer.Controls.Add(this.lblVehicleTypeCaption);
            this.pnlCustomer.Controls.Add(this.lblPlateCaption);
            this.pnlCustomer.Controls.Add(this.cmbVehicleType);
            this.pnlCustomer.Controls.Add(this.txtPlate);
            this.pnlCustomer.Controls.Add(this.pnlPlate);
            this.pnlCustomer.Controls.Add(this.btnRegister);
            this.pnlCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlCustomer.Location = new System.Drawing.Point(32, 172);
            this.pnlCustomer.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlCustomer.Name = "pnlCustomer";
            this.pnlCustomer.Size = new System.Drawing.Size(700, 700);
            this.pnlCustomer.TabIndex = 1;
            // 
            // lblCustomerTitle
            // 
            this.lblCustomerTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCustomerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblCustomerTitle.Location = new System.Drawing.Point(28, 20);
            this.lblCustomerTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomerTitle.Name = "lblCustomerTitle";
            this.lblCustomerTitle.Size = new System.Drawing.Size(644, 50);
            this.lblCustomerTitle.TabIndex = 0;
            this.lblCustomerTitle.Text = "01  /  Müşteri ve araç bilgileri";
            // 
            // lblCustomerNameCaption
            // 
            this.lblCustomerNameCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomerNameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblCustomerNameCaption.Location = new System.Drawing.Point(28, 84);
            this.lblCustomerNameCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomerNameCaption.Name = "lblCustomerNameCaption";
            this.lblCustomerNameCaption.Size = new System.Drawing.Size(300, 40);
            this.lblCustomerNameCaption.TabIndex = 1;
            this.lblCustomerNameCaption.Text = "Ad Soyad";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustomerName.Location = new System.Drawing.Point(28, 128);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(642, 39);
            this.txtCustomerName.TabIndex = 2;
            // 
            // lblPhoneCaption
            // 
            this.lblPhoneCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhoneCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblPhoneCaption.Location = new System.Drawing.Point(28, 190);
            this.lblPhoneCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPhoneCaption.Name = "lblPhoneCaption";
            this.lblPhoneCaption.Size = new System.Drawing.Size(300, 40);
            this.lblPhoneCaption.TabIndex = 3;
            this.lblPhoneCaption.Text = "Telefon";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhone.Location = new System.Drawing.Point(28, 234);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtPhone.Mask = "(999) 000-0000";
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(640, 39);
            this.txtPhone.TabIndex = 4;
            // 
            // lblBrandCaption
            // 
            this.lblBrandCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBrandCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblBrandCaption.Location = new System.Drawing.Point(28, 296);
            this.lblBrandCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrandCaption.Name = "lblBrandCaption";
            this.lblBrandCaption.Size = new System.Drawing.Size(308, 40);
            this.lblBrandCaption.TabIndex = 5;
            this.lblBrandCaption.Text = "Araç markası";
            // 
            // lblModelCaption
            // 
            this.lblModelCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModelCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblModelCaption.Location = new System.Drawing.Point(360, 296);
            this.lblModelCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblModelCaption.Name = "lblModelCaption";
            this.lblModelCaption.Size = new System.Drawing.Size(312, 40);
            this.lblModelCaption.TabIndex = 6;
            this.lblModelCaption.Text = "Model";
            // 
            // txtVehicleBrand
            // 
            this.txtVehicleBrand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVehicleBrand.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleBrand.Location = new System.Drawing.Point(28, 340);
            this.txtVehicleBrand.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVehicleBrand.Name = "txtVehicleBrand";
            this.txtVehicleBrand.Size = new System.Drawing.Size(306, 39);
            this.txtVehicleBrand.TabIndex = 7;
            // 
            // txtVehicleModel
            // 
            this.txtVehicleModel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVehicleModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleModel.Location = new System.Drawing.Point(360, 340);
            this.txtVehicleModel.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtVehicleModel.Name = "txtVehicleModel";
            this.txtVehicleModel.Size = new System.Drawing.Size(310, 39);
            this.txtVehicleModel.TabIndex = 8;
            // 
            // lblVehicleTypeCaption
            // 
            this.lblVehicleTypeCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleTypeCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblVehicleTypeCaption.Location = new System.Drawing.Point(28, 402);
            this.lblVehicleTypeCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVehicleTypeCaption.Name = "lblVehicleTypeCaption";
            this.lblVehicleTypeCaption.Size = new System.Drawing.Size(308, 40);
            this.lblVehicleTypeCaption.TabIndex = 9;
            this.lblVehicleTypeCaption.Text = "Araç türü";
            // 
            // lblPlateCaption
            // 
            this.lblPlateCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlateCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblPlateCaption.Location = new System.Drawing.Point(360, 402);
            this.lblPlateCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPlateCaption.Name = "lblPlateCaption";
            this.lblPlateCaption.Size = new System.Drawing.Size(312, 40);
            this.lblPlateCaption.TabIndex = 10;
            this.lblPlateCaption.Text = "Plaka";
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Otomobil",
            "SUV",
            "Hafif ticari"});
            this.cmbVehicleType.Location = new System.Drawing.Point(28, 446);
            this.cmbVehicleType.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(304, 40);
            this.cmbVehicleType.TabIndex = 11;
            // 
            // txtPlate
            // 
            this.txtPlate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPlate.Location = new System.Drawing.Point(360, 446);
            this.txtPlate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtPlate.MaxLength = 12;
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(310, 39);
            this.txtPlate.TabIndex = 12;
            // 
            // pnlPlate
            // 
            this.pnlPlate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.pnlPlate.Controls.Add(this.lblPlateCountry);
            this.pnlPlate.Controls.Add(this.lblPlatePreview);
            this.pnlPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlPlate.Location = new System.Drawing.Point(28, 528);
            this.pnlPlate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlPlate.Name = "pnlPlate";
            this.pnlPlate.Size = new System.Drawing.Size(644, 96);
            this.pnlPlate.TabIndex = 13;
            // 
            // lblPlateCountry
            // 
            this.lblPlateCountry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(85)))), ((int)(((byte)(165)))));
            this.lblPlateCountry.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPlateCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblPlateCountry.Location = new System.Drawing.Point(4, 4);
            this.lblPlateCountry.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPlateCountry.Name = "lblPlateCountry";
            this.lblPlateCountry.Size = new System.Drawing.Size(80, 88);
            this.lblPlateCountry.TabIndex = 0;
            this.lblPlateCountry.Text = "TR";
            this.lblPlateCountry.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPlatePreview
            // 
            this.lblPlatePreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblPlatePreview.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblPlatePreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.lblPlatePreview.Location = new System.Drawing.Point(84, 4);
            this.lblPlatePreview.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPlatePreview.Name = "lblPlatePreview";
            this.lblPlatePreview.Size = new System.Drawing.Size(556, 88);
            this.lblPlatePreview.TabIndex = 1;
            this.lblPlatePreview.Text = "00 AAA 000";
            this.lblPlatePreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(124)))), ((int)(((byte)(167)))));
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRegister.Location = new System.Drawing.Point(28, 636);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(644, 50);
            this.btnRegister.TabIndex = 14;
            this.btnRegister.Text = "Araç Bilgilerini Kaydet";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // pnlSettings
            // 
            this.pnlSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSettings.Controls.Add(this.lblSettingsTitle);
            this.pnlSettings.Controls.Add(this.lblPackageCaption);
            this.pnlSettings.Controls.Add(this.cmbWashPackage);
            this.pnlSettings.Controls.Add(this.lblPriceCaption);
            this.pnlSettings.Controls.Add(this.lblDurationCaption);
            this.pnlSettings.Controls.Add(this.nudWashPrice);
            this.pnlSettings.Controls.Add(this.nudWashInterval);
            this.pnlSettings.Controls.Add(this.lblPackageHint);
            this.pnlSettings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlSettings.Location = new System.Drawing.Point(32, 896);
            this.pnlSettings.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlSettings.Name = "pnlSettings";
            this.pnlSettings.Size = new System.Drawing.Size(700, 328);
            this.pnlSettings.TabIndex = 2;
            // 
            // lblSettingsTitle
            // 
            this.lblSettingsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSettingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblSettingsTitle.Location = new System.Drawing.Point(28, 16);
            this.lblSettingsTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSettingsTitle.Name = "lblSettingsTitle";
            this.lblSettingsTitle.Size = new System.Drawing.Size(644, 50);
            this.lblSettingsTitle.TabIndex = 0;
            this.lblSettingsTitle.Text = "02  /  Yıkama paketi";
            // 
            // lblPackageCaption
            // 
            this.lblPackageCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPackageCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblPackageCaption.Location = new System.Drawing.Point(28, 74);
            this.lblPackageCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPackageCaption.Name = "lblPackageCaption";
            this.lblPackageCaption.Size = new System.Drawing.Size(300, 36);
            this.lblPackageCaption.TabIndex = 1;
            this.lblPackageCaption.Text = "Paket seçimi";
            // 
            // cmbWashPackage
            // 
            this.cmbWashPackage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWashPackage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbWashPackage.Items.AddRange(new object[] {
            "Standart Yıkama",
            "Detaylı Yıkama",
            "Premium Yıkama"});
            this.cmbWashPackage.Location = new System.Drawing.Point(28, 114);
            this.cmbWashPackage.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbWashPackage.Name = "cmbWashPackage";
            this.cmbWashPackage.Size = new System.Drawing.Size(640, 40);
            this.cmbWashPackage.TabIndex = 2;
            this.cmbWashPackage.SelectedIndexChanged += new System.EventHandler(this.cmbWashPackage_SelectedIndexChanged);
            // 
            // lblPriceCaption
            // 
            this.lblPriceCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPriceCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblPriceCaption.Location = new System.Drawing.Point(28, 176);
            this.lblPriceCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPriceCaption.Name = "lblPriceCaption";
            this.lblPriceCaption.Size = new System.Drawing.Size(308, 36);
            this.lblPriceCaption.TabIndex = 3;
            this.lblPriceCaption.Text = "Paket ücreti (TL)";
            // 
            // lblDurationCaption
            // 
            this.lblDurationCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDurationCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblDurationCaption.Location = new System.Drawing.Point(360, 176);
            this.lblDurationCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDurationCaption.Name = "lblDurationCaption";
            this.lblDurationCaption.Size = new System.Drawing.Size(312, 36);
            this.lblDurationCaption.TabIndex = 4;
            this.lblDurationCaption.Text = "Aşama hızı (ms)";
            // 
            // nudWashPrice
            // 
            this.nudWashPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudWashPrice.Location = new System.Drawing.Point(28, 216);
            this.nudWashPrice.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudWashPrice.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudWashPrice.Name = "nudWashPrice";
            this.nudWashPrice.Size = new System.Drawing.Size(308, 39);
            this.nudWashPrice.TabIndex = 5;
            this.nudWashPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudWashPrice.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // nudWashInterval
            // 
            this.nudWashInterval.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudWashInterval.Location = new System.Drawing.Point(360, 216);
            this.nudWashInterval.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudWashInterval.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nudWashInterval.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudWashInterval.Name = "nudWashInterval";
            this.nudWashInterval.Size = new System.Drawing.Size(312, 39);
            this.nudWashInterval.TabIndex = 6;
            this.nudWashInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudWashInterval.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            // 
            // lblPackageHint
            // 
            this.lblPackageHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPackageHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblPackageHint.Location = new System.Drawing.Point(28, 278);
            this.lblPackageHint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPackageHint.Name = "lblPackageHint";
            this.lblPackageHint.Size = new System.Drawing.Size(644, 36);
            this.lblPackageHint.TabIndex = 7;
            this.lblPackageHint.Text = "Örnek ücret ve hız değiştirilebilir.";
            // 
            // pnlWash
            // 
            this.pnlWash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlWash.Controls.Add(this.lblWashTitle);
            this.pnlWash.Controls.Add(this.lblWashStatus);
            this.pnlWash.Controls.Add(this.lblPreWashCaption);
            this.pnlWash.Controls.Add(this.prgPreWash);
            this.pnlWash.Controls.Add(this.lblPreWashPercent);
            this.pnlWash.Controls.Add(this.lblFoamCaption);
            this.pnlWash.Controls.Add(this.prgFoam);
            this.pnlWash.Controls.Add(this.lblFoamPercent);
            this.pnlWash.Controls.Add(this.lblBrushCaption);
            this.pnlWash.Controls.Add(this.prgBrush);
            this.pnlWash.Controls.Add(this.lblBrushPercent);
            this.pnlWash.Controls.Add(this.lblRinseCaption);
            this.pnlWash.Controls.Add(this.prgRinse);
            this.pnlWash.Controls.Add(this.lblRinsePercent);
            this.pnlWash.Controls.Add(this.lblDryCaption);
            this.pnlWash.Controls.Add(this.prgDry);
            this.pnlWash.Controls.Add(this.lblDryPercent);
            this.pnlWash.Controls.Add(this.lblOverallCaption);
            this.pnlWash.Controls.Add(this.prgOverall);
            this.pnlWash.Controls.Add(this.lblOverallPercent);
            this.pnlWash.Controls.Add(this.btnStart);
            this.pnlWash.Controls.Add(this.btnStop);
            this.pnlWash.Controls.Add(this.btnReset);
            this.pnlWash.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlWash.Location = new System.Drawing.Point(756, 172);
            this.pnlWash.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlWash.Name = "pnlWash";
            this.pnlWash.Size = new System.Drawing.Size(1332, 676);
            this.pnlWash.TabIndex = 3;
            // 
            // lblWashTitle
            // 
            this.lblWashTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblWashTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblWashTitle.Location = new System.Drawing.Point(32, 20);
            this.lblWashTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWashTitle.Name = "lblWashTitle";
            this.lblWashTitle.Size = new System.Drawing.Size(900, 50);
            this.lblWashTitle.TabIndex = 0;
            this.lblWashTitle.Text = "03  /  Canlı yıkama ekranı";
            // 
            // lblWashStatus
            // 
            this.lblWashStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(241)))), ((int)(((byte)(245)))));
            this.lblWashStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWashStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblWashStatus.Location = new System.Drawing.Point(930, 20);
            this.lblWashStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWashStatus.Name = "lblWashStatus";
            this.lblWashStatus.Size = new System.Drawing.Size(370, 50);
            this.lblWashStatus.TabIndex = 1;
            this.lblWashStatus.Text = "BEKLENİYOR";
            this.lblWashStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPreWashCaption
            // 
            this.lblPreWashCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreWashCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.lblPreWashCaption.Location = new System.Drawing.Point(32, 92);
            this.lblPreWashCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPreWashCaption.Name = "lblPreWashCaption";
            this.lblPreWashCaption.Size = new System.Drawing.Size(276, 50);
            this.lblPreWashCaption.TabIndex = 2;
            this.lblPreWashCaption.Text = "01  Ön yıkama";
            // 
            // prgPreWash
            // 
            this.prgPreWash.Location = new System.Drawing.Point(320, 98);
            this.prgPreWash.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgPreWash.Name = "prgPreWash";
            this.prgPreWash.Size = new System.Drawing.Size(870, 40);
            this.prgPreWash.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgPreWash.TabIndex = 3;
            // 
            // lblPreWashPercent
            // 
            this.lblPreWashPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreWashPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblPreWashPercent.Location = new System.Drawing.Point(1204, 92);
            this.lblPreWashPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPreWashPercent.Name = "lblPreWashPercent";
            this.lblPreWashPercent.Size = new System.Drawing.Size(96, 50);
            this.lblPreWashPercent.TabIndex = 4;
            this.lblPreWashPercent.Text = "%0";
            this.lblPreWashPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFoamCaption
            // 
            this.lblFoamCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFoamCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.lblFoamCaption.Location = new System.Drawing.Point(32, 174);
            this.lblFoamCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFoamCaption.Name = "lblFoamCaption";
            this.lblFoamCaption.Size = new System.Drawing.Size(276, 50);
            this.lblFoamCaption.TabIndex = 5;
            this.lblFoamCaption.Text = "02  Köpükleme";
            // 
            // prgFoam
            // 
            this.prgFoam.Location = new System.Drawing.Point(320, 180);
            this.prgFoam.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgFoam.Name = "prgFoam";
            this.prgFoam.Size = new System.Drawing.Size(870, 40);
            this.prgFoam.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgFoam.TabIndex = 6;
            // 
            // lblFoamPercent
            // 
            this.lblFoamPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFoamPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblFoamPercent.Location = new System.Drawing.Point(1204, 174);
            this.lblFoamPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFoamPercent.Name = "lblFoamPercent";
            this.lblFoamPercent.Size = new System.Drawing.Size(96, 50);
            this.lblFoamPercent.TabIndex = 7;
            this.lblFoamPercent.Text = "%0";
            this.lblFoamPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBrushCaption
            // 
            this.lblBrushCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrushCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.lblBrushCaption.Location = new System.Drawing.Point(32, 256);
            this.lblBrushCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrushCaption.Name = "lblBrushCaption";
            this.lblBrushCaption.Size = new System.Drawing.Size(276, 50);
            this.lblBrushCaption.TabIndex = 8;
            this.lblBrushCaption.Text = "03  Fırçalama";
            // 
            // prgBrush
            // 
            this.prgBrush.Location = new System.Drawing.Point(320, 262);
            this.prgBrush.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgBrush.Name = "prgBrush";
            this.prgBrush.Size = new System.Drawing.Size(870, 40);
            this.prgBrush.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgBrush.TabIndex = 9;
            // 
            // lblBrushPercent
            // 
            this.lblBrushPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrushPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblBrushPercent.Location = new System.Drawing.Point(1204, 256);
            this.lblBrushPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrushPercent.Name = "lblBrushPercent";
            this.lblBrushPercent.Size = new System.Drawing.Size(96, 50);
            this.lblBrushPercent.TabIndex = 10;
            this.lblBrushPercent.Text = "%0";
            this.lblBrushPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRinseCaption
            // 
            this.lblRinseCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRinseCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.lblRinseCaption.Location = new System.Drawing.Point(32, 338);
            this.lblRinseCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRinseCaption.Name = "lblRinseCaption";
            this.lblRinseCaption.Size = new System.Drawing.Size(276, 50);
            this.lblRinseCaption.TabIndex = 11;
            this.lblRinseCaption.Text = "04  Durulama";
            // 
            // prgRinse
            // 
            this.prgRinse.Location = new System.Drawing.Point(320, 344);
            this.prgRinse.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgRinse.Name = "prgRinse";
            this.prgRinse.Size = new System.Drawing.Size(870, 40);
            this.prgRinse.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgRinse.TabIndex = 12;
            // 
            // lblRinsePercent
            // 
            this.lblRinsePercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRinsePercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblRinsePercent.Location = new System.Drawing.Point(1204, 338);
            this.lblRinsePercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRinsePercent.Name = "lblRinsePercent";
            this.lblRinsePercent.Size = new System.Drawing.Size(96, 50);
            this.lblRinsePercent.TabIndex = 13;
            this.lblRinsePercent.Text = "%0";
            this.lblRinsePercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDryCaption
            // 
            this.lblDryCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDryCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.lblDryCaption.Location = new System.Drawing.Point(32, 420);
            this.lblDryCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDryCaption.Name = "lblDryCaption";
            this.lblDryCaption.Size = new System.Drawing.Size(276, 50);
            this.lblDryCaption.TabIndex = 14;
            this.lblDryCaption.Text = "05  Kurutma";
            // 
            // prgDry
            // 
            this.prgDry.Location = new System.Drawing.Point(320, 426);
            this.prgDry.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgDry.Name = "prgDry";
            this.prgDry.Size = new System.Drawing.Size(870, 40);
            this.prgDry.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgDry.TabIndex = 15;
            // 
            // lblDryPercent
            // 
            this.lblDryPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDryPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblDryPercent.Location = new System.Drawing.Point(1204, 420);
            this.lblDryPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDryPercent.Name = "lblDryPercent";
            this.lblDryPercent.Size = new System.Drawing.Size(96, 50);
            this.lblDryPercent.TabIndex = 16;
            this.lblDryPercent.Text = "%0";
            this.lblDryPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOverallCaption
            // 
            this.lblOverallCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOverallCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblOverallCaption.Location = new System.Drawing.Point(32, 510);
            this.lblOverallCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOverallCaption.Name = "lblOverallCaption";
            this.lblOverallCaption.Size = new System.Drawing.Size(276, 44);
            this.lblOverallCaption.TabIndex = 17;
            this.lblOverallCaption.Text = "Genel ilerleme";
            // 
            // prgOverall
            // 
            this.prgOverall.Location = new System.Drawing.Point(320, 514);
            this.prgOverall.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.prgOverall.Name = "prgOverall";
            this.prgOverall.Size = new System.Drawing.Size(870, 38);
            this.prgOverall.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgOverall.TabIndex = 18;
            // 
            // lblOverallPercent
            // 
            this.lblOverallPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOverallPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblOverallPercent.Location = new System.Drawing.Point(1204, 510);
            this.lblOverallPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOverallPercent.Name = "lblOverallPercent";
            this.lblOverallPercent.Size = new System.Drawing.Size(96, 44);
            this.lblOverallPercent.TabIndex = 19;
            this.lblOverallPercent.Text = "%0";
            this.lblOverallPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnStart.Location = new System.Drawing.Point(32, 582);
            this.btnStart.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(404, 66);
            this.btnStart.TabIndex = 20;
            this.btnStart.Text = "Yıkamayı Başlat";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(109)))), ((int)(((byte)(25)))));
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnStop.Location = new System.Drawing.Point(460, 582);
            this.btnStop.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(404, 66);
            this.btnStop.TabIndex = 21;
            this.btnStop.Text = "Durdur";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReset.Location = new System.Drawing.Point(888, 582);
            this.btnReset.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(412, 66);
            this.btnReset.TabIndex = 22;
            this.btnReset.Text = "Sıfırla";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // pnlReport
            // 
            this.pnlReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlReport.Controls.Add(this.lblReportTitle);
            this.pnlReport.Controls.Add(this.lblElapsedCaption);
            this.pnlReport.Controls.Add(this.lblElapsed);
            this.pnlReport.Controls.Add(this.lblWashedCountCaption);
            this.pnlReport.Controls.Add(this.lblWashedCount);
            this.pnlReport.Controls.Add(this.lblDailyRevenueCaption);
            this.pnlReport.Controls.Add(this.lblDailyRevenue);
            this.pnlReport.Controls.Add(this.lstWashHistory);
            this.pnlReport.Controls.Add(this.lblBatchCaption);
            this.pnlReport.Controls.Add(this.nudBatchCount);
            this.pnlReport.Controls.Add(this.btnBatch);
            this.pnlReport.Controls.Add(this.lblBatchResult);
            this.pnlReport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlReport.Location = new System.Drawing.Point(756, 872);
            this.pnlReport.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlReport.Name = "pnlReport";
            this.pnlReport.Size = new System.Drawing.Size(1332, 352);
            this.pnlReport.TabIndex = 4;
            // 
            // lblReportTitle
            // 
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblReportTitle.Location = new System.Drawing.Point(32, 16);
            this.lblReportTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(1268, 50);
            this.lblReportTitle.TabIndex = 0;
            this.lblReportTitle.Text = "04  /  Günlük işlemler ve sayaçlar";
            // 
            // lblElapsedCaption
            // 
            this.lblElapsedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblElapsedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblElapsedCaption.Location = new System.Drawing.Point(32, 80);
            this.lblElapsedCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblElapsedCaption.Name = "lblElapsedCaption";
            this.lblElapsedCaption.Size = new System.Drawing.Size(412, 38);
            this.lblElapsedCaption.TabIndex = 1;
            this.lblElapsedCaption.Text = "Geçen süre";
            // 
            // lblElapsed
            // 
            this.lblElapsed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.lblElapsed.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblElapsed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblElapsed.Location = new System.Drawing.Point(32, 120);
            this.lblElapsed.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblElapsed.Name = "lblElapsed";
            this.lblElapsed.Size = new System.Drawing.Size(412, 62);
            this.lblElapsed.TabIndex = 2;
            this.lblElapsed.Text = "00:00";
            this.lblElapsed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWashedCountCaption
            // 
            this.lblWashedCountCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWashedCountCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblWashedCountCaption.Location = new System.Drawing.Point(460, 80);
            this.lblWashedCountCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWashedCountCaption.Name = "lblWashedCountCaption";
            this.lblWashedCountCaption.Size = new System.Drawing.Size(412, 38);
            this.lblWashedCountCaption.TabIndex = 3;
            this.lblWashedCountCaption.Text = "Yıkanan araç";
            // 
            // lblWashedCount
            // 
            this.lblWashedCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.lblWashedCount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblWashedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblWashedCount.Location = new System.Drawing.Point(460, 120);
            this.lblWashedCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWashedCount.Name = "lblWashedCount";
            this.lblWashedCount.Size = new System.Drawing.Size(412, 62);
            this.lblWashedCount.TabIndex = 4;
            this.lblWashedCount.Text = "0";
            this.lblWashedCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDailyRevenueCaption
            // 
            this.lblDailyRevenueCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDailyRevenueCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblDailyRevenueCaption.Location = new System.Drawing.Point(888, 80);
            this.lblDailyRevenueCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyRevenueCaption.Name = "lblDailyRevenueCaption";
            this.lblDailyRevenueCaption.Size = new System.Drawing.Size(412, 38);
            this.lblDailyRevenueCaption.TabIndex = 5;
            this.lblDailyRevenueCaption.Text = "Günlük kazanç";
            // 
            // lblDailyRevenue
            // 
            this.lblDailyRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.lblDailyRevenue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDailyRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.lblDailyRevenue.Location = new System.Drawing.Point(888, 120);
            this.lblDailyRevenue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyRevenue.Name = "lblDailyRevenue";
            this.lblDailyRevenue.Size = new System.Drawing.Size(412, 62);
            this.lblDailyRevenue.TabIndex = 6;
            this.lblDailyRevenue.Text = "0,00 TL";
            this.lblDailyRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstWashHistory
            // 
            this.lstWashHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstWashHistory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstWashHistory.HorizontalScrollbar = true;
            this.lstWashHistory.IntegralHeight = false;
            this.lstWashHistory.ItemHeight = 32;
            this.lstWashHistory.Location = new System.Drawing.Point(32, 202);
            this.lstWashHistory.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lstWashHistory.Name = "lstWashHistory";
            this.lstWashHistory.Size = new System.Drawing.Size(846, 120);
            this.lstWashHistory.TabIndex = 7;
            // 
            // lblBatchCaption
            // 
            this.lblBatchCaption.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBatchCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(103)))), ((int)(((byte)(121)))));
            this.lblBatchCaption.Location = new System.Drawing.Point(904, 198);
            this.lblBatchCaption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBatchCaption.Name = "lblBatchCaption";
            this.lblBatchCaption.Size = new System.Drawing.Size(396, 36);
            this.lblBatchCaption.TabIndex = 8;
            this.lblBatchCaption.Text = "Toplu yıkama adedi (For)";
            // 
            // nudBatchCount
            // 
            this.nudBatchCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudBatchCount.Location = new System.Drawing.Point(904, 238);
            this.nudBatchCount.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudBatchCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBatchCount.Name = "nudBatchCount";
            this.nudBatchCount.Size = new System.Drawing.Size(124, 39);
            this.nudBatchCount.TabIndex = 9;
            this.nudBatchCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudBatchCount.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnBatch
            // 
            this.btnBatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(124)))), ((int)(((byte)(167)))));
            this.btnBatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatch.FlatAppearance.BorderSize = 0;
            this.btnBatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBatch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnBatch.Location = new System.Drawing.Point(1044, 234);
            this.btnBatch.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnBatch.Name = "btnBatch";
            this.btnBatch.Size = new System.Drawing.Size(256, 54);
            this.btnBatch.TabIndex = 10;
            this.btnBatch.Text = "Toplu Hesapla";
            this.btnBatch.UseVisualStyleBackColor = false;
            // 
            // lblBatchResult
            // 
            this.lblBatchResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBatchResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lblBatchResult.Location = new System.Drawing.Point(904, 290);
            this.lblBatchResult.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBatchResult.Name = "lblBatchResult";
            this.lblBatchResult.Size = new System.Drawing.Size(396, 36);
            this.lblBatchResult.TabIndex = 11;
            this.lblBatchResult.Text = "Toplam: 0,00 TL";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(71)))));
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Controls.Add(this.lblSystemStatus);
            this.pnlFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlFooter.Location = new System.Drawing.Point(0, 1248);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(2120, 52);
            this.pnlFooter.TabIndex = 5;
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(214)))), ((int)(((byte)(225)))));
            this.lblFooter.Location = new System.Drawing.Point(32, 4);
            this.lblFooter.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(1300, 44);
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "AutoWash  |  Module 04 - Loops  |  V1.0";
            // 
            // lblSystemStatus
            // 
            this.lblSystemStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSystemStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(229)))), ((int)(((byte)(231)))));
            this.lblSystemStatus.Location = new System.Drawing.Point(1440, 4);
            this.lblSystemStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSystemStatus.Name = "lblSystemStatus";
            this.lblSystemStatus.Size = new System.Drawing.Size(648, 44);
            this.lblSystemStatus.TabIndex = 1;
            this.lblSystemStatus.Text = "Sistem hazır";
            this.lblSystemStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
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
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(2120, 1300);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCustomer);
            this.Controls.Add(this.pnlSettings);
            this.Controls.Add(this.pnlWash);
            this.Controls.Add(this.pnlReport);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.MaximizeBox = false;
            this.Name = "FrmAutoWash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutoWash - Araç Yıkama Yönetim Sistemi";
            this.Load += new System.EventHandler(this.FrmAutoWash_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.pnlPlate.ResumeLayout(false);
            this.pnlSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudWashPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWashInterval)).EndInit();
            this.pnlWash.ResumeLayout(false);
            this.pnlReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudBatchCount)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Panel pnlCustomer;
        private System.Windows.Forms.Label lblCustomerTitle;
        private System.Windows.Forms.Label lblCustomerNameCaption;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblPhoneCaption;
        private System.Windows.Forms.MaskedTextBox txtPhone;
        private System.Windows.Forms.Label lblBrandCaption;
        private System.Windows.Forms.Label lblModelCaption;
        private System.Windows.Forms.TextBox txtVehicleBrand;
        private System.Windows.Forms.TextBox txtVehicleModel;
        private System.Windows.Forms.Label lblVehicleTypeCaption;
        private System.Windows.Forms.Label lblPlateCaption;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Panel pnlPlate;
        private System.Windows.Forms.Label lblPlateCountry;
        private System.Windows.Forms.Label lblPlatePreview;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Panel pnlSettings;
        private System.Windows.Forms.Label lblSettingsTitle;
        private System.Windows.Forms.Label lblPackageCaption;
        private System.Windows.Forms.ComboBox cmbWashPackage;
        private System.Windows.Forms.Label lblPriceCaption;
        private System.Windows.Forms.Label lblDurationCaption;
        private System.Windows.Forms.NumericUpDown nudWashPrice;
        private System.Windows.Forms.NumericUpDown nudWashInterval;
        private System.Windows.Forms.Label lblPackageHint;
        private System.Windows.Forms.Panel pnlWash;
        private System.Windows.Forms.Label lblWashTitle;
        private System.Windows.Forms.Label lblWashStatus;
        private System.Windows.Forms.Label lblPreWashCaption;
        private System.Windows.Forms.ProgressBar prgPreWash;
        private System.Windows.Forms.Label lblPreWashPercent;
        private System.Windows.Forms.Label lblFoamCaption;
        private System.Windows.Forms.ProgressBar prgFoam;
        private System.Windows.Forms.Label lblFoamPercent;
        private System.Windows.Forms.Label lblBrushCaption;
        private System.Windows.Forms.ProgressBar prgBrush;
        private System.Windows.Forms.Label lblBrushPercent;
        private System.Windows.Forms.Label lblRinseCaption;
        private System.Windows.Forms.ProgressBar prgRinse;
        private System.Windows.Forms.Label lblRinsePercent;
        private System.Windows.Forms.Label lblDryCaption;
        private System.Windows.Forms.ProgressBar prgDry;
        private System.Windows.Forms.Label lblDryPercent;
        private System.Windows.Forms.Label lblOverallCaption;
        private System.Windows.Forms.ProgressBar prgOverall;
        private System.Windows.Forms.Label lblOverallPercent;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel pnlReport;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.Label lblElapsedCaption;
        private System.Windows.Forms.Label lblElapsed;
        private System.Windows.Forms.Label lblWashedCountCaption;
        private System.Windows.Forms.Label lblWashedCount;
        private System.Windows.Forms.Label lblDailyRevenueCaption;
        private System.Windows.Forms.Label lblDailyRevenue;
        private System.Windows.Forms.ListBox lstWashHistory;
        private System.Windows.Forms.Label lblBatchCaption;
        private System.Windows.Forms.NumericUpDown nudBatchCount;
        private System.Windows.Forms.Button btnBatch;
        private System.Windows.Forms.Label lblBatchResult;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label lblSystemStatus;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Timer timerWash;
        private System.Windows.Forms.Timer timerElapsedTime;
    }
}
