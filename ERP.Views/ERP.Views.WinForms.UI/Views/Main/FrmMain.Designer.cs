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
            itemCardControl2 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            pnlBreads = new Panel();
            btnDashBoard = new Button();
            pnlDashboard = new Panel();
            ucDashboard1 = new ERP.Views.WinForms.UI.Controls.Dashboard.ucDashboard();
            flpNavigation = new FlowLayoutPanel();
            pnlTitle.SuspendLayout();
            mnuMain.SuspendLayout();
            pnlMenu.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            pnlSubAdmin.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlBreads.SuspendLayout();
            pnlDashboard.SuspendLayout();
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
            mnuAdmin.Text = "❐ Administración";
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
            btnCompany.Text = "📊 Empresa";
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
            btnRoles.Text = "🔐 Roles ";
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
            btnUsers.Text = "\U0001f9d1 Usuarios";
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
            mnuBill.Text = "▤ Facturación";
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
            mnuStock.Text = "☰ Inventario";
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
            lblWindow001.Location = new Point(92, 435);
            lblWindow001.Name = "lblWindow001";
            lblWindow001.Padding = new Padding(13, 0, 0, 0);
            lblWindow001.Size = new Size(107, 23);
            lblWindow001.TabIndex = 9;
            lblWindow001.Text = "Dashboard";
            lblWindow001.TextAlign = ContentAlignment.MiddleLeft;
            lblWindow001.Visible = false;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.Font = new Font("Segoe UI", 11.25F);
            label7.ForeColor = Color.FromArgb(64, 64, 64);
            label7.Location = new Point(7, 458);
            label7.Name = "label7";
            label7.Size = new Size(196, 23);
            label7.TabIndex = 7;
            label7.Text = "📁 Documentos";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(25, 43);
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
            flowLayoutPanel1.Controls.Add(itemCardControl2);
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
            // itemCardControl2
            // 
            itemCardControl2.Location = new Point(101, 20);
            itemCardControl2.Margin = new Padding(8);
            itemCardControl2.Name = "itemCardControl2";
            itemCardControl2.Size = new Size(77, 92);
            itemCardControl2.TabIndex = 1;
            // 
            // pnlBreads
            // 
            pnlBreads.BackColor = Color.FromArgb(245, 246, 247);
            pnlBreads.BorderStyle = BorderStyle.FixedSingle;
            pnlBreads.CausesValidation = false;
            pnlBreads.Controls.Add(flpNavigation);
            pnlBreads.Controls.Add(btnDashBoard);
            pnlBreads.Dock = DockStyle.Top;
            pnlBreads.Location = new Point(0, 58);
            pnlBreads.Name = "pnlBreads";
            pnlBreads.Size = new Size(1027, 45);
            pnlBreads.TabIndex = 0;
            // 
            // btnDashBoard
            // 
            btnDashBoard.BackColor = Color.LightGray;
            btnDashBoard.FlatAppearance.BorderColor = Color.Gray;
            btnDashBoard.FlatAppearance.BorderSize = 0;
            btnDashBoard.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDashBoard.FlatStyle = FlatStyle.Flat;
            btnDashBoard.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashBoard.Location = new Point(91, 7);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(107, 30);
            btnDashBoard.TabIndex = 0;
            btnDashBoard.Text = "🏚 Inicio";
            btnDashBoard.UseVisualStyleBackColor = false;
            // 
            // pnlDashboard
            // 
            pnlDashboard.Controls.Add(ucDashboard1);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(206, 103);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(20);
            pnlDashboard.Size = new Size(821, 643);
            pnlDashboard.TabIndex = 16;
            // 
            // ucDashboard1
            // 
            ucDashboard1.BackColor = Color.White;
            ucDashboard1.Dock = DockStyle.Fill;
            ucDashboard1.Location = new Point(20, 20);
            ucDashboard1.Name = "ucDashboard1";
            ucDashboard1.Size = new Size(781, 603);
            ucDashboard1.TabIndex = 0;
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
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1027, 768);
            Controls.Add(pnlDashboard);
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
            MdiChildActivate += FrmMain_MdiChildActivate;
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            mnuMain.ResumeLayout(false);
            mnuMain.PerformLayout();
            pnlMenu.ResumeLayout(false);
            flowLayoutPanel2.ResumeLayout(false);
            pnlSubAdmin.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            pnlBreads.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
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
        private CardsControls.ItemCardControl itemCardControl2;
        private Label lblTitle;
        private Button btnDashBoard;
        private Label mnuAdmin;
        private Label label2;
        private Label lblWindow001;
        private Label label7;
        private Panel pnlDashboard;
        private Controls.Dashboard.ucDashboard ucDashboard1;
        private FlowLayoutPanel flpNavigation;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel pnlSubAdmin;
        private Button btnUsers;
        private Button btnRoles;
        private Button btnCompany;
        private Label mnuBill;
        private Label mnuStock;
        private Label mnuConfig;
    }
}