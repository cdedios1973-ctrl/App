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
            tsmClose = new ToolStripMenuItem();
            statusBar = new StatusStrip();
            pnlMenu = new Panel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            mnuAdmin = new Label();
            pnlSubAdmin = new Panel();
            btnCompany = new Button();
            btnRoles = new Button();
            btnUsers = new Button();
            mnuBill = new Label();
            mnuStock = new Label();
            mnuConfig = new Label();
            lblWindow001 = new Label();
            label7 = new Label();
            label2 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            itemCardControl1 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            pnlBreads = new Panel();
            flpNavigation = new FlowLayoutPanel();
            btnDashboard = new Button();
            pnlWorkZone = new Panel();
            pnlHome = new Panel();
            button2 = new Button();
            label1 = new Label();
            label3 = new Label();
            flowLayoutPanel3 = new FlowLayoutPanel();
            icardConfig1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            flowLayoutPanel4 = new FlowLayoutPanel();
            icardOrder1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardOrder();
            icardDeliveryNote1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardDeliveryNote();
            icardBill1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardBill();
            flpAdmin = new FlowLayoutPanel();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardUser();
            icardRoles1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardRoles();
            icardBussiness1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardBussiness();
            lblSep003 = new Label();
            lbl003 = new Label();
            lblSep002 = new Label();
            lbl002 = new Label();
            lblSep001 = new Label();
            lbl01 = new Label();
            pnlTitle.SuspendLayout();
            mnuMain.SuspendLayout();
            pnlMenu.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            pnlSubAdmin.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlBreads.SuspendLayout();
            pnlHome.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            flpAdmin.SuspendLayout();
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
            pnlTitle.Size = new Size(1027, 34);
            pnlTitle.TabIndex = 0;
            // 
            // btnMinimize
            // 
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Marlett", 8.25F);
            btnMinimize.ForeColor = Color.Black;
            btnMinimize.Location = new Point(981, 0);
            btnMinimize.Margin = new Padding(4, 3, 4, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(23, 34);
            btnMinimize.TabIndex = 5;
            btnMinimize.Text = "0";
            btnMinimize.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(1004, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 34);
            btnClose.TabIndex = 6;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.AutoSize = true;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(8, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(178, 15);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "user@erp_system:~# mainmenu";
            // 
            // lblModulePath
            // 
            lblModulePath.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblModulePath.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModulePath.Location = new Point(341, 1);
            lblModulePath.Margin = new Padding(4);
            lblModulePath.Name = "lblModulePath";
            lblModulePath.Padding = new Padding(4);
            lblModulePath.Size = new Size(401, 33);
            lblModulePath.TabIndex = 0;
            lblModulePath.Text = "Inicio";
            lblModulePath.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // mnuMain
            // 
            mnuMain.BackColor = Color.FromArgb(248, 249, 250);
            mnuMain.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            mnuMain.Location = new Point(0, 34);
            mnuMain.Name = "mnuMain";
            mnuMain.Size = new Size(1027, 24);
            mnuMain.TabIndex = 1;
            mnuMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmClose });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(75, 20);
            fileToolStripMenuItem.Text = "&Aplicación";
            // 
            // tsmClose
            // 
            tsmClose.Name = "tsmClose";
            tsmClose.Size = new Size(106, 22);
            tsmClose.Text = "&Cerrar";
            // 
            // statusBar
            // 
            statusBar.Location = new Point(0, 746);
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(1027, 22);
            statusBar.TabIndex = 2;
            statusBar.Text = "statusStrip1";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(245, 246, 247);
            pnlMenu.Controls.Add(flowLayoutPanel2);
            pnlMenu.Controls.Add(lblWindow001);
            pnlMenu.Controls.Add(label7);
            pnlMenu.Controls.Add(label2);
            pnlMenu.Controls.Add(flowLayoutPanel1);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 103);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(206, 643);
            pnlMenu.TabIndex = 3;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(mnuAdmin);
            flowLayoutPanel2.Controls.Add(pnlSubAdmin);
            flowLayoutPanel2.Controls.Add(mnuBill);
            flowLayoutPanel2.Controls.Add(mnuStock);
            flowLayoutPanel2.Controls.Add(mnuConfig);
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Location = new Point(8, 69);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(192, 248);
            flowLayoutPanel2.TabIndex = 10;
            flowLayoutPanel2.WrapContents = false;
            // 
            // mnuAdmin
            // 
            mnuAdmin.Font = new Font("Segoe UI", 11.25F);
            mnuAdmin.ForeColor = Color.FromArgb(64, 64, 64);
            mnuAdmin.Location = new Point(3, 0);
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Padding = new Padding(13, 0, 0, 0);
            mnuAdmin.Size = new Size(189, 23);
            mnuAdmin.TabIndex = 1;
            mnuAdmin.Text = "▤  Administración";
            mnuAdmin.TextAlign = ContentAlignment.MiddleLeft;
            mnuAdmin.Click += mnuAdmin_Click;
            // 
            // pnlSubAdmin
            // 
            pnlSubAdmin.Controls.Add(btnCompany);
            pnlSubAdmin.Controls.Add(btnRoles);
            pnlSubAdmin.Controls.Add(btnUsers);
            pnlSubAdmin.Location = new Point(45, 26);
            pnlSubAdmin.Margin = new Padding(45, 3, 3, 3);
            pnlSubAdmin.Name = "pnlSubAdmin";
            pnlSubAdmin.RightToLeft = RightToLeft.No;
            pnlSubAdmin.Size = new Size(146, 109);
            pnlSubAdmin.TabIndex = 11;
            pnlSubAdmin.Visible = false;
            // 
            // btnCompany
            // 
            btnCompany.BackColor = Color.FromArgb(248, 248, 248);
            btnCompany.FlatAppearance.BorderColor = Color.Gray;
            btnCompany.FlatAppearance.BorderSize = 0;
            btnCompany.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnCompany.FlatStyle = FlatStyle.Flat;
            btnCompany.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCompany.Location = new Point(4, 75);
            btnCompany.Name = "btnCompany";
            btnCompany.Size = new Size(129, 30);
            btnCompany.TabIndex = 9;
            btnCompany.Tag = "btnCompany";
            btnCompany.Text = "⌂ Empresa";
            btnCompany.TextAlign = ContentAlignment.MiddleLeft;
            btnCompany.UseVisualStyleBackColor = false;
            // 
            // btnRoles
            // 
            btnRoles.BackColor = Color.FromArgb(248, 248, 248);
            btnRoles.FlatAppearance.BorderColor = Color.Gray;
            btnRoles.FlatAppearance.BorderSize = 0;
            btnRoles.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnRoles.FlatStyle = FlatStyle.Flat;
            btnRoles.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRoles.Location = new Point(4, 39);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(129, 30);
            btnRoles.TabIndex = 8;
            btnRoles.Tag = "btnRoles";
            btnRoles.Text = "⚿ Roles ";
            btnRoles.TextAlign = ContentAlignment.MiddleLeft;
            btnRoles.UseVisualStyleBackColor = false;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.FromArgb(248, 248, 248);
            btnUsers.FlatAppearance.BorderColor = Color.Gray;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUsers.Location = new Point(4, 3);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(129, 30);
            btnUsers.TabIndex = 7;
            btnUsers.Tag = "btnUsers";
            btnUsers.Text = " Usuarios";
            btnUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnUsers.UseVisualStyleBackColor = false;
            // 
            // mnuBill
            // 
            mnuBill.Font = new Font("Segoe UI", 11.25F);
            mnuBill.ForeColor = Color.FromArgb(64, 64, 64);
            mnuBill.Location = new Point(3, 138);
            mnuBill.Name = "mnuBill";
            mnuBill.Padding = new Padding(13, 0, 0, 0);
            mnuBill.Size = new Size(189, 23);
            mnuBill.TabIndex = 12;
            mnuBill.Text = "☷  Facturación";
            mnuBill.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mnuStock
            // 
            mnuStock.Font = new Font("Segoe UI", 11.25F);
            mnuStock.ForeColor = Color.FromArgb(64, 64, 64);
            mnuStock.Location = new Point(3, 161);
            mnuStock.Name = "mnuStock";
            mnuStock.Padding = new Padding(13, 0, 0, 0);
            mnuStock.Size = new Size(189, 23);
            mnuStock.TabIndex = 13;
            mnuStock.Text = "☰  Inventario";
            mnuStock.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mnuConfig
            // 
            mnuConfig.Font = new Font("Segoe UI", 11.25F);
            mnuConfig.ForeColor = Color.FromArgb(64, 64, 64);
            mnuConfig.Location = new Point(3, 184);
            mnuConfig.Name = "mnuConfig";
            mnuConfig.Padding = new Padding(13, 0, 0, 0);
            mnuConfig.Size = new Size(189, 23);
            mnuConfig.TabIndex = 14;
            mnuConfig.Text = "⚙ Configuración";
            mnuConfig.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblWindow001
            // 
            lblWindow001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWindow001.BackColor = Color.FromArgb(230, 230, 230);
            lblWindow001.Cursor = Cursors.Hand;
            lblWindow001.FlatStyle = FlatStyle.Flat;
            lblWindow001.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblWindow001.ForeColor = Color.FromArgb(64, 64, 64);
            lblWindow001.Location = new Point(68, 419);
            lblWindow001.Name = "lblWindow001";
            lblWindow001.Size = new Size(85, 23);
            lblWindow001.TabIndex = 9;
            lblWindow001.Text = "⊞ Inicio";
            lblWindow001.TextAlign = ContentAlignment.MiddleCenter;
            lblWindow001.Visible = false;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.BackColor = Color.FromArgb(230, 230, 230);
            label7.Font = new Font("Segoe UI", 11.25F);
            label7.ForeColor = Color.FromArgb(64, 64, 64);
            label7.Location = new Point(0, 459);
            label7.Name = "label7";
            label7.Size = new Size(203, 23);
            label7.TabIndex = 7;
            label7.Text = "📁 Documentos";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(22, 41);
            label2.Name = "label2";
            label2.Size = new Size(156, 23);
            label2.TabIndex = 2;
            label2.Text = "☰ ERP Menu";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.FromArgb(245, 246, 247);
            flowLayoutPanel1.Controls.Add(itemCardControl1);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 484);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(12);
            flowLayoutPanel1.Size = new Size(206, 159);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // itemCardControl1
            // 
            itemCardControl1.Location = new Point(20, 20);
            itemCardControl1.Margin = new Padding(8);
            itemCardControl1.Name = "itemCardControl1";
            itemCardControl1.Size = new Size(65, 92);
            itemCardControl1.TabIndex = 0;
            // 
            // pnlBreads
            // 
            pnlBreads.BackColor = Color.FromArgb(245, 246, 247);
            pnlBreads.BorderStyle = BorderStyle.FixedSingle;
            pnlBreads.CausesValidation = false;
            pnlBreads.Controls.Add(flpNavigation);
            pnlBreads.Controls.Add(btnDashboard);
            pnlBreads.Dock = DockStyle.Top;
            pnlBreads.Location = new Point(0, 58);
            pnlBreads.Name = "pnlBreads";
            pnlBreads.Size = new Size(1027, 45);
            pnlBreads.TabIndex = 0;
            // 
            // flpNavigation
            // 
            flpNavigation.Location = new Point(205, 5);
            flpNavigation.Name = "flpNavigation";
            flpNavigation.Padding = new Padding(5);
            flpNavigation.Size = new Size(816, 34);
            flpNavigation.TabIndex = 18;
            flpNavigation.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(230, 230, 230);
            btnDashboard.FlatAppearance.BorderColor = Color.Gray;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.Location = new Point(100, 7);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(98, 30);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "⊞ Inicio";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // pnlWorkZone
            // 
            pnlWorkZone.Dock = DockStyle.Bottom;
            pnlWorkZone.Location = new Point(206, 706);
            pnlWorkZone.Name = "pnlWorkZone";
            pnlWorkZone.Padding = new Padding(20);
            pnlWorkZone.Size = new Size(821, 40);
            pnlWorkZone.TabIndex = 16;
            // 
            // pnlHome
            // 
            pnlHome.Controls.Add(button2);
            pnlHome.Controls.Add(label1);
            pnlHome.Controls.Add(label3);
            pnlHome.Controls.Add(flowLayoutPanel3);
            pnlHome.Controls.Add(flowLayoutPanel4);
            pnlHome.Controls.Add(flpAdmin);
            pnlHome.Controls.Add(lblSep003);
            pnlHome.Controls.Add(lbl003);
            pnlHome.Controls.Add(lblSep002);
            pnlHome.Controls.Add(lbl002);
            pnlHome.Controls.Add(lblSep001);
            pnlHome.Controls.Add(lbl01);
            pnlHome.Dock = DockStyle.Fill;
            pnlHome.Location = new Point(206, 103);
            pnlHome.Name = "pnlHome";
            pnlHome.Padding = new Padding(20);
            pnlHome.Size = new Size(821, 603);
            pnlHome.TabIndex = 0;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.FlatAppearance.BorderColor = Color.Silver;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Marlett", 8.25F);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(786, 7);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(23, 21);
            button2.TabIndex = 25;
            button2.Text = "0";
            button2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.FlatStyle = FlatStyle.Flat;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(38, 6);
            label1.Name = "label1";
            label1.Size = new Size(292, 15);
            label1.TabIndex = 23;
            label1.Text = "root@erp_system:~/erp#";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.BackColor = Color.Gray;
            label3.Location = new Point(39, 26);
            label3.Name = "label3";
            label3.Size = new Size(737, 1);
            label3.TabIndex = 22;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel3.Controls.Add(icardConfig1);
            flowLayoutPanel3.Location = new Point(146, 416);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Padding = new Padding(15, 20, 5, 5);
            flowLayoutPanel3.Size = new Size(626, 153);
            flowLayoutPanel3.TabIndex = 21;
            // 
            // icardConfig1
            // 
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
            flowLayoutPanel4.Location = new Point(146, 251);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Padding = new Padding(15, 20, 5, 5);
            flowLayoutPanel4.Size = new Size(626, 153);
            flowLayoutPanel4.TabIndex = 20;
            // 
            // icardOrder1
            // 
            icardOrder1.Enabled = false;
            icardOrder1.Location = new Point(29, 20);
            icardOrder1.Margin = new Padding(14, 0, 25, 15);
            icardOrder1.Name = "icardOrder1";
            icardOrder1.Size = new Size(104, 122);
            icardOrder1.TabIndex = 3;
            // 
            // icardDeliveryNote1
            // 
            icardDeliveryNote1.Enabled = false;
            icardDeliveryNote1.Location = new Point(172, 20);
            icardDeliveryNote1.Margin = new Padding(14, 0, 25, 15);
            icardDeliveryNote1.Name = "icardDeliveryNote1";
            icardDeliveryNote1.Size = new Size(104, 122);
            icardDeliveryNote1.TabIndex = 4;
            // 
            // icardBill1
            // 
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
            flpAdmin.Controls.Add(icardUser1);
            flpAdmin.Controls.Add(icardRoles1);
            flpAdmin.Controls.Add(icardBussiness1);
            flpAdmin.Location = new Point(147, 85);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(626, 153);
            flpAdmin.TabIndex = 19;
            // 
            // icardUser1
            // 
            icardUser1.Location = new Point(29, 20);
            icardUser1.Margin = new Padding(14, 0, 25, 15);
            icardUser1.Name = "icardUser1";
            icardUser1.Size = new Size(104, 122);
            icardUser1.TabIndex = 3;
            // 
            // icardRoles1
            // 
            icardRoles1.Location = new Point(172, 20);
            icardRoles1.Margin = new Padding(14, 0, 25, 15);
            icardRoles1.Name = "icardRoles1";
            icardRoles1.Size = new Size(104, 122);
            icardRoles1.TabIndex = 4;
            // 
            // icardBussiness1
            // 
            icardBussiness1.Enabled = false;
            icardBussiness1.Location = new Point(315, 20);
            icardBussiness1.Margin = new Padding(14, 0, 25, 15);
            icardBussiness1.Name = "icardBussiness1";
            icardBussiness1.Size = new Size(104, 122);
            icardBussiness1.TabIndex = 5;
            // 
            // lblSep003
            // 
            lblSep003.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep003.BackColor = Color.DarkGray;
            lblSep003.Location = new Point(37, 412);
            lblSep003.Name = "lblSep003";
            lblSep003.Size = new Size(735, 1);
            lblSep003.TabIndex = 18;
            // 
            // lbl003
            // 
            lbl003.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl003.AutoSize = true;
            lbl003.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl003.ForeColor = Color.DimGray;
            lbl003.Location = new Point(36, 397);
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
            lblSep002.Location = new Point(37, 246);
            lblSep002.Name = "lblSep002";
            lblSep002.Size = new Size(735, 1);
            lblSep002.TabIndex = 16;
            // 
            // lbl002
            // 
            lbl002.AutoSize = true;
            lbl002.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl002.ForeColor = Color.DimGray;
            lbl002.Location = new Point(36, 231);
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
            lblSep001.Location = new Point(39, 81);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(735, 1);
            lblSep001.TabIndex = 14;
            // 
            // lbl01
            // 
            lbl01.AutoSize = true;
            lbl01.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl01.ForeColor = Color.DimGray;
            lbl01.Location = new Point(38, 66);
            lbl01.Name = "lbl01";
            lbl01.Size = new Size(90, 15);
            lbl01.TabIndex = 13;
            lbl01.Text = "Administración";
            lbl01.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1027, 768);
            Controls.Add(pnlHome);
            Controls.Add(pnlWorkZone);
            Controls.Add(pnlMenu);
            Controls.Add(statusBar);
            Controls.Add(pnlBreads);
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
            flowLayoutPanel2.ResumeLayout(false);
            pnlSubAdmin.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            pnlBreads.ResumeLayout(false);
            pnlHome.ResumeLayout(false);
            pnlHome.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel4.ResumeLayout(false);
            flpAdmin.ResumeLayout(false);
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
        private Panel pnlBreads;
        private Label lblModulePath;
        private FlowLayoutPanel flowLayoutPanel1;
        private CardsControls.ItemCardControl itemCardControl1;
        private Label lblTitle;
        private Button btnDashboard;
        private Label mnuAdmin;
        private Label label2;
        private Label lblWindow001;
        private Label label7;
        private Panel pnlWorkZone;
        private FlowLayoutPanel flpNavigation;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel pnlSubAdmin;
        private Button btnUsers;
        private Button btnRoles;
        private Button btnCompany;
        private Label mnuBill;
        private Label mnuStock;
        private Label mnuConfig;
        private Panel pnlHome;
        private FlowLayoutPanel flowLayoutPanel3;
        private Controls.ItemCards.icardConfig icardConfig1;
        private FlowLayoutPanel flowLayoutPanel4;
        private Controls.ItemCards.Billing.icardOrder icardOrder1;
        private Controls.ItemCards.Billing.icardDeliveryNote icardDeliveryNote1;
        private Controls.ItemCards.Billing.icardBill icardBill1;
        private FlowLayoutPanel flpAdmin;
        private Controls.ItemCards.icardUser icardUser1;
        private Controls.ItemCards.Admin.icardRoles icardRoles1;
        private Controls.ItemCards.Admin.icardBussiness icardBussiness1;
        private Label lblSep003;
        private Label lbl003;
        private Label lblSep002;
        private Label lbl002;
        private Label lblSep001;
        private Label lbl01;
        private Label label1;
        private Label label3;
        private Button button2;
    }
}