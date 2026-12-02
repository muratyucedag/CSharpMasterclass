using System.Drawing;
using System.Windows.Forms;

namespace Module03_DecisionStructures
{
    partial class FrmFastFoodOrder
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTag = new System.Windows.Forms.Label();
            this.tabOrder = new System.Windows.Forms.TabControl();
            this.tabMenu = new System.Windows.Forms.TabPage();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.lblOrderHeader = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblDrink = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.cmbMenu = new System.Windows.Forms.ComboBox();
            this.cmbMenuSize = new System.Windows.Forms.ComboBox();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.cmbDrink = new System.Windows.Forms.ComboBox();
            this.lblOrderHint = new System.Windows.Forms.Label();
            this.pnlCatalog = new System.Windows.Forms.Panel();
            this.lblCatalogHeader = new System.Windows.Forms.Label();
            this.lblCatalogItem0 = new System.Windows.Forms.Label();
            this.lblCatalogPrice0 = new System.Windows.Forms.Label();
            this.lblCatalogItem1 = new System.Windows.Forms.Label();
            this.lblCatalogPrice1 = new System.Windows.Forms.Label();
            this.lblCatalogItem2 = new System.Windows.Forms.Label();
            this.lblCatalogPrice2 = new System.Windows.Forms.Label();
            this.lblCatalogItem3 = new System.Windows.Forms.Label();
            this.lblCatalogPrice3 = new System.Windows.Forms.Label();
            this.lblCatalogItem4 = new System.Windows.Forms.Label();
            this.lblCatalogPrice4 = new System.Windows.Forms.Label();
            this.lblSizePrices = new System.Windows.Forms.Label();
            this.pnlExtras = new System.Windows.Forms.Panel();
            this.lblExtrasHeader = new System.Windows.Forms.Label();
            this.chkExtraFries = new System.Windows.Forms.CheckBox();
            this.chkOnionRings = new System.Windows.Forms.CheckBox();
            this.chkExtraDrink = new System.Windows.Forms.CheckBox();
            this.chkDessert = new System.Windows.Forms.CheckBox();
            this.chkExtraSauce = new System.Windows.Forms.CheckBox();
            this.tabDelivery = new System.Windows.Forms.TabPage();
            this.pnlOptions = new System.Windows.Forms.Panel();
            this.lblDeliveryHeader = new System.Windows.Forms.Label();
            this.grpOrderType = new System.Windows.Forms.GroupBox();
            this.rdbDineIn = new System.Windows.Forms.RadioButton();
            this.rdbTakeaway = new System.Windows.Forms.RadioButton();
            this.rdbDelivery = new System.Windows.Forms.RadioButton();
            this.lblTable = new System.Windows.Forms.Label();
            this.nudTableNumber = new System.Windows.Forms.NumericUpDown();
            this.lblDistance = new System.Windows.Forms.Label();
            this.nudDistance = new System.Windows.Forms.NumericUpDown();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblDeliveryRules = new System.Windows.Forms.Label();
            this.pnlPayment = new System.Windows.Forms.Panel();
            this.lblPaymentHeader = new System.Windows.Forms.Label();
            this.grpPayment = new System.Windows.Forms.GroupBox();
            this.rdbCard = new System.Windows.Forms.RadioButton();
            this.rdbCash = new System.Windows.Forms.RadioButton();
            this.rdbMealCard = new System.Windows.Forms.RadioButton();
            this.lblPaid = new System.Windows.Forms.Label();
            this.txtPaidAmount = new System.Windows.Forms.TextBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.nudOrderHour = new System.Windows.Forms.NumericUpDown();
            this.chkPriority = new System.Windows.Forms.CheckBox();
            this.chkInvoice = new System.Windows.Forms.CheckBox();
            this.lblPaymentHint = new System.Windows.Forms.Label();
            this.tabCampaign = new System.Windows.Forms.TabPage();
            this.pnlCampaign = new System.Windows.Forms.Panel();
            this.lblCampaignHeader = new System.Windows.Forms.Label();
            this.chkStudent = new System.Windows.Forms.CheckBox();
            this.chkLoyaltyCard = new System.Windows.Forms.CheckBox();
            this.lblLoyaltyLevel = new System.Windows.Forms.Label();
            this.cmbLoyaltyLevel = new System.Windows.Forms.ComboBox();
            this.lblCoupon = new System.Windows.Forms.Label();
            this.txtCouponCode = new System.Windows.Forms.TextBox();
            this.chkWeekend = new System.Windows.Forms.CheckBox();
            this.lblCustomerAge = new System.Windows.Forms.Label();
            this.nudCustomerAge = new System.Windows.Forms.NumericUpDown();
            this.lblCampaignNote = new System.Windows.Forms.Label();
            this.pnlRules = new System.Windows.Forms.Panel();
            this.lblRulesHeader = new System.Windows.Forms.Label();
            this.lblRuleTitle0 = new System.Windows.Forms.Label();
            this.lblRuleDetail0 = new System.Windows.Forms.Label();
            this.lblRuleTitle1 = new System.Windows.Forms.Label();
            this.lblRuleDetail1 = new System.Windows.Forms.Label();
            this.lblRuleTitle2 = new System.Windows.Forms.Label();
            this.lblRuleDetail2 = new System.Windows.Forms.Label();
            this.lblRuleTitle3 = new System.Windows.Forms.Label();
            this.lblRuleDetail3 = new System.Windows.Forms.Label();
            this.lblRulesFooter = new System.Windows.Forms.Label();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblSummaryHeader = new System.Windows.Forms.Label();
            this.lblSummaryHint = new System.Windows.Forms.Label();
            this.lblMenuPriceTitle = new System.Windows.Forms.Label();
            this.lblMenuPrice = new System.Windows.Forms.Label();
            this.lblExtrasPriceTitle = new System.Windows.Forms.Label();
            this.lblExtrasPrice = new System.Windows.Forms.Label();
            this.lblDeliveryFeeTitle = new System.Windows.Forms.Label();
            this.lblDeliveryFee = new System.Windows.Forms.Label();
            this.lblPriorityFeeTitle = new System.Windows.Forms.Label();
            this.lblPriorityFee = new System.Windows.Forms.Label();
            this.lblSubtotalTitle = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscountAmountTitle = new System.Windows.Forms.Label();
            this.lblDiscountAmount = new System.Windows.Forms.Label();
            this.lblChangeTitle = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblOrderStatus = new System.Windows.Forms.Label();
            this.lblAppliedCampaign = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnSummary = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.mnuOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNewOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCalculate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSummary = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatalog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProducts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCampaigns = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader.SuspendLayout();
            this.tabOrder.SuspendLayout();
            this.tabMenu.SuspendLayout();
            this.pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.pnlCatalog.SuspendLayout();
            this.pnlExtras.SuspendLayout();
            this.tabDelivery.SuspendLayout();
            this.pnlOptions.SuspendLayout();
            this.grpOrderType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTableNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistance)).BeginInit();
            this.pnlPayment.SuspendLayout();
            this.grpPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOrderHour)).BeginInit();
            this.tabCampaign.SuspendLayout();
            this.pnlCampaign.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCustomerAge)).BeginInit();
            this.pnlRules.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.menuMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.pnlHeader.Controls.Add(this.pnlAccent);
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblHeaderTag);
            this.pnlHeader.Location = new System.Drawing.Point(0, 56);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2240, 164);
            this.pnlHeader.TabIndex = 0;
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.pnlAccent.Location = new System.Drawing.Point(44, 30);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(10, 104);
            this.pnlAccent.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(80, 16);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(1440, 80);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "URBAN BURGER";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(211)))), ((int)(((byte)(77)))));
            this.lblSubtitle.Location = new System.Drawing.Point(84, 94);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1440, 50);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "SİPARİŞ YÖNETİM SİSTEMİ  /  RESTORAN KASASI";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeaderTag
            // 
            this.lblHeaderTag.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblHeaderTag.Location = new System.Drawing.Point(1700, 44);
            this.lblHeaderTag.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHeaderTag.Name = "lblHeaderTag";
            this.lblHeaderTag.Size = new System.Drawing.Size(490, 70);
            this.lblHeaderTag.TabIndex = 3;
            this.lblHeaderTag.Text = "POS 01  •  EĞİTİM MODU";
            this.lblHeaderTag.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabOrder
            // 
            this.tabOrder.Controls.Add(this.tabMenu);
            this.tabOrder.Controls.Add(this.tabDelivery);
            this.tabOrder.Controls.Add(this.tabCampaign);
            this.tabOrder.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.tabOrder.ItemSize = new System.Drawing.Size(220, 34);
            this.tabOrder.Location = new System.Drawing.Point(36, 252);
            this.tabOrder.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabOrder.Name = "tabOrder";
            this.tabOrder.Padding = new System.Drawing.Point(12, 5);
            this.tabOrder.SelectedIndex = 0;
            this.tabOrder.Size = new System.Drawing.Size(1440, 1156);
            this.tabOrder.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabOrder.TabIndex = 1;
            // 
            // tabMenu
            // 
            this.tabMenu.AutoScroll = true;
            this.tabMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.tabMenu.Controls.Add(this.pnlOrder);
            this.tabMenu.Controls.Add(this.pnlCatalog);
            this.tabMenu.Controls.Add(this.pnlExtras);
            this.tabMenu.Location = new System.Drawing.Point(8, 42);
            this.tabMenu.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.Size = new System.Drawing.Size(1424, 1106);
            this.tabMenu.TabIndex = 0;
            this.tabMenu.Text = "01  Menü ve ürünler";
            // 
            // pnlOrder
            // 
            this.pnlOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlOrder.Controls.Add(this.lblOrderHeader);
            this.pnlOrder.Controls.Add(this.lblCustomer);
            this.pnlOrder.Controls.Add(this.lblCategory);
            this.pnlOrder.Controls.Add(this.lblMenu);
            this.pnlOrder.Controls.Add(this.lblSize);
            this.pnlOrder.Controls.Add(this.lblQuantity);
            this.pnlOrder.Controls.Add(this.lblDrink);
            this.pnlOrder.Controls.Add(this.txtCustomerName);
            this.pnlOrder.Controls.Add(this.cmbCategory);
            this.pnlOrder.Controls.Add(this.cmbMenu);
            this.pnlOrder.Controls.Add(this.cmbMenuSize);
            this.pnlOrder.Controls.Add(this.nudQuantity);
            this.pnlOrder.Controls.Add(this.cmbDrink);
            this.pnlOrder.Controls.Add(this.lblOrderHint);
            this.pnlOrder.Location = new System.Drawing.Point(24, 24);
            this.pnlOrder.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Size = new System.Drawing.Size(660, 1006);
            this.pnlOrder.TabIndex = 0;
            // 
            // lblOrderHeader
            // 
            this.lblOrderHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblOrderHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOrderHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblOrderHeader.Location = new System.Drawing.Point(0, 0);
            this.lblOrderHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOrderHeader.Name = "lblOrderHeader";
            this.lblOrderHeader.Size = new System.Drawing.Size(660, 68);
            this.lblOrderHeader.TabIndex = 0;
            this.lblOrderHeader.Text = "  SİPARİŞ BİLGİLERİ";
            this.lblOrderHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCustomer
            // 
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCustomer.Location = new System.Drawing.Point(30, 92);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(596, 46);
            this.lblCustomer.TabIndex = 1;
            this.lblCustomer.Text = "Müşteri adı soyadı";
            this.lblCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCategory
            // 
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCategory.Location = new System.Drawing.Point(30, 232);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(596, 46);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Ürün kategorisi";
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenu
            // 
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblMenu.Location = new System.Drawing.Point(30, 372);
            this.lblMenu.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(596, 46);
            this.lblMenu.TabIndex = 3;
            this.lblMenu.Text = "Menü seçimi";
            this.lblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSize
            // 
            this.lblSize.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblSize.Location = new System.Drawing.Point(30, 512);
            this.lblSize.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(596, 46);
            this.lblSize.TabIndex = 4;
            this.lblSize.Text = "Menü boyutu";
            this.lblSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblQuantity.Location = new System.Drawing.Point(30, 652);
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(596, 46);
            this.lblQuantity.TabIndex = 5;
            this.lblQuantity.Text = "Sipariş adedi";
            this.lblQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDrink
            // 
            this.lblDrink.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDrink.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblDrink.Location = new System.Drawing.Point(30, 792);
            this.lblDrink.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDrink.Name = "lblDrink";
            this.lblDrink.Size = new System.Drawing.Size(596, 46);
            this.lblDrink.TabIndex = 6;
            this.lblDrink.Text = "İçecek seçimi";
            this.lblDrink.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.txtCustomerName.Location = new System.Drawing.Point(30, 144);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(594, 47);
            this.txtCustomerName.TabIndex = 7;
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(233)))), ((int)(((byte)(222)))));
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.cmbCategory.Items.AddRange(new object[] {
            "Tümü",
            "Burger",
            "Tavuk",
            "Vejetaryen"});
            this.cmbCategory.Location = new System.Drawing.Point(30, 284);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbCategory.MaxDropDownItems = 12;
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(592, 48);
            this.cmbCategory.TabIndex = 8;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // cmbMenu
            // 
            this.cmbMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(233)))), ((int)(((byte)(222)))));
            this.cmbMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMenu.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.cmbMenu.Items.AddRange(new object[] {
            "Classic Burger",
            "Cheese Burger",
            "Double Burger",
            "Crispy Chicken",
            "Veggie Burger"});
            this.cmbMenu.Location = new System.Drawing.Point(30, 424);
            this.cmbMenu.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbMenu.MaxDropDownItems = 12;
            this.cmbMenu.Name = "cmbMenu";
            this.cmbMenu.Size = new System.Drawing.Size(592, 48);
            this.cmbMenu.TabIndex = 9;
            // 
            // cmbMenuSize
            // 
            this.cmbMenuSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(233)))), ((int)(((byte)(222)))));
            this.cmbMenuSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMenuSize.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbMenuSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.cmbMenuSize.Items.AddRange(new object[] {
            "Küçük",
            "Orta",
            "Büyük"});
            this.cmbMenuSize.Location = new System.Drawing.Point(30, 564);
            this.cmbMenuSize.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbMenuSize.MaxDropDownItems = 12;
            this.cmbMenuSize.Name = "cmbMenuSize";
            this.cmbMenuSize.Size = new System.Drawing.Size(592, 48);
            this.cmbMenuSize.TabIndex = 10;
            // 
            // nudQuantity
            // 
            this.nudQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.nudQuantity.Location = new System.Drawing.Point(30, 704);
            this.nudQuantity.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudQuantity.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(596, 47);
            this.nudQuantity.TabIndex = 11;
            this.nudQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cmbDrink
            // 
            this.cmbDrink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(233)))), ((int)(((byte)(222)))));
            this.cmbDrink.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDrink.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbDrink.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.cmbDrink.Items.AddRange(new object[] {
            "Kola",
            "Ayran",
            "Limonata",
            "Su"});
            this.cmbDrink.Location = new System.Drawing.Point(30, 844);
            this.cmbDrink.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbDrink.MaxDropDownItems = 12;
            this.cmbDrink.Name = "cmbDrink";
            this.cmbDrink.Size = new System.Drawing.Size(592, 48);
            this.cmbDrink.TabIndex = 12;
            // 
            // lblOrderHint
            // 
            this.lblOrderHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrderHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblOrderHint.Location = new System.Drawing.Point(30, 932);
            this.lblOrderHint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOrderHint.Name = "lblOrderHint";
            this.lblOrderHint.Size = new System.Drawing.Size(596, 50);
            this.lblOrderHint.TabIndex = 13;
            this.lblOrderHint.Text = "Menü fiyatları sağdaki listede yer alır.";
            this.lblOrderHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCatalog
            // 
            this.pnlCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCatalog.Controls.Add(this.lblCatalogHeader);
            this.pnlCatalog.Controls.Add(this.lblCatalogItem0);
            this.pnlCatalog.Controls.Add(this.lblCatalogPrice0);
            this.pnlCatalog.Controls.Add(this.lblCatalogItem1);
            this.pnlCatalog.Controls.Add(this.lblCatalogPrice1);
            this.pnlCatalog.Controls.Add(this.lblCatalogItem2);
            this.pnlCatalog.Controls.Add(this.lblCatalogPrice2);
            this.pnlCatalog.Controls.Add(this.lblCatalogItem3);
            this.pnlCatalog.Controls.Add(this.lblCatalogPrice3);
            this.pnlCatalog.Controls.Add(this.lblCatalogItem4);
            this.pnlCatalog.Controls.Add(this.lblCatalogPrice4);
            this.pnlCatalog.Controls.Add(this.lblSizePrices);
            this.pnlCatalog.Location = new System.Drawing.Point(708, 24);
            this.pnlCatalog.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlCatalog.Name = "pnlCatalog";
            this.pnlCatalog.Size = new System.Drawing.Size(656, 510);
            this.pnlCatalog.TabIndex = 1;
            // 
            // lblCatalogHeader
            // 
            this.lblCatalogHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblCatalogHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCatalogHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCatalogHeader.Location = new System.Drawing.Point(0, 0);
            this.lblCatalogHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogHeader.Name = "lblCatalogHeader";
            this.lblCatalogHeader.Size = new System.Drawing.Size(656, 68);
            this.lblCatalogHeader.TabIndex = 0;
            this.lblCatalogHeader.Text = "  MENÜ FİYAT LİSTESİ  /  ORTA BOY";
            this.lblCatalogHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCatalogItem0
            // 
            this.lblCatalogItem0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblCatalogItem0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCatalogItem0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCatalogItem0.Location = new System.Drawing.Point(24, 86);
            this.lblCatalogItem0.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogItem0.Name = "lblCatalogItem0";
            this.lblCatalogItem0.Size = new System.Drawing.Size(410, 60);
            this.lblCatalogItem0.TabIndex = 1;
            this.lblCatalogItem0.Text = "Classic Burger";
            this.lblCatalogItem0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCatalogPrice0
            // 
            this.lblCatalogPrice0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblCatalogPrice0.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatalogPrice0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCatalogPrice0.Location = new System.Drawing.Point(434, 86);
            this.lblCatalogPrice0.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogPrice0.Name = "lblCatalogPrice0";
            this.lblCatalogPrice0.Size = new System.Drawing.Size(198, 60);
            this.lblCatalogPrice0.TabIndex = 2;
            this.lblCatalogPrice0.Text = "240 TL";
            this.lblCatalogPrice0.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCatalogItem1
            // 
            this.lblCatalogItem1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblCatalogItem1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCatalogItem1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCatalogItem1.Location = new System.Drawing.Point(24, 152);
            this.lblCatalogItem1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogItem1.Name = "lblCatalogItem1";
            this.lblCatalogItem1.Size = new System.Drawing.Size(410, 60);
            this.lblCatalogItem1.TabIndex = 3;
            this.lblCatalogItem1.Text = "Cheese Burger";
            this.lblCatalogItem1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCatalogPrice1
            // 
            this.lblCatalogPrice1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblCatalogPrice1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatalogPrice1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCatalogPrice1.Location = new System.Drawing.Point(434, 152);
            this.lblCatalogPrice1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogPrice1.Name = "lblCatalogPrice1";
            this.lblCatalogPrice1.Size = new System.Drawing.Size(198, 60);
            this.lblCatalogPrice1.TabIndex = 4;
            this.lblCatalogPrice1.Text = "270 TL";
            this.lblCatalogPrice1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCatalogItem2
            // 
            this.lblCatalogItem2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblCatalogItem2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCatalogItem2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCatalogItem2.Location = new System.Drawing.Point(24, 218);
            this.lblCatalogItem2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogItem2.Name = "lblCatalogItem2";
            this.lblCatalogItem2.Size = new System.Drawing.Size(410, 60);
            this.lblCatalogItem2.TabIndex = 5;
            this.lblCatalogItem2.Text = "Double Burger";
            this.lblCatalogItem2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCatalogPrice2
            // 
            this.lblCatalogPrice2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblCatalogPrice2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatalogPrice2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCatalogPrice2.Location = new System.Drawing.Point(434, 218);
            this.lblCatalogPrice2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogPrice2.Name = "lblCatalogPrice2";
            this.lblCatalogPrice2.Size = new System.Drawing.Size(198, 60);
            this.lblCatalogPrice2.TabIndex = 6;
            this.lblCatalogPrice2.Text = "330 TL";
            this.lblCatalogPrice2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCatalogItem3
            // 
            this.lblCatalogItem3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblCatalogItem3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCatalogItem3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCatalogItem3.Location = new System.Drawing.Point(24, 284);
            this.lblCatalogItem3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogItem3.Name = "lblCatalogItem3";
            this.lblCatalogItem3.Size = new System.Drawing.Size(410, 60);
            this.lblCatalogItem3.TabIndex = 7;
            this.lblCatalogItem3.Text = "Crispy Chicken";
            this.lblCatalogItem3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCatalogPrice3
            // 
            this.lblCatalogPrice3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblCatalogPrice3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatalogPrice3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCatalogPrice3.Location = new System.Drawing.Point(434, 284);
            this.lblCatalogPrice3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogPrice3.Name = "lblCatalogPrice3";
            this.lblCatalogPrice3.Size = new System.Drawing.Size(198, 60);
            this.lblCatalogPrice3.TabIndex = 8;
            this.lblCatalogPrice3.Text = "220 TL";
            this.lblCatalogPrice3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCatalogItem4
            // 
            this.lblCatalogItem4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblCatalogItem4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCatalogItem4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCatalogItem4.Location = new System.Drawing.Point(24, 350);
            this.lblCatalogItem4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogItem4.Name = "lblCatalogItem4";
            this.lblCatalogItem4.Size = new System.Drawing.Size(410, 60);
            this.lblCatalogItem4.TabIndex = 9;
            this.lblCatalogItem4.Text = "Veggie Burger";
            this.lblCatalogItem4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCatalogPrice4
            // 
            this.lblCatalogPrice4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblCatalogPrice4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatalogPrice4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCatalogPrice4.Location = new System.Drawing.Point(434, 350);
            this.lblCatalogPrice4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCatalogPrice4.Name = "lblCatalogPrice4";
            this.lblCatalogPrice4.Size = new System.Drawing.Size(198, 60);
            this.lblCatalogPrice4.TabIndex = 10;
            this.lblCatalogPrice4.Text = "230 TL";
            this.lblCatalogPrice4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSizePrices
            // 
            this.lblSizePrices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSizePrices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblSizePrices.Location = new System.Drawing.Point(24, 426);
            this.lblSizePrices.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSizePrices.Name = "lblSizePrices";
            this.lblSizePrices.Size = new System.Drawing.Size(608, 64);
            this.lblSizePrices.TabIndex = 11;
            this.lblSizePrices.Text = "Küçük: -20 TL  |  Büyük: +40 TL";
            this.lblSizePrices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlExtras
            // 
            this.pnlExtras.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlExtras.Controls.Add(this.lblExtrasHeader);
            this.pnlExtras.Controls.Add(this.chkExtraFries);
            this.pnlExtras.Controls.Add(this.chkOnionRings);
            this.pnlExtras.Controls.Add(this.chkExtraDrink);
            this.pnlExtras.Controls.Add(this.chkDessert);
            this.pnlExtras.Controls.Add(this.chkExtraSauce);
            this.pnlExtras.Location = new System.Drawing.Point(708, 558);
            this.pnlExtras.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlExtras.Name = "pnlExtras";
            this.pnlExtras.Size = new System.Drawing.Size(656, 472);
            this.pnlExtras.TabIndex = 2;
            // 
            // lblExtrasHeader
            // 
            this.lblExtrasHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblExtrasHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblExtrasHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblExtrasHeader.Location = new System.Drawing.Point(0, 0);
            this.lblExtrasHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExtrasHeader.Name = "lblExtrasHeader";
            this.lblExtrasHeader.Size = new System.Drawing.Size(656, 68);
            this.lblExtrasHeader.TabIndex = 0;
            this.lblExtrasHeader.Text = "  EKSTRA ÜRÜNLER  /  MENÜ BAŞINA";
            this.lblExtrasHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkExtraFries
            // 
            this.chkExtraFries.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkExtraFries.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkExtraFries.Location = new System.Drawing.Point(28, 90);
            this.chkExtraFries.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkExtraFries.Name = "chkExtraFries";
            this.chkExtraFries.Size = new System.Drawing.Size(600, 60);
            this.chkExtraFries.TabIndex = 1;
            this.chkExtraFries.Text = "Ekstra patates  (+45 TL)";
            this.chkExtraFries.UseVisualStyleBackColor = true;
            this.chkExtraFries.CheckedChanged += new System.EventHandler(this.chkExtraFries_CheckedChanged);
            // 
            // chkOnionRings
            // 
            this.chkOnionRings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkOnionRings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkOnionRings.Location = new System.Drawing.Point(28, 156);
            this.chkOnionRings.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkOnionRings.Name = "chkOnionRings";
            this.chkOnionRings.Size = new System.Drawing.Size(600, 60);
            this.chkOnionRings.TabIndex = 2;
            this.chkOnionRings.Text = "Soğan halkası  (+50 TL)";
            this.chkOnionRings.UseVisualStyleBackColor = true;
            // 
            // chkExtraDrink
            // 
            this.chkExtraDrink.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkExtraDrink.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkExtraDrink.Location = new System.Drawing.Point(28, 222);
            this.chkExtraDrink.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkExtraDrink.Name = "chkExtraDrink";
            this.chkExtraDrink.Size = new System.Drawing.Size(600, 60);
            this.chkExtraDrink.TabIndex = 3;
            this.chkExtraDrink.Text = "Ekstra içecek  (+35 TL)";
            this.chkExtraDrink.UseVisualStyleBackColor = true;
            // 
            // chkDessert
            // 
            this.chkDessert.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDessert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkDessert.Location = new System.Drawing.Point(28, 288);
            this.chkDessert.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkDessert.Name = "chkDessert";
            this.chkDessert.Size = new System.Drawing.Size(600, 60);
            this.chkDessert.TabIndex = 4;
            this.chkDessert.Text = "Tatlı  (+65 TL)";
            this.chkDessert.UseVisualStyleBackColor = true;
            // 
            // chkExtraSauce
            // 
            this.chkExtraSauce.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkExtraSauce.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkExtraSauce.Location = new System.Drawing.Point(28, 354);
            this.chkExtraSauce.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkExtraSauce.Name = "chkExtraSauce";
            this.chkExtraSauce.Size = new System.Drawing.Size(600, 60);
            this.chkExtraSauce.TabIndex = 5;
            this.chkExtraSauce.Text = "Ekstra sos  (+15 TL)";
            this.chkExtraSauce.UseVisualStyleBackColor = true;
            // 
            // tabDelivery
            // 
            this.tabDelivery.AutoScroll = true;
            this.tabDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.tabDelivery.Controls.Add(this.pnlOptions);
            this.tabDelivery.Controls.Add(this.pnlPayment);
            this.tabDelivery.Location = new System.Drawing.Point(8, 42);
            this.tabDelivery.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabDelivery.Name = "tabDelivery";
            this.tabDelivery.Size = new System.Drawing.Size(1424, 1106);
            this.tabDelivery.TabIndex = 1;
            this.tabDelivery.Text = "02  Teslimat ve ödeme";
            // 
            // pnlOptions
            // 
            this.pnlOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlOptions.Controls.Add(this.lblDeliveryHeader);
            this.pnlOptions.Controls.Add(this.grpOrderType);
            this.pnlOptions.Controls.Add(this.lblTable);
            this.pnlOptions.Controls.Add(this.nudTableNumber);
            this.pnlOptions.Controls.Add(this.lblDistance);
            this.pnlOptions.Controls.Add(this.nudDistance);
            this.pnlOptions.Controls.Add(this.lblAddress);
            this.pnlOptions.Controls.Add(this.txtAddress);
            this.pnlOptions.Controls.Add(this.lblDeliveryRules);
            this.pnlOptions.Location = new System.Drawing.Point(24, 24);
            this.pnlOptions.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlOptions.Name = "pnlOptions";
            this.pnlOptions.Size = new System.Drawing.Size(660, 1006);
            this.pnlOptions.TabIndex = 0;
            // 
            // lblDeliveryHeader
            // 
            this.lblDeliveryHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblDeliveryHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblDeliveryHeader.Location = new System.Drawing.Point(0, 0);
            this.lblDeliveryHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeliveryHeader.Name = "lblDeliveryHeader";
            this.lblDeliveryHeader.Size = new System.Drawing.Size(660, 68);
            this.lblDeliveryHeader.TabIndex = 0;
            this.lblDeliveryHeader.Text = "  TESLİMAT BİLGİLERİ";
            this.lblDeliveryHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpOrderType
            // 
            this.grpOrderType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpOrderType.Controls.Add(this.rdbDineIn);
            this.grpOrderType.Controls.Add(this.rdbTakeaway);
            this.grpOrderType.Controls.Add(this.rdbDelivery);
            this.grpOrderType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpOrderType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.grpOrderType.Location = new System.Drawing.Point(24, 88);
            this.grpOrderType.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpOrderType.Name = "grpOrderType";
            this.grpOrderType.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpOrderType.Size = new System.Drawing.Size(612, 264);
            this.grpOrderType.TabIndex = 1;
            this.grpOrderType.TabStop = false;
            this.grpOrderType.Text = "Sipariş türü";
            // 
            // rdbDineIn
            // 
            this.rdbDineIn.Checked = true;
            this.rdbDineIn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbDineIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.rdbDineIn.Location = new System.Drawing.Point(24, 46);
            this.rdbDineIn.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbDineIn.Name = "rdbDineIn";
            this.rdbDineIn.Size = new System.Drawing.Size(550, 58);
            this.rdbDineIn.TabIndex = 0;
            this.rdbDineIn.TabStop = true;
            this.rdbDineIn.Text = "Restoranda";
            this.rdbDineIn.UseVisualStyleBackColor = true;
            // 
            // rdbTakeaway
            // 
            this.rdbTakeaway.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbTakeaway.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.rdbTakeaway.Location = new System.Drawing.Point(24, 106);
            this.rdbTakeaway.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbTakeaway.Name = "rdbTakeaway";
            this.rdbTakeaway.Size = new System.Drawing.Size(550, 58);
            this.rdbTakeaway.TabIndex = 1;
            this.rdbTakeaway.Text = "Gel-al (paket)";
            this.rdbTakeaway.UseVisualStyleBackColor = true;
            // 
            // rdbDelivery
            // 
            this.rdbDelivery.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbDelivery.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.rdbDelivery.Location = new System.Drawing.Point(24, 166);
            this.rdbDelivery.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbDelivery.Name = "rdbDelivery";
            this.rdbDelivery.Size = new System.Drawing.Size(550, 58);
            this.rdbDelivery.TabIndex = 2;
            this.rdbDelivery.Text = "Adrese teslim";
            this.rdbDelivery.UseVisualStyleBackColor = true;
            // 
            // lblTable
            // 
            this.lblTable.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblTable.Location = new System.Drawing.Point(30, 370);
            this.lblTable.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(596, 50);
            this.lblTable.TabIndex = 2;
            this.lblTable.Text = "Masa numarası";
            this.lblTable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudTableNumber
            // 
            this.nudTableNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.nudTableNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudTableNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.nudTableNumber.Location = new System.Drawing.Point(30, 424);
            this.nudTableNumber.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudTableNumber.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.nudTableNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTableNumber.Name = "nudTableNumber";
            this.nudTableNumber.Size = new System.Drawing.Size(596, 47);
            this.nudTableNumber.TabIndex = 3;
            this.nudTableNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudTableNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblDistance
            // 
            this.lblDistance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDistance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblDistance.Location = new System.Drawing.Point(30, 506);
            this.lblDistance.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(596, 50);
            this.lblDistance.TabIndex = 4;
            this.lblDistance.Text = "Teslimat mesafesi (km)";
            this.lblDistance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudDistance
            // 
            this.nudDistance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.nudDistance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudDistance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.nudDistance.Location = new System.Drawing.Point(30, 560);
            this.nudDistance.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudDistance.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudDistance.Name = "nudDistance";
            this.nudDistance.Size = new System.Drawing.Size(596, 47);
            this.nudDistance.TabIndex = 5;
            this.nudDistance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblAddress
            // 
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblAddress.Location = new System.Drawing.Point(30, 644);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(596, 50);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "Teslimat adresi";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Location = new System.Drawing.Point(36, 698);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(594, 174);
            this.txtAddress.TabIndex = 7;
            // 
            // lblDeliveryRules
            // 
            this.lblDeliveryRules.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeliveryRules.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblDeliveryRules.Location = new System.Drawing.Point(30, 900);
            this.lblDeliveryRules.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeliveryRules.Name = "lblDeliveryRules";
            this.lblDeliveryRules.Size = new System.Drawing.Size(600, 86);
            this.lblDeliveryRules.TabIndex = 8;
            this.lblDeliveryRules.Text = "Adrese teslim: 0–3 km 30 TL; 4–8 km 60 TL; 9 km ve üzeri hizmet dışı.";
            this.lblDeliveryRules.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPayment
            // 
            this.pnlPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPayment.Controls.Add(this.lblPaymentHeader);
            this.pnlPayment.Controls.Add(this.grpPayment);
            this.pnlPayment.Controls.Add(this.lblPaid);
            this.pnlPayment.Controls.Add(this.txtPaidAmount);
            this.pnlPayment.Controls.Add(this.lblTime);
            this.pnlPayment.Controls.Add(this.nudOrderHour);
            this.pnlPayment.Controls.Add(this.chkPriority);
            this.pnlPayment.Controls.Add(this.chkInvoice);
            this.pnlPayment.Controls.Add(this.lblPaymentHint);
            this.pnlPayment.Location = new System.Drawing.Point(708, 24);
            this.pnlPayment.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlPayment.Name = "pnlPayment";
            this.pnlPayment.Size = new System.Drawing.Size(656, 1006);
            this.pnlPayment.TabIndex = 1;
            // 
            // lblPaymentHeader
            // 
            this.lblPaymentHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblPaymentHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPaymentHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblPaymentHeader.Location = new System.Drawing.Point(0, 0);
            this.lblPaymentHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPaymentHeader.Name = "lblPaymentHeader";
            this.lblPaymentHeader.Size = new System.Drawing.Size(656, 68);
            this.lblPaymentHeader.TabIndex = 0;
            this.lblPaymentHeader.Text = "  ÖDEME VE HAZIRLIK";
            this.lblPaymentHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpPayment
            // 
            this.grpPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grpPayment.Controls.Add(this.rdbCard);
            this.grpPayment.Controls.Add(this.rdbCash);
            this.grpPayment.Controls.Add(this.rdbMealCard);
            this.grpPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.grpPayment.Location = new System.Drawing.Point(24, 88);
            this.grpPayment.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpPayment.Name = "grpPayment";
            this.grpPayment.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.grpPayment.Size = new System.Drawing.Size(608, 264);
            this.grpPayment.TabIndex = 1;
            this.grpPayment.TabStop = false;
            this.grpPayment.Text = "Ödeme yöntemi";
            // 
            // rdbCard
            // 
            this.rdbCard.Checked = true;
            this.rdbCard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.rdbCard.Location = new System.Drawing.Point(24, 46);
            this.rdbCard.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbCard.Name = "rdbCard";
            this.rdbCard.Size = new System.Drawing.Size(540, 58);
            this.rdbCard.TabIndex = 0;
            this.rdbCard.TabStop = true;
            this.rdbCard.Text = "Kredi / banka kartı";
            this.rdbCard.UseVisualStyleBackColor = true;
            // 
            // rdbCash
            // 
            this.rdbCash.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.rdbCash.Location = new System.Drawing.Point(24, 106);
            this.rdbCash.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbCash.Name = "rdbCash";
            this.rdbCash.Size = new System.Drawing.Size(540, 58);
            this.rdbCash.TabIndex = 1;
            this.rdbCash.Text = "Nakit";
            this.rdbCash.UseVisualStyleBackColor = true;
            this.rdbCash.CheckedChanged += new System.EventHandler(this.rdbCash_CheckedChanged);
            // 
            // rdbMealCard
            // 
            this.rdbMealCard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbMealCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.rdbMealCard.Location = new System.Drawing.Point(24, 166);
            this.rdbMealCard.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rdbMealCard.Name = "rdbMealCard";
            this.rdbMealCard.Size = new System.Drawing.Size(540, 58);
            this.rdbMealCard.TabIndex = 2;
            this.rdbMealCard.Text = "Yemek kartı";
            this.rdbMealCard.UseVisualStyleBackColor = true;
            // 
            // lblPaid
            // 
            this.lblPaid.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblPaid.Location = new System.Drawing.Point(30, 370);
            this.lblPaid.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPaid.Name = "lblPaid";
            this.lblPaid.Size = new System.Drawing.Size(596, 50);
            this.lblPaid.TabIndex = 2;
            this.lblPaid.Text = "Nakit alınan tutar (TL)";
            this.lblPaid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPaidAmount
            // 
            this.txtPaidAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.txtPaidAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaidAmount.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPaidAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.txtPaidAmount.Location = new System.Drawing.Point(30, 424);
            this.txtPaidAmount.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtPaidAmount.Name = "txtPaidAmount";
            this.txtPaidAmount.Size = new System.Drawing.Size(594, 47);
            this.txtPaidAmount.TabIndex = 3;
            this.txtPaidAmount.Text = "0";
            // 
            // lblTime
            // 
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblTime.Location = new System.Drawing.Point(30, 508);
            this.lblTime.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(596, 50);
            this.lblTime.TabIndex = 4;
            this.lblTime.Text = "Sipariş saati (0–23)";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudOrderHour
            // 
            this.nudOrderHour.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.nudOrderHour.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudOrderHour.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.nudOrderHour.Location = new System.Drawing.Point(30, 562);
            this.nudOrderHour.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudOrderHour.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudOrderHour.Name = "nudOrderHour";
            this.nudOrderHour.Size = new System.Drawing.Size(596, 47);
            this.nudOrderHour.TabIndex = 5;
            this.nudOrderHour.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudOrderHour.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // chkPriority
            // 
            this.chkPriority.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkPriority.Location = new System.Drawing.Point(30, 658);
            this.chkPriority.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkPriority.Name = "chkPriority";
            this.chkPriority.Size = new System.Drawing.Size(596, 60);
            this.chkPriority.TabIndex = 6;
            this.chkPriority.Text = "Öncelikli hazırlık";
            this.chkPriority.UseVisualStyleBackColor = true;
            // 
            // chkInvoice
            // 
            this.chkInvoice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkInvoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkInvoice.Location = new System.Drawing.Point(30, 728);
            this.chkInvoice.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkInvoice.Name = "chkInvoice";
            this.chkInvoice.Size = new System.Drawing.Size(596, 60);
            this.chkInvoice.TabIndex = 7;
            this.chkInvoice.Text = "Fatura talep ediliyor";
            this.chkInvoice.UseVisualStyleBackColor = true;
            // 
            // lblPaymentHint
            // 
            this.lblPaymentHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPaymentHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblPaymentHint.Location = new System.Drawing.Point(30, 814);
            this.lblPaymentHint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPaymentHint.Name = "lblPaymentHint";
            this.lblPaymentHint.Size = new System.Drawing.Size(596, 152);
            this.lblPaymentHint.TabIndex = 8;
            this.lblPaymentHint.Text = "Yemek kartı yalnızca restoran / gel-al. Öncelikli hazırlık: sipariş başına 25 TL." +
    " Çalışma saatleri: 10.00–22.59.";
            this.lblPaymentHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabCampaign
            // 
            this.tabCampaign.AutoScroll = true;
            this.tabCampaign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.tabCampaign.Controls.Add(this.pnlCampaign);
            this.tabCampaign.Controls.Add(this.pnlRules);
            this.tabCampaign.Location = new System.Drawing.Point(8, 42);
            this.tabCampaign.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabCampaign.Name = "tabCampaign";
            this.tabCampaign.Size = new System.Drawing.Size(1424, 1106);
            this.tabCampaign.TabIndex = 2;
            this.tabCampaign.Text = "03  Kampanya ve koşullar";
            // 
            // pnlCampaign
            // 
            this.pnlCampaign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCampaign.Controls.Add(this.lblCampaignHeader);
            this.pnlCampaign.Controls.Add(this.chkStudent);
            this.pnlCampaign.Controls.Add(this.chkLoyaltyCard);
            this.pnlCampaign.Controls.Add(this.lblLoyaltyLevel);
            this.pnlCampaign.Controls.Add(this.cmbLoyaltyLevel);
            this.pnlCampaign.Controls.Add(this.lblCoupon);
            this.pnlCampaign.Controls.Add(this.txtCouponCode);
            this.pnlCampaign.Controls.Add(this.chkWeekend);
            this.pnlCampaign.Controls.Add(this.lblCustomerAge);
            this.pnlCampaign.Controls.Add(this.nudCustomerAge);
            this.pnlCampaign.Controls.Add(this.lblCampaignNote);
            this.pnlCampaign.Location = new System.Drawing.Point(24, 24);
            this.pnlCampaign.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlCampaign.Name = "pnlCampaign";
            this.pnlCampaign.Size = new System.Drawing.Size(660, 1006);
            this.pnlCampaign.TabIndex = 0;
            // 
            // lblCampaignHeader
            // 
            this.lblCampaignHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblCampaignHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCampaignHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCampaignHeader.Location = new System.Drawing.Point(0, 0);
            this.lblCampaignHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCampaignHeader.Name = "lblCampaignHeader";
            this.lblCampaignHeader.Size = new System.Drawing.Size(660, 68);
            this.lblCampaignHeader.TabIndex = 0;
            this.lblCampaignHeader.Text = "  KAMPANYA BİLGİLERİ";
            this.lblCampaignHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkStudent
            // 
            this.chkStudent.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkStudent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkStudent.Location = new System.Drawing.Point(30, 96);
            this.chkStudent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkStudent.Name = "chkStudent";
            this.chkStudent.Size = new System.Drawing.Size(596, 60);
            this.chkStudent.TabIndex = 1;
            this.chkStudent.Text = "Öğrenci indirimi";
            this.chkStudent.UseVisualStyleBackColor = true;
            // 
            // chkLoyaltyCard
            // 
            this.chkLoyaltyCard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkLoyaltyCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkLoyaltyCard.Location = new System.Drawing.Point(30, 166);
            this.chkLoyaltyCard.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkLoyaltyCard.Name = "chkLoyaltyCard";
            this.chkLoyaltyCard.Size = new System.Drawing.Size(596, 60);
            this.chkLoyaltyCard.TabIndex = 2;
            this.chkLoyaltyCard.Text = "Sadakat kartı";
            this.chkLoyaltyCard.UseVisualStyleBackColor = true;
            // 
            // lblLoyaltyLevel
            // 
            this.lblLoyaltyLevel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoyaltyLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblLoyaltyLevel.Location = new System.Drawing.Point(30, 242);
            this.lblLoyaltyLevel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblLoyaltyLevel.Name = "lblLoyaltyLevel";
            this.lblLoyaltyLevel.Size = new System.Drawing.Size(596, 48);
            this.lblLoyaltyLevel.TabIndex = 3;
            this.lblLoyaltyLevel.Text = "Üyelik seviyesi";
            this.lblLoyaltyLevel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbLoyaltyLevel
            // 
            this.cmbLoyaltyLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(233)))), ((int)(((byte)(222)))));
            this.cmbLoyaltyLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoyaltyLevel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbLoyaltyLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.cmbLoyaltyLevel.Items.AddRange(new object[] {
            "Standart",
            "Silver",
            "Gold"});
            this.cmbLoyaltyLevel.Location = new System.Drawing.Point(30, 296);
            this.cmbLoyaltyLevel.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cmbLoyaltyLevel.MaxDropDownItems = 12;
            this.cmbLoyaltyLevel.Name = "cmbLoyaltyLevel";
            this.cmbLoyaltyLevel.Size = new System.Drawing.Size(592, 48);
            this.cmbLoyaltyLevel.TabIndex = 4;
            // 
            // lblCoupon
            // 
            this.lblCoupon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCoupon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCoupon.Location = new System.Drawing.Point(30, 388);
            this.lblCoupon.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCoupon.Name = "lblCoupon";
            this.lblCoupon.Size = new System.Drawing.Size(596, 48);
            this.lblCoupon.TabIndex = 5;
            this.lblCoupon.Text = "Kupon kodu";
            this.lblCoupon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCouponCode
            // 
            this.txtCouponCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.txtCouponCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCouponCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCouponCode.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCouponCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.txtCouponCode.Location = new System.Drawing.Point(30, 442);
            this.txtCouponCode.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtCouponCode.Name = "txtCouponCode";
            this.txtCouponCode.Size = new System.Drawing.Size(594, 47);
            this.txtCouponCode.TabIndex = 6;
            // 
            // chkWeekend
            // 
            this.chkWeekend.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkWeekend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.chkWeekend.Location = new System.Drawing.Point(30, 532);
            this.chkWeekend.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chkWeekend.Name = "chkWeekend";
            this.chkWeekend.Size = new System.Drawing.Size(596, 60);
            this.chkWeekend.TabIndex = 7;
            this.chkWeekend.Text = "Hafta sonu kampanyası";
            this.chkWeekend.UseVisualStyleBackColor = true;
            // 
            // lblCustomerAge
            // 
            this.lblCustomerAge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblCustomerAge.Location = new System.Drawing.Point(30, 616);
            this.lblCustomerAge.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCustomerAge.Name = "lblCustomerAge";
            this.lblCustomerAge.Size = new System.Drawing.Size(596, 48);
            this.lblCustomerAge.TabIndex = 8;
            this.lblCustomerAge.Text = "Müşteri yaşı";
            this.lblCustomerAge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudCustomerAge
            // 
            this.nudCustomerAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(252)))), ((int)(((byte)(247)))));
            this.nudCustomerAge.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudCustomerAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.nudCustomerAge.Location = new System.Drawing.Point(30, 670);
            this.nudCustomerAge.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nudCustomerAge.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.nudCustomerAge.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCustomerAge.Name = "nudCustomerAge";
            this.nudCustomerAge.Size = new System.Drawing.Size(596, 47);
            this.nudCustomerAge.TabIndex = 9;
            this.nudCustomerAge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudCustomerAge.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            // 
            // lblCampaignNote
            // 
            this.lblCampaignNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCampaignNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblCampaignNote.Location = new System.Drawing.Point(30, 778);
            this.lblCampaignNote.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCampaignNote.Name = "lblCampaignNote";
            this.lblCampaignNote.Size = new System.Drawing.Size(596, 180);
            this.lblCampaignNote.TabIndex = 10;
            this.lblCampaignNote.Text = "Kampanyalar birleştirilmez. Uygun indirimlerden yalnızca en yüksek olanı uygulanı" +
    "r. Kupon ve üyelik koşulları sağlanmalıdır.";
            this.lblCampaignNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRules
            // 
            this.pnlRules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlRules.Controls.Add(this.lblRulesHeader);
            this.pnlRules.Controls.Add(this.lblRuleTitle0);
            this.pnlRules.Controls.Add(this.lblRuleDetail0);
            this.pnlRules.Controls.Add(this.lblRuleTitle1);
            this.pnlRules.Controls.Add(this.lblRuleDetail1);
            this.pnlRules.Controls.Add(this.lblRuleTitle2);
            this.pnlRules.Controls.Add(this.lblRuleDetail2);
            this.pnlRules.Controls.Add(this.lblRuleTitle3);
            this.pnlRules.Controls.Add(this.lblRuleDetail3);
            this.pnlRules.Controls.Add(this.lblRulesFooter);
            this.pnlRules.Location = new System.Drawing.Point(708, 24);
            this.pnlRules.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlRules.Name = "pnlRules";
            this.pnlRules.Size = new System.Drawing.Size(656, 1006);
            this.pnlRules.TabIndex = 1;
            // 
            // lblRulesHeader
            // 
            this.lblRulesHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblRulesHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRulesHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblRulesHeader.Location = new System.Drawing.Point(0, 0);
            this.lblRulesHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRulesHeader.Name = "lblRulesHeader";
            this.lblRulesHeader.Size = new System.Drawing.Size(656, 68);
            this.lblRulesHeader.TabIndex = 0;
            this.lblRulesHeader.Text = "  KAMPANYA KATALOĞU";
            this.lblRulesHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleTitle0
            // 
            this.lblRuleTitle0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblRuleTitle0.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRuleTitle0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblRuleTitle0.Location = new System.Drawing.Point(24, 96);
            this.lblRuleTitle0.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleTitle0.Name = "lblRuleTitle0";
            this.lblRuleTitle0.Size = new System.Drawing.Size(608, 54);
            this.lblRuleTitle0.TabIndex = 1;
            this.lblRuleTitle0.Text = "Öğrenci  /  %10";
            this.lblRuleTitle0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleDetail0
            // 
            this.lblRuleDetail0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRuleDetail0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblRuleDetail0.Location = new System.Drawing.Point(24, 152);
            this.lblRuleDetail0.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleDetail0.Name = "lblRuleDetail0";
            this.lblRuleDetail0.Size = new System.Drawing.Size(608, 84);
            this.lblRuleDetail0.TabIndex = 2;
            this.lblRuleDetail0.Text = "Öğrenci seçili ve yaş 18–26.";
            this.lblRuleDetail0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleTitle1
            // 
            this.lblRuleTitle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblRuleTitle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRuleTitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblRuleTitle1.Location = new System.Drawing.Point(24, 260);
            this.lblRuleTitle1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleTitle1.Name = "lblRuleTitle1";
            this.lblRuleTitle1.Size = new System.Drawing.Size(608, 54);
            this.lblRuleTitle1.TabIndex = 3;
            this.lblRuleTitle1.Text = "Sadakat  /  %5, %10, %15";
            this.lblRuleTitle1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleDetail1
            // 
            this.lblRuleDetail1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRuleDetail1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblRuleDetail1.Location = new System.Drawing.Point(24, 316);
            this.lblRuleDetail1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleDetail1.Name = "lblRuleDetail1";
            this.lblRuleDetail1.Size = new System.Drawing.Size(608, 84);
            this.lblRuleDetail1.TabIndex = 4;
            this.lblRuleDetail1.Text = "Standart, Silver, Gold; kart gerekli.";
            this.lblRuleDetail1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleTitle2
            // 
            this.lblRuleTitle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblRuleTitle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRuleTitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblRuleTitle2.Location = new System.Drawing.Point(24, 424);
            this.lblRuleTitle2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleTitle2.Name = "lblRuleTitle2";
            this.lblRuleTitle2.Size = new System.Drawing.Size(608, 54);
            this.lblRuleTitle2.TabIndex = 5;
            this.lblRuleTitle2.Text = "BURGER20  /  %20";
            this.lblRuleTitle2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleDetail2
            // 
            this.lblRuleDetail2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRuleDetail2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblRuleDetail2.Location = new System.Drawing.Point(24, 480);
            this.lblRuleDetail2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleDetail2.Name = "lblRuleDetail2";
            this.lblRuleDetail2.Size = new System.Drawing.Size(608, 84);
            this.lblRuleDetail2.TabIndex = 6;
            this.lblRuleDetail2.Text = "En az 600 TL ürün tutarı.";
            this.lblRuleDetail2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleTitle3
            // 
            this.lblRuleTitle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblRuleTitle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRuleTitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblRuleTitle3.Location = new System.Drawing.Point(24, 588);
            this.lblRuleTitle3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleTitle3.Name = "lblRuleTitle3";
            this.lblRuleTitle3.Size = new System.Drawing.Size(608, 54);
            this.lblRuleTitle3.TabIndex = 7;
            this.lblRuleTitle3.Text = "Hafta sonu  /  %8";
            this.lblRuleTitle3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRuleDetail3
            // 
            this.lblRuleDetail3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRuleDetail3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblRuleDetail3.Location = new System.Drawing.Point(24, 644);
            this.lblRuleDetail3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRuleDetail3.Name = "lblRuleDetail3";
            this.lblRuleDetail3.Size = new System.Drawing.Size(608, 84);
            this.lblRuleDetail3.TabIndex = 8;
            this.lblRuleDetail3.Text = "En az 2 menü ve hafta sonu seçili.";
            this.lblRuleDetail3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRulesFooter
            // 
            this.lblRulesFooter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRulesFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblRulesFooter.Location = new System.Drawing.Point(24, 780);
            this.lblRulesFooter.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRulesFooter.Name = "lblRulesFooter";
            this.lblRulesFooter.Size = new System.Drawing.Size(608, 188);
            this.lblRulesFooter.TabIndex = 9;
            this.lblRulesFooter.Text = "İndirimler menü ve ekstra ürün tutarına uygulanır. Teslimat ve öncelikli hazırlık" +
    " ücretleri indirim kapsamı dışındadır.";
            this.lblRulesFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSummary.Controls.Add(this.lblSummaryHeader);
            this.pnlSummary.Controls.Add(this.lblSummaryHint);
            this.pnlSummary.Controls.Add(this.lblMenuPriceTitle);
            this.pnlSummary.Controls.Add(this.lblMenuPrice);
            this.pnlSummary.Controls.Add(this.lblExtrasPriceTitle);
            this.pnlSummary.Controls.Add(this.lblExtrasPrice);
            this.pnlSummary.Controls.Add(this.lblDeliveryFeeTitle);
            this.pnlSummary.Controls.Add(this.lblDeliveryFee);
            this.pnlSummary.Controls.Add(this.lblPriorityFeeTitle);
            this.pnlSummary.Controls.Add(this.lblPriorityFee);
            this.pnlSummary.Controls.Add(this.lblSubtotalTitle);
            this.pnlSummary.Controls.Add(this.lblSubtotal);
            this.pnlSummary.Controls.Add(this.lblDiscountAmountTitle);
            this.pnlSummary.Controls.Add(this.lblDiscountAmount);
            this.pnlSummary.Controls.Add(this.lblChangeTitle);
            this.pnlSummary.Controls.Add(this.lblChange);
            this.pnlSummary.Controls.Add(this.pnlTotal);
            this.pnlSummary.Controls.Add(this.lblStatusTitle);
            this.pnlSummary.Controls.Add(this.lblOrderStatus);
            this.pnlSummary.Controls.Add(this.lblAppliedCampaign);
            this.pnlSummary.Location = new System.Drawing.Point(1508, 252);
            this.pnlSummary.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(696, 1156);
            this.pnlSummary.TabIndex = 2;
            // 
            // lblSummaryHeader
            // 
            this.lblSummaryHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(213)))));
            this.lblSummaryHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSummaryHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblSummaryHeader.Location = new System.Drawing.Point(0, 0);
            this.lblSummaryHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryHeader.Name = "lblSummaryHeader";
            this.lblSummaryHeader.Size = new System.Drawing.Size(696, 68);
            this.lblSummaryHeader.TabIndex = 0;
            this.lblSummaryHeader.Text = "  SİPARİŞ ÖZETİ";
            this.lblSummaryHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSummaryHint
            // 
            this.lblSummaryHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblSummaryHint.Location = new System.Drawing.Point(28, 86);
            this.lblSummaryHint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSummaryHint.Name = "lblSummaryHint";
            this.lblSummaryHint.Size = new System.Drawing.Size(640, 60);
            this.lblSummaryHint.TabIndex = 1;
            this.lblSummaryHint.Text = "Hesaplama sonucu burada görüntülenir.";
            this.lblSummaryHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenuPriceTitle
            // 
            this.lblMenuPriceTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblMenuPriceTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMenuPriceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblMenuPriceTitle.Location = new System.Drawing.Point(28, 162);
            this.lblMenuPriceTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenuPriceTitle.Name = "lblMenuPriceTitle";
            this.lblMenuPriceTitle.Size = new System.Drawing.Size(368, 64);
            this.lblMenuPriceTitle.TabIndex = 2;
            this.lblMenuPriceTitle.Text = "Menü tutarı";
            this.lblMenuPriceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenuPrice
            // 
            this.lblMenuPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblMenuPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMenuPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblMenuPrice.Location = new System.Drawing.Point(396, 162);
            this.lblMenuPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMenuPrice.Name = "lblMenuPrice";
            this.lblMenuPrice.Size = new System.Drawing.Size(272, 64);
            this.lblMenuPrice.TabIndex = 3;
            this.lblMenuPrice.Text = "0,00 TL";
            this.lblMenuPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblExtrasPriceTitle
            // 
            this.lblExtrasPriceTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblExtrasPriceTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExtrasPriceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblExtrasPriceTitle.Location = new System.Drawing.Point(28, 234);
            this.lblExtrasPriceTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExtrasPriceTitle.Name = "lblExtrasPriceTitle";
            this.lblExtrasPriceTitle.Size = new System.Drawing.Size(368, 64);
            this.lblExtrasPriceTitle.TabIndex = 4;
            this.lblExtrasPriceTitle.Text = "Ekstra ürünler";
            this.lblExtrasPriceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExtrasPrice
            // 
            this.lblExtrasPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblExtrasPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblExtrasPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblExtrasPrice.Location = new System.Drawing.Point(396, 234);
            this.lblExtrasPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExtrasPrice.Name = "lblExtrasPrice";
            this.lblExtrasPrice.Size = new System.Drawing.Size(272, 64);
            this.lblExtrasPrice.TabIndex = 5;
            this.lblExtrasPrice.Text = "0,00 TL";
            this.lblExtrasPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDeliveryFeeTitle
            // 
            this.lblDeliveryFeeTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblDeliveryFeeTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDeliveryFeeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblDeliveryFeeTitle.Location = new System.Drawing.Point(28, 306);
            this.lblDeliveryFeeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeliveryFeeTitle.Name = "lblDeliveryFeeTitle";
            this.lblDeliveryFeeTitle.Size = new System.Drawing.Size(368, 64);
            this.lblDeliveryFeeTitle.TabIndex = 6;
            this.lblDeliveryFeeTitle.Text = "Teslimat ücreti";
            this.lblDeliveryFeeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDeliveryFee
            // 
            this.lblDeliveryFee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblDeliveryFee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblDeliveryFee.Location = new System.Drawing.Point(396, 306);
            this.lblDeliveryFee.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeliveryFee.Name = "lblDeliveryFee";
            this.lblDeliveryFee.Size = new System.Drawing.Size(272, 64);
            this.lblDeliveryFee.TabIndex = 7;
            this.lblDeliveryFee.Text = "0,00 TL";
            this.lblDeliveryFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPriorityFeeTitle
            // 
            this.lblPriorityFeeTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblPriorityFeeTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPriorityFeeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblPriorityFeeTitle.Location = new System.Drawing.Point(28, 378);
            this.lblPriorityFeeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPriorityFeeTitle.Name = "lblPriorityFeeTitle";
            this.lblPriorityFeeTitle.Size = new System.Drawing.Size(368, 64);
            this.lblPriorityFeeTitle.TabIndex = 8;
            this.lblPriorityFeeTitle.Text = "Öncelikli hazırlık";
            this.lblPriorityFeeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPriorityFee
            // 
            this.lblPriorityFee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblPriorityFee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPriorityFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblPriorityFee.Location = new System.Drawing.Point(396, 378);
            this.lblPriorityFee.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPriorityFee.Name = "lblPriorityFee";
            this.lblPriorityFee.Size = new System.Drawing.Size(272, 64);
            this.lblPriorityFee.TabIndex = 9;
            this.lblPriorityFee.Text = "0,00 TL";
            this.lblPriorityFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            this.lblSubtotalTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblSubtotalTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblSubtotalTitle.Location = new System.Drawing.Point(28, 450);
            this.lblSubtotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotalTitle.Name = "lblSubtotalTitle";
            this.lblSubtotalTitle.Size = new System.Drawing.Size(368, 64);
            this.lblSubtotalTitle.TabIndex = 10;
            this.lblSubtotalTitle.Text = "Ara toplam";
            this.lblSubtotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblSubtotal.Location = new System.Drawing.Point(396, 450);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(272, 64);
            this.lblSubtotal.TabIndex = 11;
            this.lblSubtotal.Text = "0,00 TL";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountAmountTitle
            // 
            this.lblDiscountAmountTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblDiscountAmountTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscountAmountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblDiscountAmountTitle.Location = new System.Drawing.Point(28, 522);
            this.lblDiscountAmountTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountAmountTitle.Name = "lblDiscountAmountTitle";
            this.lblDiscountAmountTitle.Size = new System.Drawing.Size(368, 64);
            this.lblDiscountAmountTitle.TabIndex = 12;
            this.lblDiscountAmountTitle.Text = "İndirim tutarı";
            this.lblDiscountAmountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountAmount
            // 
            this.lblDiscountAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblDiscountAmount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiscountAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblDiscountAmount.Location = new System.Drawing.Point(396, 522);
            this.lblDiscountAmount.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDiscountAmount.Name = "lblDiscountAmount";
            this.lblDiscountAmount.Size = new System.Drawing.Size(272, 64);
            this.lblDiscountAmount.TabIndex = 13;
            this.lblDiscountAmount.Text = "0,00 TL";
            this.lblDiscountAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblChangeTitle
            // 
            this.lblChangeTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblChangeTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChangeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblChangeTitle.Location = new System.Drawing.Point(28, 594);
            this.lblChangeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblChangeTitle.Name = "lblChangeTitle";
            this.lblChangeTitle.Size = new System.Drawing.Size(368, 64);
            this.lblChangeTitle.TabIndex = 14;
            this.lblChangeTitle.Text = "Para üstü";
            this.lblChangeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChange
            // 
            this.lblChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblChange.Location = new System.Drawing.Point(396, 594);
            this.lblChange.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(272, 64);
            this.lblChange.TabIndex = 15;
            this.lblChange.Text = "0,00 TL";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.pnlTotal.Controls.Add(this.lblTotalTitle);
            this.pnlTotal.Controls.Add(this.lblTotalPrice);
            this.pnlTotal.Location = new System.Drawing.Point(28, 688);
            this.pnlTotal.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(640, 176);
            this.pnlTotal.TabIndex = 16;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblTotalTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTotalTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(600, 52);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "ÖDENECEK TOPLAM";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(20, 66);
            this.lblTotalPrice.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(600, 98);
            this.lblTotalPrice.TabIndex = 1;
            this.lblTotalPrice.Text = "0,00 TL";
            this.lblTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.lblStatusTitle.Location = new System.Drawing.Point(28, 888);
            this.lblStatusTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(640, 50);
            this.lblStatusTitle.TabIndex = 17;
            this.lblStatusTitle.Text = "SİPARİŞ DURUMU";
            this.lblStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOrderStatus
            // 
            this.lblOrderStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(237)))), ((int)(((byte)(227)))));
            this.lblOrderStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblOrderStatus.Location = new System.Drawing.Point(28, 946);
            this.lblOrderStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblOrderStatus.Name = "lblOrderStatus";
            this.lblOrderStatus.Size = new System.Drawing.Size(640, 76);
            this.lblOrderStatus.TabIndex = 18;
            this.lblOrderStatus.Text = "Hesaplama bekleniyor";
            this.lblOrderStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAppliedCampaign
            // 
            this.lblAppliedCampaign.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAppliedCampaign.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(113)))), ((int)(((byte)(108)))));
            this.lblAppliedCampaign.Location = new System.Drawing.Point(28, 1038);
            this.lblAppliedCampaign.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblAppliedCampaign.Name = "lblAppliedCampaign";
            this.lblAppliedCampaign.Size = new System.Drawing.Size(640, 90);
            this.lblAppliedCampaign.TabIndex = 19;
            this.lblAppliedCampaign.Text = "Uygulanan kampanya: —";
            this.lblAppliedCampaign.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCalculate.Location = new System.Drawing.Point(36, 1436);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(700, 90);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "Siparişi Hesapla";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnSummary
            // 
            this.btnSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(87)))), ((int)(((byte)(8)))));
            this.btnSummary.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSummary.FlatAppearance.BorderSize = 0;
            this.btnSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSummary.Location = new System.Drawing.Point(768, 1436);
            this.btnSummary.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnSummary.Name = "btnSummary";
            this.btnSummary.Size = new System.Drawing.Size(700, 90);
            this.btnSummary.TabIndex = 4;
            this.btnSummary.Text = "Sipariş Özeti";
            this.btnSummary.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClear.Location = new System.Drawing.Point(1508, 1436);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(696, 90);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Location = new System.Drawing.Point(0, 1552);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(2240, 58);
            this.pnlFooter.TabIndex = 6;
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblFooter.Location = new System.Drawing.Point(36, 0);
            this.lblFooter.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(2168, 58);
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "URBAN BURGER  |  Kasa uygulaması  •  Modül 03 — Karar Yapıları";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // menuMain
            // 
            this.menuMain.AutoSize = false;
            this.menuMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(36)))));
            this.menuMain.Dock = System.Windows.Forms.DockStyle.None;
            this.menuMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuMain.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.menuMain.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOrder,
            this.mnuCatalog,
            this.mnuHelp});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Padding = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.menuMain.Size = new System.Drawing.Size(2240, 56);
            this.menuMain.TabIndex = 7;
            // 
            // mnuOrder
            // 
            this.mnuOrder.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNewOrder,
            this.mnuCalculate,
            this.mnuSummary,
            this.mnuExit});
            this.mnuOrder.ForeColor = System.Drawing.Color.White;
            this.mnuOrder.Name = "mnuOrder";
            this.mnuOrder.Size = new System.Drawing.Size(115, 48);
            this.mnuOrder.Text = "Sipariş";
            // 
            // mnuNewOrder
            // 
            this.mnuNewOrder.Name = "mnuNewOrder";
            this.mnuNewOrder.Size = new System.Drawing.Size(336, 46);
            this.mnuNewOrder.Text = "Yeni sipariş";
            // 
            // mnuCalculate
            // 
            this.mnuCalculate.Name = "mnuCalculate";
            this.mnuCalculate.Size = new System.Drawing.Size(336, 46);
            this.mnuCalculate.Text = "Siparişi hesapla";
            // 
            // mnuSummary
            // 
            this.mnuSummary.Name = "mnuSummary";
            this.mnuSummary.Size = new System.Drawing.Size(336, 46);
            this.mnuSummary.Text = "Sipariş özeti";
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(336, 46);
            this.mnuExit.Text = "Çıkış";
            // 
            // mnuCatalog
            // 
            this.mnuCatalog.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuProducts,
            this.mnuCampaigns});
            this.mnuCatalog.ForeColor = System.Drawing.Color.White;
            this.mnuCatalog.Name = "mnuCatalog";
            this.mnuCatalog.Size = new System.Drawing.Size(105, 48);
            this.mnuCatalog.Text = "Menü";
            // 
            // mnuProducts
            // 
            this.mnuProducts.Name = "mnuProducts";
            this.mnuProducts.Size = new System.Drawing.Size(322, 46);
            this.mnuProducts.Text = "Ürün kataloğu";
            // 
            // mnuCampaigns
            // 
            this.mnuCampaigns.Name = "mnuCampaigns";
            this.mnuCampaigns.Size = new System.Drawing.Size(322, 46);
            this.mnuCampaigns.Text = "Kampanyalar";
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbout});
            this.mnuHelp.ForeColor = System.Drawing.Color.White;
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(119, 48);
            this.mnuHelp.Text = "Yardım";
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Size = new System.Drawing.Size(388, 46);
            this.mnuAbout.Text = "Uygulama hakkında";
            // 
            // FrmFastFoodOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1120, 805);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(2240, 1559);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tabOrder);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnSummary);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.menuMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MainMenuStrip = this.menuMain;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "FrmFastFoodOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Urban Burger - Sipariş Yönetim Sistemi";
            this.Load += new System.EventHandler(this.FrmFastFoodOrder_Load);
            this.pnlHeader.ResumeLayout(false);
            this.tabOrder.ResumeLayout(false);
            this.tabMenu.ResumeLayout(false);
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.pnlCatalog.ResumeLayout(false);
            this.pnlExtras.ResumeLayout(false);
            this.tabDelivery.ResumeLayout(false);
            this.pnlOptions.ResumeLayout(false);
            this.pnlOptions.PerformLayout();
            this.grpOrderType.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudTableNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistance)).EndInit();
            this.pnlPayment.ResumeLayout(false);
            this.pnlPayment.PerformLayout();
            this.grpPayment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudOrderHour)).EndInit();
            this.tabCampaign.ResumeLayout(false);
            this.pnlCampaign.ResumeLayout(false);
            this.pnlCampaign.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCustomerAge)).EndInit();
            this.pnlRules.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.pnlTotal.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion

        private Panel pnlHeader;
        private Panel pnlAccent;
        private Label lblBrand;
        private Label lblSubtitle;
        private Label lblHeaderTag;
        private TabControl tabOrder;
        private TabPage tabMenu;
        private TabPage tabDelivery;
        private TabPage tabCampaign;
        private Panel pnlOrder;
        private Label lblOrderHeader;
        private Label lblCustomer;
        private Label lblCategory;
        private Label lblMenu;
        private Label lblSize;
        private Label lblQuantity;
        private Label lblDrink;
        private TextBox txtCustomerName;
        private ComboBox cmbCategory;
        private ComboBox cmbMenu;
        private ComboBox cmbMenuSize;
        private NumericUpDown nudQuantity;
        private ComboBox cmbDrink;
        private Label lblOrderHint;
        private Panel pnlCatalog;
        private Label lblCatalogHeader;
        private Label lblCatalogItem0;
        private Label lblCatalogPrice0;
        private Label lblCatalogItem1;
        private Label lblCatalogPrice1;
        private Label lblCatalogItem2;
        private Label lblCatalogPrice2;
        private Label lblCatalogItem3;
        private Label lblCatalogPrice3;
        private Label lblCatalogItem4;
        private Label lblCatalogPrice4;
        private Label lblSizePrices;
        private Panel pnlExtras;
        private Label lblExtrasHeader;
        private CheckBox chkExtraFries;
        private CheckBox chkOnionRings;
        private CheckBox chkExtraDrink;
        private CheckBox chkDessert;
        private CheckBox chkExtraSauce;
        private Panel pnlOptions;
        private Label lblDeliveryHeader;
        private GroupBox grpOrderType;
        private RadioButton rdbDineIn;
        private RadioButton rdbTakeaway;
        private RadioButton rdbDelivery;
        private Label lblTable;
        private NumericUpDown nudTableNumber;
        private Label lblDistance;
        private NumericUpDown nudDistance;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblDeliveryRules;
        private Panel pnlPayment;
        private Label lblPaymentHeader;
        private GroupBox grpPayment;
        private RadioButton rdbCard;
        private RadioButton rdbCash;
        private RadioButton rdbMealCard;
        private Label lblPaid;
        private TextBox txtPaidAmount;
        private Label lblTime;
        private NumericUpDown nudOrderHour;
        private CheckBox chkPriority;
        private CheckBox chkInvoice;
        private Label lblPaymentHint;
        private Panel pnlCampaign;
        private Label lblCampaignHeader;
        private CheckBox chkStudent;
        private CheckBox chkLoyaltyCard;
        private Label lblLoyaltyLevel;
        private ComboBox cmbLoyaltyLevel;
        private Label lblCoupon;
        private TextBox txtCouponCode;
        private CheckBox chkWeekend;
        private Label lblCustomerAge;
        private NumericUpDown nudCustomerAge;
        private Label lblCampaignNote;
        private Panel pnlRules;
        private Label lblRulesHeader;
        private Label lblRuleTitle0;
        private Label lblRuleDetail0;
        private Label lblRuleTitle1;
        private Label lblRuleDetail1;
        private Label lblRuleTitle2;
        private Label lblRuleDetail2;
        private Label lblRuleTitle3;
        private Label lblRuleDetail3;
        private Label lblRulesFooter;
        private Panel pnlSummary;
        private Label lblSummaryHeader;
        private Label lblSummaryHint;
        private Label lblMenuPriceTitle;
        private Label lblMenuPrice;
        private Label lblExtrasPriceTitle;
        private Label lblExtrasPrice;
        private Label lblDeliveryFeeTitle;
        private Label lblDeliveryFee;
        private Label lblPriorityFeeTitle;
        private Label lblPriorityFee;
        private Label lblSubtotalTitle;
        private Label lblSubtotal;
        private Label lblDiscountAmountTitle;
        private Label lblDiscountAmount;
        private Label lblChangeTitle;
        private Label lblChange;
        private Panel pnlTotal;
        private Label lblTotalTitle;
        private Label lblTotalPrice;
        private Label lblStatusTitle;
        private Label lblOrderStatus;
        private Label lblAppliedCampaign;
        private Button btnCalculate;
        private Button btnSummary;
        private Button btnClear;
        private Panel pnlFooter;
        private Label lblFooter;
        private MenuStrip menuMain;
        private ToolStripMenuItem mnuOrder;
        private ToolStripMenuItem mnuNewOrder;
        private ToolStripMenuItem mnuCalculate;
        private ToolStripMenuItem mnuSummary;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuCatalog;
        private ToolStripMenuItem mnuProducts;
        private ToolStripMenuItem mnuCampaigns;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuAbout;
    }
}
