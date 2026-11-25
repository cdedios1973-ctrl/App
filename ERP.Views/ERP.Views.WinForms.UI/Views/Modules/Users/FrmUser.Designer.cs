namespace ERP.Views.WinForms.UI.Views.Users
{
    partial class FrmUser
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
            pnlUserDetail = new Panel();
            txtCountryIdentity = new TextBox();
            chkActive = new CheckBox();
            pnlActions = new Panel();
            btnClose = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            lblRol = new Label();
            panel1 = new Panel();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.icardUser();
            lblName = new Label();
            lblIdentity = new Label();
            button2 = new Button();
            txtSurname = new TextBox();
            label1 = new Label();
            txtName = new TextBox();
            txtAddress = new TextBox();
            cboRol = new ComboBox();
            lblAddress = new Label();
            lblSurname = new Label();
            pnlUserDetail.SuspendLayout();
            pnlActions.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUserDetail
            // 
            pnlUserDetail.BackColor = Color.White;
            pnlUserDetail.Controls.Add(txtCountryIdentity);
            pnlUserDetail.Controls.Add(chkActive);
            pnlUserDetail.Controls.Add(pnlActions);
            pnlUserDetail.Controls.Add(lblRol);
            pnlUserDetail.Controls.Add(panel1);
            pnlUserDetail.Controls.Add(lblName);
            pnlUserDetail.Controls.Add(lblIdentity);
            pnlUserDetail.Controls.Add(button2);
            pnlUserDetail.Controls.Add(txtSurname);
            pnlUserDetail.Controls.Add(label1);
            pnlUserDetail.Controls.Add(txtName);
            pnlUserDetail.Controls.Add(txtAddress);
            pnlUserDetail.Controls.Add(cboRol);
            pnlUserDetail.Controls.Add(lblAddress);
            pnlUserDetail.Controls.Add(lblSurname);
            pnlUserDetail.Dock = DockStyle.Fill;
            pnlUserDetail.Location = new Point(0, 0);
            pnlUserDetail.Name = "pnlUserDetail";
            pnlUserDetail.Padding = new Padding(20);
            pnlUserDetail.Size = new Size(758, 305);
            pnlUserDetail.TabIndex = 1;
            // 
            // txtCountryIdentity
            // 
            txtCountryIdentity.Font = new Font("Segoe UI", 11.25F);
            txtCountryIdentity.Location = new Point(297, 40);
            txtCountryIdentity.Name = "txtCountryIdentity";
            txtCountryIdentity.Size = new Size(202, 27);
            txtCountryIdentity.TabIndex = 2;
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
            chkActive.Location = new Point(386, 214);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(120, 20);
            chkActive.TabIndex = 22;
            chkActive.Text = "¿ Activo ?";
            chkActive.TextAlign = ContentAlignment.MiddleCenter;
            chkActive.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlActions.Controls.Add(btnClose);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Location = new Point(364, 251);
            pnlActions.Margin = new Padding(45, 3, 3, 3);
            pnlActions.Name = "pnlActions";
            pnlActions.RightToLeft = RightToLeft.No;
            pnlActions.Size = new Size(361, 42);
            pnlActions.TabIndex = 28;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(230, 230, 230);
            btnClose.FlatAppearance.BorderColor = Color.Gray;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(235, 6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 29);
            btnClose.TabIndex = 31;
            btnClose.Tag = "";
            btnClose.Text = " Cerrar";
            btnClose.UseVisualStyleBackColor = false;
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
            btnDelete.Location = new Point(120, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 31);
            btnDelete.TabIndex = 30;
            btnDelete.Tag = "";
            btnDelete.Text = " Eliminar";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.BackColor = Color.FromArgb(230, 230, 230);
            btnSave.FlatAppearance.BorderColor = Color.Gray;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 31);
            btnSave.TabIndex = 7;
            btnSave.Tag = "btnUsers";
            btnSave.Text = " Guardar";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 11.25F);
            lblRol.Location = new Point(174, 174);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(117, 23);
            lblRol.TabIndex = 3;
            lblRol.Text = "Rol:";
            lblRol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(icardUser1);
            panel1.Location = new Point(0, 19);
            panel1.Name = "panel1";
            panel1.Size = new Size(157, 280);
            panel1.TabIndex = 28;
            // 
            // icardUser1
            // 
            icardUser1.BackColor = Color.White;
            icardUser1.Location = new Point(28, 21);
            icardUser1.Margin = new Padding(14, 0, 25, 15);
            icardUser1.Name = "icardUser1";
            icardUser1.Size = new Size(104, 122);
            icardUser1.TabIndex = 26;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11.25F);
            lblName.Location = new Point(174, 75);
            lblName.Name = "lblName";
            lblName.Size = new Size(117, 23);
            lblName.TabIndex = 8;
            lblName.Text = "Nombre:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIdentity
            // 
            lblIdentity.Font = new Font("Segoe UI", 11.25F);
            lblIdentity.Location = new Point(174, 42);
            lblIdentity.Name = "lblIdentity";
            lblIdentity.Size = new Size(117, 23);
            lblIdentity.TabIndex = 0;
            lblIdentity.Text = "Nº Identidad:";
            lblIdentity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.FlatAppearance.BorderColor = Color.Silver;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Marlett", 8.25F);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(1324, 27);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(23, 21);
            button2.TabIndex = 25;
            button2.Text = "0";
            button2.UseVisualStyleBackColor = true;
            // 
            // txtSurname
            // 
            txtSurname.Font = new Font("Segoe UI", 11.25F);
            txtSurname.Location = new Point(297, 105);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(435, 27);
            txtSurname.TabIndex = 5;
            // 
            // label1
            // 
            label1.BackColor = Color.Gainsboro;
            label1.FlatStyle = FlatStyle.Flat;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(0, 3);
            label1.Name = "label1";
            label1.Size = new Size(765, 15);
            label1.TabIndex = 23;
            label1.Text = "root@erp_system:~/erp/Users/#";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 11.25F);
            txtName.Location = new Point(297, 73);
            txtName.Name = "txtName";
            txtName.Size = new Size(202, 27);
            txtName.TabIndex = 9;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 11.25F);
            txtAddress.Location = new Point(297, 139);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(435, 27);
            txtAddress.TabIndex = 7;
            // 
            // cboRol
            // 
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.Font = new Font("Segoe UI", 11.25F);
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(297, 172);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(202, 28);
            cboRol.TabIndex = 1;
            // 
            // lblAddress
            // 
            lblAddress.Font = new Font("Segoe UI", 11.25F);
            lblAddress.Location = new Point(174, 141);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(117, 23);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Dirección:";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSurname
            // 
            lblSurname.Font = new Font("Segoe UI", 11.25F);
            lblSurname.Location = new Point(174, 108);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(117, 23);
            lblSurname.TabIndex = 4;
            lblSurname.Text = "Apellidos:";
            lblSurname.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(758, 305);
            Controls.Add(pnlUserDetail);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmUser";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Usuari@s";
            pnlUserDetail.ResumeLayout(false);
            pnlUserDetail.PerformLayout();
            pnlActions.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUserDetail;
        private Button button2;
        private Label label1;
        private Controls.ItemCards.icardUser icardUser1;
        private Label lblIdentity;
        private TextBox txtCountryIdentity;
        private ComboBox cboRol;
        private Panel pnlActions;
        private Button btnSave;
        private Label lblRol;
        private Button btnClose;
        private Button btnDelete;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblSurname;
        private TextBox txtSurname;
        private Label lblName;
        private TextBox txtName;
        private CheckBox chkActive;
        private Panel panel1;
    }
}