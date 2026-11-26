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
            txtSearch = new TextBox();
            lblSearch = new Label();
            chkFilterActive = new CheckBox();
            btnFilter = new Button();
            pnlList = new Panel();
            btnAdd = new Button();
            pnlContainer = new Panel();
            pnlDetail = new Panel();
            txtId = new TextBox();
            lblId = new Label();
            lblPnlSep001 = new Label();
            lblFrmTitle = new Label();
            txtCountryIdentity = new TextBox();
            chkUserActive = new CheckBox();
            pnlActions = new Panel();
            btnSaveInsert = new Button();
            btnCancelDetail = new Button();
            btnSaveUpdate = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            lblRol = new Label();
            lblName = new Label();
            lblIdentity = new Label();
            txtSurname = new TextBox();
            txtName = new TextBox();
            txtAddress = new TextBox();
            cboRol = new ComboBox();
            lblAddress = new Label();
            lblSurname = new Label();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardUser();
            pnlList.SuspendLayout();
            pnlContainer.SuspendLayout();
            pnlDetail.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.Transparent;
            btnClose.FlatAppearance.BorderColor = Color.Silver;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(789, 5);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 21);
            btnClose.TabIndex = 14;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // flpAdmin
            // 
            flpAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            flpAdmin.Location = new Point(172, 45);
            flpAdmin.Margin = new Padding(0);
            flpAdmin.Name = "flpAdmin";
            flpAdmin.Padding = new Padding(15, 20, 5, 5);
            flpAdmin.Size = new Size(597, 486);
            flpAdmin.TabIndex = 13;
            // 
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.Silver;
            lblSep001.Location = new Point(65, 37);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(704, 1);
            lblSep001.TabIndex = 12;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BackColor = Color.LightGray;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(64, 64, 64);
            txtSearch.Location = new Point(540, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(188, 20);
            txtSearch.TabIndex = 16;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.FlatStyle = FlatStyle.Flat;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DimGray;
            lblSearch.Location = new Point(384, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(150, 17);
            lblSearch.TabIndex = 17;
            lblSearch.Text = "buscar por 'apellidos'";
            lblSearch.TextAlign = ContentAlignment.MiddleRight;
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
            chkFilterActive.Location = new Point(266, 14);
            chkFilterActive.Name = "chkFilterActive";
            chkFilterActive.Size = new Size(112, 20);
            chkFilterActive.TabIndex = 21;
            chkFilterActive.Text = "¿ Activo ?";
            chkFilterActive.TextAlign = ContentAlignment.MiddleCenter;
            chkFilterActive.UseVisualStyleBackColor = false;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(734, 10);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(35, 23);
            btnFilter.TabIndex = 22;
            btnFilter.Text = "🔍";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // pnlList
            // 
            pnlList.BackColor = Color.Transparent;
            pnlList.Controls.Add(icardUser1);
            pnlList.Controls.Add(btnAdd);
            pnlList.Location = new Point(65, 45);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(104, 160);
            pnlList.TabIndex = 23;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 120, 212);
            btnAdd.Dock = DockStyle.Bottom;
            btnAdd.FlatAppearance.BorderColor = Color.Gray;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 131);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 29);
            btnAdd.TabIndex = 19;
            btnAdd.Tag = "btnAdd";
            btnAdd.Text = " Añadir";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // pnlContainer
            // 
            pnlContainer.Controls.Add(pnlDetail);
            pnlContainer.Controls.Add(txtSearch);
            pnlContainer.Controls.Add(lblSep001);
            pnlContainer.Controls.Add(flpAdmin);
            pnlContainer.Controls.Add(pnlList);
            pnlContainer.Controls.Add(lblSearch);
            pnlContainer.Controls.Add(btnFilter);
            pnlContainer.Controls.Add(chkFilterActive);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(821, 603);
            pnlContainer.TabIndex = 24;
            // 
            // pnlDetail
            // 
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
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(821, 603);
            pnlDetail.TabIndex = 24;
            pnlDetail.Visible = false;
            // 
            // txtId
            // 
            txtId.BackColor = Color.WhiteSmoke;
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Enabled = false;
            txtId.Font = new Font("Segoe UI", 11.25F);
            txtId.Location = new Point(248, 42);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(202, 27);
            txtId.TabIndex = 99;
            txtId.TabStop = false;
            // 
            // lblId
            // 
            lblId.Font = new Font("Segoe UI", 11.25F);
            lblId.Location = new Point(125, 42);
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
            lblPnlSep001.Location = new Point(65, 30);
            lblPnlSep001.Name = "lblPnlSep001";
            lblPnlSep001.Size = new Size(704, 1);
            lblPnlSep001.TabIndex = 42;
            // 
            // lblFrmTitle
            // 
            lblFrmTitle.BackColor = Color.Transparent;
            lblFrmTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFrmTitle.Location = new Point(66, 4);
            lblFrmTitle.Name = "lblFrmTitle";
            lblFrmTitle.Size = new Size(124, 23);
            lblFrmTitle.TabIndex = 29;
            lblFrmTitle.Text = "Detalles de usuari@";
            lblFrmTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // txtCountryIdentity
            // 
            txtCountryIdentity.Font = new Font("Segoe UI", 11.25F);
            txtCountryIdentity.Location = new Point(248, 84);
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
            chkUserActive.Location = new Point(549, 265);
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
            pnlActions.Controls.Add(btnSaveInsert);
            pnlActions.Controls.Add(btnCancelDetail);
            pnlActions.Controls.Add(btnSaveUpdate);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(197, 327);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(482, 42);
            pnlActions.TabIndex = 41;
            // 
            // btnSaveInsert
            // 
            btnSaveInsert.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveInsert.BackColor = Color.FromArgb(0, 120, 212);
            btnSaveInsert.FlatAppearance.BorderColor = Color.Gray;
            btnSaveInsert.FlatAppearance.BorderSize = 0;
            btnSaveInsert.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnSaveInsert.FlatStyle = FlatStyle.Flat;
            btnSaveInsert.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveInsert.ForeColor = Color.White;
            btnSaveInsert.Location = new Point(14, 6);
            btnSaveInsert.Name = "btnSaveInsert";
            btnSaveInsert.Size = new Size(110, 31);
            btnSaveInsert.TabIndex = 32;
            btnSaveInsert.Tag = "";
            btnSaveInsert.Text = " &Crear";
            btnSaveInsert.UseVisualStyleBackColor = false;
            // 
            // btnCancelDetail
            // 
            btnCancelDetail.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelDetail.BackColor = Color.FromArgb(230, 230, 230);
            btnCancelDetail.FlatAppearance.BorderColor = Color.Gray;
            btnCancelDetail.FlatAppearance.BorderSize = 0;
            btnCancelDetail.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnCancelDetail.FlatStyle = FlatStyle.Flat;
            btnCancelDetail.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelDetail.Location = new Point(362, 6);
            btnCancelDetail.Name = "btnCancelDetail";
            btnCancelDetail.Size = new Size(110, 31);
            btnCancelDetail.TabIndex = 8;
            btnCancelDetail.Tag = "";
            btnCancelDetail.Text = " &Volver";
            btnCancelDetail.UseVisualStyleBackColor = false;
            // 
            // btnSaveUpdate
            // 
            btnSaveUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveUpdate.BackColor = Color.FromArgb(0, 120, 212);
            btnSaveUpdate.FlatAppearance.BorderColor = Color.Gray;
            btnSaveUpdate.FlatAppearance.BorderSize = 0;
            btnSaveUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnSaveUpdate.FlatStyle = FlatStyle.Flat;
            btnSaveUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveUpdate.ForeColor = Color.White;
            btnSaveUpdate.Location = new Point(130, 6);
            btnSaveUpdate.Name = "btnSaveUpdate";
            btnSaveUpdate.Size = new Size(110, 31);
            btnSaveUpdate.TabIndex = 6;
            btnSaveUpdate.Tag = "";
            btnSaveUpdate.Text = " &Actualizar";
            btnSaveUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.BackColor = Color.FromArgb(230, 230, 230);
            btnDelete.FlatAppearance.BorderColor = Color.Gray;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(246, 6);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 31);
            btnDelete.TabIndex = 7;
            btnDelete.Tag = "";
            btnDelete.Text = " Eliminar";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.BackColor = Color.FromArgb(0, 120, 212);
            btnSave.FlatAppearance.BorderColor = Color.Gray;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 117, 197);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(4, -53);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 31);
            btnSave.TabIndex = 7;
            btnSave.Tag = "btnSave";
            btnSave.Text = " Guardar";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 11.25F);
            lblRol.Location = new Point(125, 264);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(117, 23);
            lblRol.TabIndex = 33;
            lblRol.Text = "Rol:";
            lblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11.25F);
            lblName.Location = new Point(125, 129);
            lblName.Name = "lblName";
            lblName.Size = new Size(117, 23);
            lblName.TabIndex = 38;
            lblName.Text = "Nombre:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIdentity
            // 
            lblIdentity.Font = new Font("Segoe UI", 11.25F);
            lblIdentity.Location = new Point(125, 86);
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
            txtSurname.Location = new Point(248, 171);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(421, 27);
            txtSurname.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 11.25F);
            txtName.Location = new Point(248, 127);
            txtName.Name = "txtName";
            txtName.Size = new Size(202, 27);
            txtName.TabIndex = 1;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Font = new Font("Segoe UI", 11.25F);
            txtAddress.Location = new Point(248, 217);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(421, 27);
            txtAddress.TabIndex = 3;
            // 
            // cboRol
            // 
            cboRol.BackColor = Color.White;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.Font = new Font("Segoe UI", 11.25F);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(248, 262);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(202, 28);
            cboRol.TabIndex = 4;
            // 
            // lblAddress
            // 
            lblAddress.Font = new Font("Segoe UI", 11.25F);
            lblAddress.Location = new Point(125, 219);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(117, 23);
            lblAddress.TabIndex = 36;
            lblAddress.Text = "Dirección:";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 11.25F);
            lblSurname.Location = new Point(125, 173);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(117, 23);
            lblSurname.TabIndex = 34;
            lblSurname.Text = "Apellidos:";
            lblSurname.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // icardUser1
            // 
            icardUser1.Location = new Point(1, 0);
            icardUser1.Margin = new Padding(14, 0, 25, 15);
            icardUser1.Name = "icardUser1";
            icardUser1.Size = new Size(104, 122);
            icardUser1.TabIndex = 20;
            // 
            // ucUsersList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnClose);
            Controls.Add(pnlContainer);
            Name = "ucUsersList";
            Size = new Size(821, 603);
            pnlList.ResumeLayout(false);
            pnlContainer.ResumeLayout(false);
            pnlContainer.PerformLayout();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnClose;
        private FlowLayoutPanel flpAdmin;
        private Label lblSep001;
        private TextBox txtSearch;
        private Label lblSearch;
        private ItemCards.icardUser icardUser1;
        private CheckBox chkFilterActive;
        private Button btnFilter;
        private Panel pnlList;
        private Button btnAdd;
        private Panel pnlContainer;
        private Panel pnlDetail;
        private TextBox txtCountryIdentity;
        private CheckBox chkUserActive;
        private Panel pnlActions;
        private Button btnDelete;
        private Button btnSave;
        private Label lblRol;
        private Label lblName;
        private Label lblIdentity;
        private TextBox txtSurname;
        private TextBox txtName;
        private TextBox txtAddress;
        private ComboBox cboRol;
        private Label lblAddress;
        private Label lblSurname;
        private Label lblFrmTitle;
        private Button btnCancelDetail;
        private Button btnSaveUpdate;
        private Label lblPnlSep001;
        private Button btnSaveInsert;
        private TextBox txtId;
        private Label lblId;
    }
}
