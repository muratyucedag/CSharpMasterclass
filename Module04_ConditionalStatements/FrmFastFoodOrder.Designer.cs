using System.Drawing;
using System.Windows.Forms;

namespace Module04_ConditionalStatements
{
    partial class FrmFastFoodOrder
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblCashierTitle = new System.Windows.Forms.Label();
            this.lblCashierName = new System.Windows.Forms.Label();
            this.lblRoleTitle = new System.Windows.Forms.Label();
            this.lblCashierRole = new System.Windows.Forms.Label();
            this.grpMenu = new System.Windows.Forms.GroupBox();
            this.lblMenu = new System.Windows.Forms.Label();
            this.cmbMenu = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.grpSize = new System.Windows.Forms.GroupBox();
            this.rdbRegular = new System.Windows.Forms.RadioButton();
            this.rdbLarge = new System.Windows.Forms.RadioButton();
            this.rdbXLarge = new System.Windows.Forms.RadioButton();
            this.lblMenuPriceHeader = new System.Windows.Forms.Label();
            this.lblHamburgerPrice = new System.Windows.Forms.Label();
            this.lblChickenPrice = new System.Windows.Forms.Label();
            this.lblVegetarianPrice = new System.Windows.Forms.Label();
            this.picMenu = new System.Windows.Forms.PictureBox();
            this.lblMenuImage = new System.Windows.Forms.Label();
            this.grpExtras = new System.Windows.Forms.GroupBox();
            this.chkCheese = new System.Windows.Forms.CheckBox();
            this.chkFries = new System.Windows.Forms.CheckBox();
            this.chkDrink = new System.Windows.Forms.CheckBox();
            this.lblSpiceTitle = new System.Windows.Forms.Label();
            this.lblSpiceLevel = new System.Windows.Forms.Label();
            this.trkSpiceLevel = new System.Windows.Forms.TrackBar();
            this.lblSpiceMin = new System.Windows.Forms.Label();
            this.lblSpiceMax = new System.Windows.Forms.Label();
            this.grpOrderInfo = new System.Windows.Forms.GroupBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.mskPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblOrderType = new System.Windows.Forms.Label();
            this.cmbOrderType = new System.Windows.Forms.ComboBox();
            this.lblPaymentType = new System.Windows.Forms.Label();
            this.cmbPaymentType = new System.Windows.Forms.ComboBox();
            this.lblCashReceived = new System.Windows.Forms.Label();
            this.txtCashReceived = new System.Windows.Forms.TextBox();
            this.chkLoyaltyMember = new System.Windows.Forms.CheckBox();
            this.lblDeliveryRule = new System.Windows.Forms.Label();
            this.grpNotesSummary = new System.Windows.Forms.GroupBox();
            this.lblOrderNotes = new System.Windows.Forms.Label();
            this.rtbOrderNotes = new System.Windows.Forms.RichTextBox();
            this.lblReceipt = new System.Windows.Forms.Label();
            this.lstOrderSummary = new System.Windows.Forms.ListBox();
            this.grpCampaign = new System.Windows.Forms.GroupBox();
            this.lblCouponCode = new System.Windows.Forms.Label();
            this.txtCouponCode = new System.Windows.Forms.TextBox();
            this.pnlCampaignRules = new System.Windows.Forms.Panel();
            this.lblCampaignBurger = new System.Windows.Forms.Label();
            this.lblCampaignMenu = new System.Windows.Forms.Label();
            this.lblCampaignLoyalty = new System.Windows.Forms.Label();
            this.lblCampaignNote = new System.Windows.Forms.Label();
            this.grpTotals = new System.Windows.Forms.GroupBox();
            this.lblMenuTotalTitle = new System.Windows.Forms.Label();
            this.lblMenuTotal = new System.Windows.Forms.Label();
            this.lblExtrasTotalTitle = new System.Windows.Forms.Label();
            this.lblExtrasTotal = new System.Windows.Forms.Label();
            this.lblDeliveryFeeTitle = new System.Windows.Forms.Label();
            this.lblDeliveryFee = new System.Windows.Forms.Label();
            this.lblSubtotalTitle = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscountTitle = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.pnlGrandTotal = new System.Windows.Forms.Panel();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblChangeTitle = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnConfirmOrder = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.grpSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMenu)).BeginInit();
            this.grpExtras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkSpiceLevel)).BeginInit();
            this.grpOrderInfo.SuspendLayout();
            this.grpNotesSummary.SuspendLayout();
            this.grpCampaign.SuspendLayout();
            this.pnlCampaignRules.SuspendLayout();
            this.grpTotals.SuspendLayout();
            this.pnlGrandTotal.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblCashierTitle);
            this.pnlHeader.Controls.Add(this.lblCashierName);
            this.pnlHeader.Controls.Add(this.lblRoleTitle);
            this.pnlHeader.Controls.Add(this.lblCashierRole);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2300, 148);
            this.pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderAccent
            // 
            this.pnlHeaderAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(88)))), ((int)(((byte)(39)))));
            this.pnlHeaderAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderAccent.Margin = new System.Windows.Forms.Padding(6);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new System.Drawing.Size(18, 148);
            this.pnlHeaderAccent.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(46, 16);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(780, 68);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "BUN & BITE";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(181)))), ((int)(((byte)(133)))));
            this.lblSubtitle.Location = new System.Drawing.Point(50, 86);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1240, 44);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Fast Food Sipariş ve Kampanya Sistemi";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCashierTitle
            // 
            this.lblCashierTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCashierTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(206)))), ((int)(((byte)(200)))));
            this.lblCashierTitle.Location = new System.Drawing.Point(1640, 16);
            this.lblCashierTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCashierTitle.Name = "lblCashierTitle";
            this.lblCashierTitle.Size = new System.Drawing.Size(300, 48);
            this.lblCashierTitle.TabIndex = 3;
            this.lblCashierTitle.Text = "Personel:";
            this.lblCashierTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCashierName
            // 
            this.lblCashierName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashierName.ForeColor = System.Drawing.Color.White;
            this.lblCashierName.Location = new System.Drawing.Point(1956, 16);
            this.lblCashierName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCashierName.Name = "lblCashierName";
            this.lblCashierName.Size = new System.Drawing.Size(300, 48);
            this.lblCashierName.TabIndex = 4;
            this.lblCashierName.Text = "—";
            this.lblCashierName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRoleTitle
            // 
            this.lblRoleTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoleTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(206)))), ((int)(((byte)(200)))));
            this.lblRoleTitle.Location = new System.Drawing.Point(1640, 72);
            this.lblRoleTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRoleTitle.Name = "lblRoleTitle";
            this.lblRoleTitle.Size = new System.Drawing.Size(300, 48);
            this.lblRoleTitle.TabIndex = 5;
            this.lblRoleTitle.Text = "Rol:";
            this.lblRoleTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCashierRole
            // 
            this.lblCashierRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashierRole.ForeColor = System.Drawing.Color.White;
            this.lblCashierRole.Location = new System.Drawing.Point(1956, 72);
            this.lblCashierRole.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCashierRole.Name = "lblCashierRole";
            this.lblCashierRole.Size = new System.Drawing.Size(300, 48);
            this.lblCashierRole.TabIndex = 6;
            this.lblCashierRole.Text = "—";
            this.lblCashierRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpMenu
            // 
            this.grpMenu.BackColor = System.Drawing.Color.White;
            this.grpMenu.Controls.Add(this.lblMenu);
            this.grpMenu.Controls.Add(this.cmbMenu);
            this.grpMenu.Controls.Add(this.lblQuantity);
            this.grpMenu.Controls.Add(this.nudQuantity);
            this.grpMenu.Controls.Add(this.grpSize);
            this.grpMenu.Controls.Add(this.lblMenuPriceHeader);
            this.grpMenu.Controls.Add(this.lblHamburgerPrice);
            this.grpMenu.Controls.Add(this.lblChickenPrice);
            this.grpMenu.Controls.Add(this.lblVegetarianPrice);
            this.grpMenu.Controls.Add(this.picMenu);
            this.grpMenu.Controls.Add(this.lblMenuImage);
            this.grpMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.grpMenu.Location = new System.Drawing.Point(32, 172);
            this.grpMenu.Margin = new System.Windows.Forms.Padding(6);
            this.grpMenu.Name = "grpMenu";
            this.grpMenu.Padding = new System.Windows.Forms.Padding(6);
            this.grpMenu.Size = new System.Drawing.Size(720, 628);
            this.grpMenu.TabIndex = 1;
            this.grpMenu.TabStop = false;
            this.grpMenu.Text = "Menü Seçimi";
            // 
            // lblMenu
            // 
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblMenu.Location = new System.Drawing.Point(24, 56);
            this.lblMenu.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(190, 50);
            this.lblMenu.TabIndex = 0;
            this.lblMenu.Text = "Menü:";
            this.lblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbMenu
            // 
            this.cmbMenu.BackColor = System.Drawing.Color.White;
            this.cmbMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMenu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.cmbMenu.Items.AddRange(new object[] {
            "Klasik Hamburger",
            "Tavuk Burger",
            "Vejetaryen Burger"});
            this.cmbMenu.Location = new System.Drawing.Point(220, 56);
            this.cmbMenu.Margin = new System.Windows.Forms.Padding(6);
            this.cmbMenu.Name = "cmbMenu";
            this.cmbMenu.Size = new System.Drawing.Size(468, 45);
            this.cmbMenu.TabIndex = 1;
            this.cmbMenu.SelectedIndexChanged += new System.EventHandler(this.cmbMenu_SelectedIndexChanged);
            // 
            // lblQuantity
            // 
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblQuantity.Location = new System.Drawing.Point(24, 122);
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(190, 50);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Adet:";
            this.lblQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudQuantity
            // 
            this.nudQuantity.BackColor = System.Drawing.Color.White;
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.nudQuantity.Location = new System.Drawing.Point(220, 122);
            this.nudQuantity.Margin = new System.Windows.Forms.Padding(6);
            this.nudQuantity.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(200, 43);
            this.nudQuantity.TabIndex = 3;
            this.nudQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // grpSize
            // 
            this.grpSize.BackColor = System.Drawing.Color.White;
            this.grpSize.Controls.Add(this.rdbRegular);
            this.grpSize.Controls.Add(this.rdbLarge);
            this.grpSize.Controls.Add(this.rdbXLarge);
            this.grpSize.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.grpSize.Location = new System.Drawing.Point(24, 192);
            this.grpSize.Margin = new System.Windows.Forms.Padding(6);
            this.grpSize.Name = "grpSize";
            this.grpSize.Padding = new System.Windows.Forms.Padding(6);
            this.grpSize.Size = new System.Drawing.Size(668, 132);
            this.grpSize.TabIndex = 4;
            this.grpSize.TabStop = false;
            this.grpSize.Text = "Menü Boyutu";
            // 
            // rdbRegular
            // 
            this.rdbRegular.Checked = true;
            this.rdbRegular.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbRegular.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.rdbRegular.Location = new System.Drawing.Point(20, 52);
            this.rdbRegular.Margin = new System.Windows.Forms.Padding(6);
            this.rdbRegular.Name = "rdbRegular";
            this.rdbRegular.Size = new System.Drawing.Size(198, 48);
            this.rdbRegular.TabIndex = 0;
            this.rdbRegular.TabStop = true;
            this.rdbRegular.Text = "Normal";
            this.rdbRegular.UseVisualStyleBackColor = true;
            // 
            // rdbLarge
            // 
            this.rdbLarge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbLarge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.rdbLarge.Location = new System.Drawing.Point(222, 52);
            this.rdbLarge.Margin = new System.Windows.Forms.Padding(6);
            this.rdbLarge.Name = "rdbLarge";
            this.rdbLarge.Size = new System.Drawing.Size(214, 48);
            this.rdbLarge.TabIndex = 1;
            this.rdbLarge.Text = "Büyük +40";
            this.rdbLarge.UseVisualStyleBackColor = true;
            // 
            // rdbXLarge
            // 
            this.rdbXLarge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdbXLarge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.rdbXLarge.Location = new System.Drawing.Point(440, 52);
            this.rdbXLarge.Margin = new System.Windows.Forms.Padding(6);
            this.rdbXLarge.Name = "rdbXLarge";
            this.rdbXLarge.Size = new System.Drawing.Size(216, 48);
            this.rdbXLarge.TabIndex = 2;
            this.rdbXLarge.Text = "XL +70";
            this.rdbXLarge.UseVisualStyleBackColor = true;
            // 
            // lblMenuPriceHeader
            // 
            this.lblMenuPriceHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMenuPriceHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblMenuPriceHeader.Location = new System.Drawing.Point(24, 342);
            this.lblMenuPriceHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenuPriceHeader.Name = "lblMenuPriceHeader";
            this.lblMenuPriceHeader.Size = new System.Drawing.Size(388, 44);
            this.lblMenuPriceHeader.TabIndex = 5;
            this.lblMenuPriceHeader.Text = "Başlangıç fiyatları";
            this.lblMenuPriceHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHamburgerPrice
            // 
            this.lblHamburgerPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHamburgerPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblHamburgerPrice.Location = new System.Drawing.Point(24, 394);
            this.lblHamburgerPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHamburgerPrice.Name = "lblHamburgerPrice";
            this.lblHamburgerPrice.Size = new System.Drawing.Size(388, 50);
            this.lblHamburgerPrice.TabIndex = 6;
            this.lblHamburgerPrice.Text = "Klasik Hamburger · 250 TL";
            this.lblHamburgerPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChickenPrice
            // 
            this.lblChickenPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChickenPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblChickenPrice.Location = new System.Drawing.Point(24, 452);
            this.lblChickenPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblChickenPrice.Name = "lblChickenPrice";
            this.lblChickenPrice.Size = new System.Drawing.Size(388, 50);
            this.lblChickenPrice.TabIndex = 7;
            this.lblChickenPrice.Text = "Tavuk Burger · 220 TL";
            this.lblChickenPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVegetarianPrice
            // 
            this.lblVegetarianPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVegetarianPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblVegetarianPrice.Location = new System.Drawing.Point(24, 510);
            this.lblVegetarianPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVegetarianPrice.Name = "lblVegetarianPrice";
            this.lblVegetarianPrice.Size = new System.Drawing.Size(388, 50);
            this.lblVegetarianPrice.TabIndex = 8;
            this.lblVegetarianPrice.Text = "Vejetaryen · 200 TL";
            this.lblVegetarianPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picMenu
            // 
            this.picMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.picMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMenu.Location = new System.Drawing.Point(424, 350);
            this.picMenu.Margin = new System.Windows.Forms.Padding(6);
            this.picMenu.Name = "picMenu";
            this.picMenu.Size = new System.Drawing.Size(266, 210);
            this.picMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMenu.TabIndex = 9;
            this.picMenu.TabStop = false;
            // 
            // lblMenuImage
            // 
            this.lblMenuImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMenuImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblMenuImage.Location = new System.Drawing.Point(424, 568);
            this.lblMenuImage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenuImage.Name = "lblMenuImage";
            this.lblMenuImage.Size = new System.Drawing.Size(268, 40);
            this.lblMenuImage.TabIndex = 10;
            this.lblMenuImage.Text = "Menü görseli";
            this.lblMenuImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpExtras
            // 
            this.grpExtras.BackColor = System.Drawing.Color.White;
            this.grpExtras.Controls.Add(this.chkCheese);
            this.grpExtras.Controls.Add(this.chkFries);
            this.grpExtras.Controls.Add(this.chkDrink);
            this.grpExtras.Controls.Add(this.lblSpiceTitle);
            this.grpExtras.Controls.Add(this.lblSpiceLevel);
            this.grpExtras.Controls.Add(this.trkSpiceLevel);
            this.grpExtras.Controls.Add(this.lblSpiceMin);
            this.grpExtras.Controls.Add(this.lblSpiceMax);
            this.grpExtras.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpExtras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.grpExtras.Location = new System.Drawing.Point(776, 172);
            this.grpExtras.Margin = new System.Windows.Forms.Padding(6);
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Padding = new System.Windows.Forms.Padding(6);
            this.grpExtras.Size = new System.Drawing.Size(708, 456);
            this.grpExtras.TabIndex = 2;
            this.grpExtras.TabStop = false;
            this.grpExtras.Text = "Ekstralar ve Sos";
            // 
            // chkCheese
            // 
            this.chkCheese.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCheese.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.chkCheese.Location = new System.Drawing.Point(24, 54);
            this.chkCheese.Margin = new System.Windows.Forms.Padding(6);
            this.chkCheese.Name = "chkCheese";
            this.chkCheese.Size = new System.Drawing.Size(660, 48);
            this.chkCheese.TabIndex = 0;
            this.chkCheese.Text = "Ekstra peynir (+25 TL)";
            this.chkCheese.UseVisualStyleBackColor = true;
            // 
            // chkFries
            // 
            this.chkFries.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkFries.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.chkFries.Location = new System.Drawing.Point(24, 112);
            this.chkFries.Margin = new System.Windows.Forms.Padding(6);
            this.chkFries.Name = "chkFries";
            this.chkFries.Size = new System.Drawing.Size(660, 48);
            this.chkFries.TabIndex = 1;
            this.chkFries.Text = "Ekstra patates (+35 TL)";
            this.chkFries.UseVisualStyleBackColor = true;
            // 
            // chkDrink
            // 
            this.chkDrink.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDrink.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.chkDrink.Location = new System.Drawing.Point(24, 170);
            this.chkDrink.Margin = new System.Windows.Forms.Padding(6);
            this.chkDrink.Name = "chkDrink";
            this.chkDrink.Size = new System.Drawing.Size(660, 48);
            this.chkDrink.TabIndex = 2;
            this.chkDrink.Text = "Ekstra içecek (+30 TL)";
            this.chkDrink.UseVisualStyleBackColor = true;
            // 
            // lblSpiceTitle
            // 
            this.lblSpiceTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSpiceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblSpiceTitle.Location = new System.Drawing.Point(24, 236);
            this.lblSpiceTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSpiceTitle.Name = "lblSpiceTitle";
            this.lblSpiceTitle.Size = new System.Drawing.Size(280, 50);
            this.lblSpiceTitle.TabIndex = 3;
            this.lblSpiceTitle.Text = "Acı seviyesi:";
            this.lblSpiceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSpiceLevel
            // 
            this.lblSpiceLevel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSpiceLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(62)))), ((int)(((byte)(24)))));
            this.lblSpiceLevel.Location = new System.Drawing.Point(320, 236);
            this.lblSpiceLevel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSpiceLevel.Name = "lblSpiceLevel";
            this.lblSpiceLevel.Size = new System.Drawing.Size(364, 50);
            this.lblSpiceLevel.TabIndex = 4;
            this.lblSpiceLevel.Text = "Hafif";
            this.lblSpiceLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // trkSpiceLevel
            // 
            this.trkSpiceLevel.BackColor = System.Drawing.Color.White;
            this.trkSpiceLevel.LargeChange = 1;
            this.trkSpiceLevel.Location = new System.Drawing.Point(24, 292);
            this.trkSpiceLevel.Margin = new System.Windows.Forms.Padding(6);
            this.trkSpiceLevel.Maximum = 3;
            this.trkSpiceLevel.Name = "trkSpiceLevel";
            this.trkSpiceLevel.Size = new System.Drawing.Size(660, 90);
            this.trkSpiceLevel.TabIndex = 5;
            this.trkSpiceLevel.Value = 1;
            // 
            // lblSpiceMin
            // 
            this.lblSpiceMin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSpiceMin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblSpiceMin.Location = new System.Drawing.Point(24, 386);
            this.lblSpiceMin.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSpiceMin.Name = "lblSpiceMin";
            this.lblSpiceMin.Size = new System.Drawing.Size(230, 44);
            this.lblSpiceMin.TabIndex = 6;
            this.lblSpiceMin.Text = "0 · Acısız";
            this.lblSpiceMin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSpiceMax
            // 
            this.lblSpiceMax.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSpiceMax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblSpiceMax.Location = new System.Drawing.Point(444, 386);
            this.lblSpiceMax.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSpiceMax.Name = "lblSpiceMax";
            this.lblSpiceMax.Size = new System.Drawing.Size(240, 44);
            this.lblSpiceMax.TabIndex = 7;
            this.lblSpiceMax.Text = "3 · Çok acı";
            this.lblSpiceMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpOrderInfo
            // 
            this.grpOrderInfo.BackColor = System.Drawing.Color.White;
            this.grpOrderInfo.Controls.Add(this.lblCustomerName);
            this.grpOrderInfo.Controls.Add(this.txtCustomerName);
            this.grpOrderInfo.Controls.Add(this.lblPhone);
            this.grpOrderInfo.Controls.Add(this.mskPhone);
            this.grpOrderInfo.Controls.Add(this.lblOrderType);
            this.grpOrderInfo.Controls.Add(this.cmbOrderType);
            this.grpOrderInfo.Controls.Add(this.lblPaymentType);
            this.grpOrderInfo.Controls.Add(this.cmbPaymentType);
            this.grpOrderInfo.Controls.Add(this.lblCashReceived);
            this.grpOrderInfo.Controls.Add(this.txtCashReceived);
            this.grpOrderInfo.Controls.Add(this.chkLoyaltyMember);
            this.grpOrderInfo.Controls.Add(this.lblDeliveryRule);
            this.grpOrderInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpOrderInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.grpOrderInfo.Location = new System.Drawing.Point(776, 652);
            this.grpOrderInfo.Margin = new System.Windows.Forms.Padding(6);
            this.grpOrderInfo.Name = "grpOrderInfo";
            this.grpOrderInfo.Padding = new System.Windows.Forms.Padding(6);
            this.grpOrderInfo.Size = new System.Drawing.Size(708, 598);
            this.grpOrderInfo.TabIndex = 3;
            this.grpOrderInfo.TabStop = false;
            this.grpOrderInfo.Text = "Müşteri ve Ödeme";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblCustomerName.Location = new System.Drawing.Point(24, 56);
            this.lblCustomerName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(260, 50);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "Müşteri adı:";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BackColor = System.Drawing.Color.White;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.txtCustomerName.Location = new System.Drawing.Point(290, 56);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(6);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(390, 43);
            this.txtCustomerName.TabIndex = 1;
            // 
            // lblPhone
            // 
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblPhone.Location = new System.Drawing.Point(24, 124);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(260, 50);
            this.lblPhone.TabIndex = 2;
            this.lblPhone.Text = "Telefon:";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mskPhone
            // 
            this.mskPhone.BackColor = System.Drawing.Color.White;
            this.mskPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.mskPhone.Location = new System.Drawing.Point(290, 124);
            this.mskPhone.Margin = new System.Windows.Forms.Padding(6);
            this.mskPhone.Mask = "(000) 000 00 00";
            this.mskPhone.Name = "mskPhone";
            this.mskPhone.Size = new System.Drawing.Size(390, 43);
            this.mskPhone.TabIndex = 3;
            // 
            // lblOrderType
            // 
            this.lblOrderType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrderType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblOrderType.Location = new System.Drawing.Point(24, 192);
            this.lblOrderType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOrderType.Name = "lblOrderType";
            this.lblOrderType.Size = new System.Drawing.Size(260, 50);
            this.lblOrderType.TabIndex = 4;
            this.lblOrderType.Text = "Sipariş türü:";
            this.lblOrderType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbOrderType
            // 
            this.cmbOrderType.BackColor = System.Drawing.Color.White;
            this.cmbOrderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOrderType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.cmbOrderType.Items.AddRange(new object[] {
            "Restoranda",
            "Paket Servis",
            "Adrese Teslim"});
            this.cmbOrderType.Location = new System.Drawing.Point(290, 192);
            this.cmbOrderType.Margin = new System.Windows.Forms.Padding(6);
            this.cmbOrderType.Name = "cmbOrderType";
            this.cmbOrderType.Size = new System.Drawing.Size(390, 45);
            this.cmbOrderType.TabIndex = 5;
            // 
            // lblPaymentType
            // 
            this.lblPaymentType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPaymentType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblPaymentType.Location = new System.Drawing.Point(24, 260);
            this.lblPaymentType.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPaymentType.Name = "lblPaymentType";
            this.lblPaymentType.Size = new System.Drawing.Size(260, 50);
            this.lblPaymentType.TabIndex = 6;
            this.lblPaymentType.Text = "Ödeme türü:";
            this.lblPaymentType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbPaymentType
            // 
            this.cmbPaymentType.BackColor = System.Drawing.Color.White;
            this.cmbPaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPaymentType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.cmbPaymentType.Items.AddRange(new object[] {
            "Nakit",
            "Kredi Kartı"});
            this.cmbPaymentType.Location = new System.Drawing.Point(290, 260);
            this.cmbPaymentType.Margin = new System.Windows.Forms.Padding(6);
            this.cmbPaymentType.Name = "cmbPaymentType";
            this.cmbPaymentType.Size = new System.Drawing.Size(390, 45);
            this.cmbPaymentType.TabIndex = 7;
            // 
            // lblCashReceived
            // 
            this.lblCashReceived.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCashReceived.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblCashReceived.Location = new System.Drawing.Point(24, 328);
            this.lblCashReceived.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCashReceived.Name = "lblCashReceived";
            this.lblCashReceived.Size = new System.Drawing.Size(260, 50);
            this.lblCashReceived.TabIndex = 8;
            this.lblCashReceived.Text = "Alınan nakit (TL):";
            this.lblCashReceived.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCashReceived
            // 
            this.txtCashReceived.BackColor = System.Drawing.Color.White;
            this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCashReceived.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.txtCashReceived.Location = new System.Drawing.Point(290, 328);
            this.txtCashReceived.Margin = new System.Windows.Forms.Padding(6);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.Size = new System.Drawing.Size(390, 43);
            this.txtCashReceived.TabIndex = 9;
            this.txtCashReceived.Text = "0";
            // 
            // chkLoyaltyMember
            // 
            this.chkLoyaltyMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkLoyaltyMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.chkLoyaltyMember.Location = new System.Drawing.Point(24, 410);
            this.chkLoyaltyMember.Margin = new System.Windows.Forms.Padding(6);
            this.chkLoyaltyMember.Name = "chkLoyaltyMember";
            this.chkLoyaltyMember.Size = new System.Drawing.Size(660, 50);
            this.chkLoyaltyMember.TabIndex = 10;
            this.chkLoyaltyMember.Text = "Sadakat üyesi";
            this.chkLoyaltyMember.UseVisualStyleBackColor = true;
            // 
            // lblDeliveryRule
            // 
            this.lblDeliveryRule.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeliveryRule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblDeliveryRule.Location = new System.Drawing.Point(24, 480);
            this.lblDeliveryRule.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeliveryRule.Name = "lblDeliveryRule";
            this.lblDeliveryRule.Size = new System.Drawing.Size(660, 80);
            this.lblDeliveryRule.TabIndex = 11;
            this.lblDeliveryRule.Text = "Adrese teslim: +50 TL\nRestoranda / paket servis: ücretsiz";
            this.lblDeliveryRule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpNotesSummary
            // 
            this.grpNotesSummary.BackColor = System.Drawing.Color.White;
            this.grpNotesSummary.Controls.Add(this.lblOrderNotes);
            this.grpNotesSummary.Controls.Add(this.rtbOrderNotes);
            this.grpNotesSummary.Controls.Add(this.lblReceipt);
            this.grpNotesSummary.Controls.Add(this.lstOrderSummary);
            this.grpNotesSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpNotesSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.grpNotesSummary.Location = new System.Drawing.Point(32, 824);
            this.grpNotesSummary.Margin = new System.Windows.Forms.Padding(6);
            this.grpNotesSummary.Name = "grpNotesSummary";
            this.grpNotesSummary.Padding = new System.Windows.Forms.Padding(6);
            this.grpNotesSummary.Size = new System.Drawing.Size(720, 426);
            this.grpNotesSummary.TabIndex = 4;
            this.grpNotesSummary.TabStop = false;
            this.grpNotesSummary.Text = "Sipariş Notu ve Özeti";
            // 
            // lblOrderNotes
            // 
            this.lblOrderNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrderNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblOrderNotes.Location = new System.Drawing.Point(24, 48);
            this.lblOrderNotes.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOrderNotes.Name = "lblOrderNotes";
            this.lblOrderNotes.Size = new System.Drawing.Size(668, 40);
            this.lblOrderNotes.TabIndex = 0;
            this.lblOrderNotes.Text = "Müşteri notu";
            this.lblOrderNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rtbOrderNotes
            // 
            this.rtbOrderNotes.BackColor = System.Drawing.Color.White;
            this.rtbOrderNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbOrderNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbOrderNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.rtbOrderNotes.Location = new System.Drawing.Point(24, 92);
            this.rtbOrderNotes.Margin = new System.Windows.Forms.Padding(6);
            this.rtbOrderNotes.Name = "rtbOrderNotes";
            this.rtbOrderNotes.Size = new System.Drawing.Size(664, 100);
            this.rtbOrderNotes.TabIndex = 1;
            this.rtbOrderNotes.Text = "";
            // 
            // lblReceipt
            // 
            this.lblReceipt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReceipt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblReceipt.Location = new System.Drawing.Point(24, 204);
            this.lblReceipt.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblReceipt.Name = "lblReceipt";
            this.lblReceipt.Size = new System.Drawing.Size(668, 40);
            this.lblReceipt.TabIndex = 2;
            this.lblReceipt.Text = "Sipariş özeti";
            this.lblReceipt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lstOrderSummary
            // 
            this.lstOrderSummary.BackColor = System.Drawing.Color.White;
            this.lstOrderSummary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstOrderSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lstOrderSummary.HorizontalScrollbar = true;
            this.lstOrderSummary.IntegralHeight = false;
            this.lstOrderSummary.ItemHeight = 37;
            this.lstOrderSummary.Location = new System.Drawing.Point(24, 250);
            this.lstOrderSummary.Margin = new System.Windows.Forms.Padding(6);
            this.lstOrderSummary.Name = "lstOrderSummary";
            this.lstOrderSummary.Size = new System.Drawing.Size(664, 146);
            this.lstOrderSummary.TabIndex = 3;
            // 
            // grpCampaign
            // 
            this.grpCampaign.BackColor = System.Drawing.Color.White;
            this.grpCampaign.Controls.Add(this.lblCouponCode);
            this.grpCampaign.Controls.Add(this.txtCouponCode);
            this.grpCampaign.Controls.Add(this.pnlCampaignRules);
            this.grpCampaign.Controls.Add(this.lblCampaignNote);
            this.grpCampaign.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCampaign.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.grpCampaign.Location = new System.Drawing.Point(1508, 172);
            this.grpCampaign.Margin = new System.Windows.Forms.Padding(6);
            this.grpCampaign.Name = "grpCampaign";
            this.grpCampaign.Padding = new System.Windows.Forms.Padding(6);
            this.grpCampaign.Size = new System.Drawing.Size(760, 428);
            this.grpCampaign.TabIndex = 5;
            this.grpCampaign.TabStop = false;
            this.grpCampaign.Text = "Kampanyalar";
            // 
            // lblCouponCode
            // 
            this.lblCouponCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCouponCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblCouponCode.Location = new System.Drawing.Point(24, 52);
            this.lblCouponCode.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCouponCode.Name = "lblCouponCode";
            this.lblCouponCode.Size = new System.Drawing.Size(226, 52);
            this.lblCouponCode.TabIndex = 0;
            this.lblCouponCode.Text = "Kupon kodu:";
            this.lblCouponCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCouponCode
            // 
            this.txtCouponCode.BackColor = System.Drawing.Color.White;
            this.txtCouponCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCouponCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCouponCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.txtCouponCode.Location = new System.Drawing.Point(256, 52);
            this.txtCouponCode.Margin = new System.Windows.Forms.Padding(6);
            this.txtCouponCode.Name = "txtCouponCode";
            this.txtCouponCode.Size = new System.Drawing.Size(476, 43);
            this.txtCouponCode.TabIndex = 1;
            // 
            // pnlCampaignRules
            // 
            this.pnlCampaignRules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.pnlCampaignRules.Controls.Add(this.lblCampaignBurger);
            this.pnlCampaignRules.Controls.Add(this.lblCampaignMenu);
            this.pnlCampaignRules.Controls.Add(this.lblCampaignLoyalty);
            this.pnlCampaignRules.Location = new System.Drawing.Point(24, 128);
            this.pnlCampaignRules.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCampaignRules.Name = "pnlCampaignRules";
            this.pnlCampaignRules.Size = new System.Drawing.Size(712, 208);
            this.pnlCampaignRules.TabIndex = 2;
            // 
            // lblCampaignBurger
            // 
            this.lblCampaignBurger.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCampaignBurger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblCampaignBurger.Location = new System.Drawing.Point(20, 12);
            this.lblCampaignBurger.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCampaignBurger.Name = "lblCampaignBurger";
            this.lblCampaignBurger.Size = new System.Drawing.Size(672, 54);
            this.lblCampaignBurger.TabIndex = 0;
            this.lblCampaignBurger.Text = "BURGER10  ·  Klasik Hamburger, 2+ adet: %10";
            this.lblCampaignBurger.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCampaignMenu
            // 
            this.lblCampaignMenu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCampaignMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblCampaignMenu.Location = new System.Drawing.Point(20, 74);
            this.lblCampaignMenu.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCampaignMenu.Name = "lblCampaignMenu";
            this.lblCampaignMenu.Size = new System.Drawing.Size(672, 54);
            this.lblCampaignMenu.TabIndex = 1;
            this.lblCampaignMenu.Text = "MENU15  ·  Ara toplam ≥ 750 TL: %15";
            this.lblCampaignMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCampaignLoyalty
            // 
            this.lblCampaignLoyalty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCampaignLoyalty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblCampaignLoyalty.Location = new System.Drawing.Point(20, 136);
            this.lblCampaignLoyalty.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCampaignLoyalty.Name = "lblCampaignLoyalty";
            this.lblCampaignLoyalty.Size = new System.Drawing.Size(672, 54);
            this.lblCampaignLoyalty.TabIndex = 2;
            this.lblCampaignLoyalty.Text = "Sadakat üyesi, kuponsuz: %5";
            this.lblCampaignLoyalty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCampaignNote
            // 
            this.lblCampaignNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCampaignNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblCampaignNote.Location = new System.Drawing.Point(24, 346);
            this.lblCampaignNote.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCampaignNote.Name = "lblCampaignNote";
            this.lblCampaignNote.Size = new System.Drawing.Size(712, 56);
            this.lblCampaignNote.TabIndex = 3;
            this.lblCampaignNote.Text = "İndirimler birleştirilemez.";
            this.lblCampaignNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpTotals
            // 
            this.grpTotals.BackColor = System.Drawing.Color.White;
            this.grpTotals.Controls.Add(this.lblMenuTotalTitle);
            this.grpTotals.Controls.Add(this.lblMenuTotal);
            this.grpTotals.Controls.Add(this.lblExtrasTotalTitle);
            this.grpTotals.Controls.Add(this.lblExtrasTotal);
            this.grpTotals.Controls.Add(this.lblDeliveryFeeTitle);
            this.grpTotals.Controls.Add(this.lblDeliveryFee);
            this.grpTotals.Controls.Add(this.lblSubtotalTitle);
            this.grpTotals.Controls.Add(this.lblSubtotal);
            this.grpTotals.Controls.Add(this.lblDiscountTitle);
            this.grpTotals.Controls.Add(this.lblDiscount);
            this.grpTotals.Controls.Add(this.pnlGrandTotal);
            this.grpTotals.Controls.Add(this.lblChangeTitle);
            this.grpTotals.Controls.Add(this.lblChange);
            this.grpTotals.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpTotals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.grpTotals.Location = new System.Drawing.Point(1508, 624);
            this.grpTotals.Margin = new System.Windows.Forms.Padding(6);
            this.grpTotals.Name = "grpTotals";
            this.grpTotals.Padding = new System.Windows.Forms.Padding(6);
            this.grpTotals.Size = new System.Drawing.Size(760, 626);
            this.grpTotals.TabIndex = 6;
            this.grpTotals.TabStop = false;
            this.grpTotals.Text = "Hesap ve Tahsilat";
            // 
            // lblMenuTotalTitle
            // 
            this.lblMenuTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMenuTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblMenuTotalTitle.Location = new System.Drawing.Point(24, 54);
            this.lblMenuTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenuTotalTitle.Name = "lblMenuTotalTitle";
            this.lblMenuTotalTitle.Size = new System.Drawing.Size(444, 52);
            this.lblMenuTotalTitle.TabIndex = 0;
            this.lblMenuTotalTitle.Text = "Menü bedeli:";
            this.lblMenuTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenuTotal
            // 
            this.lblMenuTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMenuTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblMenuTotal.Location = new System.Drawing.Point(472, 54);
            this.lblMenuTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenuTotal.Name = "lblMenuTotal";
            this.lblMenuTotal.Size = new System.Drawing.Size(260, 52);
            this.lblMenuTotal.TabIndex = 1;
            this.lblMenuTotal.Text = "0,00 TL";
            this.lblMenuTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblExtrasTotalTitle
            // 
            this.lblExtrasTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExtrasTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblExtrasTotalTitle.Location = new System.Drawing.Point(24, 116);
            this.lblExtrasTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExtrasTotalTitle.Name = "lblExtrasTotalTitle";
            this.lblExtrasTotalTitle.Size = new System.Drawing.Size(444, 52);
            this.lblExtrasTotalTitle.TabIndex = 2;
            this.lblExtrasTotalTitle.Text = "Ekstralar:";
            this.lblExtrasTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExtrasTotal
            // 
            this.lblExtrasTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblExtrasTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblExtrasTotal.Location = new System.Drawing.Point(472, 116);
            this.lblExtrasTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExtrasTotal.Name = "lblExtrasTotal";
            this.lblExtrasTotal.Size = new System.Drawing.Size(260, 52);
            this.lblExtrasTotal.TabIndex = 3;
            this.lblExtrasTotal.Text = "0,00 TL";
            this.lblExtrasTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDeliveryFeeTitle
            // 
            this.lblDeliveryFeeTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeliveryFeeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblDeliveryFeeTitle.Location = new System.Drawing.Point(24, 178);
            this.lblDeliveryFeeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeliveryFeeTitle.Name = "lblDeliveryFeeTitle";
            this.lblDeliveryFeeTitle.Size = new System.Drawing.Size(444, 52);
            this.lblDeliveryFeeTitle.TabIndex = 4;
            this.lblDeliveryFeeTitle.Text = "Teslimat bedeli:";
            this.lblDeliveryFeeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDeliveryFee
            // 
            this.lblDeliveryFee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblDeliveryFee.Location = new System.Drawing.Point(472, 178);
            this.lblDeliveryFee.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeliveryFee.Name = "lblDeliveryFee";
            this.lblDeliveryFee.Size = new System.Drawing.Size(260, 52);
            this.lblDeliveryFee.TabIndex = 5;
            this.lblDeliveryFee.Text = "0,00 TL";
            this.lblDeliveryFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            this.lblSubtotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblSubtotalTitle.Location = new System.Drawing.Point(24, 240);
            this.lblSubtotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotalTitle.Name = "lblSubtotalTitle";
            this.lblSubtotalTitle.Size = new System.Drawing.Size(444, 52);
            this.lblSubtotalTitle.TabIndex = 6;
            this.lblSubtotalTitle.Text = "Ara toplam:";
            this.lblSubtotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblSubtotal.Location = new System.Drawing.Point(472, 240);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(260, 52);
            this.lblSubtotal.TabIndex = 7;
            this.lblSubtotal.Text = "0,00 TL";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountTitle
            // 
            this.lblDiscountTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblDiscountTitle.Location = new System.Drawing.Point(24, 302);
            this.lblDiscountTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountTitle.Name = "lblDiscountTitle";
            this.lblDiscountTitle.Size = new System.Drawing.Size(444, 52);
            this.lblDiscountTitle.TabIndex = 8;
            this.lblDiscountTitle.Text = "İndirim:";
            this.lblDiscountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscount
            // 
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblDiscount.Location = new System.Drawing.Point(472, 302);
            this.lblDiscount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(260, 52);
            this.lblDiscount.TabIndex = 9;
            this.lblDiscount.Text = "0,00 TL";
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlGrandTotal
            // 
            this.pnlGrandTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.pnlGrandTotal.Controls.Add(this.lblTotalTitle);
            this.pnlGrandTotal.Controls.Add(this.lblTotalPrice);
            this.pnlGrandTotal.Location = new System.Drawing.Point(24, 380);
            this.pnlGrandTotal.Margin = new System.Windows.Forms.Padding(6);
            this.pnlGrandTotal.Name = "pnlGrandTotal";
            this.pnlGrandTotal.Size = new System.Drawing.Size(712, 130);
            this.pnlGrandTotal.TabIndex = 10;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(181)))), ((int)(((byte)(133)))));
            this.lblTotalTitle.Location = new System.Drawing.Point(24, 10);
            this.lblTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(664, 44);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "ÖDENECEK TUTAR";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.ForeColor = System.Drawing.Color.White;
            this.lblTotalPrice.Location = new System.Drawing.Point(24, 54);
            this.lblTotalPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(664, 66);
            this.lblTotalPrice.TabIndex = 1;
            this.lblTotalPrice.Text = "0,00 TL";
            this.lblTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblChangeTitle
            // 
            this.lblChangeTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChangeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(100)))), ((int)(((byte)(94)))));
            this.lblChangeTitle.Location = new System.Drawing.Point(24, 536);
            this.lblChangeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblChangeTitle.Name = "lblChangeTitle";
            this.lblChangeTitle.Size = new System.Drawing.Size(444, 52);
            this.lblChangeTitle.TabIndex = 11;
            this.lblChangeTitle.Text = "Para üstü:";
            this.lblChangeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChange
            // 
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(40)))));
            this.lblChange.Location = new System.Drawing.Point(472, 536);
            this.lblChange.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(260, 52);
            this.lblChange.TabIndex = 12;
            this.lblChange.Text = "0,00 TL";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlActions
            // 
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(230)))), ((int)(((byte)(222)))));
            this.pnlActions.Controls.Add(this.btnCalculate);
            this.pnlActions.Controls.Add(this.btnConfirmOrder);
            this.pnlActions.Controls.Add(this.btnClear);
            this.pnlActions.Controls.Add(this.btnLogout);
            this.pnlActions.Location = new System.Drawing.Point(32, 1274);
            this.pnlActions.Margin = new System.Windows.Forms.Padding(6);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(2236, 88);
            this.pnlActions.TabIndex = 7;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(62)))), ((int)(((byte)(24)))));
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
            // btnConfirmOrder
            // 
            this.btnConfirmOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(114)))), ((int)(((byte)(79)))));
            this.btnConfirmOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmOrder.FlatAppearance.BorderSize = 0;
            this.btnConfirmOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmOrder.ForeColor = System.Drawing.Color.White;
            this.btnConfirmOrder.Location = new System.Drawing.Point(572, 10);
            this.btnConfirmOrder.Margin = new System.Windows.Forms.Padding(6);
            this.btnConfirmOrder.Name = "btnConfirmOrder";
            this.btnConfirmOrder.Size = new System.Drawing.Size(540, 68);
            this.btnConfirmOrder.TabIndex = 1;
            this.btnConfirmOrder.Text = "Siparişi Onayla";
            this.btnConfirmOrder.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(101)))), ((int)(((byte)(97)))));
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
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1684, 10);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(6);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(536, 68);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Oturumu Kapat";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // FrmFastFoodOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(244)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(2300, 1380);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpMenu);
            this.Controls.Add(this.grpExtras);
            this.Controls.Add(this.grpOrderInfo);
            this.Controls.Add(this.grpNotesSummary);
            this.Controls.Add(this.grpCampaign);
            this.Controls.Add(this.grpTotals);
            this.Controls.Add(this.pnlActions);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FrmFastFoodOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bun & Bite | Sipariş ve Kampanya Sistemi";
            this.Load += new System.EventHandler(this.FrmFastFoodOrder_Load);
            this.pnlHeader.ResumeLayout(false);
            this.grpMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.grpSize.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMenu)).EndInit();
            this.grpExtras.ResumeLayout(false);
            this.grpExtras.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkSpiceLevel)).EndInit();
            this.grpOrderInfo.ResumeLayout(false);
            this.grpOrderInfo.PerformLayout();
            this.grpNotesSummary.ResumeLayout(false);
            this.grpCampaign.ResumeLayout(false);
            this.grpCampaign.PerformLayout();
            this.pnlCampaignRules.ResumeLayout(false);
            this.grpTotals.ResumeLayout(false);
            this.pnlGrandTotal.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlHeaderAccent;
        private Label lblBrand;
        private Label lblSubtitle;
        private Label lblCashierTitle;
        private Label lblCashierName;
        private Label lblRoleTitle;
        private Label lblCashierRole;
        private GroupBox grpMenu;
        private Label lblMenu;
        private ComboBox cmbMenu;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private GroupBox grpSize;
        private RadioButton rdbRegular;
        private RadioButton rdbLarge;
        private RadioButton rdbXLarge;
        private Label lblMenuPriceHeader;
        private Label lblHamburgerPrice;
        private Label lblChickenPrice;
        private Label lblVegetarianPrice;
        private PictureBox picMenu;
        private Label lblMenuImage;
        private GroupBox grpExtras;
        private CheckBox chkCheese;
        private CheckBox chkFries;
        private CheckBox chkDrink;
        private Label lblSpiceTitle;
        private Label lblSpiceLevel;
        private TrackBar trkSpiceLevel;
        private Label lblSpiceMin;
        private Label lblSpiceMax;
        private GroupBox grpOrderInfo;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblPhone;
        private MaskedTextBox mskPhone;
        private Label lblOrderType;
        private ComboBox cmbOrderType;
        private Label lblPaymentType;
        private ComboBox cmbPaymentType;
        private Label lblCashReceived;
        private TextBox txtCashReceived;
        private CheckBox chkLoyaltyMember;
        private Label lblDeliveryRule;
        private GroupBox grpNotesSummary;
        private Label lblOrderNotes;
        private RichTextBox rtbOrderNotes;
        private Label lblReceipt;
        private ListBox lstOrderSummary;
        private GroupBox grpCampaign;
        private Label lblCouponCode;
        private TextBox txtCouponCode;
        private Panel pnlCampaignRules;
        private Label lblCampaignBurger;
        private Label lblCampaignMenu;
        private Label lblCampaignLoyalty;
        private Label lblCampaignNote;
        private GroupBox grpTotals;
        private Label lblMenuTotalTitle;
        private Label lblMenuTotal;
        private Label lblExtrasTotalTitle;
        private Label lblExtrasTotal;
        private Label lblDeliveryFeeTitle;
        private Label lblDeliveryFee;
        private Label lblSubtotalTitle;
        private Label lblSubtotal;
        private Label lblDiscountTitle;
        private Label lblDiscount;
        private Panel pnlGrandTotal;
        private Label lblTotalTitle;
        private Label lblTotalPrice;
        private Label lblChangeTitle;
        private Label lblChange;
        private Panel pnlActions;
        private Button btnCalculate;
        private Button btnConfirmOrder;
        private Button btnClear;
        private Button btnLogout;
    }
}
