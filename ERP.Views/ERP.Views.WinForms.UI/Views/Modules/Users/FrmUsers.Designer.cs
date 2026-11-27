namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    partial class FrmUsers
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
            txtId = new TextBox();
            lblId = new Label();
            lblPnlSep001 = new Label();
            txtCountryIdentity = new TextBox();
            pnlActions = new Panel();
            btnSaveInsert = new Button();
            btnSaveUpdate = new Button();
            btnDelete = new Button();
            lblAddress = new Label();
            chkUserActive = new CheckBox();
            lblRol = new Label();
            lblName = new Label();
            lblIdentity = new Label();
            txtSurname = new TextBox();
            txtName = new TextBox();
            txtAddress = new TextBox();
            cboRol = new ComboBox();
            lblFrmTitle = new Label();
            lblSurname = new Label();
            pnlContainer = new Panel();
            txtSearch = new TextBox();
            lblSep001 = new Label();
            flpAdmin = new FlowLayoutPanel();
            pnlList = new Panel();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardUser();
            btnInsert = new Button();
            lblSearch = new Label();
            btnFilter = new Button();
            chkFilterActive = new CheckBox();
            pnlDetail = new Panel();
            pnlActions.SuspendLayout();
            pnlContainer.SuspendLayout();
            pnlList.SuspendLayout();
            pnlDetail.SuspendLayout();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.BackColor = Color.WhiteSmoke;
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Enabled = false;
            txtId.Font = new Font("Segoe UI", 11.25F);
            txtId.Location = new Point(241, 51);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(202, 27);
            txtId.TabIndex = 99;
            txtId.TabStop = false;
            // 
            // lblId
            // 
            lblId.Font = new Font("Segoe UI", 11.25F);
            lblId.Location = new Point(118, 51);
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
            lblPnlSep001.Location = new Point(3, 31);
            lblPnlSep001.Name = "lblPnlSep001";
            lblPnlSep001.Size = new Size(717, 2);
            lblPnlSep001.TabIndex = 42;
            // 
            // txtCountryIdentity
            // 
            txtCountryIdentity.Font = new Font("Segoe UI", 11.25F);
            txtCountryIdentity.Location = new Point(241, 93);
            txtCountryIdentity.Name = "txtCountryIdentity";
            txtCountryIdentity.Size = new Size(202, 27);
            txtCountryIdentity.TabIndex = 0;
            // 
            // pnlActions
            // 
            pnlActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlActions.Controls.Add(btnSaveInsert);
            pnlActions.Controls.Add(btnSaveUpdate);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(341, 318);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(352, 38);
            pnlActions.TabIndex = 41;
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
            // lblAddress
            // 
            lblAddress.Font = new Font("Segoe UI", 11.25F);
            lblAddress.Location = new Point(118, 228);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(117, 23);
            lblAddress.TabIndex = 36;
            lblAddress.Text = "Dirección:";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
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
            chkUserActive.Location = new Point(445, 53);
            chkUserActive.Name = "chkUserActive";
            chkUserActive.Size = new Size(120, 25);
            chkUserActive.TabIndex = 5;
            chkUserActive.Text = "¿ Activo ?";
            chkUserActive.TextAlign = ContentAlignment.MiddleCenter;
            chkUserActive.UseVisualStyleBackColor = false;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 11.25F);
            lblRol.Location = new Point(118, 273);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(117, 23);
            lblRol.TabIndex = 33;
            lblRol.Text = "Rol:";
            lblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11.25F);
            lblName.Location = new Point(118, 138);
            lblName.Name = "lblName";
            lblName.Size = new Size(117, 23);
            lblName.TabIndex = 38;
            lblName.Text = "Nombre:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIdentity
            // 
            lblIdentity.Font = new Font("Segoe UI", 11.25F);
            lblIdentity.Location = new Point(118, 95);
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
            txtSurname.Location = new Point(241, 182);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(452, 27);
            txtSurname.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 11.25F);
            txtName.Location = new Point(241, 136);
            txtName.Name = "txtName";
            txtName.Size = new Size(202, 27);
            txtName.TabIndex = 1;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Font = new Font("Segoe UI", 11.25F);
            txtAddress.Location = new Point(241, 226);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(452, 27);
            txtAddress.TabIndex = 3;
            // 
            // cboRol
            // 
            cboRol.BackColor = Color.White;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.Font = new Font("Segoe UI", 11.25F);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(241, 271);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(202, 28);
            cboRol.TabIndex = 4;
            // 
            // lblFrmTitle
            // 
            lblFrmTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFrmTitle.BackColor = Color.Transparent;
            lblFrmTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFrmTitle.Location = new Point(3, 5);
            lblFrmTitle.Name = "lblFrmTitle";
            lblFrmTitle.Size = new Size(717, 23);
            lblFrmTitle.TabIndex = 29;
            lblFrmTitle.Text = " Detalles de usuari@";
            lblFrmTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 11.25F);
            lblSurname.Location = new Point(118, 182);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(117, 23);
            lblSurname.TabIndex = 34;
            lblSurname.Text = "Apellidos:";
            lblSurname.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContainer
            // 
            pnlContainer.Controls.Add(txtSearch);
            pnlContainer.Controls.Add(lblSep001);
            pnlContainer.Controls.Add(flpAdmin);
            pnlContainer.Controls.Add(pnlList);
            pnlContainer.Controls.Add(lblSearch);
            pnlContainer.Controls.Add(btnFilter);
            pnlContainer.Controls.Add(chkFilterActive);
            pnlContainer.Controls.Add(pnlDetail);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(777, 604);
            pnlContainer.TabIndex = 26;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BackColor = Color.LightGray;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(64, 64, 64);
            txtSearch.Location = new Point(441, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(253, 20);
            txtSearch.TabIndex = 16;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.Silver;
            lblSep001.Location = new Point(32, 38);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(714, 2);
            lblSep001.TabIndex = 12;
            // 
            // flpAdmin
            // 
            flpAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpAdmin.Location = new Point(143, 47);
            flpAdmin.Margin = new Padding(0);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(605, 177);
            flpAdmin.TabIndex = 13;
            // 
            // pnlList
            // 
            pnlList.BackColor = Color.Transparent;
            pnlList.Controls.Add(icardUser1);
            pnlList.Controls.Add(btnInsert);
            pnlList.Location = new Point(25, 47);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(104, 160);
            pnlList.TabIndex = 23;
            // 
            // icardUser1
            // 
            icardUser1.Location = new Point(1, 0);
            icardUser1.Margin = new Padding(14, 0, 25, 15);
            icardUser1.Name = "icardUser1";
            icardUser1.Size = new Size(104, 122);
            icardUser1.TabIndex = 20;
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
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.FlatStyle = FlatStyle.Flat;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DimGray;
            lblSearch.Location = new Point(285, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(150, 17);
            lblSearch.TabIndex = 17;
            lblSearch.Text = "buscar por 'apellidos'";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnFilter
            // 
            btnFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnFilter.Location = new Point(700, 12);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(48, 23);
            btnFilter.TabIndex = 22;
            btnFilter.Text = "🔍";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // chkFilterActive
            // 
            chkFilterActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkFilterActive.BackColor = Color.Transparent;
            chkFilterActive.CheckAlign = ContentAlignment.MiddleRight;
            chkFilterActive.Checked = true;
            chkFilterActive.CheckState = CheckState.Checked;
            chkFilterActive.FlatStyle = FlatStyle.Flat;
            chkFilterActive.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkFilterActive.Location = new Point(139, 13);
            chkFilterActive.Name = "chkFilterActive";
            chkFilterActive.Size = new Size(112, 20);
            chkFilterActive.TabIndex = 21;
            chkFilterActive.Text = "¿ Activo ?";
            chkFilterActive.TextAlign = ContentAlignment.MiddleCenter;
            chkFilterActive.UseVisualStyleBackColor = false;
            // 
            // pnlDetail
            // 
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDetail.Controls.Add(txtId);
            pnlDetail.Controls.Add(lblId);
            pnlDetail.Controls.Add(lblPnlSep001);
            pnlDetail.Controls.Add(lblFrmTitle);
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
            pnlDetail.Location = new Point(25, 227);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(723, 374);
            pnlDetail.TabIndex = 24;
            // 
            // FrmUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(777, 604);
            Controls.Add(pnlContainer);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmUsers";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mantenimiento de Usuarios";
            pnlActions.ResumeLayout(false);
            pnlContainer.ResumeLayout(false);
            pnlContainer.PerformLayout();
            pnlList.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtId;
        private Label lblId;
        private Label lblPnlSep001;
        private TextBox txtCountryIdentity;
        private Panel pnlActions;
        private Button btnSaveInsert;
        private Button btnSaveUpdate;
        private Button btnDelete;
        private Label lblAddress;
        private CheckBox chkUserActive;
        private Label lblRol;
        private Label lblName;
        private Label lblIdentity;
        private TextBox txtSurname;
        private TextBox txtName;
        private TextBox txtAddress;
        private ComboBox cboRol;
        private Label lblFrmTitle;
        private Label lblSurname;
        private Panel pnlContainer;
        private TextBox txtSearch;
        private Label lblSep001;
        private FlowLayoutPanel flpAdmin;
        private Panel pnlList;
        private Controls.ItemCards.icardUser icardUser1;
        private Button btnInsert;
        private Label lblSearch;
        private Button btnFilter;
        private CheckBox chkFilterActive;
        private Panel pnlDetail;
    }
}