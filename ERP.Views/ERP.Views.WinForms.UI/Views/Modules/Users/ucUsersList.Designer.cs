namespace ERP.Views.WinForms.UI.Controls.Entity
{
    partial class ucUsersList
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
            icardListUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardListUser();
            icardListUser2 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardListUser();
            lblSep001 = new Label();
            lblWindow001 = new Label();
            txtFilter = new TextBox();
            lblSearch = new Label();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardUser();
            lblTitle = new Label();
            chkActive = new CheckBox();
            btnFilter = new Button();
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
            flpAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            flpAdmin.Controls.Add(icardListUser1);
            flpAdmin.Controls.Add(icardListUser2);
            flpAdmin.Location = new Point(132, 68);
            flpAdmin.Margin = new Padding(0);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(608, 478);
            flpAdmin.TabIndex = 13;
            // 
            // icardListUser1
            // 
            icardListUser1.BackColor = Color.White;
            icardListUser1.Location = new Point(18, 23);
            icardListUser1.Name = "icardListUser1";
            icardListUser1.Size = new Size(69, 113);
            icardListUser1.TabIndex = 0;
            // 
            // icardListUser2
            // 
            icardListUser2.BackColor = Color.White;
            icardListUser2.Location = new Point(93, 23);
            icardListUser2.Name = "icardListUser2";
            icardListUser2.Size = new Size(69, 113);
            icardListUser2.TabIndex = 1;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.Gray;
            lblSep001.Location = new Point(25, 63);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(716, 1);
            lblSep001.TabIndex = 12;
            // 
            // lblWindow001
            // 
            lblWindow001.BackColor = Color.FromArgb(230, 230, 230);
            lblWindow001.Cursor = Cursors.Hand;
            lblWindow001.FlatStyle = FlatStyle.Flat;
            lblWindow001.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWindow001.ForeColor = Color.FromArgb(64, 64, 64);
            lblWindow001.Location = new Point(25, 205);
            lblWindow001.Name = "lblWindow001";
            lblWindow001.Padding = new Padding(13, 0, 0, 0);
            lblWindow001.Size = new Size(104, 23);
            lblWindow001.TabIndex = 15;
            lblWindow001.Text = "Añadir ";
            lblWindow001.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtFilter
            // 
            txtFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtFilter.BackColor = Color.LightGray;
            txtFilter.BorderStyle = BorderStyle.None;
            txtFilter.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFilter.ForeColor = Color.FromArgb(64, 64, 64);
            txtFilter.Location = new Point(408, 40);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(188, 20);
            txtFilter.TabIndex = 16;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.FlatStyle = FlatStyle.Flat;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DimGray;
            lblSearch.Location = new Point(322, 41);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(80, 17);
            lblSearch.TabIndex = 17;
            lblSearch.Text = "buscar:";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // icardUser1
            // 
            icardUser1.Location = new Point(24, 68);
            icardUser1.Margin = new Padding(14, 0, 25, 15);
            icardUser1.Name = "icardUser1";
            icardUser1.Size = new Size(104, 122);
            icardUser1.TabIndex = 18;
            // 
            // lblTitle
            // 
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(24, 43);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(292, 15);
            lblTitle.TabIndex = 19;
            lblTitle.Text = "root@erp_system:~/erp/administracion/usuarios#";
            // 
            // chkActive
            // 
            chkActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkActive.BackColor = Color.Transparent;
            chkActive.Checked = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.FlatStyle = FlatStyle.Flat;
            chkActive.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkActive.Location = new Point(643, 37);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(88, 22);
            chkActive.TabIndex = 21;
            chkActive.Text = "¿ Activo ?";
            chkActive.TextAlign = ContentAlignment.MiddleCenter;
            chkActive.UseVisualStyleBackColor = false;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(602, 37);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(35, 23);
            btnFilter.TabIndex = 22;
            btnFilter.Text = "🔍";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // ucUsersList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnFilter);
            Controls.Add(chkActive);
            Controls.Add(lblTitle);
            Controls.Add(icardUser1);
            Controls.Add(txtFilter);
            Controls.Add(lblSearch);
            Controls.Add(lblWindow001);
            Controls.Add(btnClose);
            Controls.Add(flpAdmin);
            Controls.Add(lblSep001);
            Name = "ucUsersList";
            Size = new Size(769, 562);
            flpAdmin.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private FlowLayoutPanel flpAdmin;
        private Label lblSep001;
        private Label lblWindow001;
        private TextBox txtFilter;
        private Label lblSearch;
        private ItemCards.icardUser icardUser1;
        private Label lblTitle;
        private CheckBox chkActive;
        private ItemCards.Admin.icardListUser icardListUser1;
        private ItemCards.Admin.icardListUser icardListUser2;
        private Button btnFilter;
    }
}
