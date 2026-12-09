namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    partial class FrmUserDetail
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
            pnlDetail = new Panel();
            pnlDocs = new Panel();
            pnlNas = new Panel();
            lblDocCount = new Label();
            lblDocs = new Label();
            btnNas = new Button();
            flpDocuments = new FlowLayoutPanel();
            label2 = new Label();
            txtId = new TextBox();
            lblId = new Label();
            txtCountryIdentity = new TextBox();
            chkUserActive = new CheckBox();
            pnlActions = new Panel();
            btnClose = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            lblRol = new Label();
            lblName = new Label();
            lblIdentity = new Label();
            txtSurname = new TextBox();
            txtName = new TextBox();
            txtAddress = new TextBox();
            cboRol = new ComboBox();
            lblAddress = new Label();
            lblSurname = new Label();
            pnlTitle = new Panel();
            lblIcon = new Label();
            lblTitle = new Label();
            pnlDetail.SuspendLayout();
            pnlDocs.SuspendLayout();
            pnlNas.SuspendLayout();
            flpDocuments.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlTitle.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDetail
            // 
            pnlDetail.Controls.Add(pnlDocs);
            pnlDetail.Controls.Add(txtId);
            pnlDetail.Controls.Add(lblId);
            pnlDetail.Controls.Add(txtCountryIdentity);
            pnlDetail.Controls.Add(chkUserActive);
            pnlDetail.Controls.Add(pnlActions);
            pnlDetail.Controls.Add(lblRol);
            pnlDetail.Controls.Add(lblName);
            pnlDetail.Controls.Add(lblIdentity);
            pnlDetail.Controls.Add(txtSurname);
            pnlDetail.Controls.Add(txtName);
            pnlDetail.Controls.Add(txtAddress);
            pnlDetail.Controls.Add(cboRol);
            pnlDetail.Controls.Add(lblAddress);
            pnlDetail.Controls.Add(lblSurname);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 36);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(700, 394);
            pnlDetail.TabIndex = 25;
            // 
            // pnlDocs
            // 
            pnlDocs.BackColor = Color.Gainsboro;
            pnlDocs.Controls.Add(pnlNas);
            pnlDocs.Controls.Add(btnNas);
            pnlDocs.Controls.Add(flpDocuments);
            pnlDocs.Dock = DockStyle.Bottom;
            pnlDocs.Location = new Point(0, 356);
            pnlDocs.Name = "pnlDocs";
            pnlDocs.Size = new Size(700, 38);
            pnlDocs.TabIndex = 100;
            // 
            // pnlNas
            // 
            pnlNas.Controls.Add(lblDocCount);
            pnlNas.Controls.Add(lblDocs);
            pnlNas.Location = new Point(12, 3);
            pnlNas.Name = "pnlNas";
            pnlNas.Size = new Size(167, 32);
            pnlNas.TabIndex = 101;
            // 
            // lblDocCount
            // 
            lblDocCount.BackColor = Color.Transparent;
            lblDocCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDocCount.ForeColor = Color.FromArgb(64, 64, 64);
            lblDocCount.Location = new Point(133, 3);
            lblDocCount.Name = "lblDocCount";
            lblDocCount.Size = new Size(31, 22);
            lblDocCount.TabIndex = 102;
            lblDocCount.Text = "(0)";
            lblDocCount.TextAlign = ContentAlignment.MiddleLeft;
            lblDocCount.Visible = false;
            // 
            // lblDocs
            // 
            lblDocs.BackColor = Color.Transparent;
            lblDocs.Cursor = Cursors.Hand;
            lblDocs.FlatStyle = FlatStyle.Flat;
            lblDocs.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDocs.ForeColor = Color.FromArgb(64, 64, 64);
            lblDocs.Location = new Point(3, 3);
            lblDocs.Name = "lblDocs";
            lblDocs.Size = new Size(124, 22);
            lblDocs.TabIndex = 8;
            lblDocs.Text = "📁 Documentos:";
            lblDocs.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnNas
            // 
            btnNas.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNas.BackColor = SystemColors.ScrollBar;
            btnNas.FlatAppearance.BorderColor = Color.Gray;
            btnNas.FlatAppearance.BorderSize = 0;
            btnNas.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnNas.FlatStyle = FlatStyle.Flat;
            btnNas.Font = new Font("Segoe UI", 9.75F);
            btnNas.ForeColor = Color.Black;
            btnNas.Location = new Point(616, 4);
            btnNas.Name = "btnNas";
            btnNas.Size = new Size(29, 31);
            btnNas.TabIndex = 102;
            btnNas.Tag = "";
            btnNas.Text = "📁";
            btnNas.UseVisualStyleBackColor = false;
            // 
            // flpDocuments
            // 
            flpDocuments.BackColor = Color.FromArgb(235, 240, 245);
            flpDocuments.BorderStyle = BorderStyle.FixedSingle;
            flpDocuments.Controls.Add(label2);
            flpDocuments.Location = new Point(185, 3);
            flpDocuments.Name = "flpDocuments";
            flpDocuments.Padding = new Padding(5, 5, 0, 0);
            flpDocuments.Size = new Size(425, 32);
            flpDocuments.TabIndex = 0;
            // 
            // label2
            // 
            label2.Location = new Point(8, 5);
            label2.Name = "label2";
            label2.Size = new Size(152, 19);
            label2.TabIndex = 0;
            label2.Text = "Sin Documentos asociados";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtId
            // 
            txtId.BackColor = Color.WhiteSmoke;
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Enabled = false;
            txtId.Font = new Font("Segoe UI", 9.75F);
            txtId.Location = new Point(185, 21);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(169, 25);
            txtId.TabIndex = 99;
            txtId.TabStop = false;
            // 
            // lblId
            // 
            lblId.Font = new Font("Segoe UI", 9.75F);
            lblId.Location = new Point(62, 21);
            lblId.Name = "lblId";
            lblId.Size = new Size(117, 23);
            lblId.TabIndex = 44;
            lblId.Text = "ID:";
            lblId.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCountryIdentity
            // 
            txtCountryIdentity.BorderStyle = BorderStyle.FixedSingle;
            txtCountryIdentity.Font = new Font("Segoe UI", 9.75F);
            txtCountryIdentity.Location = new Point(185, 63);
            txtCountryIdentity.Name = "txtCountryIdentity";
            txtCountryIdentity.Size = new Size(169, 25);
            txtCountryIdentity.TabIndex = 0;
            // 
            // chkUserActive
            // 
            chkUserActive.BackColor = Color.Transparent;
            chkUserActive.CheckAlign = ContentAlignment.MiddleRight;
            chkUserActive.Checked = true;
            chkUserActive.CheckState = CheckState.Checked;
            chkUserActive.FlatStyle = FlatStyle.Flat;
            chkUserActive.Font = new Font("Segoe UI", 9.75F);
            chkUserActive.Location = new Point(464, 19);
            chkUserActive.Name = "chkUserActive";
            chkUserActive.Size = new Size(120, 25);
            chkUserActive.TabIndex = 5;
            chkUserActive.Text = "¿ Activo ?";
            chkUserActive.TextAlign = ContentAlignment.MiddleCenter;
            chkUserActive.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnClose);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(247, 291);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(378, 38);
            pnlActions.TabIndex = 41;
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
            btnClose.Location = new Point(250, 4);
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
            btnSave.Location = new Point(20, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 31);
            btnSave.TabIndex = 6;
            btnSave.Tag = "";
            btnSave.Text = " &Guardar";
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
            btnDelete.Location = new Point(136, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 31);
            btnDelete.TabIndex = 7;
            btnDelete.Tag = "";
            btnDelete.Text = " Eliminar";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 9.75F);
            lblRol.Location = new Point(62, 243);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(117, 23);
            lblRol.TabIndex = 33;
            lblRol.Text = "Rol:";
            lblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 9.75F);
            lblName.Location = new Point(62, 108);
            lblName.Name = "lblName";
            lblName.Size = new Size(117, 23);
            lblName.TabIndex = 38;
            lblName.Text = "Nombre:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIdentity
            // 
            lblIdentity.Font = new Font("Segoe UI", 9.75F);
            lblIdentity.Location = new Point(62, 65);
            lblIdentity.Name = "lblIdentity";
            lblIdentity.Size = new Size(117, 23);
            lblIdentity.TabIndex = 30;
            lblIdentity.Text = "Nº Identidad:";
            lblIdentity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSurname
            // 
            txtSurname.BorderStyle = BorderStyle.FixedSingle;
            txtSurname.Font = new Font("Segoe UI", 9.75F);
            txtSurname.Location = new Point(185, 152);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(425, 25);
            txtSurname.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.75F);
            txtName.Location = new Point(185, 106);
            txtName.Name = "txtName";
            txtName.Size = new Size(426, 25);
            txtName.TabIndex = 1;
            // 
            // txtAddress
            // 
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 9.75F);
            txtAddress.Location = new Point(185, 196);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(425, 25);
            txtAddress.TabIndex = 3;
            // 
            // cboRol
            // 
            cboRol.BackColor = Color.White;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FlatStyle = FlatStyle.Flat;
            cboRol.Font = new Font("Segoe UI", 9.75F);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(185, 241);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(177, 25);
            cboRol.TabIndex = 4;
            // 
            // lblAddress
            // 
            lblAddress.Font = new Font("Segoe UI", 9.75F);
            lblAddress.Location = new Point(62, 198);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(117, 23);
            lblAddress.TabIndex = 36;
            lblAddress.Text = "Dirección:";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 9.75F);
            lblSurname.Location = new Point(62, 152);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(117, 23);
            lblSurname.TabIndex = 34;
            lblSurname.Text = "Apellidos:";
            lblSurname.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.FromArgb(200, 200, 200);
            pnlTitle.Controls.Add(lblIcon);
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(700, 36);
            pnlTitle.TabIndex = 26;
            // 
            // lblIcon
            // 
            lblIcon.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIcon.ForeColor = Color.FromArgb(64, 64, 64);
            lblIcon.Location = new Point(18, 3);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(39, 30);
            lblIcon.TabIndex = 110;
            lblIcon.Text = "";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitle.Location = new Point(256, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(114, 17);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Ficha de Usuari@";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmUserDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 242, 242);
            ClientSize = new Size(700, 430);
            Controls.Add(pnlDetail);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmUserDetail";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlDocs.ResumeLayout(false);
            pnlNas.ResumeLayout(false);
            flpDocuments.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDetail;
        private TextBox txtId;
        private Label lblId;
        private TextBox txtCountryIdentity;
        private CheckBox chkUserActive;
        private Panel pnlActions;
        private Button btnClose;
        private Button btnSave;
        private Button btnDelete;
        private Label lblRol;
        private Label lblName;
        private Label lblIdentity;
        private TextBox txtSurname;
        private TextBox txtName;
        private TextBox txtAddress;
        private ComboBox cboRol;
        private Label lblAddress;
        private Label lblSurname;
        private Panel pnlTitle;
        private Label lblTitle;
        private Panel pnlDocs;
        private Label lblDocs;
        private Label label2;
        private FlowLayoutPanel flpDocuments;
        private Panel pnlNas;
        private Button btnNas;
        private Label lblDocCount;
        private Label lblIcon;
    }
}