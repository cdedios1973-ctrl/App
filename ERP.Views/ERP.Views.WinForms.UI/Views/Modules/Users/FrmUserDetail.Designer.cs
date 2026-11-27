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
            txtId = new TextBox();
            lblId = new Label();
            lblPnlSep001 = new Label();
            txtCountryIdentity = new TextBox();
            chkUserActive = new CheckBox();
            pnlActions = new Panel();
            btnClose = new Button();
            btnSaveInsert = new Button();
            btnSaveUpdate = new Button();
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
            pnlDetail.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDetail
            // 
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDetail.BorderStyle = BorderStyle.FixedSingle;
            pnlDetail.Controls.Add(txtId);
            pnlDetail.Controls.Add(lblId);
            pnlDetail.Controls.Add(lblPnlSep001);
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
            pnlDetail.Location = new Point(2, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(731, 349);
            pnlDetail.TabIndex = 25;
            // 
            // txtId
            // 
            txtId.BackColor = Color.WhiteSmoke;
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Enabled = false;
            txtId.Font = new Font("Segoe UI", 11.25F);
            txtId.Location = new Point(241, 21);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(202, 27);
            txtId.TabIndex = 99;
            txtId.TabStop = false;
            // 
            // lblId
            // 
            lblId.Font = new Font("Segoe UI", 11.25F);
            lblId.Location = new Point(118, 21);
            lblId.Name = "lblId";
            lblId.Size = new Size(117, 23);
            lblId.TabIndex = 44;
            lblId.Text = "ID:";
            lblId.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPnlSep001
            // 
            lblPnlSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPnlSep001.BackColor = Color.Silver;
            lblPnlSep001.Location = new Point(0, 0);
            lblPnlSep001.Name = "lblPnlSep001";
            lblPnlSep001.Size = new Size(726, 10);
            lblPnlSep001.TabIndex = 42;
            // 
            // txtCountryIdentity
            // 
            txtCountryIdentity.Font = new Font("Segoe UI", 11.25F);
            txtCountryIdentity.Location = new Point(241, 63);
            txtCountryIdentity.Name = "txtCountryIdentity";
            txtCountryIdentity.Size = new Size(202, 27);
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
            chkUserActive.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkUserActive.Location = new Point(453, 21);
            chkUserActive.Name = "chkUserActive";
            chkUserActive.Size = new Size(120, 25);
            chkUserActive.TabIndex = 5;
            chkUserActive.Text = "¿ Activo ?";
            chkUserActive.TextAlign = ContentAlignment.MiddleCenter;
            chkUserActive.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlActions.Controls.Add(btnClose);
            pnlActions.Controls.Add(btnSaveInsert);
            pnlActions.Controls.Add(btnSaveUpdate);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(216, 291);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(480, 38);
            pnlActions.TabIndex = 41;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(230, 230, 230);
            btnClose.FlatAppearance.BorderColor = Color.Gray;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(365, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 31);
            btnClose.TabIndex = 33;
            btnClose.Tag = "";
            btnClose.Text = " Cerrar";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnSaveInsert
            // 
            btnSaveInsert.BackColor = Color.FromArgb(230, 230, 230);
            btnSaveInsert.FlatAppearance.BorderColor = Color.Gray;
            btnSaveInsert.FlatAppearance.BorderSize = 0;
            btnSaveInsert.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnSaveInsert.FlatStyle = FlatStyle.Flat;
            btnSaveInsert.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveInsert.ForeColor = Color.Black;
            btnSaveInsert.Location = new Point(3, 3);
            btnSaveInsert.Name = "btnSaveInsert";
            btnSaveInsert.Size = new Size(110, 31);
            btnSaveInsert.TabIndex = 32;
            btnSaveInsert.Tag = "";
            btnSaveInsert.Text = " &Crear";
            btnSaveInsert.UseVisualStyleBackColor = false;
            // 
            // btnSaveUpdate
            // 
            btnSaveUpdate.BackColor = Color.FromArgb(0, 120, 212);
            btnSaveUpdate.FlatAppearance.BorderColor = Color.Gray;
            btnSaveUpdate.FlatAppearance.BorderSize = 0;
            btnSaveUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnSaveUpdate.FlatStyle = FlatStyle.Flat;
            btnSaveUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveUpdate.ForeColor = Color.White;
            btnSaveUpdate.Location = new Point(119, 4);
            btnSaveUpdate.Name = "btnSaveUpdate";
            btnSaveUpdate.Size = new Size(110, 31);
            btnSaveUpdate.TabIndex = 6;
            btnSaveUpdate.Tag = "";
            btnSaveUpdate.Text = " &Actualizar";
            btnSaveUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(230, 230, 230);
            btnDelete.FlatAppearance.BorderColor = Color.Gray;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(235, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 31);
            btnDelete.TabIndex = 7;
            btnDelete.Tag = "";
            btnDelete.Text = " Eliminar";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 11.25F);
            lblRol.Location = new Point(118, 243);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(117, 23);
            lblRol.TabIndex = 33;
            lblRol.Text = "Rol:";
            lblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11.25F);
            lblName.Location = new Point(118, 108);
            lblName.Name = "lblName";
            lblName.Size = new Size(117, 23);
            lblName.TabIndex = 38;
            lblName.Text = "Nombre:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIdentity
            // 
            lblIdentity.Font = new Font("Segoe UI", 11.25F);
            lblIdentity.Location = new Point(118, 65);
            lblIdentity.Name = "lblIdentity";
            lblIdentity.Size = new Size(117, 23);
            lblIdentity.TabIndex = 30;
            lblIdentity.Text = "Nº Identidad:";
            lblIdentity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSurname
            // 
            txtSurname.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSurname.Font = new Font("Segoe UI", 11.25F);
            txtSurname.Location = new Point(241, 152);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(455, 27);
            txtSurname.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 11.25F);
            txtName.Location = new Point(241, 106);
            txtName.Name = "txtName";
            txtName.Size = new Size(202, 27);
            txtName.TabIndex = 1;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Font = new Font("Segoe UI", 11.25F);
            txtAddress.Location = new Point(241, 196);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(455, 27);
            txtAddress.TabIndex = 3;
            // 
            // cboRol
            // 
            cboRol.BackColor = Color.White;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.Font = new Font("Segoe UI", 11.25F);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(241, 241);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(202, 28);
            cboRol.TabIndex = 4;
            // 
            // lblAddress
            // 
            lblAddress.Font = new Font("Segoe UI", 11.25F);
            lblAddress.Location = new Point(118, 198);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(117, 23);
            lblAddress.TabIndex = 36;
            lblAddress.Text = "Dirección:";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 11.25F);
            lblSurname.Location = new Point(118, 152);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(117, 23);
            lblSurname.TabIndex = 34;
            lblSurname.Text = "Apellidos:";
            lblSurname.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmUserDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(737, 350);
            Controls.Add(pnlDetail);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FrmUserDetail";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detalles del Usuari@";
            TopMost = true;
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDetail;
        private TextBox txtId;
        private Label lblId;
        private Label lblPnlSep001;
        private TextBox txtCountryIdentity;
        private CheckBox chkUserActive;
        private Panel pnlActions;
        private Button btnClose;
        private Button btnSaveInsert;
        private Button btnSaveUpdate;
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
    }
}