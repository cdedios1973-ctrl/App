namespace ERP.Views.WinForms.UI.Views.Main
{
    partial class FrmERPMain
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
            pnlTitle = new Panel();
            btnMinimize = new Button();
            btnClose = new Button();
            mnuMain = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            closeToolStripMenuItem = new ToolStripMenuItem();
            statusBar = new StatusStrip();
            panel1 = new Panel();
            pnlDetail = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            itemCardControl1 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            itemCardControl2 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            pnlHeaderModule = new Panel();
            lblModulePath = new Label();
            pnlTitle.SuspendLayout();
            mnuMain.SuspendLayout();
            pnlDetail.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlHeaderModule.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.Silver;
            pnlTitle.Controls.Add(btnMinimize);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(800, 30);
            pnlTitle.TabIndex = 0;
            // 
            // btnMinimize
            // 
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Marlett", 8.25F, FontStyle.Bold);
            btnMinimize.Location = new Point(754, 0);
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
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Bold);
            btnClose.Location = new Point(777, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 30);
            btnClose.TabIndex = 6;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // mnuMain
            // 
            mnuMain.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            mnuMain.Location = new Point(0, 30);
            mnuMain.Name = "mnuMain";
            mnuMain.Size = new Size(800, 24);
            mnuMain.TabIndex = 1;
            mnuMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { closeToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(80, 20);
            fileToolStripMenuItem.Text = "&Application";
            // 
            // closeToolStripMenuItem
            // 
            closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            closeToolStripMenuItem.Size = new Size(103, 22);
            closeToolStripMenuItem.Text = "&Close";
            // 
            // statusBar
            // 
            statusBar.Location = new Point(0, 428);
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(800, 22);
            statusBar.TabIndex = 2;
            statusBar.Text = "statusStrip1";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 84);
            panel1.Name = "panel1";
            panel1.Size = new Size(206, 344);
            panel1.TabIndex = 3;
            // 
            // pnlDetail
            // 
            pnlDetail.Controls.Add(flowLayoutPanel1);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(206, 84);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(594, 344);
            pnlDetail.TabIndex = 4;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Controls.Add(itemCardControl1);
            flowLayoutPanel1.Controls.Add(itemCardControl2);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(12);
            flowLayoutPanel1.Size = new Size(594, 344);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // itemCardControl1
            // 
            itemCardControl1.Location = new Point(20, 20);
            itemCardControl1.Margin = new Padding(8);
            itemCardControl1.Name = "itemCardControl1";
            itemCardControl1.Size = new Size(77, 110);
            itemCardControl1.TabIndex = 0;
            // 
            // itemCardControl2
            // 
            itemCardControl2.Location = new Point(113, 20);
            itemCardControl2.Margin = new Padding(8);
            itemCardControl2.Name = "itemCardControl2";
            itemCardControl2.Size = new Size(77, 110);
            itemCardControl2.TabIndex = 1;
            // 
            // pnlHeaderModule
            // 
            pnlHeaderModule.BackColor = Color.FromArgb(234, 234, 234);
            pnlHeaderModule.BorderStyle = BorderStyle.FixedSingle;
            pnlHeaderModule.CausesValidation = false;
            pnlHeaderModule.Controls.Add(lblModulePath);
            pnlHeaderModule.Dock = DockStyle.Top;
            pnlHeaderModule.Location = new Point(0, 54);
            pnlHeaderModule.Name = "pnlHeaderModule";
            pnlHeaderModule.Size = new Size(800, 30);
            pnlHeaderModule.TabIndex = 0;
            // 
            // lblModulePath
            // 
            lblModulePath.AutoSize = true;
            lblModulePath.Dock = DockStyle.Left;
            lblModulePath.Font = new Font("Segoe UI Light", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblModulePath.Location = new Point(0, 0);
            lblModulePath.Margin = new Padding(4);
            lblModulePath.Name = "lblModulePath";
            lblModulePath.Padding = new Padding(4);
            lblModulePath.Size = new Size(57, 29);
            lblModulePath.TabIndex = 0;
            lblModulePath.Text = "Home";
            lblModulePath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmERPMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlDetail);
            Controls.Add(panel1);
            Controls.Add(statusBar);
            Controls.Add(pnlHeaderModule);
            Controls.Add(mnuMain);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = mnuMain;
            Name = "FrmERPMain";
            Text = "FrmERPMain";
            pnlTitle.ResumeLayout(false);
            mnuMain.ResumeLayout(false);
            mnuMain.PerformLayout();
            pnlDetail.ResumeLayout(false);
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
        private ToolStripMenuItem closeToolStripMenuItem;
        private StatusStrip statusBar;
        private Panel panel1;
        private Panel pnlDetail;
        private Panel pnlHeaderModule;
        private Label lblModulePath;
        private FlowLayoutPanel flowLayoutPanel1;
        private CardsControls.ItemCardControl itemCardControl1;
        private CardsControls.ItemCardControl itemCardControl2;
    }
}