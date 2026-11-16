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
            gbLogin = new GroupBox();
            txtPass = new TextBox();
            txtUser = new TextBox();
            lblPassword = new Label();
            lblUser = new Label();
            btnAccept = new Button();
            pnlTitle = new Panel();
            lblTitle = new Label();
            btnMinimize = new Button();
            btnClose = new Button();
            button1 = new Button();
            gbLogin.SuspendLayout();
            pnlTitle.SuspendLayout();
            SuspendLayout();
            // 
            // gbLogin
            // 
            gbLogin.Controls.Add(txtPass);
            gbLogin.Controls.Add(txtUser);
            gbLogin.Controls.Add(lblPassword);
            gbLogin.Controls.Add(lblUser);
            gbLogin.Dock = DockStyle.Top;
            gbLogin.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            gbLogin.Location = new Point(0, 26);
            gbLogin.Margin = new Padding(4);
            gbLogin.Name = "gbLogin";
            gbLogin.Padding = new Padding(4);
            gbLogin.Size = new Size(397, 102);
            gbLogin.TabIndex = 0;
            gbLogin.TabStop = false;
            gbLogin.Text = "Introduzca:";
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.White;
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            txtPass.ForeColor = Color.DarkBlue;
            txtPass.Location = new Point(189, 60);
            txtPass.Margin = new Padding(4, 3, 4, 3);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(173, 25);
            txtPass.TabIndex = 3;
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.White;
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            txtUser.ForeColor = Color.DarkBlue;
            txtUser.Location = new Point(189, 23);
            txtUser.Margin = new Padding(4, 3, 4, 3);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(173, 25);
            txtUser.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            lblPassword.ForeColor = Color.Black;
            lblPassword.Location = new Point(38, 65);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(99, 17);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Clave de acceso:";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            lblUser.ForeColor = Color.Black;
            lblUser.Location = new Point(38, 33);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(54, 17);
            lblUser.TabIndex = 0;
            lblUser.Text = "Usuario:";
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.DarkGray;
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI", 9.75F);
            btnAccept.ForeColor = Color.Black;
            btnAccept.Location = new Point(282, 135);
            btnAccept.Margin = new Padding(4, 3, 4, 3);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(80, 26);
            btnAccept.TabIndex = 0;
            btnAccept.Text = "&Login";
            btnAccept.UseVisualStyleBackColor = false;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.Silver;
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(btnMinimize);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.ForeColor = Color.White;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Margin = new Padding(4, 3, 4, 3);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(397, 26);
            pnlTitle.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.AutoSize = true;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.ForeColor = Color.Maroon;
            lblTitle.Location = new Point(9, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(147, 15);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "root@erp_system:~# login";
            // 
            // btnMinimize
            // 
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Marlett", 9F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnMinimize.ForeColor = Color.Black;
            btnMinimize.Location = new Point(351, 0);
            btnMinimize.Margin = new Padding(4, 3, 4, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(23, 26);
            btnMinimize.TabIndex = 3;
            btnMinimize.Text = "0";
            btnMinimize.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 9F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(374, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(23, 26);
            btnClose.TabIndex = 4;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkGray;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(189, 135);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(80, 26);
            button1.TabIndex = 3;
            button1.Text = "&Salir";
            button1.UseVisualStyleBackColor = false;
            // 
            // FrmLoginService
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 245);
            ClientSize = new Size(397, 170);
            Controls.Add(button1);
            Controls.Add(btnAccept);
            Controls.Add(gbLogin);
            Controls.Add(pnlTitle);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmLoginService";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Servicio de Acceso a la Aplicación";
            gbLogin.ResumeLayout(false);
            gbLogin.PerformLayout();
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnClose;
        private Label lblTitle;
        private Button button1;
    }
}