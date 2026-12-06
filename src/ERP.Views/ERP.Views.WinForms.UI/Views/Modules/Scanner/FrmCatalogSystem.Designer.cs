namespace ERP.Views.WinForms.UI.Views.Modules.Scanner
{
    partial class FrmCatalogSystem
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
            txtCountryIdentity = new TextBox();
            chkUserActive = new CheckBox();
            pnlActions = new Panel();
            lblDocs = new Label();
            btnClose = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            pbIcon = new PictureBox();
            lblCatalogTitle = new Label();
            pnlDocs = new Panel();
            pnlHeader = new Panel();
            lblEntityType = new Label();
            lblSelect = new Label();
            lblIdentity = new Label();
            txtName = new TextBox();
            cboRol = new ComboBox();
            pnlDetail = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            itemCardControl1 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            itemCardControl2 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            itemCardControl3 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            itemCardControl4 = new ERP.Views.WinForms.UI.CardsControls.ItemCardControl();
            label2 = new Label();
            label1 = new Label();
            txtFileName = new TextBox();
            btnFilter = new Button();
            button1 = new Button();
            pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            pnlHeader.SuspendLayout();
            pnlDetail.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtCountryIdentity
            // 
            txtCountryIdentity.BorderStyle = BorderStyle.FixedSingle;
            txtCountryIdentity.Font = new Font("Segoe UI", 9.75F);
            txtCountryIdentity.Location = new Point(173, 145);
            txtCountryIdentity.Name = "txtCountryIdentity";
            txtCountryIdentity.Size = new Size(144, 25);
            txtCountryIdentity.TabIndex = 0;
            // 
            // chkUserActive
            // 
            chkUserActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkUserActive.BackColor = Color.Transparent;
            chkUserActive.CheckAlign = ContentAlignment.MiddleRight;
            chkUserActive.Checked = true;
            chkUserActive.CheckState = CheckState.Checked;
            chkUserActive.FlatStyle = FlatStyle.Flat;
            chkUserActive.Font = new Font("Segoe UI", 9.75F);
            chkUserActive.Location = new Point(952, 19);
            chkUserActive.Name = "chkUserActive";
            chkUserActive.Size = new Size(120, 25);
            chkUserActive.TabIndex = 5;
            chkUserActive.Text = "¿ Activo ?";
            chkUserActive.TextAlign = ContentAlignment.MiddleCenter;
            chkUserActive.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlActions.Controls.Add(lblDocs);
            pnlActions.Controls.Add(btnClose);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(290, 278);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(358, 38);
            pnlActions.TabIndex = 41;
            // 
            // lblDocs
            // 
            lblDocs.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDocs.BackColor = Color.Transparent;
            lblDocs.Cursor = Cursors.Hand;
            lblDocs.FlatStyle = FlatStyle.Flat;
            lblDocs.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDocs.ForeColor = Color.FromArgb(64, 64, 64);
            lblDocs.Location = new Point(3, -54);
            lblDocs.Name = "lblDocs";
            lblDocs.Size = new Size(285, 23);
            lblDocs.TabIndex = 8;
            lblDocs.Text = "📁 Documentos";
            lblDocs.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(230, 230, 230);
            btnClose.FlatAppearance.BorderColor = Color.Gray;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.75F);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(235, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 31);
            btnClose.TabIndex = 33;
            btnClose.Tag = "";
            btnClose.Text = " Cerrar";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 120, 212);
            btnSave.FlatAppearance.BorderColor = Color.Gray;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.75F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(3, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 31);
            btnSave.TabIndex = 6;
            btnSave.Tag = "";
            btnSave.Text = " &Catalogar";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(230, 230, 230);
            btnDelete.FlatAppearance.BorderColor = Color.Gray;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.75F);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(119, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 31);
            btnDelete.TabIndex = 7;
            btnDelete.Tag = "";
            btnDelete.Text = " Descartar";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // pbIcon
            // 
            pbIcon.Image = Properties.Resources.IconoUser;
            pbIcon.Location = new Point(12, 2);
            pbIcon.Name = "pbIcon";
            pbIcon.Size = new Size(20, 27);
            pbIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pbIcon.TabIndex = 100;
            pbIcon.TabStop = false;
            // 
            // lblCatalogTitle
            // 
            lblCatalogTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCatalogTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCatalogTitle.Location = new Point(220, 4);
            lblCatalogTitle.Name = "lblCatalogTitle";
            lblCatalogTitle.Size = new Size(205, 23);
            lblCatalogTitle.TabIndex = 0;
            lblCatalogTitle.Text = "Catalogación de Archivos";
            lblCatalogTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDocs
            // 
            pnlDocs.Dock = DockStyle.Bottom;
            pnlDocs.Location = new Point(0, 319);
            pnlDocs.Name = "pnlDocs";
            pnlDocs.Size = new Size(685, 18);
            pnlDocs.TabIndex = 103;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(200, 200, 200);
            pnlHeader.Controls.Add(pbIcon);
            pnlHeader.Controls.Add(lblCatalogTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(685, 31);
            pnlHeader.TabIndex = 102;
            // 
            // lblEntityType
            // 
            lblEntityType.Font = new Font("Segoe UI", 9.75F);
            lblEntityType.Location = new Point(50, 102);
            lblEntityType.Name = "lblEntityType";
            lblEntityType.Size = new Size(117, 23);
            lblEntityType.TabIndex = 33;
            lblEntityType.Text = "Entidad / Usuario";
            lblEntityType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSelect
            // 
            lblSelect.Font = new Font("Segoe UI", 9.75F);
            lblSelect.Location = new Point(50, 188);
            lblSelect.Name = "lblSelect";
            lblSelect.Size = new Size(117, 23);
            lblSelect.TabIndex = 38;
            lblSelect.Text = "Seleccionar";
            lblSelect.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIdentity
            // 
            lblIdentity.Font = new Font("Segoe UI", 9.75F);
            lblIdentity.Location = new Point(50, 145);
            lblIdentity.Name = "lblIdentity";
            lblIdentity.Size = new Size(117, 23);
            lblIdentity.TabIndex = 30;
            lblIdentity.Text = "Nº Identidad:";
            lblIdentity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.BackColor = Color.White;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.75F);
            txtName.Location = new Point(406, 145);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(187, 25);
            txtName.TabIndex = 1;
            txtName.Text = "%use%";
            // 
            // cboRol
            // 
            cboRol.BackColor = Color.White;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FlatStyle = FlatStyle.Flat;
            cboRol.Font = new Font("Segoe UI", 9.75F);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(173, 100);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(169, 25);
            cboRol.TabIndex = 4;
            // 
            // pnlDetail
            // 
            pnlDetail.Controls.Add(button1);
            pnlDetail.Controls.Add(flowLayoutPanel1);
            pnlDetail.Controls.Add(label2);
            pnlDetail.Controls.Add(label1);
            pnlDetail.Controls.Add(txtFileName);
            pnlDetail.Controls.Add(btnFilter);
            pnlDetail.Controls.Add(txtCountryIdentity);
            pnlDetail.Controls.Add(chkUserActive);
            pnlDetail.Controls.Add(pnlActions);
            pnlDetail.Controls.Add(lblEntityType);
            pnlDetail.Controls.Add(lblSelect);
            pnlDetail.Controls.Add(lblIdentity);
            pnlDetail.Controls.Add(txtName);
            pnlDetail.Controls.Add(cboRol);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(685, 337);
            pnlDetail.TabIndex = 101;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(itemCardControl1);
            flowLayoutPanel1.Controls.Add(itemCardControl2);
            flowLayoutPanel1.Controls.Add(itemCardControl3);
            flowLayoutPanel1.Controls.Add(itemCardControl4);
            flowLayoutPanel1.Location = new Point(171, 188);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(6);
            flowLayoutPanel1.Size = new Size(465, 84);
            flowLayoutPanel1.TabIndex = 46;
            // 
            // itemCardControl1
            // 
            itemCardControl1.Location = new Point(6, 6);
            itemCardControl1.Margin = new Padding(0, 0, 20, 15);
            itemCardControl1.Name = "itemCardControl1";
            itemCardControl1.Size = new Size(59, 76);
            itemCardControl1.TabIndex = 0;
            // 
            // itemCardControl2
            // 
            itemCardControl2.Location = new Point(85, 6);
            itemCardControl2.Margin = new Padding(0, 0, 20, 15);
            itemCardControl2.Name = "itemCardControl2";
            itemCardControl2.Size = new Size(59, 76);
            itemCardControl2.TabIndex = 1;
            // 
            // itemCardControl3
            // 
            itemCardControl3.Location = new Point(164, 6);
            itemCardControl3.Margin = new Padding(0, 0, 20, 15);
            itemCardControl3.Name = "itemCardControl3";
            itemCardControl3.Size = new Size(59, 76);
            itemCardControl3.TabIndex = 2;
            // 
            // itemCardControl4
            // 
            itemCardControl4.Location = new Point(243, 6);
            itemCardControl4.Margin = new Padding(0, 0, 20, 15);
            itemCardControl4.Name = "itemCardControl4";
            itemCardControl4.Size = new Size(59, 76);
            itemCardControl4.TabIndex = 3;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.Location = new Point(323, 147);
            label2.Name = "label2";
            label2.Size = new Size(77, 23);
            label2.TabIndex = 45;
            label2.Text = "o Nombre:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F);
            label1.ForeColor = Color.FromArgb(0, 120, 212);
            label1.Location = new Point(50, 54);
            label1.Name = "label1";
            label1.Size = new Size(117, 23);
            label1.TabIndex = 44;
            label1.Text = "Archivo a guardar:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFileName
            // 
            txtFileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFileName.BorderStyle = BorderStyle.FixedSingle;
            txtFileName.Font = new Font("Segoe UI", 9.75F);
            txtFileName.ForeColor = Color.FromArgb(0, 120, 212);
            txtFileName.Location = new Point(173, 55);
            txtFileName.Name = "txtFileName";
            txtFileName.ReadOnly = true;
            txtFileName.Size = new Size(420, 25);
            txtFileName.TabIndex = 43;
            // 
            // btnFilter
            // 
            btnFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnFilter.Location = new Point(599, 144);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(37, 26);
            btnFilter.TabIndex = 42;
            btnFilter.Text = "🔍";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button1.Location = new Point(599, 55);
            button1.Name = "button1";
            button1.Size = new Size(37, 26);
            button1.TabIndex = 47;
            button1.Text = "🔍";
            button1.UseVisualStyleBackColor = true;
            // 
            // FrmCatalogSystem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(685, 337);
            Controls.Add(pnlDocs);
            Controls.Add(pnlHeader);
            Controls.Add(pnlDetail);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FrmCatalogSystem";
            ShowInTaskbar = false;
            Text = "Catalogacion";
            pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtCountryIdentity;
        private CheckBox chkUserActive;
        private Panel pnlActions;
        private Label lblDocs;
        private Button btnClose;
        private Button btnSave;
        private Button btnDelete;
        private PictureBox pbIcon;
        private Label lblCatalogTitle;
        private Panel pnlDocs;
        private Panel pnlHeader;
        private Label lblEntityType;
        private Label lblSelect;
        private Label lblIdentity;
        private TextBox txtName;
        private ComboBox cboRol;
        private Panel pnlDetail;
        private Button btnFilter;
        private Label label1;
        private TextBox txtFileName;
        private Label label2;
        private FlowLayoutPanel flowLayoutPanel1;
        private CardsControls.ItemCardControl itemCardControl1;
        private CardsControls.ItemCardControl itemCardControl2;
        private CardsControls.ItemCardControl itemCardControl3;
        private CardsControls.ItemCardControl itemCardControl4;
        private Button button1;
    }
}