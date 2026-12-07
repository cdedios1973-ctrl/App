namespace ERP.Views.WinForms.UI.Views.Modules.Scanner
{
    partial class FrmFolderWatcher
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
            lblTitle = new Label();
            btnClose = new Button();
            flpFiles = new FlowLayoutPanel();
            btnScan = new Button();
            pnlTitle.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.FromArgb(15, 76, 129);
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.ForeColor = Color.Silver;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Margin = new Padding(4, 3, 4, 3);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(390, 22);
            pnlTitle.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(18, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(175, 13);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Archivos pendientes de procesar";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 9F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnClose.Location = new Point(823, 3);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 23);
            btnClose.TabIndex = 4;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // flpFiles
            // 
            flpFiles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpFiles.AutoScroll = true;
            flpFiles.BorderStyle = BorderStyle.FixedSingle;
            flpFiles.Location = new Point(110, 28);
            flpFiles.Name = "flpFiles";
            flpFiles.Size = new Size(268, 32);
            flpFiles.TabIndex = 5;
            // 
            // btnScan
            // 
            btnScan.BackColor = Color.FromArgb(0, 120, 212);
            btnScan.FlatAppearance.BorderColor = Color.Gray;
            btnScan.FlatAppearance.BorderSize = 0;
            btnScan.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.Font = new Font("Segoe UI", 9.75F);
            btnScan.ForeColor = Color.White;
            btnScan.Location = new Point(12, 28);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(92, 32);
            btnScan.TabIndex = 7;
            btnScan.Tag = "";
            btnScan.Text = " &Escanear";
            btnScan.UseVisualStyleBackColor = false;
            // 
            // FrmFolderWatcher
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 71);
            Controls.Add(btnScan);
            Controls.Add(flpFiles);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmFolderWatcher";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Archivos pendientes";
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitle;
        private Label lblTitle;
        private Button btnClose;
        private FlowLayoutPanel flpFiles;
        private Button btnScan;
    }
}