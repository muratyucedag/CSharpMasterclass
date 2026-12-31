using System.Drawing;
using System.Windows.Forms;

namespace Module02_BasicOutputOperations
{
    partial class FrmHotelReservation
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHotelReservation));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHotelName = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.picHotel = new System.Windows.Forms.PictureBox();
            this.grpGuestInformation = new System.Windows.Forms.GroupBox();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.lblIdentityNumber = new System.Windows.Forms.Label();
            this.mskIdentityNumber = new System.Windows.Forms.MaskedTextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.mskPhoneNumber = new System.Windows.Forms.MaskedTextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.rdbMale = new System.Windows.Forms.RadioButton();
            this.rdbFemale = new System.Windows.Forms.RadioButton();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.picGuest = new System.Windows.Forms.PictureBox();
            this.btnSelectPhoto = new System.Windows.Forms.Button();
            this.btnRemovePhoto = new System.Windows.Forms.Button();
            this.grpRoomPreference = new System.Windows.Forms.GroupBox();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.lblRoomView = new System.Windows.Forms.Label();
            this.cmbRoomView = new System.Windows.Forms.ComboBox();
            this.lblBedType = new System.Windows.Forms.Label();
            this.rdbSingleBed = new System.Windows.Forms.RadioButton();
            this.rdbDoubleBed = new System.Windows.Forms.RadioButton();
            this.picRoom = new System.Windows.Forms.PictureBox();
            this.lblRoomFeatures = new System.Windows.Forms.Label();
            this.lstRoomFeatures = new System.Windows.Forms.ListBox();
            this.grpReservation = new System.Windows.Forms.GroupBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.lblNightCount = new System.Windows.Forms.Label();
            this.txtNightCount = new System.Windows.Forms.TextBox();
            this.lblGuestCount = new System.Windows.Forms.Label();
            this.txtGuestCount = new System.Windows.Forms.TextBox();
            this.grpServices = new System.Windows.Forms.GroupBox();
            this.chkBreakfast = new System.Windows.Forms.CheckBox();
            this.chkTransfer = new System.Windows.Forms.CheckBox();
            this.chkSpa = new System.Windows.Forms.CheckBox();
            this.chkLateCheckout = new System.Windows.Forms.CheckBox();
            this.grpNotes = new System.Windows.Forms.GroupBox();
            this.rtbNotes = new System.Windows.Forms.RichTextBox();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.pnlSummaryTitle = new System.Windows.Forms.Panel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.lblSummarySubtitle = new System.Windows.Forms.Label();
            this.lblSummaryGuestName = new System.Windows.Forms.Label();
            this.lblResultGuestName = new System.Windows.Forms.Label();
            this.lblSummaryRoomType = new System.Windows.Forms.Label();
            this.lblResultRoomType = new System.Windows.Forms.Label();
            this.lblSummaryCheckIn = new System.Windows.Forms.Label();
            this.lblResultCheckIn = new System.Windows.Forms.Label();
            this.lblSummaryCheckOut = new System.Windows.Forms.Label();
            this.lblResultCheckOut = new System.Windows.Forms.Label();
            this.lblSummaryNightCount = new System.Windows.Forms.Label();
            this.lblResultNightCount = new System.Windows.Forms.Label();
            this.lblSummaryGuestCount = new System.Windows.Forms.Label();
            this.lblResultGuestCount = new System.Windows.Forms.Label();
            this.lblSummaryNightPrice = new System.Windows.Forms.Label();
            this.lblResultNightPrice = new System.Windows.Forms.Label();
            this.lblSummarySubtotal = new System.Windows.Forms.Label();
            this.lblResultSubtotal = new System.Windows.Forms.Label();
            this.lblSummaryDiscount = new System.Windows.Forms.Label();
            this.lblResultDiscount = new System.Windows.Forms.Label();
            this.lblSummaryTax = new System.Windows.Forms.Label();
            this.lblResultTax = new System.Windows.Forms.Label();
            this.lblDiscountRate = new System.Windows.Forms.Label();
            this.txtDiscountRate = new System.Windows.Forms.TextBox();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHotel)).BeginInit();
            this.grpGuestInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGuest)).BeginInit();
            this.grpRoomPreference.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picRoom)).BeginInit();
            this.grpReservation.SuspendLayout();
            this.grpServices.SuspendLayout();
            this.grpNotes.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.pnlSummaryTitle.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.pnlHeader.Controls.Add(this.lblHotelName);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.picHotel);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2200, 172);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHotelName
            // 
            this.lblHotelName.AutoSize = true;
            this.lblHotelName.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblHotelName.ForeColor = System.Drawing.Color.White;
            this.lblHotelName.Location = new System.Drawing.Point(44, 20);
            this.lblHotelName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHotelName.Name = "lblHotelName";
            this.lblHotelName.Size = new System.Drawing.Size(728, 72);
            this.lblHotelName.TabIndex = 1;
            this.lblHotelName.Text = "Grand Horizon Hotel";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(211)))), ((int)(((byte)(163)))));
            this.lblSubtitle.Location = new System.Drawing.Point(50, 98);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1200, 48);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "R E Z E R V A S Y O N   S İ S T E M İ";
            // 
            // picHotel
            // 
            this.picHotel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(86)))), ((int)(((byte)(133)))));
            this.picHotel.Image = ((System.Drawing.Image)(resources.GetObject("picHotel.Image")));
            this.picHotel.Location = new System.Drawing.Point(1312, 0);
            this.picHotel.Margin = new System.Windows.Forms.Padding(6);
            this.picHotel.Name = "picHotel";
            this.picHotel.Size = new System.Drawing.Size(888, 172);
            this.picHotel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picHotel.TabIndex = 3;
            this.picHotel.TabStop = false;
            // 
            // grpGuestInformation
            // 
            this.grpGuestInformation.BackColor = System.Drawing.Color.White;
            this.grpGuestInformation.Controls.Add(this.lblGuestName);
            this.grpGuestInformation.Controls.Add(this.txtGuestName);
            this.grpGuestInformation.Controls.Add(this.lblIdentityNumber);
            this.grpGuestInformation.Controls.Add(this.mskIdentityNumber);
            this.grpGuestInformation.Controls.Add(this.lblPhoneNumber);
            this.grpGuestInformation.Controls.Add(this.mskPhoneNumber);
            this.grpGuestInformation.Controls.Add(this.lblEmail);
            this.grpGuestInformation.Controls.Add(this.txtEmail);
            this.grpGuestInformation.Controls.Add(this.lblGender);
            this.grpGuestInformation.Controls.Add(this.rdbMale);
            this.grpGuestInformation.Controls.Add(this.rdbFemale);
            this.grpGuestInformation.Controls.Add(this.lblBirthDate);
            this.grpGuestInformation.Controls.Add(this.dtpBirthDate);
            this.grpGuestInformation.Controls.Add(this.picGuest);
            this.grpGuestInformation.Controls.Add(this.btnSelectPhoto);
            this.grpGuestInformation.Controls.Add(this.btnRemovePhoto);
            this.grpGuestInformation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpGuestInformation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.grpGuestInformation.Location = new System.Drawing.Point(28, 196);
            this.grpGuestInformation.Margin = new System.Windows.Forms.Padding(6);
            this.grpGuestInformation.Name = "grpGuestInformation";
            this.grpGuestInformation.Padding = new System.Windows.Forms.Padding(6);
            this.grpGuestInformation.Size = new System.Drawing.Size(816, 488);
            this.grpGuestInformation.TabIndex = 4;
            this.grpGuestInformation.TabStop = false;
            this.grpGuestInformation.Text = "Misafir Bilgileri";
            // 
            // lblGuestName
            // 
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblGuestName.Location = new System.Drawing.Point(24, 60);
            this.lblGuestName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(208, 48);
            this.lblGuestName.TabIndex = 5;
            this.lblGuestName.Text = "Ad Soyad:";
            // 
            // txtGuestName
            // 
            this.txtGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtGuestName.Location = new System.Drawing.Point(238, 60);
            this.txtGuestName.Margin = new System.Windows.Forms.Padding(6);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.Size = new System.Drawing.Size(318, 39);
            this.txtGuestName.TabIndex = 6;
            // 
            // lblIdentityNumber
            // 
            this.lblIdentityNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdentityNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblIdentityNumber.Location = new System.Drawing.Point(24, 128);
            this.lblIdentityNumber.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblIdentityNumber.Name = "lblIdentityNumber";
            this.lblIdentityNumber.Size = new System.Drawing.Size(208, 48);
            this.lblIdentityNumber.TabIndex = 7;
            this.lblIdentityNumber.Text = "T.C. Kimlik No:";
            // 
            // mskIdentityNumber
            // 
            this.mskIdentityNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mskIdentityNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.mskIdentityNumber.Location = new System.Drawing.Point(238, 128);
            this.mskIdentityNumber.Margin = new System.Windows.Forms.Padding(6);
            this.mskIdentityNumber.Mask = "00000000000";
            this.mskIdentityNumber.Name = "mskIdentityNumber";
            this.mskIdentityNumber.Size = new System.Drawing.Size(318, 39);
            this.mskIdentityNumber.TabIndex = 8;
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblPhoneNumber.Location = new System.Drawing.Point(24, 196);
            this.lblPhoneNumber.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(208, 48);
            this.lblPhoneNumber.TabIndex = 9;
            this.lblPhoneNumber.Text = "Telefon:";
            // 
            // mskPhoneNumber
            // 
            this.mskPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mskPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.mskPhoneNumber.Location = new System.Drawing.Point(238, 196);
            this.mskPhoneNumber.Margin = new System.Windows.Forms.Padding(6);
            this.mskPhoneNumber.Mask = "(999) 000 00 00";
            this.mskPhoneNumber.Name = "mskPhoneNumber";
            this.mskPhoneNumber.Size = new System.Drawing.Size(318, 39);
            this.mskPhoneNumber.TabIndex = 10;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblEmail.Location = new System.Drawing.Point(24, 264);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(208, 48);
            this.lblEmail.TabIndex = 11;
            this.lblEmail.Text = "E-posta:";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtEmail.Location = new System.Drawing.Point(238, 264);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(6);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(318, 39);
            this.txtEmail.TabIndex = 12;
            // 
            // lblGender
            // 
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblGender.Location = new System.Drawing.Point(24, 332);
            this.lblGender.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(208, 48);
            this.lblGender.TabIndex = 13;
            this.lblGender.Text = "Cinsiyet:";
            // 
            // rdbMale
            // 
            this.rdbMale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbMale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rdbMale.Location = new System.Drawing.Point(238, 330);
            this.rdbMale.Margin = new System.Windows.Forms.Padding(6);
            this.rdbMale.Name = "rdbMale";
            this.rdbMale.Size = new System.Drawing.Size(148, 48);
            this.rdbMale.TabIndex = 14;
            this.rdbMale.Text = "Erkek";
            // 
            // rdbFemale
            // 
            this.rdbFemale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbFemale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rdbFemale.Location = new System.Drawing.Point(390, 330);
            this.rdbFemale.Margin = new System.Windows.Forms.Padding(6);
            this.rdbFemale.Name = "rdbFemale";
            this.rdbFemale.Size = new System.Drawing.Size(160, 48);
            this.rdbFemale.TabIndex = 15;
            this.rdbFemale.Text = "Kadın";
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBirthDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblBirthDate.Location = new System.Drawing.Point(24, 400);
            this.lblBirthDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(208, 48);
            this.lblBirthDate.TabIndex = 16;
            this.lblBirthDate.Text = "Doğum Tarihi:";
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpBirthDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(238, 400);
            this.dtpBirthDate.Margin = new System.Windows.Forms.Padding(6);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(318, 39);
            this.dtpBirthDate.TabIndex = 17;
            // 
            // picGuest
            // 
            this.picGuest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.picGuest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picGuest.Location = new System.Drawing.Point(584, 60);
            this.picGuest.Margin = new System.Windows.Forms.Padding(6);
            this.picGuest.Name = "picGuest";
            this.picGuest.Size = new System.Drawing.Size(202, 202);
            this.picGuest.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGuest.TabIndex = 18;
            this.picGuest.TabStop = false;
            // 
            // btnSelectPhoto
            // 
            this.btnSelectPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(86)))), ((int)(((byte)(133)))));
            this.btnSelectPhoto.FlatAppearance.BorderSize = 0;
            this.btnSelectPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectPhoto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSelectPhoto.ForeColor = System.Drawing.Color.White;
            this.btnSelectPhoto.Location = new System.Drawing.Point(584, 280);
            this.btnSelectPhoto.Margin = new System.Windows.Forms.Padding(6);
            this.btnSelectPhoto.Name = "btnSelectPhoto";
            this.btnSelectPhoto.Size = new System.Drawing.Size(204, 58);
            this.btnSelectPhoto.TabIndex = 19;
            this.btnSelectPhoto.Text = "Resim Seç";
            this.btnSelectPhoto.UseVisualStyleBackColor = false;
            // 
            // btnRemovePhoto
            // 
            this.btnRemovePhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnRemovePhoto.FlatAppearance.BorderSize = 0;
            this.btnRemovePhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemovePhoto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemovePhoto.ForeColor = System.Drawing.Color.White;
            this.btnRemovePhoto.Location = new System.Drawing.Point(584, 350);
            this.btnRemovePhoto.Margin = new System.Windows.Forms.Padding(6);
            this.btnRemovePhoto.Name = "btnRemovePhoto";
            this.btnRemovePhoto.Size = new System.Drawing.Size(204, 58);
            this.btnRemovePhoto.TabIndex = 20;
            this.btnRemovePhoto.Text = "Kaldır";
            this.btnRemovePhoto.UseVisualStyleBackColor = false;
            // 
            // grpRoomPreference
            // 
            this.grpRoomPreference.BackColor = System.Drawing.Color.White;
            this.grpRoomPreference.Controls.Add(this.lblRoomType);
            this.grpRoomPreference.Controls.Add(this.cmbRoomType);
            this.grpRoomPreference.Controls.Add(this.lblRoomView);
            this.grpRoomPreference.Controls.Add(this.cmbRoomView);
            this.grpRoomPreference.Controls.Add(this.lblBedType);
            this.grpRoomPreference.Controls.Add(this.rdbSingleBed);
            this.grpRoomPreference.Controls.Add(this.rdbDoubleBed);
            this.grpRoomPreference.Controls.Add(this.picRoom);
            this.grpRoomPreference.Controls.Add(this.lblRoomFeatures);
            this.grpRoomPreference.Controls.Add(this.lstRoomFeatures);
            this.grpRoomPreference.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpRoomPreference.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.grpRoomPreference.Location = new System.Drawing.Point(28, 704);
            this.grpRoomPreference.Margin = new System.Windows.Forms.Padding(6);
            this.grpRoomPreference.Name = "grpRoomPreference";
            this.grpRoomPreference.Padding = new System.Windows.Forms.Padding(6);
            this.grpRoomPreference.Size = new System.Drawing.Size(816, 464);
            this.grpRoomPreference.TabIndex = 21;
            this.grpRoomPreference.TabStop = false;
            this.grpRoomPreference.Text = "Oda Tercihi";
            // 
            // lblRoomType
            // 
            this.lblRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblRoomType.Location = new System.Drawing.Point(24, 60);
            this.lblRoomType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(208, 48);
            this.lblRoomType.TabIndex = 22;
            this.lblRoomType.Text = "Oda Tipi:";
            // 
            // cmbRoomType
            // 
            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRoomType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbRoomType.Items.AddRange(new object[] {
            "Standart Oda",
            "Deluxe Oda",
            "Suit Oda",
            "Aile Odası"});
            this.cmbRoomType.Location = new System.Drawing.Point(238, 60);
            this.cmbRoomType.Margin = new System.Windows.Forms.Padding(6);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(546, 40);
            this.cmbRoomType.TabIndex = 23;
            // 
            // lblRoomView
            // 
            this.lblRoomView.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblRoomView.Location = new System.Drawing.Point(24, 126);
            this.lblRoomView.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRoomView.Name = "lblRoomView";
            this.lblRoomView.Size = new System.Drawing.Size(208, 48);
            this.lblRoomView.TabIndex = 24;
            this.lblRoomView.Text = "Oda Manzarası:";
            // 
            // cmbRoomView
            // 
            this.cmbRoomView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomView.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRoomView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbRoomView.Items.AddRange(new object[] {
            "Şehir Manzarası",
            "Deniz Manzarası",
            "Bahçe Manzarası"});
            this.cmbRoomView.Location = new System.Drawing.Point(238, 126);
            this.cmbRoomView.Margin = new System.Windows.Forms.Padding(6);
            this.cmbRoomView.Name = "cmbRoomView";
            this.cmbRoomView.Size = new System.Drawing.Size(546, 40);
            this.cmbRoomView.TabIndex = 25;
            // 
            // lblBedType
            // 
            this.lblBedType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBedType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblBedType.Location = new System.Drawing.Point(24, 192);
            this.lblBedType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBedType.Name = "lblBedType";
            this.lblBedType.Size = new System.Drawing.Size(208, 48);
            this.lblBedType.TabIndex = 26;
            this.lblBedType.Text = "Yatak Tipi:";
            // 
            // rdbSingleBed
            // 
            this.rdbSingleBed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbSingleBed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rdbSingleBed.Location = new System.Drawing.Point(238, 192);
            this.rdbSingleBed.Margin = new System.Windows.Forms.Padding(6);
            this.rdbSingleBed.Name = "rdbSingleBed";
            this.rdbSingleBed.Size = new System.Drawing.Size(256, 48);
            this.rdbSingleBed.TabIndex = 27;
            this.rdbSingleBed.Text = "Tek Kişilik";
            // 
            // rdbDoubleBed
            // 
            this.rdbDoubleBed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbDoubleBed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rdbDoubleBed.Location = new System.Drawing.Point(498, 192);
            this.rdbDoubleBed.Margin = new System.Windows.Forms.Padding(6);
            this.rdbDoubleBed.Name = "rdbDoubleBed";
            this.rdbDoubleBed.Size = new System.Drawing.Size(280, 48);
            this.rdbDoubleBed.TabIndex = 28;
            this.rdbDoubleBed.Text = "Çift Kişilik";
            // 
            // picRoom
            // 
            this.picRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.picRoom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRoom.Image = ((System.Drawing.Image)(resources.GetObject("picRoom.Image")));
            this.picRoom.Location = new System.Drawing.Point(24, 256);
            this.picRoom.Margin = new System.Windows.Forms.Padding(6);
            this.picRoom.Name = "picRoom";
            this.picRoom.Size = new System.Drawing.Size(330, 182);
            this.picRoom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picRoom.TabIndex = 29;
            this.picRoom.TabStop = false;
            // 
            // lblRoomFeatures
            // 
            this.lblRoomFeatures.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoomFeatures.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblRoomFeatures.Location = new System.Drawing.Point(378, 248);
            this.lblRoomFeatures.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRoomFeatures.Name = "lblRoomFeatures";
            this.lblRoomFeatures.Size = new System.Drawing.Size(410, 48);
            this.lblRoomFeatures.TabIndex = 30;
            this.lblRoomFeatures.Text = "Oda Özellikleri";
            // 
            // lstRoomFeatures
            // 
            this.lstRoomFeatures.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstRoomFeatures.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lstRoomFeatures.IntegralHeight = false;
            this.lstRoomFeatures.ItemHeight = 32;
            this.lstRoomFeatures.Items.AddRange(new object[] {
            "Klima",
            "Minibar",
            "Ücretsiz Wi-Fi",
            "TV",
            "Saç Kurutma Makinesi",
            "Oda Servisi"});
            this.lstRoomFeatures.Location = new System.Drawing.Point(378, 296);
            this.lstRoomFeatures.Margin = new System.Windows.Forms.Padding(6);
            this.lstRoomFeatures.Name = "lstRoomFeatures";
            this.lstRoomFeatures.Size = new System.Drawing.Size(406, 140);
            this.lstRoomFeatures.TabIndex = 31;
            // 
            // grpReservation
            // 
            this.grpReservation.BackColor = System.Drawing.Color.White;
            this.grpReservation.Controls.Add(this.lblCheckIn);
            this.grpReservation.Controls.Add(this.dtpCheckIn);
            this.grpReservation.Controls.Add(this.lblCheckOut);
            this.grpReservation.Controls.Add(this.dtpCheckOut);
            this.grpReservation.Controls.Add(this.lblNightCount);
            this.grpReservation.Controls.Add(this.txtNightCount);
            this.grpReservation.Controls.Add(this.lblGuestCount);
            this.grpReservation.Controls.Add(this.txtGuestCount);
            this.grpReservation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpReservation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.grpReservation.Location = new System.Drawing.Point(864, 196);
            this.grpReservation.Margin = new System.Windows.Forms.Padding(6);
            this.grpReservation.Name = "grpReservation";
            this.grpReservation.Padding = new System.Windows.Forms.Padding(6);
            this.grpReservation.Size = new System.Drawing.Size(584, 348);
            this.grpReservation.TabIndex = 32;
            this.grpReservation.TabStop = false;
            this.grpReservation.Text = "Rezervasyon Bilgileri";
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCheckIn.Location = new System.Drawing.Point(24, 56);
            this.lblCheckIn.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(210, 48);
            this.lblCheckIn.TabIndex = 33;
            this.lblCheckIn.Text = "Giriş Tarihi:";
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckIn.Location = new System.Drawing.Point(240, 56);
            this.dtpCheckIn.Margin = new System.Windows.Forms.Padding(6);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(312, 39);
            this.dtpCheckIn.TabIndex = 34;
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCheckOut.Location = new System.Drawing.Point(24, 124);
            this.lblCheckOut.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(210, 48);
            this.lblCheckOut.TabIndex = 35;
            this.lblCheckOut.Text = "Çıkış Tarihi:";
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckOut.Location = new System.Drawing.Point(240, 124);
            this.dtpCheckOut.Margin = new System.Windows.Forms.Padding(6);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(312, 39);
            this.dtpCheckOut.TabIndex = 36;
            // 
            // lblNightCount
            // 
            this.lblNightCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNightCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblNightCount.Location = new System.Drawing.Point(24, 192);
            this.lblNightCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblNightCount.Name = "lblNightCount";
            this.lblNightCount.Size = new System.Drawing.Size(210, 48);
            this.lblNightCount.TabIndex = 37;
            this.lblNightCount.Text = "Gece Sayısı:";
            // 
            // txtNightCount
            // 
            this.txtNightCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNightCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtNightCount.Location = new System.Drawing.Point(240, 192);
            this.txtNightCount.Margin = new System.Windows.Forms.Padding(6);
            this.txtNightCount.Name = "txtNightCount";
            this.txtNightCount.Size = new System.Drawing.Size(312, 39);
            this.txtNightCount.TabIndex = 38;
            // 
            // lblGuestCount
            // 
            this.lblGuestCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGuestCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblGuestCount.Location = new System.Drawing.Point(24, 260);
            this.lblGuestCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGuestCount.Name = "lblGuestCount";
            this.lblGuestCount.Size = new System.Drawing.Size(210, 48);
            this.lblGuestCount.TabIndex = 39;
            this.lblGuestCount.Text = "Kişi Sayısı:";
            // 
            // txtGuestCount
            // 
            this.txtGuestCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGuestCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtGuestCount.Location = new System.Drawing.Point(240, 260);
            this.txtGuestCount.Margin = new System.Windows.Forms.Padding(6);
            this.txtGuestCount.Name = "txtGuestCount";
            this.txtGuestCount.Size = new System.Drawing.Size(312, 39);
            this.txtGuestCount.TabIndex = 40;
            // 
            // grpServices
            // 
            this.grpServices.BackColor = System.Drawing.Color.White;
            this.grpServices.Controls.Add(this.chkBreakfast);
            this.grpServices.Controls.Add(this.chkTransfer);
            this.grpServices.Controls.Add(this.chkSpa);
            this.grpServices.Controls.Add(this.chkLateCheckout);
            this.grpServices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpServices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.grpServices.Location = new System.Drawing.Point(864, 564);
            this.grpServices.Margin = new System.Windows.Forms.Padding(6);
            this.grpServices.Name = "grpServices";
            this.grpServices.Padding = new System.Windows.Forms.Padding(6);
            this.grpServices.Size = new System.Drawing.Size(584, 292);
            this.grpServices.TabIndex = 41;
            this.grpServices.TabStop = false;
            this.grpServices.Text = "Ek Hizmetler";
            // 
            // chkBreakfast
            // 
            this.chkBreakfast.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkBreakfast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkBreakfast.Location = new System.Drawing.Point(28, 52);
            this.chkBreakfast.Margin = new System.Windows.Forms.Padding(6);
            this.chkBreakfast.Name = "chkBreakfast";
            this.chkBreakfast.Size = new System.Drawing.Size(520, 48);
            this.chkBreakfast.TabIndex = 42;
            this.chkBreakfast.Text = "Kahvaltı Dahil";
            // 
            // chkTransfer
            // 
            this.chkTransfer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkTransfer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkTransfer.Location = new System.Drawing.Point(28, 106);
            this.chkTransfer.Margin = new System.Windows.Forms.Padding(6);
            this.chkTransfer.Name = "chkTransfer";
            this.chkTransfer.Size = new System.Drawing.Size(520, 48);
            this.chkTransfer.TabIndex = 43;
            this.chkTransfer.Text = "Havalimanı Transferi";
            // 
            // chkSpa
            // 
            this.chkSpa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSpa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkSpa.Location = new System.Drawing.Point(28, 160);
            this.chkSpa.Margin = new System.Windows.Forms.Padding(6);
            this.chkSpa.Name = "chkSpa";
            this.chkSpa.Size = new System.Drawing.Size(520, 48);
            this.chkSpa.TabIndex = 44;
            this.chkSpa.Text = "Spa & Wellness";
            // 
            // chkLateCheckout
            // 
            this.chkLateCheckout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkLateCheckout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkLateCheckout.Location = new System.Drawing.Point(28, 214);
            this.chkLateCheckout.Margin = new System.Windows.Forms.Padding(6);
            this.chkLateCheckout.Name = "chkLateCheckout";
            this.chkLateCheckout.Size = new System.Drawing.Size(520, 48);
            this.chkLateCheckout.TabIndex = 45;
            this.chkLateCheckout.Text = "Geç Çıkış (14:00)";
            // 
            // grpNotes
            // 
            this.grpNotes.BackColor = System.Drawing.Color.White;
            this.grpNotes.Controls.Add(this.rtbNotes);
            this.grpNotes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.grpNotes.Location = new System.Drawing.Point(864, 876);
            this.grpNotes.Margin = new System.Windows.Forms.Padding(6);
            this.grpNotes.Name = "grpNotes";
            this.grpNotes.Padding = new System.Windows.Forms.Padding(6);
            this.grpNotes.Size = new System.Drawing.Size(584, 292);
            this.grpNotes.TabIndex = 46;
            this.grpNotes.TabStop = false;
            this.grpNotes.Text = "Özel Notlar";
            // 
            // rtbNotes
            // 
            this.rtbNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rtbNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rtbNotes.Location = new System.Drawing.Point(24, 56);
            this.rtbNotes.Margin = new System.Windows.Forms.Padding(6);
            this.rtbNotes.Name = "rtbNotes";
            this.rtbNotes.Size = new System.Drawing.Size(528, 204);
            this.rtbNotes.TabIndex = 47;
            this.rtbNotes.Text = "";
            // 
            // grpSummary
            // 
            this.grpSummary.BackColor = System.Drawing.Color.White;
            this.grpSummary.Controls.Add(this.pnlSummaryTitle);
            this.grpSummary.Controls.Add(this.lblSummaryGuestName);
            this.grpSummary.Controls.Add(this.lblResultGuestName);
            this.grpSummary.Controls.Add(this.lblSummaryRoomType);
            this.grpSummary.Controls.Add(this.lblResultRoomType);
            this.grpSummary.Controls.Add(this.lblSummaryCheckIn);
            this.grpSummary.Controls.Add(this.lblResultCheckIn);
            this.grpSummary.Controls.Add(this.lblSummaryCheckOut);
            this.grpSummary.Controls.Add(this.lblResultCheckOut);
            this.grpSummary.Controls.Add(this.lblSummaryNightCount);
            this.grpSummary.Controls.Add(this.lblResultNightCount);
            this.grpSummary.Controls.Add(this.lblSummaryGuestCount);
            this.grpSummary.Controls.Add(this.lblResultGuestCount);
            this.grpSummary.Controls.Add(this.lblSummaryNightPrice);
            this.grpSummary.Controls.Add(this.lblResultNightPrice);
            this.grpSummary.Controls.Add(this.lblSummarySubtotal);
            this.grpSummary.Controls.Add(this.lblResultSubtotal);
            this.grpSummary.Controls.Add(this.lblSummaryDiscount);
            this.grpSummary.Controls.Add(this.lblResultDiscount);
            this.grpSummary.Controls.Add(this.lblSummaryTax);
            this.grpSummary.Controls.Add(this.lblResultTax);
            this.grpSummary.Controls.Add(this.lblDiscountRate);
            this.grpSummary.Controls.Add(this.txtDiscountRate);
            this.grpSummary.Controls.Add(this.pnlTotal);
            this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.grpSummary.Location = new System.Drawing.Point(1468, 196);
            this.grpSummary.Margin = new System.Windows.Forms.Padding(6);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Padding = new System.Windows.Forms.Padding(6);
            this.grpSummary.Size = new System.Drawing.Size(704, 972);
            this.grpSummary.TabIndex = 48;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Rezervasyon Özeti";
            // 
            // pnlSummaryTitle
            // 
            this.pnlSummaryTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(240)))), ((int)(((byte)(216)))));
            this.pnlSummaryTitle.Controls.Add(this.lblSummaryTitle);
            this.pnlSummaryTitle.Controls.Add(this.lblSummarySubtitle);
            this.pnlSummaryTitle.Location = new System.Drawing.Point(24, 56);
            this.pnlSummaryTitle.Margin = new System.Windows.Forms.Padding(6);
            this.pnlSummaryTitle.Name = "pnlSummaryTitle";
            this.pnlSummaryTitle.Size = new System.Drawing.Size(656, 106);
            this.pnlSummaryTitle.TabIndex = 49;
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(20, 14);
            this.lblSummaryTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(610, 48);
            this.lblSummaryTitle.TabIndex = 50;
            this.lblSummaryTitle.Text = "Grand Horizon Hotel";
            // 
            // lblSummarySubtitle
            // 
            this.lblSummarySubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummarySubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummarySubtitle.Location = new System.Drawing.Point(20, 58);
            this.lblSummarySubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummarySubtitle.Name = "lblSummarySubtitle";
            this.lblSummarySubtitle.Size = new System.Drawing.Size(610, 48);
            this.lblSummarySubtitle.TabIndex = 51;
            this.lblSummarySubtitle.Text = "Rezervasyon Bilgileri";
            // 
            // lblSummaryGuestName
            // 
            this.lblSummaryGuestName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryGuestName.Location = new System.Drawing.Point(28, 182);
            this.lblSummaryGuestName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryGuestName.Name = "lblSummaryGuestName";
            this.lblSummaryGuestName.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryGuestName.TabIndex = 52;
            this.lblSummaryGuestName.Text = "Misafir:";
            // 
            // lblResultGuestName
            // 
            this.lblResultGuestName.AutoEllipsis = true;
            this.lblResultGuestName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultGuestName.Location = new System.Drawing.Point(260, 182);
            this.lblResultGuestName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultGuestName.Name = "lblResultGuestName";
            this.lblResultGuestName.Size = new System.Drawing.Size(410, 48);
            this.lblResultGuestName.TabIndex = 53;
            this.lblResultGuestName.Text = "—";
            this.lblResultGuestName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryRoomType
            // 
            this.lblSummaryRoomType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryRoomType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryRoomType.Location = new System.Drawing.Point(28, 238);
            this.lblSummaryRoomType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryRoomType.Name = "lblSummaryRoomType";
            this.lblSummaryRoomType.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryRoomType.TabIndex = 54;
            this.lblSummaryRoomType.Text = "Oda Tipi:";
            // 
            // lblResultRoomType
            // 
            this.lblResultRoomType.AutoEllipsis = true;
            this.lblResultRoomType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultRoomType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultRoomType.Location = new System.Drawing.Point(260, 238);
            this.lblResultRoomType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultRoomType.Name = "lblResultRoomType";
            this.lblResultRoomType.Size = new System.Drawing.Size(410, 48);
            this.lblResultRoomType.TabIndex = 55;
            this.lblResultRoomType.Text = "—";
            this.lblResultRoomType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryCheckIn
            // 
            this.lblSummaryCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryCheckIn.Location = new System.Drawing.Point(28, 294);
            this.lblSummaryCheckIn.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryCheckIn.Name = "lblSummaryCheckIn";
            this.lblSummaryCheckIn.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryCheckIn.TabIndex = 56;
            this.lblSummaryCheckIn.Text = "Giriş Tarihi:";
            // 
            // lblResultCheckIn
            // 
            this.lblResultCheckIn.AutoEllipsis = true;
            this.lblResultCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultCheckIn.Location = new System.Drawing.Point(260, 294);
            this.lblResultCheckIn.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultCheckIn.Name = "lblResultCheckIn";
            this.lblResultCheckIn.Size = new System.Drawing.Size(410, 48);
            this.lblResultCheckIn.TabIndex = 57;
            this.lblResultCheckIn.Text = "—";
            this.lblResultCheckIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryCheckOut
            // 
            this.lblSummaryCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryCheckOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryCheckOut.Location = new System.Drawing.Point(28, 350);
            this.lblSummaryCheckOut.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryCheckOut.Name = "lblSummaryCheckOut";
            this.lblSummaryCheckOut.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryCheckOut.TabIndex = 58;
            this.lblSummaryCheckOut.Text = "Çıkış Tarihi:";
            // 
            // lblResultCheckOut
            // 
            this.lblResultCheckOut.AutoEllipsis = true;
            this.lblResultCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultCheckOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultCheckOut.Location = new System.Drawing.Point(260, 350);
            this.lblResultCheckOut.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultCheckOut.Name = "lblResultCheckOut";
            this.lblResultCheckOut.Size = new System.Drawing.Size(410, 48);
            this.lblResultCheckOut.TabIndex = 59;
            this.lblResultCheckOut.Text = "—";
            this.lblResultCheckOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryNightCount
            // 
            this.lblSummaryNightCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryNightCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryNightCount.Location = new System.Drawing.Point(28, 406);
            this.lblSummaryNightCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryNightCount.Name = "lblSummaryNightCount";
            this.lblSummaryNightCount.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryNightCount.TabIndex = 60;
            this.lblSummaryNightCount.Text = "Gece Sayısı:";
            // 
            // lblResultNightCount
            // 
            this.lblResultNightCount.AutoEllipsis = true;
            this.lblResultNightCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultNightCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultNightCount.Location = new System.Drawing.Point(260, 406);
            this.lblResultNightCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultNightCount.Name = "lblResultNightCount";
            this.lblResultNightCount.Size = new System.Drawing.Size(410, 48);
            this.lblResultNightCount.TabIndex = 61;
            this.lblResultNightCount.Text = "—";
            this.lblResultNightCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryGuestCount
            // 
            this.lblSummaryGuestCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryGuestCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryGuestCount.Location = new System.Drawing.Point(28, 462);
            this.lblSummaryGuestCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryGuestCount.Name = "lblSummaryGuestCount";
            this.lblSummaryGuestCount.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryGuestCount.TabIndex = 62;
            this.lblSummaryGuestCount.Text = "Kişi Sayısı:";
            // 
            // lblResultGuestCount
            // 
            this.lblResultGuestCount.AutoEllipsis = true;
            this.lblResultGuestCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultGuestCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultGuestCount.Location = new System.Drawing.Point(260, 462);
            this.lblResultGuestCount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultGuestCount.Name = "lblResultGuestCount";
            this.lblResultGuestCount.Size = new System.Drawing.Size(410, 48);
            this.lblResultGuestCount.TabIndex = 63;
            this.lblResultGuestCount.Text = "—";
            this.lblResultGuestCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryNightPrice
            // 
            this.lblSummaryNightPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryNightPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryNightPrice.Location = new System.Drawing.Point(28, 518);
            this.lblSummaryNightPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryNightPrice.Name = "lblSummaryNightPrice";
            this.lblSummaryNightPrice.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryNightPrice.TabIndex = 64;
            this.lblSummaryNightPrice.Text = "Gecelik Fiyat:";
            // 
            // lblResultNightPrice
            // 
            this.lblResultNightPrice.AutoEllipsis = true;
            this.lblResultNightPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultNightPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultNightPrice.Location = new System.Drawing.Point(260, 518);
            this.lblResultNightPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultNightPrice.Name = "lblResultNightPrice";
            this.lblResultNightPrice.Size = new System.Drawing.Size(410, 48);
            this.lblResultNightPrice.TabIndex = 65;
            this.lblResultNightPrice.Text = "0,00 TL";
            this.lblResultNightPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummarySubtotal
            // 
            this.lblSummarySubtotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummarySubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummarySubtotal.Location = new System.Drawing.Point(28, 574);
            this.lblSummarySubtotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummarySubtotal.Name = "lblSummarySubtotal";
            this.lblSummarySubtotal.Size = new System.Drawing.Size(230, 48);
            this.lblSummarySubtotal.TabIndex = 66;
            this.lblSummarySubtotal.Text = "Ara Toplam:";
            // 
            // lblResultSubtotal
            // 
            this.lblResultSubtotal.AutoEllipsis = true;
            this.lblResultSubtotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultSubtotal.Location = new System.Drawing.Point(260, 574);
            this.lblResultSubtotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultSubtotal.Name = "lblResultSubtotal";
            this.lblResultSubtotal.Size = new System.Drawing.Size(410, 48);
            this.lblResultSubtotal.TabIndex = 67;
            this.lblResultSubtotal.Text = "0,00 TL";
            this.lblResultSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryDiscount
            // 
            this.lblSummaryDiscount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryDiscount.Location = new System.Drawing.Point(28, 630);
            this.lblSummaryDiscount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryDiscount.Name = "lblSummaryDiscount";
            this.lblSummaryDiscount.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryDiscount.TabIndex = 68;
            this.lblSummaryDiscount.Text = "İndirim Tutarı:";
            // 
            // lblResultDiscount
            // 
            this.lblResultDiscount.AutoEllipsis = true;
            this.lblResultDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultDiscount.Location = new System.Drawing.Point(260, 630);
            this.lblResultDiscount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultDiscount.Name = "lblResultDiscount";
            this.lblResultDiscount.Size = new System.Drawing.Size(410, 48);
            this.lblResultDiscount.TabIndex = 69;
            this.lblResultDiscount.Text = "0,00 TL";
            this.lblResultDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSummaryTax
            // 
            this.lblSummaryTax.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSummaryTax.Location = new System.Drawing.Point(28, 686);
            this.lblSummaryTax.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryTax.Name = "lblSummaryTax";
            this.lblSummaryTax.Size = new System.Drawing.Size(230, 48);
            this.lblSummaryTax.TabIndex = 70;
            this.lblSummaryTax.Text = "KDV:";
            // 
            // lblResultTax
            // 
            this.lblResultTax.AutoEllipsis = true;
            this.lblResultTax.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResultTax.Location = new System.Drawing.Point(260, 686);
            this.lblResultTax.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultTax.Name = "lblResultTax";
            this.lblResultTax.Size = new System.Drawing.Size(410, 48);
            this.lblResultTax.TabIndex = 71;
            this.lblResultTax.Text = "0,00 TL";
            this.lblResultTax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountRate
            // 
            this.lblDiscountRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscountRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDiscountRate.Location = new System.Drawing.Point(28, 750);
            this.lblDiscountRate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountRate.Name = "lblDiscountRate";
            this.lblDiscountRate.Size = new System.Drawing.Size(300, 48);
            this.lblDiscountRate.TabIndex = 72;
            this.lblDiscountRate.Text = "İndirim Oranı (%):";
            // 
            // txtDiscountRate
            // 
            this.txtDiscountRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDiscountRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtDiscountRate.Location = new System.Drawing.Point(454, 750);
            this.txtDiscountRate.Margin = new System.Windows.Forms.Padding(6);
            this.txtDiscountRate.Name = "txtDiscountRate";
            this.txtDiscountRate.Size = new System.Drawing.Size(212, 39);
            this.txtDiscountRate.TabIndex = 73;
            this.txtDiscountRate.Text = "0";
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(52)))), ((int)(((byte)(88)))));
            this.pnlTotal.Controls.Add(this.lblTotalTitle);
            this.pnlTotal.Controls.Add(this.lblTotal);
            this.pnlTotal.Location = new System.Drawing.Point(24, 828);
            this.pnlTotal.Margin = new System.Windows.Forms.Padding(6);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(656, 96);
            this.pnlTotal.TabIndex = 74;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalTitle.Location = new System.Drawing.Point(20, 24);
            this.lblTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(310, 48);
            this.lblTotalTitle.TabIndex = 75;
            this.lblTotalTitle.Text = "Genel Toplam:";
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(330, 24);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(306, 48);
            this.lblTotal.TabIndex = 76;
            this.lblTotal.Text = "0,00 TL";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlActions
            // 
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlActions.Controls.Add(this.btnNew);
            this.pnlActions.Controls.Add(this.btnSave);
            this.pnlActions.Controls.Add(this.btnPreview);
            this.pnlActions.Controls.Add(this.btnClear);
            this.pnlActions.Controls.Add(this.btnExit);
            this.pnlActions.Location = new System.Drawing.Point(0, 1192);
            this.pnlActions.Margin = new System.Windows.Forms.Padding(6);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(2200, 108);
            this.pnlActions.TabIndex = 77;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(125)))), ((int)(((byte)(76)))));
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(28, 16);
            this.btnNew.Margin = new System.Windows.Forms.Padding(6);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(380, 76);
            this.btnNew.TabIndex = 78;
            this.btnNew.Text = "Yeni Rezervasyon";
            this.btnNew.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(86)))), ((int)(((byte)(133)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(428, 16);
            this.btnSave.Margin = new System.Windows.Forms.Padding(6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(380, 76);
            this.btnSave.TabIndex = 79;
            this.btnSave.Text = "Kaydet";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(150)))));
            this.btnPreview.FlatAppearance.BorderSize = 0;
            this.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPreview.ForeColor = System.Drawing.Color.White;
            this.btnPreview.Location = new System.Drawing.Point(828, 16);
            this.btnPreview.Margin = new System.Windows.Forms.Padding(6);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(500, 76);
            this.btnPreview.TabIndex = 80;
            this.btnPreview.Text = "Rezervasyon Özeti";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(1348, 16);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(400, 76);
            this.btnClear.TabIndex = 81;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(1768, 16);
            this.btnExit.Margin = new System.Windows.Forms.Padding(6);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(404, 76);
            this.btnExit.TabIndex = 82;
            this.btnExit.Text = "Çıkış";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // FrmHotelReservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(2200, 1300);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpGuestInformation);
            this.Controls.Add(this.grpRoomPreference);
            this.Controls.Add(this.grpReservation);
            this.Controls.Add(this.grpServices);
            this.Controls.Add(this.grpNotes);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.pnlActions);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FrmHotelReservation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grand Horizon Hotel – Rezervasyon";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHotel)).EndInit();
            this.grpGuestInformation.ResumeLayout(false);
            this.grpGuestInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGuest)).EndInit();
            this.grpRoomPreference.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picRoom)).EndInit();
            this.grpReservation.ResumeLayout(false);
            this.grpReservation.PerformLayout();
            this.grpServices.ResumeLayout(false);
            this.grpNotes.ResumeLayout(false);
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            this.pnlSummaryTitle.ResumeLayout(false);
            this.pnlTotal.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlHeader;
        private Label lblHotelName;
        private Label lblSubtitle;
        private PictureBox picHotel;
        private GroupBox grpGuestInformation;
        private Label lblGuestName;
        private TextBox txtGuestName;
        private Label lblIdentityNumber;
        private MaskedTextBox mskIdentityNumber;
        private Label lblPhoneNumber;
        private MaskedTextBox mskPhoneNumber;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblGender;
        private RadioButton rdbMale;
        private RadioButton rdbFemale;
        private Label lblBirthDate;
        private DateTimePicker dtpBirthDate;
        private PictureBox picGuest;
        private Button btnSelectPhoto;
        private Button btnRemovePhoto;
        private GroupBox grpRoomPreference;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblRoomView;
        private ComboBox cmbRoomView;
        private Label lblBedType;
        private RadioButton rdbSingleBed;
        private RadioButton rdbDoubleBed;
        private PictureBox picRoom;
        private Label lblRoomFeatures;
        private ListBox lstRoomFeatures;
        private GroupBox grpReservation;
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Label lblNightCount;
        private TextBox txtNightCount;
        private Label lblGuestCount;
        private TextBox txtGuestCount;
        private GroupBox grpServices;
        private CheckBox chkBreakfast;
        private CheckBox chkTransfer;
        private CheckBox chkSpa;
        private CheckBox chkLateCheckout;
        private GroupBox grpNotes;
        private RichTextBox rtbNotes;
        private GroupBox grpSummary;
        private Panel pnlSummaryTitle;
        private Label lblSummaryTitle;
        private Label lblSummarySubtitle;
        private Label lblSummaryGuestName;
        private Label lblResultGuestName;
        private Label lblSummaryRoomType;
        private Label lblResultRoomType;
        private Label lblSummaryCheckIn;
        private Label lblResultCheckIn;
        private Label lblSummaryCheckOut;
        private Label lblResultCheckOut;
        private Label lblSummaryNightCount;
        private Label lblResultNightCount;
        private Label lblSummaryGuestCount;
        private Label lblResultGuestCount;
        private Label lblSummaryNightPrice;
        private Label lblResultNightPrice;
        private Label lblSummarySubtotal;
        private Label lblResultSubtotal;
        private Label lblSummaryDiscount;
        private Label lblResultDiscount;
        private Label lblSummaryTax;
        private Label lblResultTax;
        private Label lblDiscountRate;
        private TextBox txtDiscountRate;
        private Panel pnlTotal;
        private Label lblTotalTitle;
        private Label lblTotal;
        private Panel pnlActions;
        private Button btnNew;
        private Button btnSave;
        private Button btnPreview;
        private Button btnClear;
        private Button btnExit;
    }
}
