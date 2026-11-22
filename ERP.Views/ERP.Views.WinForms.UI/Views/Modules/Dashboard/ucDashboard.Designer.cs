namespace ERP.Views.WinForms.UI.Controls.Dashboard
{
    partial class ucDashboard
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lbl01 = new Label();
            lblSep001 = new Label();
            lblSep002 = new Label();
            lbl002 = new Label();
            lblSep003 = new Label();
            lbl003 = new Label();
            flpAdmin = new FlowLayoutPanel();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardUser();
            icardRoles1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardRoles();
            icardBussiness1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardBussiness();
            flowLayoutPanel1 = new FlowLayoutPanel();
            icardOrder1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardOrder();
            icardDeliveryNote1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardDeliveryNote();
            icardBill1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Billing.icardBill();
            flowLayoutPanel2 = new FlowLayoutPanel();
            icardConfig1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            flpAdmin.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // lbl01
            // 
            lbl01.AutoSize = true;
            lbl01.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl01.ForeColor = Color.DimGray;
            lbl01.Location = new Point(23, 34);
            lbl01.Name = "lbl01";
            lbl01.Size = new Size(90, 15);
            lbl01.TabIndex = 3;
            lbl01.Text = "Administración";
            lbl01.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.DarkGray;
            lblSep001.Location = new Point(24, 49);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(717, 1);
            lblSep001.TabIndex = 4;
            // 
            // lblSep002
            // 
            lblSep002.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep002.BackColor = Color.DarkGray;
            lblSep002.Location = new Point(22, 214);
            lblSep002.Name = "lblSep002";
            lblSep002.Size = new Size(717, 1);
            lblSep002.TabIndex = 6;
            // 
            // lbl002
            // 
            lbl002.AutoSize = true;
            lbl002.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl002.ForeColor = Color.DimGray;
            lbl002.Location = new Point(21, 199);
            lbl002.Name = "lbl002";
            lbl002.Size = new Size(71, 15);
            lbl002.TabIndex = 5;
            lbl002.Text = "Facturación";
            lbl002.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSep003
            // 
            lblSep003.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep003.BackColor = Color.DarkGray;
            lblSep003.Location = new Point(22, 380);
            lblSep003.Name = "lblSep003";
            lblSep003.Size = new Size(717, 1);
            lblSep003.TabIndex = 8;
            // 
            // lbl003
            // 
            lbl003.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl003.AutoSize = true;
            lbl003.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl003.ForeColor = Color.DimGray;
            lbl003.Location = new Point(21, 365);
            lbl003.Name = "lbl003";
            lbl003.Size = new Size(84, 15);
            lbl003.TabIndex = 7;
            lbl003.Text = "Configuración";
            lbl003.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpAdmin
            // 
            flpAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpAdmin.Controls.Add(icardUser1);
            flpAdmin.Controls.Add(icardRoles1);
            flpAdmin.Controls.Add(icardBussiness1);
            flpAdmin.Location = new Point(132, 53);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(608, 153);
            flpAdmin.TabIndex = 9;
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
            icardRoles1.Enabled = false;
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
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.Controls.Add(icardOrder1);
            flowLayoutPanel1.Controls.Add(icardDeliveryNote1);
            flowLayoutPanel1.Controls.Add(icardBill1);
            flowLayoutPanel1.Location = new Point(131, 219);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(15, 20, 5, 5);
            flowLayoutPanel1.Size = new Size(608, 153);
            flowLayoutPanel1.TabIndex = 11;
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
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel2.Controls.Add(icardConfig1);
            flowLayoutPanel2.Location = new Point(131, 384);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Padding = new Padding(15, 20, 5, 5);
            flowLayoutPanel2.Size = new Size(608, 153);
            flowLayoutPanel2.TabIndex = 12;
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
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(flpAdmin);
            Controls.Add(lblSep003);
            Controls.Add(lbl003);
            Controls.Add(lblSep002);
            Controls.Add(lbl002);
            Controls.Add(lblSep001);
            Controls.Add(lbl01);
            Name = "ucDashboard";
            Size = new Size(769, 562);
            flpAdmin.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lbl01;
        private Label lblSep001;
        private Label lblSep002;
        private Label lbl002;
        private Label lblSep003;
        private Label lbl003;
        private FlowLayoutPanel flpAdmin;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private ItemCards.icardConfig icardConfig1;
        private ItemCards.icardUser icardUser1;
        private ItemCards.Admin.icardRoles icardRoles1;
        private ItemCards.Admin.icardBussiness icardBussiness1;
        private ItemCards.Billing.icardOrder icardOrder1;
        private ItemCards.Billing.icardDeliveryNote icardDeliveryNote1;
        private ItemCards.Billing.icardBill icardBill1;
    }
}
