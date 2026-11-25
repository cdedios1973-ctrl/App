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
            lblSep001 = new Label();
            lblWindow001 = new Label();
            txtSurname = new TextBox();
            lblSearch = new Label();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardUser();
            chkActive = new CheckBox();
            btnFilter = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderColor = Color.Silver;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(788, 3);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 21);
            btnClose.TabIndex = 14;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // flpAdmin
            // 
            flpAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            flpAdmin.Location = new Point(171, 60);
            flpAdmin.Margin = new Padding(0);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(597, 529);
            flpAdmin.TabIndex = 13;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.Silver;
            lblSep001.Location = new Point(168, 52);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(600, 1);
            lblSep001.TabIndex = 12;
            // 
            // lblWindow001
            // 
            lblWindow001.BackColor = Color.FromArgb(230, 230, 230);
            lblWindow001.Cursor = Cursors.Hand;
            lblWindow001.Dock = DockStyle.Bottom;
            lblWindow001.FlatStyle = FlatStyle.Flat;
            lblWindow001.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWindow001.ForeColor = Color.FromArgb(64, 64, 64);
            lblWindow001.Location = new Point(0, 136);
            lblWindow001.Name = "lblWindow001";
            lblWindow001.Padding = new Padding(13, 0, 0, 0);
            lblWindow001.Size = new Size(81, 23);
            lblWindow001.TabIndex = 15;
            lblWindow001.Text = "Añadir ";
            lblWindow001.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtSurname
            // 
            txtSurname.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSurname.BackColor = Color.LightGray;
            txtSurname.BorderStyle = BorderStyle.None;
            txtSurname.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSurname.ForeColor = Color.FromArgb(64, 64, 64);
            txtSurname.Location = new Point(539, 28);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(188, 20);
            txtSurname.TabIndex = 16;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.FlatStyle = FlatStyle.Flat;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DimGray;
            lblSearch.Location = new Point(383, 31);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(150, 17);
            lblSearch.TabIndex = 17;
            lblSearch.Text = "buscar por 'apellidos'";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // icardUser1
            // 
            icardUser1.Dock = DockStyle.Top;
            icardUser1.Location = new Point(0, 0);
            icardUser1.Margin = new Padding(14, 0, 25, 15);
            icardUser1.Name = "icardUser1";
            icardUser1.Size = new Size(81, 115);
            icardUser1.TabIndex = 18;
            // 
            // chkActive
            // 
            chkActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkActive.BackColor = Color.Transparent;
            chkActive.CheckAlign = ContentAlignment.MiddleRight;
            chkActive.Checked = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.FlatStyle = FlatStyle.Flat;
            chkActive.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkActive.Location = new Point(265, 29);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(112, 20);
            chkActive.TabIndex = 21;
            chkActive.Text = "¿ Activo ?";
            chkActive.TextAlign = ContentAlignment.MiddleCenter;
            chkActive.UseVisualStyleBackColor = false;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(733, 25);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(35, 23);
            btnFilter.TabIndex = 22;
            btnFilter.Text = "🔍";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(icardUser1);
            panel1.Controls.Add(lblWindow001);
            panel1.Location = new Point(67, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(81, 159);
            panel1.TabIndex = 23;
            // 
            // ucUsersList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblSep001);
            Controls.Add(panel1);
            Controls.Add(btnFilter);
            Controls.Add(chkActive);
            Controls.Add(txtSurname);
            Controls.Add(lblSearch);
            Controls.Add(btnClose);
            Controls.Add(flpAdmin);
            Name = "ucUsersList";
            Size = new Size(821, 603);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private FlowLayoutPanel flpAdmin;
        private Label lblSep001;
        private Label lblWindow001;
        private TextBox txtSurname;
        private Label lblSearch;
        private ItemCards.icardUser icardUser1;
        private CheckBox chkActive;
        private Button btnFilter;
        private Panel panel1;
    }
}
