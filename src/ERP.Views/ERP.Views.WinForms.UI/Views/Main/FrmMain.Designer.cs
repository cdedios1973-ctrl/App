namespace ERP.Views.WinForms.UI.Views.Main
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            pnlTitle = new Panel();
            btnMinimize = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            lblModulePath = new Label();
            mnuMain = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            tsmScanner = new ToolStripMenuItem();
            tsmClose = new ToolStripMenuItem();
            statusBar = new StatusStrip();
            pnlMenu = new Panel();
            btnToggleMenu = new Button();
            flpMainMenu = new FlowLayoutPanel();
            mnuAdmin = new Label();
            pnlSubAdmin = new Panel();
            btnCompany = new Button();
            btnRoles = new Button();
            btnUsers = new Button();
            mnuBill = new Label();
            pnlSubBilling = new Panel();
            button1 = new Button();
            button2 = new Button();
            btnOrder = new Button();
            btnQuote = new Button();
            mnuStock = new Label();
            mnuConfig = new Label();
            label7 = new Label();
            label2 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnDashboard = new Button();
            flpNavigation = new FlowLayoutPanel();
            pnlDashboard = new Panel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            icardConfig1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            flowLayoutPanel4 = new FlowLayoutPanel();
            icardOrder1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardOrder();
            icardDeliveryNote1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardDeliveryNote();
            icardBill1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardBill();
            flpAdmin = new FlowLayoutPanel();
            icardUser = new ERP.Views.WinForms.UI.Controls.ItemCards.IcardUser();
            icardRoles = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardRoles();
            icardBussiness = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardBussiness();
            lblSep003 = new Label();
            lbl003 = new Label();
            lblSep002 = new Label();
            lbl002 = new Label();
            lblSep001 = new Label();
            lbl01 = new Label();
            pnlWindows = new Panel();
            panel1 = new Panel();
            btnWindows = new Button();
            pnlTitle.SuspendLayout();
            mnuMain.SuspendLayout();
            pnlMenu.SuspendLayout();
            flpMainMenu.SuspendLayout();
            pnlSubAdmin.SuspendLayout();
            pnlSubBilling.SuspendLayout();
            pnlDashboard.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            flpAdmin.SuspendLayout();
            pnlWindows.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.Silver;
            pnlTitle.Controls.Add(btnMinimize);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(lblModulePath);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(1360, 34);
            pnlTitle.TabIndex = 0;
            // 
            // btnMinimize
            // 
            btnMinimize.BackColor = Color.Transparent;
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Marlett", 8.25F);
            btnMinimize.ForeColor = Color.Black;
            btnMinimize.Location = new Point(1289, 0);
            btnMinimize.Margin = new Padding(4, 3, 4, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(35, 34);
            btnMinimize.TabIndex = 5;
            btnMinimize.Text = "0";
            btnMinimize.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(1324, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(36, 34);
            btnClose.TabIndex = 6;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(9, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(178, 15);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "user@erp_system:~# mainmenu";
            // 
            // lblModulePath
            // 
            lblModulePath.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblModulePath.BackColor = Color.Transparent;
            lblModulePath.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModulePath.ForeColor = Color.Black;
            lblModulePath.Location = new Point(508, 1);
            lblModulePath.Margin = new Padding(4);
            lblModulePath.Name = "lblModulePath";
            lblModulePath.Padding = new Padding(4);
            lblModulePath.Size = new Size(405, 33);
            lblModulePath.TabIndex = 0;
            lblModulePath.Text = "Inicio";
            lblModulePath.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // mnuMain
            // 
            mnuMain.BackColor = Color.LightGray;
            mnuMain.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            mnuMain.Location = new Point(0, 34);
            mnuMain.Name = "mnuMain";
            mnuMain.Size = new Size(1360, 24);
            mnuMain.TabIndex = 1;
            mnuMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmScanner, tsmClose });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(75, 20);
            fileToolStripMenuItem.Text = "&Aplicación";
            // 
            // tsmScanner
            // 
            tsmScanner.Name = "tsmScanner";
            tsmScanner.Size = new Size(181, 22);
            tsmScanner.Text = "&Sistema de escanner";
            // 
            // tsmClose
            // 
            tsmClose.Name = "tsmClose";
            tsmClose.Size = new Size(181, 22);
            tsmClose.Text = "&Cerrar";
            // 
            // statusBar
            // 
            statusBar.BackColor = Color.Silver;
            statusBar.Location = new Point(0, 746);
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(1360, 22);
            statusBar.TabIndex = 2;
            statusBar.Text = "statusStrip1";
            statusBar.Visible = false;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(235, 240, 245);
            pnlMenu.Controls.Add(btnToggleMenu);
            pnlMenu.Controls.Add(flpMainMenu);
            pnlMenu.Controls.Add(label7);
            pnlMenu.Controls.Add(label2);
            pnlMenu.Controls.Add(flowLayoutPanel1);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 58);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(206, 710);
            pnlMenu.TabIndex = 3;
            // 
            // btnToggleMenu
            // 
            btnToggleMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggleMenu.Location = new Point(163, 37);
            btnToggleMenu.Name = "btnToggleMenu";
            btnToggleMenu.Size = new Size(37, 23);
            btnToggleMenu.TabIndex = 11;
            btnToggleMenu.Text = "☰";
            btnToggleMenu.UseVisualStyleBackColor = true;
            // 
            // flpMainMenu
            // 
            flpMainMenu.BackColor = Color.Transparent;
            flpMainMenu.Controls.Add(mnuAdmin);
            flpMainMenu.Controls.Add(pnlSubAdmin);
            flpMainMenu.Controls.Add(mnuBill);
            flpMainMenu.Controls.Add(pnlSubBilling);
            flpMainMenu.Controls.Add(mnuStock);
            flpMainMenu.Controls.Add(mnuConfig);
            flpMainMenu.FlowDirection = FlowDirection.TopDown;
            flpMainMenu.Location = new Point(3, 68);
            flpMainMenu.Name = "flpMainMenu";
            flpMainMenu.Size = new Size(197, 427);
            flpMainMenu.TabIndex = 10;
            flpMainMenu.WrapContents = false;
            // 
            // mnuAdmin
            // 
            mnuAdmin.BackColor = Color.Transparent;
            mnuAdmin.Cursor = Cursors.Hand;
            mnuAdmin.FlatStyle = FlatStyle.Flat;
            mnuAdmin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            mnuAdmin.ForeColor = Color.FromArgb(64, 64, 64);
            mnuAdmin.Location = new Point(3, 0);
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Padding = new Padding(6, 0, 0, 0);
            mnuAdmin.Size = new Size(189, 32);
            mnuAdmin.TabIndex = 1;
            mnuAdmin.Text = "📁 Administración";
            mnuAdmin.TextAlign = ContentAlignment.MiddleLeft;
            mnuAdmin.Click += MnuAdmin_Click;
            // 
            // pnlSubAdmin
            // 
            pnlSubAdmin.Controls.Add(btnCompany);
            pnlSubAdmin.Controls.Add(btnRoles);
            pnlSubAdmin.Controls.Add(btnUsers);
            pnlSubAdmin.Location = new Point(20, 36);
            pnlSubAdmin.Margin = new Padding(20, 4, 0, 4);
            pnlSubAdmin.Name = "pnlSubAdmin";
            pnlSubAdmin.RightToLeft = RightToLeft.No;
            pnlSubAdmin.Size = new Size(163, 92);
            pnlSubAdmin.TabIndex = 11;
            pnlSubAdmin.Visible = false;
            // 
            // btnCompany
            // 
            btnCompany.BackColor = Color.Transparent;
            btnCompany.Cursor = Cursors.Hand;
            btnCompany.Dock = DockStyle.Top;
            btnCompany.Enabled = false;
            btnCompany.FlatAppearance.BorderColor = Color.Gray;
            btnCompany.FlatAppearance.BorderSize = 0;
            btnCompany.FlatAppearance.MouseOverBackColor = Color.FromArgb(207, 214, 220);
            btnCompany.FlatStyle = FlatStyle.Flat;
            btnCompany.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCompany.Location = new Point(0, 60);
            btnCompany.Name = "btnCompany";
            btnCompany.Padding = new Padding(2, 0, 0, 0);
            btnCompany.Size = new Size(163, 30);
            btnCompany.TabIndex = 9;
            btnCompany.Tag = "btnCompany";
            btnCompany.Text = "⌂ Empresa";
            btnCompany.TextAlign = ContentAlignment.MiddleLeft;
            btnCompany.UseVisualStyleBackColor = false;
            // 
            // btnRoles
            // 
            btnRoles.BackColor = Color.Transparent;
            btnRoles.Cursor = Cursors.Hand;
            btnRoles.Dock = DockStyle.Top;
            btnRoles.FlatAppearance.BorderColor = Color.Gray;
            btnRoles.FlatAppearance.BorderSize = 0;
            btnRoles.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnRoles.FlatStyle = FlatStyle.Flat;
            btnRoles.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRoles.Location = new Point(0, 30);
            btnRoles.Name = "btnRoles";
            btnRoles.Padding = new Padding(2, 0, 0, 0);
            btnRoles.Size = new Size(163, 30);
            btnRoles.TabIndex = 8;
            btnRoles.Tag = "btnRoles";
            btnRoles.Text = "⚿ Roles ";
            btnRoles.TextAlign = ContentAlignment.MiddleLeft;
            btnRoles.UseVisualStyleBackColor = false;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.Transparent;
            btnUsers.Cursor = Cursors.Hand;
            btnUsers.Dock = DockStyle.Top;
            btnUsers.FlatAppearance.BorderColor = Color.Gray;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUsers.Location = new Point(0, 0);
            btnUsers.Name = "btnUsers";
            btnUsers.Padding = new Padding(2, 0, 0, 0);
            btnUsers.Size = new Size(163, 30);
            btnUsers.TabIndex = 7;
            btnUsers.Tag = "btnUsers";
            btnUsers.Text = " Usuarios";
            btnUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnUsers.UseVisualStyleBackColor = false;
            // 
            // mnuBill
            // 
            mnuBill.BackColor = Color.Transparent;
            mnuBill.Cursor = Cursors.Hand;
            mnuBill.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            mnuBill.ForeColor = Color.FromArgb(64, 64, 64);
            mnuBill.Location = new Point(3, 132);
            mnuBill.Name = "mnuBill";
            mnuBill.Padding = new Padding(6, 0, 0, 0);
            mnuBill.Size = new Size(189, 32);
            mnuBill.TabIndex = 12;
            mnuBill.Text = "📁 Facturación";
            mnuBill.TextAlign = ContentAlignment.MiddleLeft;
            mnuBill.Click += MnuBill_Click;
            // 
            // pnlSubBilling
            // 
            pnlSubBilling.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSubBilling.Controls.Add(button1);
            pnlSubBilling.Controls.Add(button2);
            pnlSubBilling.Controls.Add(btnOrder);
            pnlSubBilling.Controls.Add(btnQuote);
            pnlSubBilling.Location = new Point(20, 168);
            pnlSubBilling.Margin = new Padding(20, 4, 0, 4);
            pnlSubBilling.Name = "pnlSubBilling";
            pnlSubBilling.RightToLeft = RightToLeft.No;
            pnlSubBilling.Size = new Size(130, 120);
            pnlSubBilling.TabIndex = 15;
            pnlSubBilling.Visible = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.Cursor = Cursors.Hand;
            button1.Dock = DockStyle.Top;
            button1.Enabled = false;
            button1.FlatAppearance.BorderColor = Color.Gray;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.LightGray;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(0, 90);
            button1.Name = "button1";
            button1.Padding = new Padding(2, 0, 0, 0);
            button1.Size = new Size(130, 30);
            button1.TabIndex = 9;
            button1.Tag = "";
            button1.Text = " Facturas";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.Cursor = Cursors.Hand;
            button2.Dock = DockStyle.Top;
            button2.Enabled = false;
            button2.FlatAppearance.BorderColor = Color.Gray;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.LightGray;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(0, 60);
            button2.Name = "button2";
            button2.Padding = new Padding(2, 0, 0, 0);
            button2.Size = new Size(130, 30);
            button2.TabIndex = 8;
            button2.Tag = "";
            button2.Text = " Albaranes";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            // 
            // btnOrder
            // 
            btnOrder.BackColor = Color.Transparent;
            btnOrder.Cursor = Cursors.Hand;
            btnOrder.Dock = DockStyle.Top;
            btnOrder.Enabled = false;
            btnOrder.FlatAppearance.BorderColor = Color.Gray;
            btnOrder.FlatAppearance.BorderSize = 0;
            btnOrder.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnOrder.FlatStyle = FlatStyle.Flat;
            btnOrder.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOrder.Location = new Point(0, 30);
            btnOrder.Name = "btnOrder";
            btnOrder.Padding = new Padding(2, 0, 0, 0);
            btnOrder.Size = new Size(130, 30);
            btnOrder.TabIndex = 7;
            btnOrder.Tag = "";
            btnOrder.Text = " Pedidos";
            btnOrder.TextAlign = ContentAlignment.MiddleLeft;
            btnOrder.UseVisualStyleBackColor = false;
            // 
            // btnQuote
            // 
            btnQuote.BackColor = Color.Transparent;
            btnQuote.Cursor = Cursors.Hand;
            btnQuote.Dock = DockStyle.Top;
            btnQuote.FlatAppearance.BorderColor = Color.Gray;
            btnQuote.FlatAppearance.BorderSize = 0;
            btnQuote.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnQuote.FlatStyle = FlatStyle.Flat;
            btnQuote.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuote.Location = new Point(0, 0);
            btnQuote.Name = "btnQuote";
            btnQuote.Padding = new Padding(2, 0, 0, 0);
            btnQuote.Size = new Size(130, 30);
            btnQuote.TabIndex = 16;
            btnQuote.Tag = "btnQuote";
            btnQuote.Text = " Presupuestos";
            btnQuote.TextAlign = ContentAlignment.MiddleLeft;
            btnQuote.UseVisualStyleBackColor = false;
            // 
            // mnuStock
            // 
            mnuStock.BackColor = Color.Transparent;
            mnuStock.Cursor = Cursors.Hand;
            mnuStock.Enabled = false;
            mnuStock.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            mnuStock.ForeColor = Color.FromArgb(64, 64, 64);
            mnuStock.Location = new Point(3, 292);
            mnuStock.Name = "mnuStock";
            mnuStock.Padding = new Padding(6, 0, 0, 0);
            mnuStock.Size = new Size(189, 32);
            mnuStock.TabIndex = 13;
            mnuStock.Text = "📁  Inventario";
            mnuStock.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mnuConfig
            // 
            mnuConfig.BackColor = Color.Transparent;
            mnuConfig.Cursor = Cursors.Hand;
            mnuConfig.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            mnuConfig.ForeColor = Color.FromArgb(64, 64, 64);
            mnuConfig.Location = new Point(3, 324);
            mnuConfig.Name = "mnuConfig";
            mnuConfig.Padding = new Padding(6, 0, 0, 0);
            mnuConfig.Size = new Size(189, 32);
            mnuConfig.TabIndex = 14;
            mnuConfig.Text = "⚙ Configuración";
            mnuConfig.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.SlateGray;
            label7.Location = new Point(3, 526);
            label7.Name = "label7";
            label7.Size = new Size(194, 23);
            label7.TabIndex = 7;
            label7.Text = "📁 Documentos Modelo";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(6, 37);
            label2.Name = "label2";
            label2.Size = new Size(151, 23);
            label2.TabIndex = 2;
            label2.Text = "📁 Repositorio";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.FromArgb(224, 224, 224);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 552);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(12);
            flowLayoutPanel1.Size = new Size(206, 158);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.LightGray;
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderColor = Color.Gray;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.Location = new Point(35, 3);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(95, 30);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "⊞ Inicio";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // flpNavigation
            // 
            flpNavigation.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flpNavigation.BackColor = Color.Transparent;
            flpNavigation.FlowDirection = FlowDirection.TopDown;
            flpNavigation.Location = new Point(26, 43);
            flpNavigation.Name = "flpNavigation";
            flpNavigation.Padding = new Padding(5, 1, 5, 5);
            flpNavigation.Size = new Size(116, 664);
            flpNavigation.TabIndex = 18;
            flpNavigation.WrapContents = false;
            // 
            // pnlDashboard
            // 
            pnlDashboard.BackColor = Color.FromArgb(220, 227, 236);
            pnlDashboard.Controls.Add(flowLayoutPanel3);
            pnlDashboard.Controls.Add(flowLayoutPanel4);
            pnlDashboard.Controls.Add(flpAdmin);
            pnlDashboard.Controls.Add(lblSep003);
            pnlDashboard.Controls.Add(lbl003);
            pnlDashboard.Controls.Add(lblSep002);
            pnlDashboard.Controls.Add(lbl002);
            pnlDashboard.Controls.Add(lblSep001);
            pnlDashboard.Controls.Add(lbl01);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(206, 58);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(20);
            pnlDashboard.Size = new Size(1154, 710);
            pnlDashboard.TabIndex = 0;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel3.Controls.Add(icardConfig1);
            flowLayoutPanel3.Location = new Point(147, 396);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Padding = new Padding(15, 20, 5, 5);
            flowLayoutPanel3.Size = new Size(771, 153);
            flowLayoutPanel3.TabIndex = 21;
            // 
            // icardConfig1
            // 
            icardConfig1.BackColor = Color.Transparent;
            icardConfig1.Enabled = false;
            icardConfig1.Location = new Point(29, 20);
            icardConfig1.Margin = new Padding(14, 0, 25, 15);
            icardConfig1.Name = "icardConfig1";
            icardConfig1.Padding = new Padding(2);
            icardConfig1.Size = new Size(104, 122);
            icardConfig1.TabIndex = 1;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel4.Controls.Add(icardOrder1);
            flowLayoutPanel4.Controls.Add(icardDeliveryNote1);
            flowLayoutPanel4.Controls.Add(icardBill1);
            flowLayoutPanel4.Location = new Point(147, 231);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Padding = new Padding(15, 20, 5, 5);
            flowLayoutPanel4.Size = new Size(771, 153);
            flowLayoutPanel4.TabIndex = 20;
            // 
            // icardOrder1
            // 
            icardOrder1.BackColor = Color.Transparent;
            icardOrder1.Enabled = false;
            icardOrder1.Location = new Point(29, 20);
            icardOrder1.Margin = new Padding(14, 0, 25, 15);
            icardOrder1.Name = "icardOrder1";
            icardOrder1.Size = new Size(104, 122);
            icardOrder1.TabIndex = 3;
            // 
            // icardDeliveryNote1
            // 
            icardDeliveryNote1.BackColor = Color.Transparent;
            icardDeliveryNote1.Enabled = false;
            icardDeliveryNote1.Location = new Point(172, 20);
            icardDeliveryNote1.Margin = new Padding(14, 0, 25, 15);
            icardDeliveryNote1.Name = "icardDeliveryNote1";
            icardDeliveryNote1.Size = new Size(104, 122);
            icardDeliveryNote1.TabIndex = 4;
            // 
            // icardBill1
            // 
            icardBill1.BackColor = Color.Transparent;
            icardBill1.Enabled = false;
            icardBill1.Location = new Point(315, 20);
            icardBill1.Margin = new Padding(14, 0, 25, 15);
            icardBill1.Name = "icardBill1";
            icardBill1.Size = new Size(104, 122);
            icardBill1.TabIndex = 5;
            // 
            // flpAdmin
            // 
            flpAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpAdmin.Controls.Add(icardUser);
            flpAdmin.Controls.Add(icardRoles);
            flpAdmin.Controls.Add(icardBussiness);
            flpAdmin.Location = new Point(148, 65);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(771, 153);
            flpAdmin.TabIndex = 19;
            // 
            // icardUser
            // 
            icardUser.BackColor = Color.Transparent;
            icardUser.Location = new Point(29, 20);
            icardUser.Margin = new Padding(14, 0, 25, 15);
            icardUser.Name = "icardUser";
            icardUser.Size = new Size(104, 122);
            icardUser.TabIndex = 3;
            // 
            // icardRoles
            // 
            icardRoles.BackColor = Color.Transparent;
            icardRoles.Location = new Point(172, 20);
            icardRoles.Margin = new Padding(14, 0, 25, 15);
            icardRoles.Name = "icardRoles";
            icardRoles.Size = new Size(104, 122);
            icardRoles.TabIndex = 4;
            // 
            // icardBussiness
            // 
            icardBussiness.BackColor = Color.Transparent;
            icardBussiness.Enabled = false;
            icardBussiness.Location = new Point(315, 20);
            icardBussiness.Margin = new Padding(14, 0, 25, 15);
            icardBussiness.Name = "icardBussiness";
            icardBussiness.Size = new Size(104, 122);
            icardBussiness.TabIndex = 5;
            // 
            // lblSep003
            // 
            lblSep003.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep003.BackColor = Color.DarkGray;
            lblSep003.Location = new Point(38, 392);
            lblSep003.Name = "lblSep003";
            lblSep003.Size = new Size(880, 1);
            lblSep003.TabIndex = 18;
            // 
            // lbl003
            // 
            lbl003.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl003.AutoSize = true;
            lbl003.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl003.ForeColor = Color.DimGray;
            lbl003.Location = new Point(37, 377);
            lbl003.Name = "lbl003";
            lbl003.Size = new Size(84, 15);
            lbl003.TabIndex = 17;
            lbl003.Text = "Configuración";
            lbl003.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSep002
            // 
            lblSep002.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep002.BackColor = Color.DarkGray;
            lblSep002.Location = new Point(38, 226);
            lblSep002.Name = "lblSep002";
            lblSep002.Size = new Size(880, 1);
            lblSep002.TabIndex = 16;
            // 
            // lbl002
            // 
            lbl002.AutoSize = true;
            lbl002.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl002.ForeColor = Color.DimGray;
            lbl002.Location = new Point(37, 211);
            lbl002.Name = "lbl002";
            lbl002.Size = new Size(71, 15);
            lbl002.TabIndex = 15;
            lbl002.Text = "Facturación";
            lbl002.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.DarkGray;
            lblSep001.Location = new Point(40, 61);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(880, 1);
            lblSep001.TabIndex = 14;
            // 
            // lbl01
            // 
            lbl01.AutoSize = true;
            lbl01.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl01.ForeColor = Color.DimGray;
            lbl01.Location = new Point(39, 46);
            lbl01.Name = "lbl01";
            lbl01.Size = new Size(90, 15);
            lbl01.TabIndex = 13;
            lbl01.Text = "Administración";
            lbl01.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlWindows
            // 
            pnlWindows.BackColor = Color.FromArgb(235, 240, 245);
            pnlWindows.Controls.Add(panel1);
            pnlWindows.Controls.Add(flpNavigation);
            pnlWindows.Dock = DockStyle.Right;
            pnlWindows.Location = new Point(1215, 58);
            pnlWindows.Name = "pnlWindows";
            pnlWindows.Size = new Size(145, 710);
            pnlWindows.TabIndex = 20;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(220, 227, 236);
            panel1.Controls.Add(btnDashboard);
            panel1.Controls.Add(btnWindows);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(139, 36);
            panel1.TabIndex = 0;
            // 
            // btnWindows
            // 
            btnWindows.BackColor = Color.LightGray;
            btnWindows.FlatStyle = FlatStyle.Flat;
            btnWindows.Location = new Point(3, 3);
            btnWindows.Name = "btnWindows";
            btnWindows.Size = new Size(23, 30);
            btnWindows.TabIndex = 19;
            btnWindows.Text = "";
            btnWindows.UseVisualStyleBackColor = false;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1360, 768);
            Controls.Add(pnlWindows);
            Controls.Add(pnlDashboard);
            Controls.Add(pnlMenu);
            Controls.Add(statusBar);
            Controls.Add(mnuMain);
            Controls.Add(pnlTitle);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            IsMdiContainer = true;
            MainMenuStrip = mnuMain;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu principal";
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            mnuMain.ResumeLayout(false);
            mnuMain.PerformLayout();
            pnlMenu.ResumeLayout(false);
            flpMainMenu.ResumeLayout(false);
            pnlSubAdmin.ResumeLayout(false);
            pnlSubBilling.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel4.ResumeLayout(false);
            flpAdmin.ResumeLayout(false);
            pnlWindows.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTitle;
        private Button btnClose;
        private Button btnMinimize;
        private MenuStrip mnuMain;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem tsmClose;
        private StatusStrip statusBar;
        private Panel pnlMenu;
        private Label lblModulePath;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label lblTitle;
        private Button btnDashboard;
        private Label mnuAdmin;
        private Label label2;
        private Label label7;
        private FlowLayoutPanel flpNavigation;
        private FlowLayoutPanel flpMainMenu;
        private Panel pnlSubAdmin;
        private Button btnUsers;
        private Button btnRoles;
        private Button btnCompany;
        private Label mnuBill;
        private Label mnuStock;
        private Label mnuConfig;
        private Panel pnlDashboard;
        private FlowLayoutPanel flowLayoutPanel3;
        private Controls.ItemCards.icardConfig icardConfig1;
        private FlowLayoutPanel flowLayoutPanel4;
        private Controls.ItemCards.Billing.icardOrder icardOrder1;
        private Controls.ItemCards.Billing.icardDeliveryNote icardDeliveryNote1;
        private Controls.ItemCards.Billing.icardBill icardBill1;
        private FlowLayoutPanel flpAdmin;
        private Controls.ItemCards.IcardUser icardUser;
        private Controls.ItemCards.Admin.icardRoles icardRoles;
        private Controls.ItemCards.Admin.icardBussiness icardBussiness;
        private Label lblSep003;
        private Label lbl003;
        private Label lblSep002;
        private Label lbl002;
        private Label lblSep001;
        private Label lbl01;
        private Panel pnlSubBilling;
        private Button button1;
        private Button button2;
        private Button btnOrder;
        private Panel pnlWindows;
        private Button btnWindows;
        private ToolStripMenuItem tsmScanner;
        private Panel panel1;
        private Button btnQuote;
        private Button btnToggleMenu;
    }
}