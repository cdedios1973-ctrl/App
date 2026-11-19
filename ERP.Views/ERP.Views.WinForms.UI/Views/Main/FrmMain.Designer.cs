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
            tsmAbout = new ToolStripMenuItem();
            statusBar = new StatusStrip();
            pnlMenu = new Panel();
            label7 = new Label();
            mnuConfig = new Label();
            mnuStock = new Label();
            mnuBill = new Label();
            label2 = new Label();
            mnuAdmin = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            itemCardControl1 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            itemCardControl2 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            lblForward = new Label();
            lblBack = new Label();
            lblFile = new Label();
            pnlBreads = new Panel();
            txtSearch = new TextBox();
            lblSearch = new Label();
            flpBread = new FlowLayoutPanel();
            ucAdmin1 = new ERP.Views.WinForms.UI.Controls.Breads.ucAdmin();
            btnDashBoard = new Button();
            flpDashBoard = new FlowLayoutPanel();
            pnlNavigation = new Panel();
            pnlTitle.SuspendLayout();
            mnuMain.SuspendLayout();
            pnlMenu.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlBreads.SuspendLayout();
            flpBread.SuspendLayout();
            pnlNavigation.SuspendLayout();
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
            mnuMain.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, tsmAbout });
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
            // tsmAbout
            // 
            tsmAbout.Name = "tsmAbout";
            tsmAbout.Size = new Size(84, 20);
            tsmAbout.Text = "I&nformación";
            // 
            // statusBar
            // 
            statusBar.Location = new Point(206, 746);
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(821, 22);
            statusBar.TabIndex = 2;
            statusBar.Text = "statusStrip1";
            // 
            // pnlMenu
            // 
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(label7);
            pnlMenu.Controls.Add(mnuConfig);
            pnlMenu.Controls.Add(mnuStock);
            pnlMenu.Controls.Add(mnuBill);
            pnlMenu.Controls.Add(label2);
            pnlMenu.Controls.Add(mnuAdmin);
            pnlMenu.Controls.Add(flowLayoutPanel1);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 103);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(206, 665);
            pnlMenu.TabIndex = 3;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.Font = new Font("Segoe UI", 11.25F);
            label7.ForeColor = Color.FromArgb(64, 64, 64);
            label7.Location = new Point(7, 478);
            label7.Name = "label7";
            label7.Size = new Size(194, 23);
            label7.TabIndex = 7;
            label7.Text = "📁 Documentos";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // mnuConfig
            // 
            mnuConfig.Font = new Font("Segoe UI", 11.25F);
            mnuConfig.ForeColor = Color.FromArgb(64, 64, 64);
            mnuConfig.Location = new Point(33, 138);
            mnuConfig.Name = "mnuConfig";
            mnuConfig.Padding = new Padding(13, 0, 0, 0);
            mnuConfig.Size = new Size(156, 23);
            mnuConfig.TabIndex = 5;
            mnuConfig.Text = "⚙ Configuración";
            mnuConfig.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mnuStock
            // 
            mnuStock.Font = new Font("Segoe UI", 11.25F);
            mnuStock.ForeColor = Color.FromArgb(64, 64, 64);
            mnuStock.Location = new Point(33, 108);
            mnuStock.Name = "mnuStock";
            mnuStock.Padding = new Padding(13, 0, 0, 0);
            mnuStock.Size = new Size(156, 23);
            mnuStock.TabIndex = 4;
            mnuStock.Text = "☰ Inventario";
            mnuStock.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mnuBill
            // 
            mnuBill.Font = new Font("Segoe UI", 11.25F);
            mnuBill.ForeColor = Color.FromArgb(64, 64, 64);
            mnuBill.Location = new Point(33, 79);
            mnuBill.Name = "mnuBill";
            mnuBill.Padding = new Padding(13, 0, 0, 0);
            mnuBill.Size = new Size(156, 23);
            mnuBill.TabIndex = 3;
            mnuBill.Text = "▤ Facturación";
            mnuBill.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(18, 19);
            label2.Name = "label2";
            label2.Size = new Size(156, 23);
            label2.TabIndex = 2;
            label2.Text = "☰ ERP Menu";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mnuAdmin
            // 
            mnuAdmin.Font = new Font("Segoe UI", 11.25F);
            mnuAdmin.ForeColor = Color.FromArgb(64, 64, 64);
            mnuAdmin.Location = new Point(33, 50);
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Padding = new Padding(13, 0, 0, 0);
            mnuAdmin.Size = new Size(156, 23);
            mnuAdmin.TabIndex = 1;
            mnuAdmin.Text = "❐ Administración";
            mnuAdmin.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.FromArgb(245, 246, 247);
            flowLayoutPanel1.Controls.Add(itemCardControl1);
            flowLayoutPanel1.Controls.Add(itemCardControl2);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 504);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(12);
            flowLayoutPanel1.Size = new Size(204, 159);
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
            // lblForward
            // 
            lblForward.Font = new Font("Segoe UI", 11.25F);
            lblForward.ForeColor = Color.FromArgb(64, 64, 64);
            lblForward.Location = new Point(424, 5);
            lblForward.Name = "lblForward";
            lblForward.Padding = new Padding(13, 0, 0, 0);
            lblForward.Size = new Size(107, 23);
            lblForward.TabIndex = 10;
            lblForward.Text = "A&delante →";
            lblForward.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBack
            // 
            lblBack.Font = new Font("Segoe UI", 11.25F);
            lblBack.ForeColor = Color.FromArgb(64, 64, 64);
            lblBack.Location = new Point(198, 5);
            lblBack.Name = "lblBack";
            lblBack.Padding = new Padding(13, 0, 0, 0);
            lblBack.Size = new Size(107, 23);
            lblBack.TabIndex = 9;
            lblBack.Text = "← &Atras";
            lblBack.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFile
            // 
            lblFile.Font = new Font("Segoe UI", 11.25F);
            lblFile.ForeColor = Color.FromArgb(64, 64, 64);
            lblFile.Location = new Point(311, 5);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(107, 23);
            lblFile.TabIndex = 8;
            lblFile.Text = "▤  Archivos";
            lblFile.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBreads
            // 
            pnlBreads.BackColor = Color.FromArgb(245, 246, 247);
            pnlBreads.BorderStyle = BorderStyle.FixedSingle;
            pnlBreads.CausesValidation = false;
            pnlBreads.Controls.Add(txtSearch);
            pnlBreads.Controls.Add(lblSearch);
            pnlBreads.Controls.Add(flpBread);
            pnlBreads.Controls.Add(btnDashBoard);
            pnlBreads.Dock = DockStyle.Top;
            pnlBreads.Location = new Point(0, 58);
            pnlBreads.Name = "pnlBreads";
            pnlBreads.Size = new Size(1027, 45);
            pnlBreads.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(224, 224, 224);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(793, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(210, 18);
            txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.FlatStyle = FlatStyle.Flat;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.FromArgb(64, 64, 64);
            lblSearch.Location = new Point(720, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(69, 17);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "🔍 buscar";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpBread
            // 
            flpBread.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flpBread.Controls.Add(ucAdmin1);
            flpBread.Location = new Point(204, 3);
            flpBread.Name = "flpBread";
            flpBread.Size = new Size(510, 37);
            flpBread.TabIndex = 0;
            // 
            // ucAdmin1
            // 
            ucAdmin1.Location = new Point(3, 3);
            ucAdmin1.Name = "ucAdmin1";
            ucAdmin1.Size = new Size(337, 32);
            ucAdmin1.TabIndex = 0;
            // 
            // btnDashBoard
            // 
            btnDashBoard.BackColor = Color.LightGray;
            btnDashBoard.FlatAppearance.BorderColor = Color.Gray;
            btnDashBoard.FlatAppearance.BorderSize = 0;
            btnDashBoard.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDashBoard.FlatStyle = FlatStyle.Flat;
            btnDashBoard.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashBoard.Location = new Point(88, 7);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(90, 30);
            btnDashBoard.TabIndex = 0;
            btnDashBoard.Text = "🏛 Inicio";
            btnDashBoard.UseVisualStyleBackColor = false;
            // 
            // flpDashBoard
            // 
            flpDashBoard.BackColor = Color.WhiteSmoke;
            flpDashBoard.Dock = DockStyle.Fill;
            flpDashBoard.Location = new Point(206, 103);
            flpDashBoard.Name = "flpDashBoard";
            flpDashBoard.Size = new Size(821, 609);
            flpDashBoard.TabIndex = 12;
            // 
            // pnlNavigation
            // 
            pnlNavigation.Controls.Add(lblForward);
            pnlNavigation.Controls.Add(lblFile);
            pnlNavigation.Controls.Add(lblBack);
            pnlNavigation.Dock = DockStyle.Bottom;
            pnlNavigation.Location = new Point(206, 712);
            pnlNavigation.Name = "pnlNavigation";
            pnlNavigation.Size = new Size(821, 34);
            pnlNavigation.TabIndex = 14;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1027, 768);
            Controls.Add(flpDashBoard);
            Controls.Add(pnlNavigation);
            Controls.Add(statusBar);
            Controls.Add(pnlMenu);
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
            flowLayoutPanel1.ResumeLayout(false);
            pnlBreads.ResumeLayout(false);
            pnlBreads.PerformLayout();
            flpBread.ResumeLayout(false);
            pnlNavigation.ResumeLayout(false);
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
        private Label lblSearch;
        private TextBox txtSearch;
        private ToolStripMenuItem tsmAbout;
        private Label mnuAdmin;
        private Label mnuBill;
        private Label label2;
        private Label mnuStock;
        private Label mnuConfig;
        private Label lblForward;
        private Label lblBack;
        private Label lblFile;
        private Label label7;
        private FlowLayoutPanel flpBread;
        private Controls.Breads.ucAdmin ucAdmin1;
        private FlowLayoutPanel flpDashBoard;
        private Panel pnlNavigation;
    }
}