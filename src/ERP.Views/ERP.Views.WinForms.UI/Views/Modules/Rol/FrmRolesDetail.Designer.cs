namespace ERP.Views.WinForms.UI.Views.Modules.Rol
{
    partial class FrmRolesDetail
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
            lblTitle = new Label();
            pnlTitle = new Panel();
            pnlDetail = new Panel();
            panel1 = new Panel();
            chkNasRead = new CheckBox();
            chkNasWrite = new CheckBox();
            pnlFooter = new Panel();
            lblNas = new Label();
            txtId = new TextBox();
            lblId = new Label();
            chkRolActive = new CheckBox();
            pnlActions = new Panel();
            btnClose = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            lblName = new Label();
            txtDescription = new TextBox();
            txtName = new TextBox();
            lblDescription = new Label();
            lblIcon = new Label();
            pnlTitle.SuspendLayout();
            pnlDetail.SuspendLayout();
            panel1.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitle.Location = new Point(264, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(130, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Ficha de Roles";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.FromArgb(200, 200, 200);
            pnlTitle.Controls.Add(lblIcon);
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(687, 36);
            pnlTitle.TabIndex = 27;
            // 
            // pnlDetail
            // 
            pnlDetail.Controls.Add(panel1);
            pnlDetail.Controls.Add(pnlFooter);
            pnlDetail.Controls.Add(lblNas);
            pnlDetail.Controls.Add(txtId);
            pnlDetail.Controls.Add(lblId);
            pnlDetail.Controls.Add(chkRolActive);
            pnlDetail.Controls.Add(pnlActions);
            pnlDetail.Controls.Add(lblName);
            pnlDetail.Controls.Add(txtDescription);
            pnlDetail.Controls.Add(txtName);
            pnlDetail.Controls.Add(lblDescription);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 36);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(687, 248);
            pnlDetail.TabIndex = 28;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(chkNasRead);
            panel1.Controls.Add(chkNasWrite);
            panel1.Location = new Point(185, 129);
            panel1.Name = "panel1";
            panel1.Size = new Size(395, 25);
            panel1.TabIndex = 105;
            // 
            // chkNasRead
            // 
            chkNasRead.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkNasRead.BackColor = Color.Transparent;
            chkNasRead.CheckAlign = ContentAlignment.MiddleRight;
            chkNasRead.FlatStyle = FlatStyle.Flat;
            chkNasRead.Font = new Font("Segoe UI", 9.75F);
            chkNasRead.ForeColor = Color.FromArgb(0, 64, 0);
            chkNasRead.Location = new Point(79, 2);
            chkNasRead.Name = "chkNasRead";
            chkNasRead.RightToLeft = RightToLeft.Yes;
            chkNasRead.Size = new Size(87, 19);
            chkNasRead.TabIndex = 100;
            chkNasRead.Text = "Lectura:";
            chkNasRead.TextAlign = ContentAlignment.MiddleCenter;
            chkNasRead.UseVisualStyleBackColor = false;
            // 
            // chkNasWrite
            // 
            chkNasWrite.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkNasWrite.BackColor = Color.Transparent;
            chkNasWrite.CheckAlign = ContentAlignment.MiddleRight;
            chkNasWrite.FlatStyle = FlatStyle.Flat;
            chkNasWrite.Font = new Font("Segoe UI", 9.75F);
            chkNasWrite.ForeColor = Color.FromArgb(0, 0, 192);
            chkNasWrite.Location = new Point(187, 2);
            chkNasWrite.Name = "chkNasWrite";
            chkNasWrite.Size = new Size(112, 20);
            chkNasWrite.TabIndex = 103;
            chkNasWrite.Text = "Escritura:";
            chkNasWrite.TextAlign = ContentAlignment.MiddleCenter;
            chkNasWrite.UseVisualStyleBackColor = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.Gainsboro;
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 236);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(687, 12);
            pnlFooter.TabIndex = 104;
            // 
            // lblNas
            // 
            lblNas.BackColor = Color.Transparent;
            lblNas.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblNas.Location = new Point(62, 129);
            lblNas.Name = "lblNas";
            lblNas.Size = new Size(117, 23);
            lblNas.TabIndex = 102;
            lblNas.Text = "Acceso a NAS:";
            lblNas.TextAlign = ContentAlignment.MiddleLeft;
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
            lblId.BackColor = Color.Transparent;
            lblId.Font = new Font("Segoe UI", 9.75F);
            lblId.Location = new Point(62, 21);
            lblId.Name = "lblId";
            lblId.Size = new Size(117, 23);
            lblId.TabIndex = 44;
            lblId.Text = "ID:";
            lblId.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkRolActive
            // 
            chkRolActive.BackColor = Color.Transparent;
            chkRolActive.CheckAlign = ContentAlignment.MiddleRight;
            chkRolActive.Checked = true;
            chkRolActive.CheckState = CheckState.Checked;
            chkRolActive.FlatStyle = FlatStyle.Flat;
            chkRolActive.Font = new Font("Segoe UI", 9.75F);
            chkRolActive.Location = new Point(460, 19);
            chkRolActive.Name = "chkRolActive";
            chkRolActive.Size = new Size(120, 25);
            chkRolActive.TabIndex = 5;
            chkRolActive.Text = "¿ Activo ?";
            chkRolActive.TextAlign = ContentAlignment.MiddleCenter;
            chkRolActive.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnClose);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(204, 176);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(387, 38);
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
            btnClose.Location = new Point(268, 3);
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
            btnSave.Location = new Point(13, 3);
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
            btnDelete.Location = new Point(129, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 31);
            btnDelete.TabIndex = 7;
            btnDelete.Tag = "";
            btnDelete.Text = " Eliminar";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // lblName
            // 
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Segoe UI", 9.75F);
            lblName.Location = new Point(62, 57);
            lblName.Name = "lblName";
            lblName.Size = new Size(117, 23);
            lblName.TabIndex = 38;
            lblName.Text = "Nombre:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDescription
            // 
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 9.75F);
            txtDescription.Location = new Point(185, 93);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(395, 25);
            txtDescription.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.75F);
            txtName.Location = new Point(185, 57);
            txtName.Name = "txtName";
            txtName.Size = new Size(395, 25);
            txtName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 9.75F);
            lblDescription.Location = new Point(62, 93);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(117, 23);
            lblDescription.TabIndex = 34;
            lblDescription.Text = "Descripcion:";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIcon
            // 
            lblIcon.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIcon.ForeColor = Color.FromArgb(64, 64, 64);
            lblIcon.Location = new Point(22, 3);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(34, 30);
            lblIcon.TabIndex = 109;
            lblIcon.Text = "";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmRolesDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 242, 242);
            ClientSize = new Size(687, 284);
            Controls.Add(pnlDetail);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmRolesDetail";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            pnlTitle.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            panel1.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label lblTitle;
        private Panel pnlTitle;
        private Panel pnlDetail;
        private TextBox txtId;
        private Label lblId;
        private CheckBox chkRolActive;
        private Panel pnlActions;
        private Button btnClose;
        private Button btnSave;
        private Button btnDelete;
        private Label lblName;
        private TextBox txtDescription;
        private TextBox txtName;
        private Label lblDescription;
        private Label lblNas;
        private CheckBox chkNasRead;
        private CheckBox chkNasWrite;
        private Panel panel1;
        private Panel pnlFooter;
        private Label lblIcon;
    }
}