namespace ERP.Views.WinForms.UI.Views.Modules.Quote
{
    partial class FrmQuote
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
            label1 = new Label();
            pnlTitle = new Panel();
            lblIcon = new Label();
            btnMinimize = new Button();
            btnClose = new Button();
            lblQuoteTtile = new Label();
            pnlFooter = new Panel();
            lblSep001 = new Label();
            lblList = new Label();
            pnlList = new Panel();
            icardOrder1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardOrder();
            btnInsert = new Button();
            label2 = new Label();
            pnlDetail = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pnlTitle.SuspendLayout();
            pnlList.SuspendLayout();
            pnlDetail.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 64, 0);
            label1.Location = new Point(10, 263);
            label1.Name = "label1";
            label1.Size = new Size(231, 44);
            label1.TabIndex = 0;
            label1.Text = "// TODO : Hire me";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.FromArgb(15, 76, 129);
            pnlTitle.Controls.Add(lblIcon);
            pnlTitle.Controls.Add(btnMinimize);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Controls.Add(lblQuoteTtile);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(892, 31);
            pnlTitle.TabIndex = 105;
            // 
            // lblIcon
            // 
            lblIcon.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIcon.ForeColor = Color.White;
            lblIcon.Location = new Point(27, 0);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(34, 30);
            lblIcon.TabIndex = 108;
            lblIcon.Text = "";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMinimize
            // 
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Marlett", 8.25F);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Location = new Point(832, 0);
            btnMinimize.Margin = new Padding(4, 3, 4, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(30, 31);
            btnMinimize.TabIndex = 101;
            btnMinimize.Text = "0";
            btnMinimize.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(862, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(30, 31);
            btnClose.TabIndex = 102;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblQuoteTtile
            // 
            lblQuoteTtile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblQuoteTtile.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblQuoteTtile.ForeColor = Color.White;
            lblQuoteTtile.Location = new Point(305, 4);
            lblQuoteTtile.Name = "lblQuoteTtile";
            lblQuoteTtile.Size = new Size(211, 23);
            lblQuoteTtile.TabIndex = 0;
            lblQuoteTtile.Text = "Presupuestos";
            lblQuoteTtile.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(15, 76, 129);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 384);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(892, 4);
            pnlFooter.TabIndex = 106;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.Silver;
            lblSep001.Location = new Point(0, 38);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(835, 2);
            lblSep001.TabIndex = 108;
            // 
            // lblList
            // 
            lblList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblList.BackColor = Color.Transparent;
            lblList.FlatStyle = FlatStyle.Flat;
            lblList.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblList.ForeColor = Color.FromArgb(64, 64, 64);
            lblList.Location = new Point(10, 12);
            lblList.Name = "lblList";
            lblList.Size = new Size(78, 17);
            lblList.TabIndex = 109;
            lblList.Text = " Listado:";
            lblList.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlList
            // 
            pnlList.BackColor = Color.Transparent;
            pnlList.Controls.Add(icardOrder1);
            pnlList.Controls.Add(btnInsert);
            pnlList.Location = new Point(10, 59);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(104, 160);
            pnlList.TabIndex = 110;
            // 
            // icardOrder1
            // 
            icardOrder1.BackColor = Color.Transparent;
            icardOrder1.Location = new Point(0, 0);
            icardOrder1.Margin = new Padding(14, 0, 25, 15);
            icardOrder1.Name = "icardOrder1";
            icardOrder1.Size = new Size(104, 118);
            icardOrder1.TabIndex = 111;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.FromArgb(0, 120, 212);
            btnInsert.Dock = DockStyle.Bottom;
            btnInsert.FlatAppearance.BorderColor = Color.Gray;
            btnInsert.FlatAppearance.BorderSize = 0;
            btnInsert.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnInsert.FlatStyle = FlatStyle.Flat;
            btnInsert.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInsert.ForeColor = Color.White;
            btnInsert.Location = new Point(0, 131);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(104, 29);
            btnInsert.TabIndex = 19;
            btnInsert.Tag = "btnAdd";
            btnInsert.Text = " Añadir";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.BackColor = Color.WhiteSmoke;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(15, 76, 129);
            label2.Location = new Point(679, 263);
            label2.Name = "label2";
            label2.Size = new Size(153, 44);
            label2.TabIndex = 111;
            label2.Text = "Find me on LinkedIn";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDetail
            // 
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlDetail.Controls.Add(flowLayoutPanel1);
            pnlDetail.Controls.Add(label2);
            pnlDetail.Controls.Add(lblSep001);
            pnlDetail.Controls.Add(pnlList);
            pnlDetail.Controls.Add(lblList);
            pnlDetail.Controls.Add(label1);
            pnlDetail.Location = new Point(27, 48);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(835, 314);
            pnlDetail.TabIndex = 112;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(120, 59);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(699, 201);
            flowLayoutPanel1.TabIndex = 112;
            // 
            // FrmQuote
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(892, 388);
            Controls.Add(pnlDetail);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmQuote";
            pnlTitle.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel pnlTitle;
        private Label lblIcon;
        private Button btnMinimize;
        private Button btnClose;
        private Label lblQuoteTtile;
        private Panel pnlFooter;
        private Label lblSep001;
        private Label lblList;
        private Panel pnlList;
        private Controls.ItemCards.Billing.icardOrder icardOrder1;
        private Button btnInsert;
        private Label label2;
        private Panel pnlDetail;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}