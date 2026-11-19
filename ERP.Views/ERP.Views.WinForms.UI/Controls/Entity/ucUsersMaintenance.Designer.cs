namespace ERP.Views.WinForms.UI.Controls.Entity
{
    partial class ucUsersMaintenance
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
            btnClose = new Button();
            flpAdmin = new FlowLayoutPanel();
            lblSep001 = new Label();
            itemCardControl1 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            itemCardControl2 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            lblWindow001 = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            flpAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(716, 4);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 27);
            btnClose.TabIndex = 14;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // flpAdmin
            // 
            flpAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpAdmin.Controls.Add(itemCardControl1);
            flpAdmin.Controls.Add(itemCardControl2);
            flpAdmin.Location = new Point(132, 53);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(608, 493);
            flpAdmin.TabIndex = 13;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.DarkGray;
            lblSep001.Location = new Point(24, 49);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(717, 1);
            lblSep001.TabIndex = 12;
            // 
            // itemCardControl1
            // 
            itemCardControl1.Location = new Point(15, 20);
            itemCardControl1.Margin = new Padding(0, 0, 20, 15);
            itemCardControl1.Name = "itemCardControl1";
            itemCardControl1.Size = new Size(77, 89);
            itemCardControl1.TabIndex = 0;
            // 
            // itemCardControl2
            // 
            itemCardControl2.Location = new Point(112, 20);
            itemCardControl2.Margin = new Padding(0, 0, 20, 15);
            itemCardControl2.Name = "itemCardControl2";
            itemCardControl2.Size = new Size(77, 89);
            itemCardControl2.TabIndex = 1;
            // 
            // lblWindow001
            // 
            lblWindow001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWindow001.BackColor = Color.FromArgb(230, 230, 230);
            lblWindow001.Cursor = Cursors.Hand;
            lblWindow001.FlatStyle = FlatStyle.Flat;
            lblWindow001.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWindow001.ForeColor = Color.FromArgb(64, 64, 64);
            lblWindow001.Location = new Point(44, 73);
            lblWindow001.Name = "lblWindow001";
            lblWindow001.Padding = new Padding(13, 0, 0, 0);
            lblWindow001.Size = new Size(82, 23);
            lblWindow001.TabIndex = 15;
            lblWindow001.Text = "Añadir +";
            lblWindow001.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.Gainsboro;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(64, 64, 64);
            txtSearch.Location = new Point(143, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(248, 20);
            txtSearch.TabIndex = 16;
            // 
            // lblSearch
            // 
            lblSearch.FlatStyle = FlatStyle.Flat;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DimGray;
            lblSearch.Location = new Point(9, 26);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(123, 17);
            lblSearch.TabIndex = 17;
            lblSearch.Text = "🔍 buscar usuarios:";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ucUsersMaintenance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblWindow001);
            Controls.Add(btnClose);
            Controls.Add(flpAdmin);
            Controls.Add(lblSep001);
            Name = "ucUsersMaintenance";
            Size = new Size(769, 562);
            flpAdmin.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private FlowLayoutPanel flpAdmin;
        private Label lblSep001;
        private CardsControls.ItemCardControl itemCardControl1;
        private CardsControls.ItemCardControl itemCardControl2;
        private Label lblWindow001;
        private TextBox txtSearch;
        private Label lblSearch;
    }
}
