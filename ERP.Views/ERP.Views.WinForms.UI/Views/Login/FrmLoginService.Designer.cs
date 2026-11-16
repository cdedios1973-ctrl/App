namespace ERP.Views.WinForms.UI
{
    partial class FrmLoginService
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLoginService));
            txtPass = new TextBox();
            txtUser = new TextBox();
            lblPassword = new Label();
            lblUser = new Label();
            btnAccept = new Button();
            pnlTitle = new Panel();
            lblTitle = new Label();
            btnClose = new Button();
            btnCancel = new Button();
            pnlLeft = new Panel();
            lblSubTitle = new Label();
            lblAppName = new Label();
            pbIcon = new PictureBox();
            pnlBody = new Panel();
            lblGroup = new Label();
            pnlTitle.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.White;
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtPass.ForeColor = Color.DarkBlue;
            txtPass.Location = new Point(118, 166);
            txtPass.Margin = new Padding(4, 3, 4, 3);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(271, 33);
            txtPass.TabIndex = 3;
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.White;
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtUser.ForeColor = Color.DarkBlue;
            txtUser.Location = new Point(118, 71);
            txtUser.Margin = new Padding(4, 3, 4, 3);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(271, 33);
            txtUser.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 14.25F);
            lblPassword.ForeColor = Color.Black;
            lblPassword.Location = new Point(118, 138);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(150, 25);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Clave de acceso:";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 14.25F);
            lblUser.ForeColor = Color.Black;
            lblUser.Location = new Point(118, 43);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(81, 25);
            lblUser.TabIndex = 0;
            lblUser.Text = "Usuario:";
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.FromArgb(15, 76, 129);
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAccept.ForeColor = Color.White;
            btnAccept.Location = new Point(263, 256);
            btnAccept.Margin = new Padding(4, 3, 4, 3);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(126, 35);
            btnAccept.TabIndex = 0;
            btnAccept.Text = "&Login";
            btnAccept.UseVisualStyleBackColor = false;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.LightGray;
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.ForeColor = Color.White;
            pnlTitle.Location = new Point(1, 1);
            pnlTitle.Margin = new Padding(4, 3, 4, 3);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(769, 26);
            pnlTitle.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.AutoSize = true;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(13, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(147, 15);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "root@erp_system:~# login";
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 9F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(746, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 26);
            btnClose.TabIndex = 4;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.WhiteSmoke;
            btnCancel.FlatAppearance.BorderColor = SystemColors.ScrollBar;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(118, 256);
            btnCancel.Margin = new Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(81, 35);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "&Salir";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(15, 76, 129);
            pnlLeft.Controls.Add(lblSubTitle);
            pnlLeft.Controls.Add(lblAppName);
            pnlLeft.Controls.Add(pbIcon);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(1, 27);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(260, 472);
            pnlLeft.TabIndex = 4;
            // 
            // lblSubTitle
            // 
            lblSubTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblSubTitle.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = Color.FromArgb(180, 190, 200);
            lblSubTitle.Location = new Point(13, 121);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(233, 25);
            lblSubTitle.TabIndex = 2;
            lblSubTitle.Text = "Panel de administración";
            lblSubTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAppName
            // 
            lblAppName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblAppName.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(13, 96);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(233, 25);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "APP SYSTEM DEMO";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbIcon
            // 
            pbIcon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbIcon.Image = (Image)resources.GetObject("pbIcon.Image");
            pbIcon.Location = new Point(13, 12);
            pbIcon.Name = "pbIcon";
            pbIcon.Size = new Size(233, 50);
            pbIcon.SizeMode = PictureBoxSizeMode.CenterImage;
            pbIcon.TabIndex = 0;
            pbIcon.TabStop = false;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(txtUser);
            pnlBody.Controls.Add(lblUser);
            pnlBody.Controls.Add(txtPass);
            pnlBody.Controls.Add(lblPassword);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Controls.Add(btnAccept);
            pnlBody.Location = new Point(267, 92);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(492, 337);
            pnlBody.TabIndex = 6;
            // 
            // lblGroup
            // 
            lblGroup.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGroup.ForeColor = Color.Black;
            lblGroup.Location = new Point(267, 64);
            lblGroup.Margin = new Padding(4, 0, 4, 0);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(492, 25);
            lblGroup.TabIndex = 7;
            lblGroup.Text = "Introduzca credenciales";
            lblGroup.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmLoginService
            // 
            AcceptButton = btnAccept;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(771, 500);
            Controls.Add(lblGroup);
            Controls.Add(pnlBody);
            Controls.Add(pnlLeft);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmLoginService";
            Padding = new Padding(1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Servicio de Acceso a la Aplicación";
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Button btnClose;
        private Label lblTitle;
        private Button btnCancel;
        private Panel pnlLeft;
        private Panel pnlBody;
        private Label lblGroup;
        private PictureBox pbIcon;
        private Label lblAppName;
        private Label lblSubTitle;
    }
}