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
            icardConfig1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            icardConfig3 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            icardConfig2 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            icardConfig6 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            icardConfig4 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            icardConfig5 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardConfig();
            lbl01 = new Label();
            lblSep001 = new Label();
            lblSep002 = new Label();
            lbl002 = new Label();
            lblSep003 = new Label();
            lbl003 = new Label();
            SuspendLayout();
            // 
            // icardConfig1
            // 
            icardConfig1.Location = new Point(150, 374);
            icardConfig1.Name = "icardConfig1";
            icardConfig1.Size = new Size(104, 122);
            icardConfig1.TabIndex = 0;
            // 
            // icardConfig3
            // 
            icardConfig3.Location = new Point(336, 213);
            icardConfig3.Name = "icardConfig3";
            icardConfig3.Size = new Size(104, 122);
            icardConfig3.TabIndex = 1;
            // 
            // icardConfig2
            // 
            icardConfig2.Location = new Point(150, 213);
            icardConfig2.Name = "icardConfig2";
            icardConfig2.Size = new Size(104, 122);
            icardConfig2.TabIndex = 0;
            // 
            // icardConfig6
            // 
            icardConfig6.Location = new Point(336, 53);
            icardConfig6.Name = "icardConfig6";
            icardConfig6.Size = new Size(104, 122);
            icardConfig6.TabIndex = 2;
            // 
            // icardConfig4
            // 
            icardConfig4.Location = new Point(150, 53);
            icardConfig4.Name = "icardConfig4";
            icardConfig4.Size = new Size(104, 122);
            icardConfig4.TabIndex = 1;
            // 
            // icardConfig5
            // 
            icardConfig5.Location = new Point(524, 53);
            icardConfig5.Name = "icardConfig5";
            icardConfig5.Size = new Size(104, 122);
            icardConfig5.TabIndex = 0;
            // 
            // lbl01
            // 
            lbl01.AutoSize = true;
            lbl01.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl01.ForeColor = Color.DimGray;
            lbl01.Location = new Point(23, 25);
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
            lblSep001.Location = new Point(26, 40);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(649, 1);
            lblSep001.TabIndex = 4;
            // 
            // lblSep002
            // 
            lblSep002.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep002.BackColor = Color.DarkGray;
            lblSep002.Location = new Point(24, 200);
            lblSep002.Name = "lblSep002";
            lblSep002.Size = new Size(649, 1);
            lblSep002.TabIndex = 6;
            // 
            // lbl002
            // 
            lbl002.AutoSize = true;
            lbl002.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl002.ForeColor = Color.DimGray;
            lbl002.Location = new Point(21, 185);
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
            lblSep003.Location = new Point(24, 361);
            lblSep003.Name = "lblSep003";
            lblSep003.Size = new Size(649, 1);
            lblSep003.TabIndex = 8;
            // 
            // lbl003
            // 
            lbl003.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl003.AutoSize = true;
            lbl003.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl003.ForeColor = Color.DimGray;
            lbl003.Location = new Point(21, 346);
            lbl003.Name = "lbl003";
            lbl003.Size = new Size(71, 15);
            lbl003.TabIndex = 7;
            lbl003.Text = "Facturación";
            lbl003.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblSep003);
            Controls.Add(lbl003);
            Controls.Add(lblSep002);
            Controls.Add(lbl002);
            Controls.Add(lblSep001);
            Controls.Add(lbl01);
            Controls.Add(icardConfig5);
            Controls.Add(icardConfig4);
            Controls.Add(icardConfig6);
            Controls.Add(icardConfig3);
            Controls.Add(icardConfig1);
            Controls.Add(icardConfig2);
            Name = "ucDashboard";
            Size = new Size(702, 541);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ItemCards.icardConfig icardConfig1;
        private ItemCards.icardConfig icardConfig3;
        private ItemCards.icardConfig icardConfig2;
        private ItemCards.icardConfig icardConfig6;
        private ItemCards.icardConfig icardConfig4;
        private ItemCards.icardConfig icardConfig5;
        private Label lbl01;
        private Label lblSep001;
        private Label lblSep002;
        private Label lbl002;
        private Label lblSep003;
        private Label lbl003;
    }
}
