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
            pbIcon = new PictureBox();
            label1 = new Label();
            pnlHeader = new Panel();
            pnlDetail = new Panel();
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
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            pnlHeader.SuspendLayout();
            pnlDetail.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // pbIcon
            // 
            pbIcon.Image = Properties.Resources.IconoUser;
            pbIcon.Location = new Point(12, 3);
            pbIcon.Name = "pbIcon";
            pbIcon.Size = new Size(23, 30);
            pbIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pbIcon.TabIndex = 100;
            pbIcon.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(252, 7);
            label1.Name = "label1";
            label1.Size = new Size(163, 23);
            label1.TabIndex = 0;
            label1.Text = "Ficha de Roles";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(200, 200, 200);
            pnlHeader.Controls.Add(pbIcon);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(687, 36);
            pnlHeader.TabIndex = 27;
            // 
            // pnlDetail
            // 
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
            pnlDetail.Size = new Size(687, 196);
            pnlDetail.TabIndex = 28;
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
            // chkRolActive
            // 
            chkRolActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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
            pnlActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlActions.Controls.Add(btnClose);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Location = new Point(204, 134);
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
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.75F);
            txtName.Location = new Point(185, 57);
            txtName.Name = "txtName";
            txtName.Size = new Size(395, 25);
            txtName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 9.75F);
            lblDescription.Location = new Point(62, 93);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(117, 23);
            lblDescription.TabIndex = 34;
            lblDescription.Text = "Descripcion:";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmRolesDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 242, 242);
            ClientSize = new Size(687, 232);
            Controls.Add(pnlDetail);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmRolesDetail";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbIcon;
        private Label label1;
        private Panel pnlHeader;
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
    }
}