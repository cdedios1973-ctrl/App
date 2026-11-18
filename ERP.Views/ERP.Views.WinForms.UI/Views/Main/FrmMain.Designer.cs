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
            lblTitle = new Label();
            lblModulePath = new Label();
            btnMinimize = new Button();
            btnClose = new Button();
            mnuMain = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            tsmClose = new ToolStripMenuItem();
            modulosToolStripMenuItem = new ToolStripMenuItem();
            statusBar = new StatusStrip();
            panel1 = new Panel();
            label7 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            itemCardControl1 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            itemCardControl2 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            label9 = new Label();
            label10 = new Label();
            label8 = new Label();
            pnlHeaderModule = new Panel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnDashBoard = new Button();
            pnlTitle.SuspendLayout();
            mnuMain.SuspendLayout();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlHeaderModule.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.Silver;
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(lblModulePath);
            pnlTitle.Controls.Add(btnMinimize);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(1027, 30);
            pnlTitle.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.AutoSize = true;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(8, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(178, 15);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "user@erp_system:~# mainmenu";
            // 
            // lblModulePath
            // 
            lblModulePath.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblModulePath.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModulePath.Location = new Point(193, 1);
            lblModulePath.Margin = new Padding(4);
            lblModulePath.Name = "lblModulePath";
            lblModulePath.Padding = new Padding(4);
            lblModulePath.Size = new Size(706, 29);
            lblModulePath.TabIndex = 0;
            lblModulePath.Text = "Inicio";
            lblModulePath.TextAlign = ContentAlignment.MiddleCenter;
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
            btnMinimize.Size = new Size(23, 30);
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
            btnClose.Size = new Size(23, 30);
            btnClose.TabIndex = 6;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // mnuMain
            // 
            mnuMain.BackColor = Color.FromArgb(248, 249, 250);
            mnuMain.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, modulosToolStripMenuItem });
            mnuMain.Location = new Point(0, 30);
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
            // modulosToolStripMenuItem
            // 
            modulosToolStripMenuItem.Name = "modulosToolStripMenuItem";
            modulosToolStripMenuItem.Size = new Size(66, 20);
            modulosToolStripMenuItem.Text = "&Modulos";
            // 
            // statusBar
            // 
            statusBar.Location = new Point(0, 746);
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(1027, 22);
            statusBar.TabIndex = 2;
            statusBar.Text = "statusStrip1";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 99);
            panel1.Name = "panel1";
            panel1.Size = new Size(206, 647);
            panel1.TabIndex = 3;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.Font = new Font("Segoe UI", 11.25F);
            label7.ForeColor = Color.FromArgb(64, 64, 64);
            label7.Location = new Point(7, 460);
            label7.Name = "label7";
            label7.Size = new Size(194, 23);
            label7.TabIndex = 7;
            label7.Text = "📁 Documentos";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 11.25F);
            label5.ForeColor = Color.FromArgb(64, 64, 64);
            label5.Location = new Point(33, 138);
            label5.Name = "label5";
            label5.Padding = new Padding(13, 0, 0, 0);
            label5.Size = new Size(156, 23);
            label5.TabIndex = 5;
            label5.Text = "⚙ Configuración";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 11.25F);
            label4.ForeColor = Color.FromArgb(64, 64, 64);
            label4.Location = new Point(33, 108);
            label4.Name = "label4";
            label4.Padding = new Padding(13, 0, 0, 0);
            label4.Size = new Size(156, 23);
            label4.TabIndex = 4;
            label4.Text = "☰ Inventario";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 11.25F);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(33, 79);
            label3.Name = "label3";
            label3.Padding = new Padding(13, 0, 0, 0);
            label3.Size = new Size(156, 23);
            label3.TabIndex = 3;
            label3.Text = "▤ Facturación";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(18, 19);
            label2.Name = "label2";
            label2.Size = new Size(156, 23);
            label2.TabIndex = 2;
            label2.Text = "☰ Mi menu";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 11.25F);
            label1.ForeColor = Color.FromArgb(64, 64, 64);
            label1.Location = new Point(33, 50);
            label1.Name = "label1";
            label1.Padding = new Padding(13, 0, 0, 0);
            label1.Size = new Size(156, 23);
            label1.TabIndex = 1;
            label1.Text = "❐ Administración";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.FromArgb(245, 246, 247);
            flowLayoutPanel1.Controls.Add(itemCardControl1);
            flowLayoutPanel1.Controls.Add(itemCardControl2);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 486);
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
            // label9
            // 
            label9.Font = new Font("Segoe UI", 11.25F);
            label9.ForeColor = Color.FromArgb(64, 64, 64);
            label9.Location = new Point(543, 707);
            label9.Name = "label9";
            label9.Padding = new Padding(13, 0, 0, 0);
            label9.Size = new Size(107, 23);
            label9.TabIndex = 10;
            label9.Text = "A&delante ▶";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.Font = new Font("Segoe UI", 11.25F);
            label10.ForeColor = Color.FromArgb(64, 64, 64);
            label10.Location = new Point(430, 707);
            label10.Name = "label10";
            label10.Padding = new Padding(13, 0, 0, 0);
            label10.Size = new Size(107, 23);
            label10.TabIndex = 9;
            label10.Text = "◀ &Atras";
            label10.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 11.25F);
            label8.ForeColor = Color.FromArgb(64, 64, 64);
            label8.Location = new Point(491, 675);
            label8.Name = "label8";
            label8.Size = new Size(107, 23);
            label8.TabIndex = 8;
            label8.Text = "▤  Archivos";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlHeaderModule
            // 
            pnlHeaderModule.BackColor = Color.FromArgb(245, 246, 247);
            pnlHeaderModule.BorderStyle = BorderStyle.FixedSingle;
            pnlHeaderModule.CausesValidation = false;
            pnlHeaderModule.Controls.Add(button3);
            pnlHeaderModule.Controls.Add(button2);
            pnlHeaderModule.Controls.Add(button1);
            pnlHeaderModule.Controls.Add(lblSearch);
            pnlHeaderModule.Controls.Add(txtSearch);
            pnlHeaderModule.Controls.Add(btnDashBoard);
            pnlHeaderModule.Dock = DockStyle.Top;
            pnlHeaderModule.Location = new Point(0, 54);
            pnlHeaderModule.Name = "pnlHeaderModule";
            pnlHeaderModule.Size = new Size(1027, 45);
            pnlHeaderModule.TabIndex = 0;
            // 
            // button3
            // 
            button3.BackColor = Color.LightGray;
            button3.FlatAppearance.BorderColor = Color.Gray;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(436, 6);
            button3.Name = "button3";
            button3.Size = new Size(106, 30);
            button3.TabIndex = 5;
            button3.Text = "📁 Empresa";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.LightGray;
            button2.FlatAppearance.BorderColor = Color.Gray;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(324, 6);
            button2.Name = "button2";
            button2.Size = new Size(106, 30);
            button2.TabIndex = 4;
            button2.Text = "▤ Roles ";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.LightGray;
            button1.FlatAppearance.BorderColor = Color.Gray;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(212, 6);
            button1.Name = "button1";
            button1.Size = new Size(106, 30);
            button1.TabIndex = 3;
            button1.Text = "❐ Usuarios";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.FlatStyle = FlatStyle.Flat;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.FromArgb(64, 64, 64);
            lblSearch.Location = new Point(724, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(69, 17);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "buscar 🔍";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(224, 224, 224);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(798, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(210, 18);
            txtSearch.TabIndex = 1;
            // 
            // btnDashBoard
            // 
            btnDashBoard.BackColor = Color.LightGray;
            btnDashBoard.FlatAppearance.BorderColor = Color.Gray;
            btnDashBoard.FlatAppearance.BorderSize = 0;
            btnDashBoard.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDashBoard.FlatStyle = FlatStyle.Flat;
            btnDashBoard.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashBoard.Location = new Point(105, 6);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(90, 30);
            btnDashBoard.TabIndex = 0;
            btnDashBoard.Text = "☰ Dash";
            btnDashBoard.UseVisualStyleBackColor = false;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1027, 768);
            Controls.Add(label9);
            Controls.Add(panel1);
            Controls.Add(label10);
            Controls.Add(statusBar);
            Controls.Add(label8);
            Controls.Add(pnlHeaderModule);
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
            panel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            pnlHeaderModule.ResumeLayout(false);
            pnlHeaderModule.PerformLayout();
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
        private Panel panel1;
        private Panel pnlHeaderModule;
        private Label lblModulePath;
        private FlowLayoutPanel flowLayoutPanel1;
        private CardsControls.ItemCardControl itemCardControl1;
        private CardsControls.ItemCardControl itemCardControl2;
        private Label lblTitle;
        private Button btnDashBoard;
        private Label lblSearch;
        private TextBox txtSearch;
        private ToolStripMenuItem modulosToolStripMenuItem;
        private Label label1;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label5;
        private Button button1;
        private Label label9;
        private Label label10;
        private Label label8;
        private Label label7;
        private Button button2;
        private Button button3;
    }
}