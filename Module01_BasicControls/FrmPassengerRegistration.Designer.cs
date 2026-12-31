namespace Module01_BasicControls
{
    partial class FrmPassengerRegistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPassengerRegistration));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.picAirport = new System.Windows.Forms.PictureBox();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnPassenger = new System.Windows.Forms.Button();
            this.btnFlightBoard = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblSidebarFooter = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.grpPassenger = new System.Windows.Forms.GroupBox();
            this.lblPassengerName = new System.Windows.Forms.Label();
            this.txtPassengerName = new System.Windows.Forms.TextBox();
            this.lblIdentityNumber = new System.Windows.Forms.Label();
            this.mskIdentityNumber = new System.Windows.Forms.MaskedTextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.mskPhoneNumber = new System.Windows.Forms.MaskedTextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblGender = new System.Windows.Forms.Label();
            this.rdbMale = new System.Windows.Forms.RadioButton();
            this.rdbFemale = new System.Windows.Forms.RadioButton();
            this.picPassenger = new System.Windows.Forms.PictureBox();
            this.btnSelectPhoto = new System.Windows.Forms.Button();
            this.btnRemovePhoto = new System.Windows.Forms.Button();
            this.grpFlight = new System.Windows.Forms.GroupBox();
            this.lblFlightCode = new System.Windows.Forms.Label();
            this.lblDeparture = new System.Windows.Forms.Label();
            this.lblDestination = new System.Windows.Forms.Label();
            this.lblFlightDate = new System.Windows.Forms.Label();
            this.lblFlightTime = new System.Windows.Forms.Label();
            this.lblFlightClass = new System.Windows.Forms.Label();
            this.txtFlightCode = new System.Windows.Forms.TextBox();
            this.cmbDeparture = new System.Windows.Forms.ComboBox();
            this.cmbDestination = new System.Windows.Forms.ComboBox();
            this.dtpFlightDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFlightTime = new System.Windows.Forms.DateTimePicker();
            this.cmbFlightClass = new System.Windows.Forms.ComboBox();
            this.grpServices = new System.Windows.Forms.GroupBox();
            this.chkExtraBaggage = new System.Windows.Forms.CheckBox();
            this.chkSpecialMeal = new System.Windows.Forms.CheckBox();
            this.chkSeatSelection = new System.Windows.Forms.CheckBox();
            this.chkFastTrack = new System.Windows.Forms.CheckBox();
            this.grpSeat = new System.Windows.Forms.GroupBox();
            this.lblSeat = new System.Windows.Forms.Label();
            this.cmbSeat = new System.Windows.Forms.ComboBox();
            this.grpNotes = new System.Windows.Forms.GroupBox();
            this.rtbNotes = new System.Windows.Forms.RichTextBox();
            this.grpTicket = new System.Windows.Forms.GroupBox();
            this.lblTicketNumber = new System.Windows.Forms.Label();
            this.lblTicketPrice = new System.Windows.Forms.Label();
            this.lblDiscountRate = new System.Windows.Forms.Label();
            this.mskTicketNumber = new System.Windows.Forms.MaskedTextBox();
            this.txtTicketPrice = new System.Windows.Forms.TextBox();
            this.txtDiscountRate = new System.Windows.Forms.TextBox();
            this.lblPercent = new System.Windows.Forms.Label();
            this.chkTaxIncluded = new System.Windows.Forms.CheckBox();
            this.pnlTotals = new System.Windows.Forms.Panel();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblSubtotalValue = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblDiscountValue = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblTaxValue = new System.Windows.Forms.Label();
            this.pnlGrandTotal = new System.Windows.Forms.Panel();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.lblGrandTotalValue = new System.Windows.Forms.Label();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAirport)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.grpPassenger.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPassenger)).BeginInit();
            this.grpFlight.SuspendLayout();
            this.grpServices.SuspendLayout();
            this.grpSeat.SuspendLayout();
            this.grpNotes.SuspendLayout();
            this.grpTicket.SuspendLayout();
            this.pnlTotals.SuspendLayout();
            this.pnlGrandTotal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(47)))), ((int)(((byte)(88)))));
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.picAirport);
            this.pnlHeader.Location = new System.Drawing.Point(0, -3);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2448, 205);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblHeader.Location = new System.Drawing.Point(40, 24);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(886, 88);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Havayolu Bilet ve Yolcu İşlemleri";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(250)))));
            this.lblSubtitle.Location = new System.Drawing.Point(44, 116);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(871, 56);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Yolcu Kayıt, Bilet Oluşturma ve Rezervasyon";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picAirport
            // 
            this.picAirport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(75)))), ((int)(((byte)(119)))));
            this.picAirport.Image = ((System.Drawing.Image)(resources.GetObject("picAirport.Image")));
            this.picAirport.Location = new System.Drawing.Point(1157, 0);
            this.picAirport.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.picAirport.Name = "picAirport";
            this.picAirport.Size = new System.Drawing.Size(1285, 211);
            this.picAirport.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAirport.TabIndex = 2;
            this.picAirport.TabStop = false;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.pnlSidebar.Controls.Add(this.pictureBox1);
            this.pnlSidebar.Controls.Add(this.btnPassenger);
            this.pnlSidebar.Controls.Add(this.btnFlightBoard);
            this.pnlSidebar.Controls.Add(this.btnExit);
            this.pnlSidebar.Controls.Add(this.lblSidebarFooter);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 202);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(382, 974);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnPassenger
            // 
            this.btnPassenger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(153)))), ((int)(((byte)(173)))));
            this.btnPassenger.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPassenger.FlatAppearance.BorderSize = 0;
            this.btnPassenger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPassenger.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPassenger.ForeColor = System.Drawing.Color.White;
            this.btnPassenger.Location = new System.Drawing.Point(16, 74);
            this.btnPassenger.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnPassenger.Name = "btnPassenger";
            this.btnPassenger.Size = new System.Drawing.Size(348, 88);
            this.btnPassenger.TabIndex = 0;
            this.btnPassenger.Text = "Yolcu ve Bilet İşlemleri";
            this.btnPassenger.UseVisualStyleBackColor = false;
            // 
            // btnFlightBoard
            // 
            this.btnFlightBoard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(75)))), ((int)(((byte)(119)))));
            this.btnFlightBoard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFlightBoard.FlatAppearance.BorderSize = 0;
            this.btnFlightBoard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFlightBoard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFlightBoard.ForeColor = System.Drawing.Color.White;
            this.btnFlightBoard.Location = new System.Drawing.Point(16, 180);
            this.btnFlightBoard.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnFlightBoard.Name = "btnFlightBoard";
            this.btnFlightBoard.Size = new System.Drawing.Size(348, 88);
            this.btnFlightBoard.TabIndex = 1;
            this.btnFlightBoard.Text = "Uçuş Bilgi Ekranı";
            this.btnFlightBoard.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(75)))), ((int)(((byte)(119)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(16, 288);
            this.btnExit.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(348, 88);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Çıkış";
            this.btnExit.UseVisualStyleBackColor = false;
            // 
            // lblSidebarFooter
            // 
            this.lblSidebarFooter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSidebarFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(212)))), ((int)(((byte)(238)))));
            this.lblSidebarFooter.Location = new System.Drawing.Point(9, 900);
            this.lblSidebarFooter.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSidebarFooter.Name = "lblSidebarFooter";
            this.lblSidebarFooter.Size = new System.Drawing.Size(324, 74);
            this.lblSidebarFooter.TabIndex = 3;
            this.lblSidebarFooter.Text = "AIRPORT SERVICES";
            this.lblSidebarFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlContent.Controls.Add(this.grpPassenger);
            this.pnlContent.Controls.Add(this.grpFlight);
            this.pnlContent.Controls.Add(this.grpServices);
            this.pnlContent.Controls.Add(this.grpSeat);
            this.pnlContent.Controls.Add(this.grpNotes);
            this.pnlContent.Controls.Add(this.grpTicket);
            this.pnlContent.Controls.Add(this.btnNew);
            this.pnlContent.Controls.Add(this.btnSave);
            this.pnlContent.Controls.Add(this.btnClear);
            this.pnlContent.Location = new System.Drawing.Point(382, 202);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(2066, 974);
            this.pnlContent.TabIndex = 2;
            // 
            // grpPassenger
            // 
            this.grpPassenger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpPassenger.Controls.Add(this.lblPassengerName);
            this.grpPassenger.Controls.Add(this.txtPassengerName);
            this.grpPassenger.Controls.Add(this.lblIdentityNumber);
            this.grpPassenger.Controls.Add(this.mskIdentityNumber);
            this.grpPassenger.Controls.Add(this.lblPhoneNumber);
            this.grpPassenger.Controls.Add(this.mskPhoneNumber);
            this.grpPassenger.Controls.Add(this.lblEmail);
            this.grpPassenger.Controls.Add(this.txtEmail);
            this.grpPassenger.Controls.Add(this.lblBirthDate);
            this.grpPassenger.Controls.Add(this.dtpBirthDate);
            this.grpPassenger.Controls.Add(this.lblGender);
            this.grpPassenger.Controls.Add(this.rdbMale);
            this.grpPassenger.Controls.Add(this.rdbFemale);
            this.grpPassenger.Controls.Add(this.picPassenger);
            this.grpPassenger.Controls.Add(this.btnSelectPhoto);
            this.grpPassenger.Controls.Add(this.btnRemovePhoto);
            this.grpPassenger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPassenger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(107)))));
            this.grpPassenger.Location = new System.Drawing.Point(24, 18);
            this.grpPassenger.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpPassenger.Name = "grpPassenger";
            this.grpPassenger.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpPassenger.Size = new System.Drawing.Size(832, 478);
            this.grpPassenger.TabIndex = 0;
            this.grpPassenger.TabStop = false;
            this.grpPassenger.Text = "Yolcu Bilgileri";
            // 
            // lblPassengerName
            // 
            this.lblPassengerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassengerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblPassengerName.Location = new System.Drawing.Point(20, 58);
            this.lblPassengerName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPassengerName.Name = "lblPassengerName";
            this.lblPassengerName.Size = new System.Drawing.Size(212, 50);
            this.lblPassengerName.TabIndex = 0;
            this.lblPassengerName.Text = "Ad Soyad:";
            this.lblPassengerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPassengerName
            // 
            this.txtPassengerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassengerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.txtPassengerName.Location = new System.Drawing.Point(238, 58);
            this.txtPassengerName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtPassengerName.Name = "txtPassengerName";
            this.txtPassengerName.Size = new System.Drawing.Size(344, 39);
            this.txtPassengerName.TabIndex = 1;
            // 
            // lblIdentityNumber
            // 
            this.lblIdentityNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdentityNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblIdentityNumber.Location = new System.Drawing.Point(20, 124);
            this.lblIdentityNumber.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblIdentityNumber.Name = "lblIdentityNumber";
            this.lblIdentityNumber.Size = new System.Drawing.Size(212, 50);
            this.lblIdentityNumber.TabIndex = 2;
            this.lblIdentityNumber.Text = "T.C. Kimlik No:";
            this.lblIdentityNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mskIdentityNumber
            // 
            this.mskIdentityNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mskIdentityNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.mskIdentityNumber.Location = new System.Drawing.Point(238, 124);
            this.mskIdentityNumber.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.mskIdentityNumber.Mask = "00000000000";
            this.mskIdentityNumber.Name = "mskIdentityNumber";
            this.mskIdentityNumber.Size = new System.Drawing.Size(344, 39);
            this.mskIdentityNumber.TabIndex = 3;
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblPhoneNumber.Location = new System.Drawing.Point(20, 188);
            this.lblPhoneNumber.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(212, 50);
            this.lblPhoneNumber.TabIndex = 4;
            this.lblPhoneNumber.Text = "Telefon:";
            this.lblPhoneNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mskPhoneNumber
            // 
            this.mskPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mskPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.mskPhoneNumber.Location = new System.Drawing.Point(238, 188);
            this.mskPhoneNumber.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.mskPhoneNumber.Mask = "(000) 000 00 00";
            this.mskPhoneNumber.Name = "mskPhoneNumber";
            this.mskPhoneNumber.Size = new System.Drawing.Size(344, 39);
            this.mskPhoneNumber.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblEmail.Location = new System.Drawing.Point(20, 252);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(212, 50);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "E-Posta:";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.txtEmail.Location = new System.Drawing.Point(238, 252);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(344, 39);
            this.txtEmail.TabIndex = 7;
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBirthDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblBirthDate.Location = new System.Drawing.Point(20, 316);
            this.lblBirthDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(212, 50);
            this.lblBirthDate.TabIndex = 8;
            this.lblBirthDate.Text = "Doğum Tarihi:";
            this.lblBirthDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Checked = false;
            this.dtpBirthDate.CustomFormat = "dd.MM.yyyy";
            this.dtpBirthDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpBirthDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirthDate.Location = new System.Drawing.Point(238, 316);
            this.dtpBirthDate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.ShowCheckBox = true;
            this.dtpBirthDate.Size = new System.Drawing.Size(344, 39);
            this.dtpBirthDate.TabIndex = 9;
            // 
            // lblGender
            // 
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblGender.Location = new System.Drawing.Point(20, 384);
            this.lblGender.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(212, 50);
            this.lblGender.TabIndex = 10;
            this.lblGender.Text = "Cinsiyet:";
            this.lblGender.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rdbMale
            // 
            this.rdbMale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbMale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.rdbMale.Location = new System.Drawing.Point(238, 384);
            this.rdbMale.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbMale.Name = "rdbMale";
            this.rdbMale.Size = new System.Drawing.Size(152, 50);
            this.rdbMale.TabIndex = 11;
            this.rdbMale.Text = "Erkek";
            // 
            // rdbFemale
            // 
            this.rdbFemale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbFemale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.rdbFemale.Location = new System.Drawing.Point(400, 384);
            this.rdbFemale.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbFemale.Name = "rdbFemale";
            this.rdbFemale.Size = new System.Drawing.Size(170, 50);
            this.rdbFemale.TabIndex = 12;
            this.rdbFemale.Text = "Kadın";
            // 
            // picPassenger
            // 
            this.picPassenger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(237)))), ((int)(((byte)(245)))));
            this.picPassenger.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPassenger.Location = new System.Drawing.Point(608, 56);
            this.picPassenger.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.picPassenger.Name = "picPassenger";
            this.picPassenger.Size = new System.Drawing.Size(202, 206);
            this.picPassenger.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPassenger.TabIndex = 13;
            this.picPassenger.TabStop = false;
            // 
            // btnSelectPhoto
            // 
            this.btnSelectPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(101)))), ((int)(((byte)(181)))));
            this.btnSelectPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectPhoto.FlatAppearance.BorderSize = 0;
            this.btnSelectPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectPhoto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSelectPhoto.ForeColor = System.Drawing.Color.White;
            this.btnSelectPhoto.Location = new System.Drawing.Point(608, 278);
            this.btnSelectPhoto.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnSelectPhoto.Name = "btnSelectPhoto";
            this.btnSelectPhoto.Size = new System.Drawing.Size(204, 64);
            this.btnSelectPhoto.TabIndex = 14;
            this.btnSelectPhoto.Text = "Resim Seç";
            this.btnSelectPhoto.UseVisualStyleBackColor = false;
            // 
            // btnRemovePhoto
            // 
            this.btnRemovePhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnRemovePhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemovePhoto.FlatAppearance.BorderSize = 0;
            this.btnRemovePhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemovePhoto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemovePhoto.ForeColor = System.Drawing.Color.White;
            this.btnRemovePhoto.Location = new System.Drawing.Point(608, 354);
            this.btnRemovePhoto.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnRemovePhoto.Name = "btnRemovePhoto";
            this.btnRemovePhoto.Size = new System.Drawing.Size(204, 64);
            this.btnRemovePhoto.TabIndex = 15;
            this.btnRemovePhoto.Text = "Kaldır";
            this.btnRemovePhoto.UseVisualStyleBackColor = false;
            // 
            // grpFlight
            // 
            this.grpFlight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpFlight.Controls.Add(this.lblFlightCode);
            this.grpFlight.Controls.Add(this.lblDeparture);
            this.grpFlight.Controls.Add(this.lblDestination);
            this.grpFlight.Controls.Add(this.lblFlightDate);
            this.grpFlight.Controls.Add(this.lblFlightTime);
            this.grpFlight.Controls.Add(this.lblFlightClass);
            this.grpFlight.Controls.Add(this.txtFlightCode);
            this.grpFlight.Controls.Add(this.cmbDeparture);
            this.grpFlight.Controls.Add(this.cmbDestination);
            this.grpFlight.Controls.Add(this.dtpFlightDate);
            this.grpFlight.Controls.Add(this.dtpFlightTime);
            this.grpFlight.Controls.Add(this.cmbFlightClass);
            this.grpFlight.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpFlight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(107)))));
            this.grpFlight.Location = new System.Drawing.Point(878, 18);
            this.grpFlight.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpFlight.Name = "grpFlight";
            this.grpFlight.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpFlight.Size = new System.Drawing.Size(620, 478);
            this.grpFlight.TabIndex = 1;
            this.grpFlight.TabStop = false;
            this.grpFlight.Text = "Uçuş Bilgileri";
            // 
            // lblFlightCode
            // 
            this.lblFlightCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFlightCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblFlightCode.Location = new System.Drawing.Point(20, 56);
            this.lblFlightCode.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFlightCode.Name = "lblFlightCode";
            this.lblFlightCode.Size = new System.Drawing.Size(196, 50);
            this.lblFlightCode.TabIndex = 0;
            this.lblFlightCode.Text = "Uçuş Kodu:";
            this.lblFlightCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDeparture
            // 
            this.lblDeparture.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeparture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblDeparture.Location = new System.Drawing.Point(20, 120);
            this.lblDeparture.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeparture.Name = "lblDeparture";
            this.lblDeparture.Size = new System.Drawing.Size(196, 50);
            this.lblDeparture.TabIndex = 1;
            this.lblDeparture.Text = "Kalkış:";
            this.lblDeparture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDestination
            // 
            this.lblDestination.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDestination.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblDestination.Location = new System.Drawing.Point(20, 184);
            this.lblDestination.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Size = new System.Drawing.Size(196, 50);
            this.lblDestination.TabIndex = 2;
            this.lblDestination.Text = "Varış:";
            this.lblDestination.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFlightDate
            // 
            this.lblFlightDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFlightDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblFlightDate.Location = new System.Drawing.Point(20, 248);
            this.lblFlightDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFlightDate.Name = "lblFlightDate";
            this.lblFlightDate.Size = new System.Drawing.Size(196, 50);
            this.lblFlightDate.TabIndex = 3;
            this.lblFlightDate.Text = "Uçuş Tarihi:";
            this.lblFlightDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFlightTime
            // 
            this.lblFlightTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFlightTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblFlightTime.Location = new System.Drawing.Point(20, 312);
            this.lblFlightTime.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFlightTime.Name = "lblFlightTime";
            this.lblFlightTime.Size = new System.Drawing.Size(196, 50);
            this.lblFlightTime.TabIndex = 4;
            this.lblFlightTime.Text = "Uçuş Saati:";
            this.lblFlightTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFlightClass
            // 
            this.lblFlightClass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFlightClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblFlightClass.Location = new System.Drawing.Point(20, 378);
            this.lblFlightClass.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFlightClass.Name = "lblFlightClass";
            this.lblFlightClass.Size = new System.Drawing.Size(196, 50);
            this.lblFlightClass.TabIndex = 5;
            this.lblFlightClass.Text = "Sınıf:";
            this.lblFlightClass.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFlightCode
            // 
            this.txtFlightCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFlightCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.txtFlightCode.Location = new System.Drawing.Point(220, 56);
            this.txtFlightCode.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtFlightCode.Name = "txtFlightCode";
            this.txtFlightCode.Size = new System.Drawing.Size(370, 39);
            this.txtFlightCode.TabIndex = 6;
            // 
            // cmbDeparture
            // 
            this.cmbDeparture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeparture.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDeparture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.cmbDeparture.Items.AddRange(new object[] {
            "Seçiniz...",
            "İstanbul (IST)",
            "Ankara (ESB)",
            "İzmir (ADB)",
            "Antalya (AYT)"});
            this.cmbDeparture.Location = new System.Drawing.Point(220, 120);
            this.cmbDeparture.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbDeparture.Name = "cmbDeparture";
            this.cmbDeparture.Size = new System.Drawing.Size(370, 40);
            this.cmbDeparture.TabIndex = 7;
            // 
            // cmbDestination
            // 
            this.cmbDestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestination.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDestination.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.cmbDestination.Items.AddRange(new object[] {
            "Seçiniz...",
            "İstanbul (IST)",
            "Ankara (ESB)",
            "İzmir (ADB)",
            "Antalya (AYT)"});
            this.cmbDestination.Location = new System.Drawing.Point(220, 184);
            this.cmbDestination.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbDestination.Name = "cmbDestination";
            this.cmbDestination.Size = new System.Drawing.Size(370, 40);
            this.cmbDestination.TabIndex = 8;
            // 
            // dtpFlightDate
            // 
            this.dtpFlightDate.CustomFormat = "dd.MM.yyyy";
            this.dtpFlightDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFlightDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.dtpFlightDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFlightDate.Location = new System.Drawing.Point(220, 248);
            this.dtpFlightDate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dtpFlightDate.Name = "dtpFlightDate";
            this.dtpFlightDate.Size = new System.Drawing.Size(370, 39);
            this.dtpFlightDate.TabIndex = 9;
            // 
            // dtpFlightTime
            // 
            this.dtpFlightTime.CustomFormat = "HH:mm";
            this.dtpFlightTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFlightTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.dtpFlightTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFlightTime.Location = new System.Drawing.Point(220, 312);
            this.dtpFlightTime.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dtpFlightTime.Name = "dtpFlightTime";
            this.dtpFlightTime.ShowUpDown = true;
            this.dtpFlightTime.Size = new System.Drawing.Size(370, 39);
            this.dtpFlightTime.TabIndex = 10;
            // 
            // cmbFlightClass
            // 
            this.cmbFlightClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlightClass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFlightClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.cmbFlightClass.Items.AddRange(new object[] {
            "Ekonomi",
            "Business",
            "First Class"});
            this.cmbFlightClass.Location = new System.Drawing.Point(220, 378);
            this.cmbFlightClass.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbFlightClass.Name = "cmbFlightClass";
            this.cmbFlightClass.Size = new System.Drawing.Size(370, 40);
            this.cmbFlightClass.TabIndex = 11;
            // 
            // grpServices
            // 
            this.grpServices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpServices.Controls.Add(this.chkExtraBaggage);
            this.grpServices.Controls.Add(this.chkSpecialMeal);
            this.grpServices.Controls.Add(this.chkSeatSelection);
            this.grpServices.Controls.Add(this.chkFastTrack);
            this.grpServices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpServices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(107)))));
            this.grpServices.Location = new System.Drawing.Point(1518, 18);
            this.grpServices.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpServices.Name = "grpServices";
            this.grpServices.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpServices.Size = new System.Drawing.Size(524, 304);
            this.grpServices.TabIndex = 2;
            this.grpServices.TabStop = false;
            this.grpServices.Text = "Ek Hizmetler";
            // 
            // chkExtraBaggage
            // 
            this.chkExtraBaggage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkExtraBaggage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.chkExtraBaggage.Location = new System.Drawing.Point(26, 56);
            this.chkExtraBaggage.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkExtraBaggage.Name = "chkExtraBaggage";
            this.chkExtraBaggage.Size = new System.Drawing.Size(460, 50);
            this.chkExtraBaggage.TabIndex = 0;
            this.chkExtraBaggage.Text = "Ek Bagaj (20 kg)";
            // 
            // chkSpecialMeal
            // 
            this.chkSpecialMeal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSpecialMeal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.chkSpecialMeal.Location = new System.Drawing.Point(26, 110);
            this.chkSpecialMeal.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkSpecialMeal.Name = "chkSpecialMeal";
            this.chkSpecialMeal.Size = new System.Drawing.Size(460, 50);
            this.chkSpecialMeal.TabIndex = 1;
            this.chkSpecialMeal.Text = "Özel Yemek";
            // 
            // chkSeatSelection
            // 
            this.chkSeatSelection.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSeatSelection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.chkSeatSelection.Location = new System.Drawing.Point(26, 166);
            this.chkSeatSelection.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkSeatSelection.Name = "chkSeatSelection";
            this.chkSeatSelection.Size = new System.Drawing.Size(460, 50);
            this.chkSeatSelection.TabIndex = 2;
            this.chkSeatSelection.Text = "Koltuk Seçimi";
            // 
            // chkFastTrack
            // 
            this.chkFastTrack.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkFastTrack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.chkFastTrack.Location = new System.Drawing.Point(26, 220);
            this.chkFastTrack.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkFastTrack.Name = "chkFastTrack";
            this.chkFastTrack.Size = new System.Drawing.Size(460, 50);
            this.chkFastTrack.TabIndex = 3;
            this.chkFastTrack.Text = "Hızlı Geçiş (Fast Track)";
            // 
            // grpSeat
            // 
            this.grpSeat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpSeat.Controls.Add(this.lblSeat);
            this.grpSeat.Controls.Add(this.cmbSeat);
            this.grpSeat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(107)))));
            this.grpSeat.Location = new System.Drawing.Point(1518, 334);
            this.grpSeat.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpSeat.Name = "grpSeat";
            this.grpSeat.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpSeat.Size = new System.Drawing.Size(524, 164);
            this.grpSeat.TabIndex = 3;
            this.grpSeat.TabStop = false;
            this.grpSeat.Text = "Koltuk Seçimi";
            // 
            // lblSeat
            // 
            this.lblSeat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblSeat.Location = new System.Drawing.Point(20, 64);
            this.lblSeat.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSeat.Name = "lblSeat";
            this.lblSeat.Size = new System.Drawing.Size(170, 50);
            this.lblSeat.TabIndex = 0;
            this.lblSeat.Text = "Koltuk No:";
            this.lblSeat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSeat
            // 
            this.cmbSeat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.cmbSeat.Items.AddRange(new object[] {
            "Seçiniz...",
            "12A",
            "12B",
            "12C",
            "4C",
            "21B"});
            this.cmbSeat.Location = new System.Drawing.Point(196, 64);
            this.cmbSeat.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbSeat.Name = "cmbSeat";
            this.cmbSeat.Size = new System.Drawing.Size(298, 40);
            this.cmbSeat.TabIndex = 1;
            // 
            // grpNotes
            // 
            this.grpNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpNotes.Controls.Add(this.rtbNotes);
            this.grpNotes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(107)))));
            this.grpNotes.Location = new System.Drawing.Point(24, 516);
            this.grpNotes.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpNotes.Name = "grpNotes";
            this.grpNotes.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpNotes.Size = new System.Drawing.Size(832, 322);
            this.grpNotes.TabIndex = 4;
            this.grpNotes.TabStop = false;
            this.grpNotes.Text = "Açıklama ve Notlar";
            // 
            // rtbNotes
            // 
            this.rtbNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rtbNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.rtbNotes.Location = new System.Drawing.Point(20, 56);
            this.rtbNotes.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rtbNotes.Name = "rtbNotes";
            this.rtbNotes.Size = new System.Drawing.Size(788, 238);
            this.rtbNotes.TabIndex = 0;
            this.rtbNotes.Text = "";
            // 
            // grpTicket
            // 
            this.grpTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpTicket.Controls.Add(this.lblTicketNumber);
            this.grpTicket.Controls.Add(this.lblTicketPrice);
            this.grpTicket.Controls.Add(this.lblDiscountRate);
            this.grpTicket.Controls.Add(this.mskTicketNumber);
            this.grpTicket.Controls.Add(this.txtTicketPrice);
            this.grpTicket.Controls.Add(this.txtDiscountRate);
            this.grpTicket.Controls.Add(this.lblPercent);
            this.grpTicket.Controls.Add(this.chkTaxIncluded);
            this.grpTicket.Controls.Add(this.pnlTotals);
            this.grpTicket.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpTicket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(107)))));
            this.grpTicket.Location = new System.Drawing.Point(878, 516);
            this.grpTicket.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpTicket.Name = "grpTicket";
            this.grpTicket.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpTicket.Size = new System.Drawing.Size(1164, 322);
            this.grpTicket.TabIndex = 5;
            this.grpTicket.TabStop = false;
            this.grpTicket.Text = "Bilet Bilgileri";
            // 
            // lblTicketNumber
            // 
            this.lblTicketNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTicketNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblTicketNumber.Location = new System.Drawing.Point(20, 56);
            this.lblTicketNumber.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTicketNumber.Name = "lblTicketNumber";
            this.lblTicketNumber.Size = new System.Drawing.Size(204, 50);
            this.lblTicketNumber.TabIndex = 0;
            this.lblTicketNumber.Text = "Bilet No:";
            this.lblTicketNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTicketPrice
            // 
            this.lblTicketPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTicketPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblTicketPrice.Location = new System.Drawing.Point(20, 120);
            this.lblTicketPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTicketPrice.Name = "lblTicketPrice";
            this.lblTicketPrice.Size = new System.Drawing.Size(204, 50);
            this.lblTicketPrice.TabIndex = 1;
            this.lblTicketPrice.Text = "Bilet Fiyatı:";
            this.lblTicketPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountRate
            // 
            this.lblDiscountRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscountRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblDiscountRate.Location = new System.Drawing.Point(20, 184);
            this.lblDiscountRate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountRate.Name = "lblDiscountRate";
            this.lblDiscountRate.Size = new System.Drawing.Size(204, 50);
            this.lblDiscountRate.TabIndex = 2;
            this.lblDiscountRate.Text = "İndirim Oranı:";
            this.lblDiscountRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mskTicketNumber
            // 
            this.mskTicketNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mskTicketNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.mskTicketNumber.Location = new System.Drawing.Point(234, 56);
            this.mskTicketNumber.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.mskTicketNumber.Mask = "0000 0000 0000";
            this.mskTicketNumber.Name = "mskTicketNumber";
            this.mskTicketNumber.Size = new System.Drawing.Size(302, 39);
            this.mskTicketNumber.TabIndex = 3;
            // 
            // txtTicketPrice
            // 
            this.txtTicketPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTicketPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.txtTicketPrice.Location = new System.Drawing.Point(234, 120);
            this.txtTicketPrice.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtTicketPrice.Name = "txtTicketPrice";
            this.txtTicketPrice.Size = new System.Drawing.Size(302, 39);
            this.txtTicketPrice.TabIndex = 4;
            // 
            // txtDiscountRate
            // 
            this.txtDiscountRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDiscountRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.txtDiscountRate.Location = new System.Drawing.Point(234, 184);
            this.txtDiscountRate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtDiscountRate.Name = "txtDiscountRate";
            this.txtDiscountRate.Size = new System.Drawing.Size(132, 39);
            this.txtDiscountRate.TabIndex = 5;
            this.txtDiscountRate.Text = "0";
            // 
            // lblPercent
            // 
            this.lblPercent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblPercent.Location = new System.Drawing.Point(380, 184);
            this.lblPercent.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(52, 50);
            this.lblPercent.TabIndex = 6;
            this.lblPercent.Text = "%";
            this.lblPercent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkTaxIncluded
            // 
            this.chkTaxIncluded.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkTaxIncluded.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.chkTaxIncluded.Location = new System.Drawing.Point(20, 248);
            this.chkTaxIncluded.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkTaxIncluded.Name = "chkTaxIncluded";
            this.chkTaxIncluded.Size = new System.Drawing.Size(374, 50);
            this.chkTaxIncluded.TabIndex = 7;
            this.chkTaxIncluded.Text = "KDV Dahil";
            // 
            // pnlTotals
            // 
            this.pnlTotals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(240)))), ((int)(((byte)(247)))));
            this.pnlTotals.Controls.Add(this.lblSubtotal);
            this.pnlTotals.Controls.Add(this.lblSubtotalValue);
            this.pnlTotals.Controls.Add(this.lblDiscount);
            this.pnlTotals.Controls.Add(this.lblDiscountValue);
            this.pnlTotals.Controls.Add(this.lblTax);
            this.pnlTotals.Controls.Add(this.lblTaxValue);
            this.pnlTotals.Controls.Add(this.pnlGrandTotal);
            this.pnlTotals.Location = new System.Drawing.Point(570, 48);
            this.pnlTotals.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlTotals.Name = "pnlTotals";
            this.pnlTotals.Size = new System.Drawing.Size(570, 250);
            this.pnlTotals.TabIndex = 8;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblSubtotal.Location = new System.Drawing.Point(16, 6);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(272, 56);
            this.lblSubtotal.TabIndex = 0;
            this.lblSubtotal.Text = "Ara Toplam:";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotalValue
            // 
            this.lblSubtotalValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblSubtotalValue.Location = new System.Drawing.Point(306, 6);
            this.lblSubtotalValue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotalValue.Name = "lblSubtotalValue";
            this.lblSubtotalValue.Size = new System.Drawing.Size(246, 56);
            this.lblSubtotalValue.TabIndex = 1;
            this.lblSubtotalValue.Text = "0,00 TL";
            this.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscount
            // 
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblDiscount.Location = new System.Drawing.Point(16, 66);
            this.lblDiscount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(272, 56);
            this.lblDiscount.TabIndex = 2;
            this.lblDiscount.Text = "İndirim:";
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountValue
            // 
            this.lblDiscountValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiscountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblDiscountValue.Location = new System.Drawing.Point(306, 66);
            this.lblDiscountValue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountValue.Name = "lblDiscountValue";
            this.lblDiscountValue.Size = new System.Drawing.Size(246, 56);
            this.lblDiscountValue.TabIndex = 3;
            this.lblDiscountValue.Text = "0,00 TL";
            this.lblDiscountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTax
            // 
            this.lblTax.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblTax.Location = new System.Drawing.Point(16, 126);
            this.lblTax.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(272, 56);
            this.lblTax.TabIndex = 4;
            this.lblTax.Text = "KDV (%20):";
            this.lblTax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTaxValue
            // 
            this.lblTaxValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTaxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblTaxValue.Location = new System.Drawing.Point(306, 126);
            this.lblTaxValue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTaxValue.Name = "lblTaxValue";
            this.lblTaxValue.Size = new System.Drawing.Size(246, 56);
            this.lblTaxValue.TabIndex = 5;
            this.lblTaxValue.Text = "0,00 TL";
            this.lblTaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlGrandTotal
            // 
            this.pnlGrandTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(86)))), ((int)(((byte)(164)))));
            this.pnlGrandTotal.Controls.Add(this.lblGrandTotal);
            this.pnlGrandTotal.Controls.Add(this.lblGrandTotalValue);
            this.pnlGrandTotal.Location = new System.Drawing.Point(0, 188);
            this.pnlGrandTotal.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlGrandTotal.Name = "pnlGrandTotal";
            this.pnlGrandTotal.Size = new System.Drawing.Size(570, 62);
            this.pnlGrandTotal.TabIndex = 6;
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblGrandTotal.Location = new System.Drawing.Point(16, 0);
            this.lblGrandTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(256, 62);
            this.lblGrandTotal.TabIndex = 0;
            this.lblGrandTotal.Text = "Genel Toplam:";
            this.lblGrandTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGrandTotalValue
            // 
            this.lblGrandTotalValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblGrandTotalValue.Location = new System.Drawing.Point(306, 0);
            this.lblGrandTotalValue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGrandTotalValue.Name = "lblGrandTotalValue";
            this.lblGrandTotalValue.Size = new System.Drawing.Size(246, 62);
            this.lblGrandTotalValue.TabIndex = 1;
            this.lblGrandTotalValue.Text = "0,00 TL";
            this.lblGrandTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(132)))), ((int)(((byte)(66)))));
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(50, 864);
            this.btnNew.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(580, 80);
            this.btnNew.TabIndex = 6;
            this.btnNew.Text = "Yeni Kayıt";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(730, 864);
            this.btnSave.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(580, 80);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Kaydet";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(1410, 864);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(580, 80);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-3, 385);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(385, 463);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // FrmPassengerRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(2448, 1176);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlContent);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "FrmPassengerRegistration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yolcu ve Bilet Kayıt Sistemi";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAirport)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.grpPassenger.ResumeLayout(false);
            this.grpPassenger.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPassenger)).EndInit();
            this.grpFlight.ResumeLayout(false);
            this.grpFlight.PerformLayout();
            this.grpServices.ResumeLayout(false);
            this.grpSeat.ResumeLayout(false);
            this.grpNotes.ResumeLayout(false);
            this.grpTicket.ResumeLayout(false);
            this.grpTicket.PerformLayout();
            this.pnlTotals.ResumeLayout(false);
            this.pnlGrandTotal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.PictureBox picAirport;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnPassenger;
        private System.Windows.Forms.Button btnFlightBoard;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblSidebarFooter;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.GroupBox grpPassenger;
        private System.Windows.Forms.Label lblPassengerName;
        private System.Windows.Forms.TextBox txtPassengerName;
        private System.Windows.Forms.Label lblIdentityNumber;
        private System.Windows.Forms.MaskedTextBox mskIdentityNumber;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.MaskedTextBox mskPhoneNumber;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rdbMale;
        private System.Windows.Forms.RadioButton rdbFemale;
        private System.Windows.Forms.PictureBox picPassenger;
        private System.Windows.Forms.Button btnSelectPhoto;
        private System.Windows.Forms.Button btnRemovePhoto;
        private System.Windows.Forms.GroupBox grpFlight;
        private System.Windows.Forms.Label lblFlightCode;
        private System.Windows.Forms.Label lblDeparture;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.Label lblFlightDate;
        private System.Windows.Forms.Label lblFlightTime;
        private System.Windows.Forms.Label lblFlightClass;
        private System.Windows.Forms.TextBox txtFlightCode;
        private System.Windows.Forms.ComboBox cmbDeparture;
        private System.Windows.Forms.ComboBox cmbDestination;
        private System.Windows.Forms.DateTimePicker dtpFlightDate;
        private System.Windows.Forms.DateTimePicker dtpFlightTime;
        private System.Windows.Forms.ComboBox cmbFlightClass;
        private System.Windows.Forms.GroupBox grpServices;
        private System.Windows.Forms.CheckBox chkExtraBaggage;
        private System.Windows.Forms.CheckBox chkSpecialMeal;
        private System.Windows.Forms.CheckBox chkSeatSelection;
        private System.Windows.Forms.CheckBox chkFastTrack;
        private System.Windows.Forms.GroupBox grpSeat;
        private System.Windows.Forms.Label lblSeat;
        private System.Windows.Forms.ComboBox cmbSeat;
        private System.Windows.Forms.GroupBox grpNotes;
        private System.Windows.Forms.RichTextBox rtbNotes;
        private System.Windows.Forms.GroupBox grpTicket;
        private System.Windows.Forms.Label lblTicketNumber;
        private System.Windows.Forms.Label lblTicketPrice;
        private System.Windows.Forms.Label lblDiscountRate;
        private System.Windows.Forms.MaskedTextBox mskTicketNumber;
        private System.Windows.Forms.TextBox txtTicketPrice;
        private System.Windows.Forms.TextBox txtDiscountRate;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.CheckBox chkTaxIncluded;
        private System.Windows.Forms.Panel pnlTotals;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblSubtotalValue;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblDiscountValue;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Label lblTaxValue;
        private System.Windows.Forms.Panel pnlGrandTotal;
        private System.Windows.Forms.Label lblGrandTotal;
        private System.Windows.Forms.Label lblGrandTotalValue;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
