using System.Drawing;
using System.Windows.Forms;

namespace Module03_Variables
{
    partial class FrmCarRental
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCarRental));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblCompanyName = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.mskPhoneNumber = new System.Windows.Forms.MaskedTextBox();
            this.lblReservationNumber = new System.Windows.Forms.Label();
            this.txtReservationNumber = new System.Windows.Forms.TextBox();
            this.lblCustomerType = new System.Windows.Forms.Label();
            this.rdbIndividual = new System.Windows.Forms.RadioButton();
            this.rdbCorporate = new System.Windows.Forms.RadioButton();
            this.grpVehicle = new System.Windows.Forms.GroupBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.lblFuelType = new System.Windows.Forms.Label();
            this.cmbFuelType = new System.Windows.Forms.ComboBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.mskPlate = new System.Windows.Forms.MaskedTextBox();
            this.lblSegment = new System.Windows.Forms.Label();
            this.txtSegment = new System.Windows.Forms.TextBox();
            this.lblModelYear = new System.Windows.Forms.Label();
            this.txtModelYear = new System.Windows.Forms.TextBox();
            this.lblSeatCount = new System.Windows.Forms.Label();
            this.txtSeatCount = new System.Windows.Forms.TextBox();
            this.picVehicle = new System.Windows.Forms.PictureBox();
            this.lblVehicleImage = new System.Windows.Forms.Label();
            this.grpRental = new System.Windows.Forms.GroupBox();
            this.lblRentalDate = new System.Windows.Forms.Label();
            this.dtpRentalDate = new System.Windows.Forms.DateTimePicker();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblRentalDays = new System.Windows.Forms.Label();
            this.txtRentalDays = new System.Windows.Forms.TextBox();
            this.lblDailyPrice = new System.Windows.Forms.Label();
            this.txtDailyPrice = new System.Windows.Forms.TextBox();
            this.lblDailyInsurance = new System.Windows.Forms.Label();
            this.txtDailyInsurance = new System.Windows.Forms.TextBox();
            this.lblDiscountRate = new System.Windows.Forms.Label();
            this.txtDiscountRate = new System.Windows.Forms.TextBox();
            this.chkPaymentCompleted = new System.Windows.Forms.CheckBox();
            this.chkVehicleReturned = new System.Windows.Forms.CheckBox();
            this.grpMileageFuel = new System.Windows.Forms.GroupBox();
            this.lblStartMileage = new System.Windows.Forms.Label();
            this.txtStartMileage = new System.Windows.Forms.TextBox();
            this.lblEndMileage = new System.Windows.Forms.Label();
            this.txtEndMileage = new System.Windows.Forms.TextBox();
            this.lblFuelConsumption = new System.Windows.Forms.Label();
            this.txtFuelConsumption = new System.Windows.Forms.TextBox();
            this.lblFuelPrice = new System.Windows.Forms.Label();
            this.txtFuelPrice = new System.Windows.Forms.TextBox();
            this.lblFuelLevel = new System.Windows.Forms.Label();
            this.txtFuelLevel = new System.Windows.Forms.TextBox();
            this.pnlFuelResults = new System.Windows.Forms.Panel();
            this.lblUsedMileageTitle = new System.Windows.Forms.Label();
            this.lblUsedMileage = new System.Windows.Forms.Label();
            this.lblEstimatedFuelTitle = new System.Windows.Forms.Label();
            this.lblEstimatedFuel = new System.Windows.Forms.Label();
            this.lblFuelCostTitle = new System.Windows.Forms.Label();
            this.lblFuelCost = new System.Windows.Forms.Label();
            this.grpFinancial = new System.Windows.Forms.GroupBox();
            this.lblRentalTotalTitle = new System.Windows.Forms.Label();
            this.lblRentalTotal = new System.Windows.Forms.Label();
            this.lblInsuranceTotalTitle = new System.Windows.Forms.Label();
            this.lblInsuranceTotal = new System.Windows.Forms.Label();
            this.lblSubtotalTitle = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscountAmountTitle = new System.Windows.Forms.Label();
            this.lblDiscountAmount = new System.Windows.Forms.Label();
            this.lblDiscountedTotalTitle = new System.Windows.Forms.Label();
            this.lblDiscountedTotal = new System.Windows.Forms.Label();
            this.lblTaxAmountTitle = new System.Windows.Forms.Label();
            this.lblTaxAmount = new System.Windows.Forms.Label();
            this.pnlGrandTotal = new System.Windows.Forms.Panel();
            this.lblGrandTotalTitle = new System.Windows.Forms.Label();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.rtbNotes = new System.Windows.Forms.RichTextBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lstRentalSummary = new System.Windows.Forms.ListBox();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnShowSummary = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpCustomer.SuspendLayout();
            this.grpVehicle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).BeginInit();
            this.grpRental.SuspendLayout();
            this.grpMileageFuel.SuspendLayout();
            this.pnlFuelResults.SuspendLayout();
            this.grpFinancial.SuspendLayout();
            this.pnlGrandTotal.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.pnlHeader.Controls.Add(this.lblCompanyName);
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2300, 156);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblCompanyName.ForeColor = System.Drawing.Color.White;
            this.lblCompanyName.Location = new System.Drawing.Point(40, 16);
            this.lblCompanyName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.Size = new System.Drawing.Size(900, 80);
            this.lblCompanyName.TabIndex = 0;
            this.lblCompanyName.Text = "NovaDrive";
            this.lblCompanyName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(219)))), ((int)(((byte)(236)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(46, 96);
            this.lblHeaderSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(1420, 44);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Araç Kiralama ve Teslimat Sistemi";
            this.lblHeaderSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpCustomer
            // 
            this.grpCustomer.BackColor = System.Drawing.Color.White;
            this.grpCustomer.Controls.Add(this.lblCustomerName);
            this.grpCustomer.Controls.Add(this.txtCustomerName);
            this.grpCustomer.Controls.Add(this.lblPhoneNumber);
            this.grpCustomer.Controls.Add(this.mskPhoneNumber);
            this.grpCustomer.Controls.Add(this.lblReservationNumber);
            this.grpCustomer.Controls.Add(this.txtReservationNumber);
            this.grpCustomer.Controls.Add(this.lblCustomerType);
            this.grpCustomer.Controls.Add(this.rdbIndividual);
            this.grpCustomer.Controls.Add(this.rdbCorporate);
            this.grpCustomer.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.grpCustomer.Location = new System.Drawing.Point(32, 180);
            this.grpCustomer.Margin = new System.Windows.Forms.Padding(6);
            this.grpCustomer.Name = "grpCustomer";
            this.grpCustomer.Padding = new System.Windows.Forms.Padding(6);
            this.grpCustomer.Size = new System.Drawing.Size(720, 380);
            this.grpCustomer.TabIndex = 1;
            this.grpCustomer.TabStop = false;
            this.grpCustomer.Text = "Müşteri Bilgileri";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblCustomerName.Location = new System.Drawing.Point(24, 56);
            this.lblCustomerName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(266, 52);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "Ad Soyad:";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BackColor = System.Drawing.Color.White;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtCustomerName.Location = new System.Drawing.Point(300, 56);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(6);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(388, 43);
            this.txtCustomerName.TabIndex = 1;
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblPhoneNumber.Location = new System.Drawing.Point(24, 124);
            this.lblPhoneNumber.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(266, 52);
            this.lblPhoneNumber.TabIndex = 2;
            this.lblPhoneNumber.Text = "Telefon:";
            this.lblPhoneNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mskPhoneNumber
            // 
            this.mskPhoneNumber.BackColor = System.Drawing.Color.White;
            this.mskPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.mskPhoneNumber.Location = new System.Drawing.Point(300, 124);
            this.mskPhoneNumber.Margin = new System.Windows.Forms.Padding(6);
            this.mskPhoneNumber.Mask = "(000) 000 00 00";
            this.mskPhoneNumber.Name = "mskPhoneNumber";
            this.mskPhoneNumber.Size = new System.Drawing.Size(388, 43);
            this.mskPhoneNumber.TabIndex = 3;
            // 
            // lblReservationNumber
            // 
            this.lblReservationNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReservationNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblReservationNumber.Location = new System.Drawing.Point(24, 192);
            this.lblReservationNumber.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblReservationNumber.Name = "lblReservationNumber";
            this.lblReservationNumber.Size = new System.Drawing.Size(266, 52);
            this.lblReservationNumber.TabIndex = 4;
            this.lblReservationNumber.Text = "Rezervasyon No:";
            this.lblReservationNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReservationNumber
            // 
            this.txtReservationNumber.BackColor = System.Drawing.Color.White;
            this.txtReservationNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReservationNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtReservationNumber.Location = new System.Drawing.Point(300, 192);
            this.txtReservationNumber.Margin = new System.Windows.Forms.Padding(6);
            this.txtReservationNumber.MaxLength = 19;
            this.txtReservationNumber.Name = "txtReservationNumber";
            this.txtReservationNumber.Size = new System.Drawing.Size(388, 43);
            this.txtReservationNumber.TabIndex = 5;
            this.txtReservationNumber.Text = "202612240001";
            // 
            // lblCustomerType
            // 
            this.lblCustomerType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomerType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblCustomerType.Location = new System.Drawing.Point(24, 278);
            this.lblCustomerType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomerType.Name = "lblCustomerType";
            this.lblCustomerType.Size = new System.Drawing.Size(260, 48);
            this.lblCustomerType.TabIndex = 6;
            this.lblCustomerType.Text = "Müşteri Tipi:";
            this.lblCustomerType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rdbIndividual
            // 
            this.rdbIndividual.Checked = true;
            this.rdbIndividual.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbIndividual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.rdbIndividual.Location = new System.Drawing.Point(300, 278);
            this.rdbIndividual.Margin = new System.Windows.Forms.Padding(6);
            this.rdbIndividual.Name = "rdbIndividual";
            this.rdbIndividual.Size = new System.Drawing.Size(174, 48);
            this.rdbIndividual.TabIndex = 7;
            this.rdbIndividual.TabStop = true;
            this.rdbIndividual.Text = "Bireysel";
            this.rdbIndividual.UseVisualStyleBackColor = true;
            this.rdbIndividual.CheckedChanged += new System.EventHandler(this.rdbIndividual_CheckedChanged);
            // 
            // rdbCorporate
            // 
            this.rdbCorporate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbCorporate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.rdbCorporate.Location = new System.Drawing.Point(476, 278);
            this.rdbCorporate.Margin = new System.Windows.Forms.Padding(6);
            this.rdbCorporate.Name = "rdbCorporate";
            this.rdbCorporate.Size = new System.Drawing.Size(216, 48);
            this.rdbCorporate.TabIndex = 8;
            this.rdbCorporate.Text = "Kurumsal";
            this.rdbCorporate.UseVisualStyleBackColor = true;
            this.rdbCorporate.CheckedChanged += new System.EventHandler(this.rdbCorporate_CheckedChanged);
            // 
            // grpVehicle
            // 
            this.grpVehicle.BackColor = System.Drawing.Color.White;
            this.grpVehicle.Controls.Add(this.lblBrand);
            this.grpVehicle.Controls.Add(this.cmbBrand);
            this.grpVehicle.Controls.Add(this.lblModel);
            this.grpVehicle.Controls.Add(this.cmbModel);
            this.grpVehicle.Controls.Add(this.lblFuelType);
            this.grpVehicle.Controls.Add(this.cmbFuelType);
            this.grpVehicle.Controls.Add(this.lblPlate);
            this.grpVehicle.Controls.Add(this.mskPlate);
            this.grpVehicle.Controls.Add(this.lblSegment);
            this.grpVehicle.Controls.Add(this.txtSegment);
            this.grpVehicle.Controls.Add(this.lblModelYear);
            this.grpVehicle.Controls.Add(this.txtModelYear);
            this.grpVehicle.Controls.Add(this.lblSeatCount);
            this.grpVehicle.Controls.Add(this.txtSeatCount);
            this.grpVehicle.Controls.Add(this.picVehicle);
            this.grpVehicle.Controls.Add(this.lblVehicleImage);
            this.grpVehicle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpVehicle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.grpVehicle.Location = new System.Drawing.Point(32, 584);
            this.grpVehicle.Margin = new System.Windows.Forms.Padding(6);
            this.grpVehicle.Name = "grpVehicle";
            this.grpVehicle.Padding = new System.Windows.Forms.Padding(6);
            this.grpVehicle.Size = new System.Drawing.Size(720, 676);
            this.grpVehicle.TabIndex = 2;
            this.grpVehicle.TabStop = false;
            this.grpVehicle.Text = "Araç Bilgileri";
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblBrand.Location = new System.Drawing.Point(24, 56);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(266, 52);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "Marka:";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbBrand
            // 
            this.cmbBrand.BackColor = System.Drawing.Color.White;
            this.cmbBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrand.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.cmbBrand.Items.AddRange(new object[] {
            "Toyota",
            "Renault",
            "Fiat",
            "Hyundai",
            "Volkswagen"});
            this.cmbBrand.Location = new System.Drawing.Point(300, 56);
            this.cmbBrand.Margin = new System.Windows.Forms.Padding(6);
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.Size = new System.Drawing.Size(388, 45);
            this.cmbBrand.TabIndex = 1;
            // 
            // lblModel
            // 
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblModel.Location = new System.Drawing.Point(24, 122);
            this.lblModel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(266, 52);
            this.lblModel.TabIndex = 2;
            this.lblModel.Text = "Model:";
            this.lblModel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbModel
            // 
            this.cmbModel.BackColor = System.Drawing.Color.White;
            this.cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.cmbModel.Items.AddRange(new object[] {
            "Corolla Cross",
            "Clio",
            "Egea",
            "i20",
            "Golf"});
            this.cmbModel.Location = new System.Drawing.Point(300, 122);
            this.cmbModel.Margin = new System.Windows.Forms.Padding(6);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Size = new System.Drawing.Size(388, 45);
            this.cmbModel.TabIndex = 3;
            // 
            // lblFuelType
            // 
            this.lblFuelType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFuelType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblFuelType.Location = new System.Drawing.Point(24, 188);
            this.lblFuelType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFuelType.Name = "lblFuelType";
            this.lblFuelType.Size = new System.Drawing.Size(266, 52);
            this.lblFuelType.TabIndex = 4;
            this.lblFuelType.Text = "Yakıt Türü:";
            this.lblFuelType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbFuelType
            // 
            this.cmbFuelType.BackColor = System.Drawing.Color.White;
            this.cmbFuelType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFuelType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFuelType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.cmbFuelType.Items.AddRange(new object[] {
            "Benzin",
            "Dizel",
            "Hibrit",
            "Elektrik"});
            this.cmbFuelType.Location = new System.Drawing.Point(300, 188);
            this.cmbFuelType.Margin = new System.Windows.Forms.Padding(6);
            this.cmbFuelType.Name = "cmbFuelType";
            this.cmbFuelType.Size = new System.Drawing.Size(388, 45);
            this.cmbFuelType.TabIndex = 5;
            // 
            // lblPlate
            // 
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblPlate.Location = new System.Drawing.Point(24, 254);
            this.lblPlate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(266, 52);
            this.lblPlate.TabIndex = 6;
            this.lblPlate.Text = "Plaka:";
            this.lblPlate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mskPlate
            // 
            this.mskPlate.BackColor = System.Drawing.Color.White;
            this.mskPlate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskPlate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.mskPlate.Location = new System.Drawing.Point(300, 254);
            this.mskPlate.Margin = new System.Windows.Forms.Padding(6);
            this.mskPlate.Mask = "00 LLL 000";
            this.mskPlate.Name = "mskPlate";
            this.mskPlate.Size = new System.Drawing.Size(388, 43);
            this.mskPlate.TabIndex = 7;
            // 
            // lblSegment
            // 
            this.lblSegment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSegment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblSegment.Location = new System.Drawing.Point(24, 360);
            this.lblSegment.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSegment.Name = "lblSegment";
            this.lblSegment.Size = new System.Drawing.Size(208, 52);
            this.lblSegment.TabIndex = 8;
            this.lblSegment.Text = "Segment:";
            this.lblSegment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSegment
            // 
            this.txtSegment.BackColor = System.Drawing.Color.White;
            this.txtSegment.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSegment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSegment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtSegment.Location = new System.Drawing.Point(232, 360);
            this.txtSegment.Margin = new System.Windows.Forms.Padding(6);
            this.txtSegment.MaxLength = 1;
            this.txtSegment.Name = "txtSegment";
            this.txtSegment.Size = new System.Drawing.Size(142, 43);
            this.txtSegment.TabIndex = 9;
            this.txtSegment.Text = "C";
            // 
            // lblModelYear
            // 
            this.lblModelYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModelYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblModelYear.Location = new System.Drawing.Point(24, 428);
            this.lblModelYear.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblModelYear.Name = "lblModelYear";
            this.lblModelYear.Size = new System.Drawing.Size(208, 52);
            this.lblModelYear.TabIndex = 10;
            this.lblModelYear.Text = "Model Yılı:";
            this.lblModelYear.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtModelYear
            // 
            this.txtModelYear.BackColor = System.Drawing.Color.White;
            this.txtModelYear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtModelYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtModelYear.Location = new System.Drawing.Point(232, 428);
            this.txtModelYear.Margin = new System.Windows.Forms.Padding(6);
            this.txtModelYear.MaxLength = 4;
            this.txtModelYear.Name = "txtModelYear";
            this.txtModelYear.Size = new System.Drawing.Size(142, 43);
            this.txtModelYear.TabIndex = 11;
            this.txtModelYear.Text = "2026";
            // 
            // lblSeatCount
            // 
            this.lblSeatCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSeatCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblSeatCount.Location = new System.Drawing.Point(24, 496);
            this.lblSeatCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSeatCount.Name = "lblSeatCount";
            this.lblSeatCount.Size = new System.Drawing.Size(208, 52);
            this.lblSeatCount.TabIndex = 12;
            this.lblSeatCount.Text = "Koltuk Sayısı:";
            this.lblSeatCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSeatCount
            // 
            this.txtSeatCount.BackColor = System.Drawing.Color.White;
            this.txtSeatCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSeatCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtSeatCount.Location = new System.Drawing.Point(232, 496);
            this.txtSeatCount.Margin = new System.Windows.Forms.Padding(6);
            this.txtSeatCount.MaxLength = 3;
            this.txtSeatCount.Name = "txtSeatCount";
            this.txtSeatCount.Size = new System.Drawing.Size(142, 43);
            this.txtSeatCount.TabIndex = 13;
            this.txtSeatCount.Text = "5";
            // 
            // picVehicle
            // 
            this.picVehicle.BackColor = System.Drawing.Color.Transparent;
            this.picVehicle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picVehicle.Image = ((System.Drawing.Image)(resources.GetObject("picVehicle.Image")));
            this.picVehicle.Location = new System.Drawing.Point(410, 338);
            this.picVehicle.Margin = new System.Windows.Forms.Padding(6);
            this.picVehicle.Name = "picVehicle";
            this.picVehicle.Size = new System.Drawing.Size(280, 248);
            this.picVehicle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picVehicle.TabIndex = 14;
            this.picVehicle.TabStop = false;
            // 
            // lblVehicleImage
            // 
            this.lblVehicleImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblVehicleImage.Location = new System.Drawing.Point(410, 592);
            this.lblVehicleImage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVehicleImage.Name = "lblVehicleImage";
            this.lblVehicleImage.Size = new System.Drawing.Size(282, 44);
            this.lblVehicleImage.TabIndex = 15;
            this.lblVehicleImage.Text = "Araç fotoğrafı";
            this.lblVehicleImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpRental
            // 
            this.grpRental.BackColor = System.Drawing.Color.White;
            this.grpRental.Controls.Add(this.lblRentalDate);
            this.grpRental.Controls.Add(this.dtpRentalDate);
            this.grpRental.Controls.Add(this.lblReturnDate);
            this.grpRental.Controls.Add(this.dtpReturnDate);
            this.grpRental.Controls.Add(this.lblRentalDays);
            this.grpRental.Controls.Add(this.txtRentalDays);
            this.grpRental.Controls.Add(this.lblDailyPrice);
            this.grpRental.Controls.Add(this.txtDailyPrice);
            this.grpRental.Controls.Add(this.lblDailyInsurance);
            this.grpRental.Controls.Add(this.txtDailyInsurance);
            this.grpRental.Controls.Add(this.lblDiscountRate);
            this.grpRental.Controls.Add(this.txtDiscountRate);
            this.grpRental.Controls.Add(this.chkPaymentCompleted);
            this.grpRental.Controls.Add(this.chkVehicleReturned);
            this.grpRental.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpRental.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.grpRental.Location = new System.Drawing.Point(776, 180);
            this.grpRental.Margin = new System.Windows.Forms.Padding(6);
            this.grpRental.Name = "grpRental";
            this.grpRental.Padding = new System.Windows.Forms.Padding(6);
            this.grpRental.Size = new System.Drawing.Size(708, 500);
            this.grpRental.TabIndex = 3;
            this.grpRental.TabStop = false;
            this.grpRental.Text = "Kiralama Bilgileri";
            // 
            // lblRentalDate
            // 
            this.lblRentalDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRentalDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblRentalDate.Location = new System.Drawing.Point(24, 54);
            this.lblRentalDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRentalDate.Name = "lblRentalDate";
            this.lblRentalDate.Size = new System.Drawing.Size(266, 52);
            this.lblRentalDate.TabIndex = 0;
            this.lblRentalDate.Text = "Kiralama Tarihi:";
            this.lblRentalDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpRentalDate
            // 
            this.dtpRentalDate.BackColor = System.Drawing.Color.White;
            this.dtpRentalDate.CustomFormat = "dd.MM.yyyy";
            this.dtpRentalDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpRentalDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.dtpRentalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRentalDate.Location = new System.Drawing.Point(300, 54);
            this.dtpRentalDate.Margin = new System.Windows.Forms.Padding(6);
            this.dtpRentalDate.Name = "dtpRentalDate";
            this.dtpRentalDate.Size = new System.Drawing.Size(378, 43);
            this.dtpRentalDate.TabIndex = 1;
            this.dtpRentalDate.Value = new System.DateTime(2026, 12, 24, 0, 0, 0, 0);
            // 
            // lblReturnDate
            // 
            this.lblReturnDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblReturnDate.Location = new System.Drawing.Point(24, 114);
            this.lblReturnDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblReturnDate.Name = "lblReturnDate";
            this.lblReturnDate.Size = new System.Drawing.Size(266, 52);
            this.lblReturnDate.TabIndex = 2;
            this.lblReturnDate.Text = "Teslim Tarihi:";
            this.lblReturnDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpReturnDate
            // 
            this.dtpReturnDate.BackColor = System.Drawing.Color.White;
            this.dtpReturnDate.CustomFormat = "dd.MM.yyyy";
            this.dtpReturnDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpReturnDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpReturnDate.Location = new System.Drawing.Point(300, 114);
            this.dtpReturnDate.Margin = new System.Windows.Forms.Padding(6);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(378, 43);
            this.dtpReturnDate.TabIndex = 3;
            this.dtpReturnDate.Value = new System.DateTime(2026, 12, 29, 0, 0, 0, 0);
            // 
            // lblRentalDays
            // 
            this.lblRentalDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRentalDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblRentalDays.Location = new System.Drawing.Point(24, 174);
            this.lblRentalDays.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRentalDays.Name = "lblRentalDays";
            this.lblRentalDays.Size = new System.Drawing.Size(266, 52);
            this.lblRentalDays.TabIndex = 4;
            this.lblRentalDays.Text = "Kiralama Süresi (gün):";
            this.lblRentalDays.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRentalDays
            // 
            this.txtRentalDays.BackColor = System.Drawing.Color.White;
            this.txtRentalDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRentalDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtRentalDays.Location = new System.Drawing.Point(300, 174);
            this.txtRentalDays.Margin = new System.Windows.Forms.Padding(6);
            this.txtRentalDays.Name = "txtRentalDays";
            this.txtRentalDays.Size = new System.Drawing.Size(378, 43);
            this.txtRentalDays.TabIndex = 5;
            this.txtRentalDays.Text = "5";
            // 
            // lblDailyPrice
            // 
            this.lblDailyPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDailyPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblDailyPrice.Location = new System.Drawing.Point(24, 234);
            this.lblDailyPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyPrice.Name = "lblDailyPrice";
            this.lblDailyPrice.Size = new System.Drawing.Size(266, 52);
            this.lblDailyPrice.TabIndex = 6;
            this.lblDailyPrice.Text = "Günlük Ücret (TL):";
            this.lblDailyPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDailyPrice
            // 
            this.txtDailyPrice.BackColor = System.Drawing.Color.White;
            this.txtDailyPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDailyPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtDailyPrice.Location = new System.Drawing.Point(300, 234);
            this.txtDailyPrice.Margin = new System.Windows.Forms.Padding(6);
            this.txtDailyPrice.Name = "txtDailyPrice";
            this.txtDailyPrice.Size = new System.Drawing.Size(378, 43);
            this.txtDailyPrice.TabIndex = 7;
            this.txtDailyPrice.Text = "1750,90";
            // 
            // lblDailyInsurance
            // 
            this.lblDailyInsurance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDailyInsurance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblDailyInsurance.Location = new System.Drawing.Point(24, 294);
            this.lblDailyInsurance.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDailyInsurance.Name = "lblDailyInsurance";
            this.lblDailyInsurance.Size = new System.Drawing.Size(266, 52);
            this.lblDailyInsurance.TabIndex = 8;
            this.lblDailyInsurance.Text = "Günlük Sigorta (TL):";
            this.lblDailyInsurance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDailyInsurance
            // 
            this.txtDailyInsurance.BackColor = System.Drawing.Color.White;
            this.txtDailyInsurance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDailyInsurance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtDailyInsurance.Location = new System.Drawing.Point(300, 294);
            this.txtDailyInsurance.Margin = new System.Windows.Forms.Padding(6);
            this.txtDailyInsurance.Name = "txtDailyInsurance";
            this.txtDailyInsurance.Size = new System.Drawing.Size(378, 43);
            this.txtDailyInsurance.TabIndex = 9;
            this.txtDailyInsurance.Text = "200";
            // 
            // lblDiscountRate
            // 
            this.lblDiscountRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscountRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblDiscountRate.Location = new System.Drawing.Point(24, 354);
            this.lblDiscountRate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountRate.Name = "lblDiscountRate";
            this.lblDiscountRate.Size = new System.Drawing.Size(266, 52);
            this.lblDiscountRate.TabIndex = 10;
            this.lblDiscountRate.Text = "İndirim Oranı (%):";
            this.lblDiscountRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDiscountRate
            // 
            this.txtDiscountRate.BackColor = System.Drawing.Color.White;
            this.txtDiscountRate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiscountRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtDiscountRate.Location = new System.Drawing.Point(300, 354);
            this.txtDiscountRate.Margin = new System.Windows.Forms.Padding(6);
            this.txtDiscountRate.Name = "txtDiscountRate";
            this.txtDiscountRate.Size = new System.Drawing.Size(378, 43);
            this.txtDiscountRate.TabIndex = 11;
            this.txtDiscountRate.Text = "10";
            // 
            // chkPaymentCompleted
            // 
            this.chkPaymentCompleted.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkPaymentCompleted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.chkPaymentCompleted.Location = new System.Drawing.Point(24, 426);
            this.chkPaymentCompleted.Margin = new System.Windows.Forms.Padding(6);
            this.chkPaymentCompleted.Name = "chkPaymentCompleted";
            this.chkPaymentCompleted.Size = new System.Drawing.Size(328, 48);
            this.chkPaymentCompleted.TabIndex = 12;
            this.chkPaymentCompleted.Text = "Ödeme tamamlandı";
            this.chkPaymentCompleted.UseVisualStyleBackColor = true;
            this.chkPaymentCompleted.CheckedChanged += new System.EventHandler(this.chkPaymentCompleted_CheckedChanged);
            // 
            // chkVehicleReturned
            // 
            this.chkVehicleReturned.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkVehicleReturned.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.chkVehicleReturned.Location = new System.Drawing.Point(358, 426);
            this.chkVehicleReturned.Margin = new System.Windows.Forms.Padding(6);
            this.chkVehicleReturned.Name = "chkVehicleReturned";
            this.chkVehicleReturned.Size = new System.Drawing.Size(324, 48);
            this.chkVehicleReturned.TabIndex = 13;
            this.chkVehicleReturned.Text = "Araç teslim edildi";
            this.chkVehicleReturned.UseVisualStyleBackColor = true;
            this.chkVehicleReturned.CheckedChanged += new System.EventHandler(this.chkVehicleReturned_CheckedChanged);
            // 
            // grpMileageFuel
            // 
            this.grpMileageFuel.BackColor = System.Drawing.Color.White;
            this.grpMileageFuel.Controls.Add(this.lblStartMileage);
            this.grpMileageFuel.Controls.Add(this.txtStartMileage);
            this.grpMileageFuel.Controls.Add(this.lblEndMileage);
            this.grpMileageFuel.Controls.Add(this.txtEndMileage);
            this.grpMileageFuel.Controls.Add(this.lblFuelConsumption);
            this.grpMileageFuel.Controls.Add(this.txtFuelConsumption);
            this.grpMileageFuel.Controls.Add(this.lblFuelPrice);
            this.grpMileageFuel.Controls.Add(this.txtFuelPrice);
            this.grpMileageFuel.Controls.Add(this.lblFuelLevel);
            this.grpMileageFuel.Controls.Add(this.txtFuelLevel);
            this.grpMileageFuel.Controls.Add(this.pnlFuelResults);
            this.grpMileageFuel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpMileageFuel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.grpMileageFuel.Location = new System.Drawing.Point(776, 704);
            this.grpMileageFuel.Margin = new System.Windows.Forms.Padding(6);
            this.grpMileageFuel.Name = "grpMileageFuel";
            this.grpMileageFuel.Padding = new System.Windows.Forms.Padding(6);
            this.grpMileageFuel.Size = new System.Drawing.Size(708, 556);
            this.grpMileageFuel.TabIndex = 4;
            this.grpMileageFuel.TabStop = false;
            this.grpMileageFuel.Text = "Kilometre ve Yakıt Bilgileri";
            // 
            // lblStartMileage
            // 
            this.lblStartMileage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStartMileage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblStartMileage.Location = new System.Drawing.Point(24, 52);
            this.lblStartMileage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStartMileage.Name = "lblStartMileage";
            this.lblStartMileage.Size = new System.Drawing.Size(266, 52);
            this.lblStartMileage.TabIndex = 0;
            this.lblStartMileage.Text = "Başlangıç km:";
            this.lblStartMileage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtStartMileage
            // 
            this.txtStartMileage.BackColor = System.Drawing.Color.White;
            this.txtStartMileage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStartMileage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtStartMileage.Location = new System.Drawing.Point(300, 52);
            this.txtStartMileage.Margin = new System.Windows.Forms.Padding(6);
            this.txtStartMileage.Name = "txtStartMileage";
            this.txtStartMileage.Size = new System.Drawing.Size(378, 43);
            this.txtStartMileage.TabIndex = 1;
            this.txtStartMileage.Text = "12500";
            // 
            // lblEndMileage
            // 
            this.lblEndMileage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEndMileage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblEndMileage.Location = new System.Drawing.Point(24, 112);
            this.lblEndMileage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEndMileage.Name = "lblEndMileage";
            this.lblEndMileage.Size = new System.Drawing.Size(266, 52);
            this.lblEndMileage.TabIndex = 2;
            this.lblEndMileage.Text = "Teslim km:";
            this.lblEndMileage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEndMileage
            // 
            this.txtEndMileage.BackColor = System.Drawing.Color.White;
            this.txtEndMileage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEndMileage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtEndMileage.Location = new System.Drawing.Point(300, 112);
            this.txtEndMileage.Margin = new System.Windows.Forms.Padding(6);
            this.txtEndMileage.Name = "txtEndMileage";
            this.txtEndMileage.Size = new System.Drawing.Size(378, 43);
            this.txtEndMileage.TabIndex = 3;
            this.txtEndMileage.Text = "13120";
            // 
            // lblFuelConsumption
            // 
            this.lblFuelConsumption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFuelConsumption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblFuelConsumption.Location = new System.Drawing.Point(24, 172);
            this.lblFuelConsumption.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFuelConsumption.Name = "lblFuelConsumption";
            this.lblFuelConsumption.Size = new System.Drawing.Size(266, 52);
            this.lblFuelConsumption.TabIndex = 4;
            this.lblFuelConsumption.Text = "Tüketim (L/100 km):";
            this.lblFuelConsumption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFuelConsumption
            // 
            this.txtFuelConsumption.BackColor = System.Drawing.Color.White;
            this.txtFuelConsumption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFuelConsumption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtFuelConsumption.Location = new System.Drawing.Point(300, 172);
            this.txtFuelConsumption.Margin = new System.Windows.Forms.Padding(6);
            this.txtFuelConsumption.Name = "txtFuelConsumption";
            this.txtFuelConsumption.Size = new System.Drawing.Size(378, 43);
            this.txtFuelConsumption.TabIndex = 5;
            this.txtFuelConsumption.Text = "6,8";
            // 
            // lblFuelPrice
            // 
            this.lblFuelPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFuelPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblFuelPrice.Location = new System.Drawing.Point(24, 232);
            this.lblFuelPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFuelPrice.Name = "lblFuelPrice";
            this.lblFuelPrice.Size = new System.Drawing.Size(266, 52);
            this.lblFuelPrice.TabIndex = 6;
            this.lblFuelPrice.Text = "Litre Fiyatı (TL):";
            this.lblFuelPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFuelPrice
            // 
            this.txtFuelPrice.BackColor = System.Drawing.Color.White;
            this.txtFuelPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFuelPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtFuelPrice.Location = new System.Drawing.Point(300, 232);
            this.txtFuelPrice.Margin = new System.Windows.Forms.Padding(6);
            this.txtFuelPrice.Name = "txtFuelPrice";
            this.txtFuelPrice.Size = new System.Drawing.Size(378, 43);
            this.txtFuelPrice.TabIndex = 7;
            this.txtFuelPrice.Text = "52,50";
            // 
            // lblFuelLevel
            // 
            this.lblFuelLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFuelLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblFuelLevel.Location = new System.Drawing.Point(24, 292);
            this.lblFuelLevel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFuelLevel.Name = "lblFuelLevel";
            this.lblFuelLevel.Size = new System.Drawing.Size(266, 52);
            this.lblFuelLevel.TabIndex = 8;
            this.lblFuelLevel.Text = "Yakıt Seviyesi (%):";
            this.lblFuelLevel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFuelLevel
            // 
            this.txtFuelLevel.BackColor = System.Drawing.Color.White;
            this.txtFuelLevel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFuelLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.txtFuelLevel.Location = new System.Drawing.Point(300, 292);
            this.txtFuelLevel.Margin = new System.Windows.Forms.Padding(6);
            this.txtFuelLevel.Name = "txtFuelLevel";
            this.txtFuelLevel.Size = new System.Drawing.Size(378, 43);
            this.txtFuelLevel.TabIndex = 9;
            this.txtFuelLevel.Text = "75,5";
            // 
            // pnlFuelResults
            // 
            this.pnlFuelResults.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlFuelResults.Controls.Add(this.lblUsedMileageTitle);
            this.pnlFuelResults.Controls.Add(this.lblUsedMileage);
            this.pnlFuelResults.Controls.Add(this.lblEstimatedFuelTitle);
            this.pnlFuelResults.Controls.Add(this.lblEstimatedFuel);
            this.pnlFuelResults.Controls.Add(this.lblFuelCostTitle);
            this.pnlFuelResults.Controls.Add(this.lblFuelCost);
            this.pnlFuelResults.Location = new System.Drawing.Point(24, 362);
            this.pnlFuelResults.Margin = new System.Windows.Forms.Padding(6);
            this.pnlFuelResults.Name = "pnlFuelResults";
            this.pnlFuelResults.Size = new System.Drawing.Size(660, 168);
            this.pnlFuelResults.TabIndex = 10;
            // 
            // lblUsedMileageTitle
            // 
            this.lblUsedMileageTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsedMileageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblUsedMileageTitle.Location = new System.Drawing.Point(20, 8);
            this.lblUsedMileageTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblUsedMileageTitle.Name = "lblUsedMileageTitle";
            this.lblUsedMileageTitle.Size = new System.Drawing.Size(360, 48);
            this.lblUsedMileageTitle.TabIndex = 0;
            this.lblUsedMileageTitle.Text = "Kullanılan mesafe:";
            this.lblUsedMileageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUsedMileage
            // 
            this.lblUsedMileage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsedMileage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblUsedMileage.Location = new System.Drawing.Point(384, 8);
            this.lblUsedMileage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblUsedMileage.Name = "lblUsedMileage";
            this.lblUsedMileage.Size = new System.Drawing.Size(256, 48);
            this.lblUsedMileage.TabIndex = 1;
            this.lblUsedMileage.Text = "0 km";
            this.lblUsedMileage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEstimatedFuelTitle
            // 
            this.lblEstimatedFuelTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstimatedFuelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblEstimatedFuelTitle.Location = new System.Drawing.Point(20, 60);
            this.lblEstimatedFuelTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEstimatedFuelTitle.Name = "lblEstimatedFuelTitle";
            this.lblEstimatedFuelTitle.Size = new System.Drawing.Size(360, 48);
            this.lblEstimatedFuelTitle.TabIndex = 2;
            this.lblEstimatedFuelTitle.Text = "Tahmini tüketim:";
            this.lblEstimatedFuelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEstimatedFuel
            // 
            this.lblEstimatedFuel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstimatedFuel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblEstimatedFuel.Location = new System.Drawing.Point(384, 60);
            this.lblEstimatedFuel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEstimatedFuel.Name = "lblEstimatedFuel";
            this.lblEstimatedFuel.Size = new System.Drawing.Size(256, 48);
            this.lblEstimatedFuel.TabIndex = 3;
            this.lblEstimatedFuel.Text = "0,00 L";
            this.lblEstimatedFuel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFuelCostTitle
            // 
            this.lblFuelCostTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFuelCostTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblFuelCostTitle.Location = new System.Drawing.Point(20, 112);
            this.lblFuelCostTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFuelCostTitle.Name = "lblFuelCostTitle";
            this.lblFuelCostTitle.Size = new System.Drawing.Size(360, 48);
            this.lblFuelCostTitle.TabIndex = 4;
            this.lblFuelCostTitle.Text = "Tahmini yakıt maliyeti:";
            this.lblFuelCostTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFuelCost
            // 
            this.lblFuelCost.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFuelCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblFuelCost.Location = new System.Drawing.Point(384, 112);
            this.lblFuelCost.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFuelCost.Name = "lblFuelCost";
            this.lblFuelCost.Size = new System.Drawing.Size(256, 48);
            this.lblFuelCost.TabIndex = 5;
            this.lblFuelCost.Text = "0,00 TL";
            this.lblFuelCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpFinancial
            // 
            this.grpFinancial.BackColor = System.Drawing.Color.White;
            this.grpFinancial.Controls.Add(this.lblRentalTotalTitle);
            this.grpFinancial.Controls.Add(this.lblRentalTotal);
            this.grpFinancial.Controls.Add(this.lblInsuranceTotalTitle);
            this.grpFinancial.Controls.Add(this.lblInsuranceTotal);
            this.grpFinancial.Controls.Add(this.lblSubtotalTitle);
            this.grpFinancial.Controls.Add(this.lblSubtotal);
            this.grpFinancial.Controls.Add(this.lblDiscountAmountTitle);
            this.grpFinancial.Controls.Add(this.lblDiscountAmount);
            this.grpFinancial.Controls.Add(this.lblDiscountedTotalTitle);
            this.grpFinancial.Controls.Add(this.lblDiscountedTotal);
            this.grpFinancial.Controls.Add(this.lblTaxAmountTitle);
            this.grpFinancial.Controls.Add(this.lblTaxAmount);
            this.grpFinancial.Controls.Add(this.pnlGrandTotal);
            this.grpFinancial.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpFinancial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.grpFinancial.Location = new System.Drawing.Point(1508, 180);
            this.grpFinancial.Margin = new System.Windows.Forms.Padding(6);
            this.grpFinancial.Name = "grpFinancial";
            this.grpFinancial.Padding = new System.Windows.Forms.Padding(6);
            this.grpFinancial.Size = new System.Drawing.Size(760, 636);
            this.grpFinancial.TabIndex = 5;
            this.grpFinancial.TabStop = false;
            this.grpFinancial.Text = "Finansal Hesaplamalar";
            // 
            // lblRentalTotalTitle
            // 
            this.lblRentalTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRentalTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblRentalTotalTitle.Location = new System.Drawing.Point(24, 56);
            this.lblRentalTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRentalTotalTitle.Name = "lblRentalTotalTitle";
            this.lblRentalTotalTitle.Size = new System.Drawing.Size(448, 50);
            this.lblRentalTotalTitle.TabIndex = 0;
            this.lblRentalTotalTitle.Text = "Kiralama bedeli:";
            this.lblRentalTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRentalTotal
            // 
            this.lblRentalTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRentalTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblRentalTotal.Location = new System.Drawing.Point(476, 56);
            this.lblRentalTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRentalTotal.Name = "lblRentalTotal";
            this.lblRentalTotal.Size = new System.Drawing.Size(256, 50);
            this.lblRentalTotal.TabIndex = 1;
            this.lblRentalTotal.Text = "0,00 TL";
            this.lblRentalTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblInsuranceTotalTitle
            // 
            this.lblInsuranceTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInsuranceTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblInsuranceTotalTitle.Location = new System.Drawing.Point(24, 120);
            this.lblInsuranceTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblInsuranceTotalTitle.Name = "lblInsuranceTotalTitle";
            this.lblInsuranceTotalTitle.Size = new System.Drawing.Size(448, 50);
            this.lblInsuranceTotalTitle.TabIndex = 2;
            this.lblInsuranceTotalTitle.Text = "Sigorta bedeli:";
            this.lblInsuranceTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInsuranceTotal
            // 
            this.lblInsuranceTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInsuranceTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblInsuranceTotal.Location = new System.Drawing.Point(476, 120);
            this.lblInsuranceTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblInsuranceTotal.Name = "lblInsuranceTotal";
            this.lblInsuranceTotal.Size = new System.Drawing.Size(256, 50);
            this.lblInsuranceTotal.TabIndex = 3;
            this.lblInsuranceTotal.Text = "0,00 TL";
            this.lblInsuranceTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            this.lblSubtotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblSubtotalTitle.Location = new System.Drawing.Point(24, 184);
            this.lblSubtotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotalTitle.Name = "lblSubtotalTitle";
            this.lblSubtotalTitle.Size = new System.Drawing.Size(448, 50);
            this.lblSubtotalTitle.TabIndex = 4;
            this.lblSubtotalTitle.Text = "Ara toplam:";
            this.lblSubtotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblSubtotal.Location = new System.Drawing.Point(476, 184);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(256, 50);
            this.lblSubtotal.TabIndex = 5;
            this.lblSubtotal.Text = "0,00 TL";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountAmountTitle
            // 
            this.lblDiscountAmountTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscountAmountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblDiscountAmountTitle.Location = new System.Drawing.Point(24, 248);
            this.lblDiscountAmountTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountAmountTitle.Name = "lblDiscountAmountTitle";
            this.lblDiscountAmountTitle.Size = new System.Drawing.Size(448, 50);
            this.lblDiscountAmountTitle.TabIndex = 6;
            this.lblDiscountAmountTitle.Text = "İndirim tutarı:";
            this.lblDiscountAmountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountAmount
            // 
            this.lblDiscountAmount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiscountAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblDiscountAmount.Location = new System.Drawing.Point(476, 248);
            this.lblDiscountAmount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountAmount.Name = "lblDiscountAmount";
            this.lblDiscountAmount.Size = new System.Drawing.Size(256, 50);
            this.lblDiscountAmount.TabIndex = 7;
            this.lblDiscountAmount.Text = "0,00 TL";
            this.lblDiscountAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountedTotalTitle
            // 
            this.lblDiscountedTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscountedTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblDiscountedTotalTitle.Location = new System.Drawing.Point(24, 312);
            this.lblDiscountedTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountedTotalTitle.Name = "lblDiscountedTotalTitle";
            this.lblDiscountedTotalTitle.Size = new System.Drawing.Size(448, 50);
            this.lblDiscountedTotalTitle.TabIndex = 8;
            this.lblDiscountedTotalTitle.Text = "İndirimli tutar:";
            this.lblDiscountedTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountedTotal
            // 
            this.lblDiscountedTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiscountedTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblDiscountedTotal.Location = new System.Drawing.Point(476, 312);
            this.lblDiscountedTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountedTotal.Name = "lblDiscountedTotal";
            this.lblDiscountedTotal.Size = new System.Drawing.Size(256, 50);
            this.lblDiscountedTotal.TabIndex = 9;
            this.lblDiscountedTotal.Text = "0,00 TL";
            this.lblDiscountedTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTaxAmountTitle
            // 
            this.lblTaxAmountTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTaxAmountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(104)))), ((int)(((byte)(121)))));
            this.lblTaxAmountTitle.Location = new System.Drawing.Point(24, 376);
            this.lblTaxAmountTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTaxAmountTitle.Name = "lblTaxAmountTitle";
            this.lblTaxAmountTitle.Size = new System.Drawing.Size(448, 50);
            this.lblTaxAmountTitle.TabIndex = 10;
            this.lblTaxAmountTitle.Text = "KDV (%20):";
            this.lblTaxAmountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTaxAmount
            // 
            this.lblTaxAmount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTaxAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblTaxAmount.Location = new System.Drawing.Point(476, 376);
            this.lblTaxAmount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTaxAmount.Name = "lblTaxAmount";
            this.lblTaxAmount.Size = new System.Drawing.Size(256, 50);
            this.lblTaxAmount.TabIndex = 11;
            this.lblTaxAmount.Text = "0,00 TL";
            this.lblTaxAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlGrandTotal
            // 
            this.pnlGrandTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.pnlGrandTotal.Controls.Add(this.lblGrandTotalTitle);
            this.pnlGrandTotal.Controls.Add(this.lblGrandTotal);
            this.pnlGrandTotal.Location = new System.Drawing.Point(24, 464);
            this.pnlGrandTotal.Margin = new System.Windows.Forms.Padding(6);
            this.pnlGrandTotal.Name = "pnlGrandTotal";
            this.pnlGrandTotal.Size = new System.Drawing.Size(712, 144);
            this.pnlGrandTotal.TabIndex = 12;
            // 
            // lblGrandTotalTitle
            // 
            this.lblGrandTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(224)))), ((int)(((byte)(237)))));
            this.lblGrandTotalTitle.Location = new System.Drawing.Point(24, 16);
            this.lblGrandTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGrandTotalTitle.Name = "lblGrandTotalTitle";
            this.lblGrandTotalTitle.Size = new System.Drawing.Size(664, 46);
            this.lblGrandTotalTitle.TabIndex = 0;
            this.lblGrandTotalTitle.Text = "GENEL TOPLAM";
            this.lblGrandTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotal.ForeColor = System.Drawing.Color.White;
            this.lblGrandTotal.Location = new System.Drawing.Point(24, 64);
            this.lblGrandTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(664, 68);
            this.lblGrandTotal.TabIndex = 1;
            this.lblGrandTotal.Text = "0,00 TL";
            this.lblGrandTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpSummary
            // 
            this.grpSummary.BackColor = System.Drawing.Color.White;
            this.grpSummary.Controls.Add(this.lblNotes);
            this.grpSummary.Controls.Add(this.rtbNotes);
            this.grpSummary.Controls.Add(this.lblSummary);
            this.grpSummary.Controls.Add(this.lstRentalSummary);
            this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.grpSummary.Location = new System.Drawing.Point(1508, 840);
            this.grpSummary.Margin = new System.Windows.Forms.Padding(6);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Padding = new System.Windows.Forms.Padding(6);
            this.grpSummary.Size = new System.Drawing.Size(760, 420);
            this.grpSummary.TabIndex = 6;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Teslimat Notları ve Kiralama Özeti";
            // 
            // lblNotes
            // 
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblNotes.Location = new System.Drawing.Point(24, 48);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(708, 40);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Teslimat notları";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rtbNotes
            // 
            this.rtbNotes.BackColor = System.Drawing.Color.White;
            this.rtbNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.rtbNotes.Location = new System.Drawing.Point(24, 94);
            this.rtbNotes.Margin = new System.Windows.Forms.Padding(6);
            this.rtbNotes.Name = "rtbNotes";
            this.rtbNotes.Size = new System.Drawing.Size(708, 102);
            this.rtbNotes.TabIndex = 1;
            this.rtbNotes.Text = "";
            // 
            // lblSummary
            // 
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lblSummary.Location = new System.Drawing.Point(24, 206);
            this.lblSummary.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(708, 40);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.Text = "Kiralama özeti";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lstRentalSummary
            // 
            this.lstRentalSummary.BackColor = System.Drawing.Color.White;
            this.lstRentalSummary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstRentalSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(65)))));
            this.lstRentalSummary.HorizontalScrollbar = true;
            this.lstRentalSummary.IntegralHeight = false;
            this.lstRentalSummary.ItemHeight = 37;
            this.lstRentalSummary.Location = new System.Drawing.Point(24, 250);
            this.lstRentalSummary.Margin = new System.Windows.Forms.Padding(6);
            this.lstRentalSummary.Name = "lstRentalSummary";
            this.lstRentalSummary.Size = new System.Drawing.Size(708, 138);
            this.lstRentalSummary.TabIndex = 3;
            // 
            // pnlActions
            // 
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlActions.Controls.Add(this.btnCalculate);
            this.pnlActions.Controls.Add(this.btnShowSummary);
            this.pnlActions.Controls.Add(this.btnClear);
            this.pnlActions.Controls.Add(this.btnExit);
            this.pnlActions.Location = new System.Drawing.Point(32, 1284);
            this.pnlActions.Margin = new System.Windows.Forms.Padding(6);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(2236, 88);
            this.pnlActions.TabIndex = 7;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(113)))), ((int)(((byte)(80)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(16, 10);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(6);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(540, 68);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Hesapla";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnShowSummary
            // 
            this.btnShowSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(92)))), ((int)(((byte)(156)))));
            this.btnShowSummary.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowSummary.FlatAppearance.BorderSize = 0;
            this.btnShowSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnShowSummary.ForeColor = System.Drawing.Color.White;
            this.btnShowSummary.Location = new System.Drawing.Point(572, 10);
            this.btnShowSummary.Margin = new System.Windows.Forms.Padding(6);
            this.btnShowSummary.Name = "btnShowSummary";
            this.btnShowSummary.Size = new System.Drawing.Size(540, 68);
            this.btnShowSummary.TabIndex = 1;
            this.btnShowSummary.Text = "Özeti Göster";
            this.btnShowSummary.UseVisualStyleBackColor = false;
            this.btnShowSummary.Click += new System.EventHandler(this.btnShowSummary_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(110)))), ((int)(((byte)(128)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(1128, 10);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(540, 68);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(66)))), ((int)(((byte)(63)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(1684, 10);
            this.btnExit.Margin = new System.Windows.Forms.Padding(6);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(536, 68);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Çıkış";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // FrmCarRental
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(243)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(2300, 1396);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpCustomer);
            this.Controls.Add(this.grpVehicle);
            this.Controls.Add(this.grpRental);
            this.Controls.Add(this.grpMileageFuel);
            this.Controls.Add(this.grpFinancial);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.pnlActions);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FrmCarRental";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NovaDrive | Araç Kiralama ve Teslimat Sistemi";
            this.pnlHeader.ResumeLayout(false);
            this.grpCustomer.ResumeLayout(false);
            this.grpCustomer.PerformLayout();
            this.grpVehicle.ResumeLayout(false);
            this.grpVehicle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).EndInit();
            this.grpRental.ResumeLayout(false);
            this.grpRental.PerformLayout();
            this.grpMileageFuel.ResumeLayout(false);
            this.grpMileageFuel.PerformLayout();
            this.pnlFuelResults.ResumeLayout(false);
            this.grpFinancial.ResumeLayout(false);
            this.pnlGrandTotal.ResumeLayout(false);
            this.grpSummary.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlHeader;
        private Label lblCompanyName;
        private Label lblHeaderSubtitle;
        private GroupBox grpCustomer;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblPhoneNumber;
        private MaskedTextBox mskPhoneNumber;
        private Label lblReservationNumber;
        private TextBox txtReservationNumber;
        private Label lblCustomerType;
        private RadioButton rdbIndividual;
        private RadioButton rdbCorporate;
        private GroupBox grpVehicle;
        private Label lblBrand;
        private ComboBox cmbBrand;
        private Label lblModel;
        private ComboBox cmbModel;
        private Label lblFuelType;
        private ComboBox cmbFuelType;
        private Label lblPlate;
        private MaskedTextBox mskPlate;
        private Label lblSegment;
        private TextBox txtSegment;
        private Label lblModelYear;
        private TextBox txtModelYear;
        private Label lblSeatCount;
        private TextBox txtSeatCount;
        private PictureBox picVehicle;
        private Label lblVehicleImage;
        private GroupBox grpRental;
        private Label lblRentalDate;
        private DateTimePicker dtpRentalDate;
        private Label lblReturnDate;
        private DateTimePicker dtpReturnDate;
        private Label lblRentalDays;
        private TextBox txtRentalDays;
        private Label lblDailyPrice;
        private TextBox txtDailyPrice;
        private Label lblDailyInsurance;
        private TextBox txtDailyInsurance;
        private Label lblDiscountRate;
        private TextBox txtDiscountRate;
        private CheckBox chkPaymentCompleted;
        private CheckBox chkVehicleReturned;
        private GroupBox grpMileageFuel;
        private Label lblStartMileage;
        private TextBox txtStartMileage;
        private Label lblEndMileage;
        private TextBox txtEndMileage;
        private Label lblFuelConsumption;
        private TextBox txtFuelConsumption;
        private Label lblFuelPrice;
        private TextBox txtFuelPrice;
        private Label lblFuelLevel;
        private TextBox txtFuelLevel;
        private Panel pnlFuelResults;
        private Label lblUsedMileageTitle;
        private Label lblUsedMileage;
        private Label lblEstimatedFuelTitle;
        private Label lblEstimatedFuel;
        private Label lblFuelCostTitle;
        private Label lblFuelCost;
        private GroupBox grpFinancial;
        private Label lblRentalTotalTitle;
        private Label lblRentalTotal;
        private Label lblInsuranceTotalTitle;
        private Label lblInsuranceTotal;
        private Label lblSubtotalTitle;
        private Label lblSubtotal;
        private Label lblDiscountAmountTitle;
        private Label lblDiscountAmount;
        private Label lblDiscountedTotalTitle;
        private Label lblDiscountedTotal;
        private Label lblTaxAmountTitle;
        private Label lblTaxAmount;
        private Panel pnlGrandTotal;
        private Label lblGrandTotalTitle;
        private Label lblGrandTotal;
        private GroupBox grpSummary;
        private Label lblNotes;
        private RichTextBox rtbNotes;
        private Label lblSummary;
        private ListBox lstRentalSummary;
        private Panel pnlActions;
        private Button btnCalculate;
        private Button btnShowSummary;
        private Button btnClear;
        private Button btnExit;
    }
}
