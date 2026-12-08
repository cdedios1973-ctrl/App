namespace ERP.Views.WinForms.UI.Views.Modules.Rol
{
    partial class FrmRoles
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
            pnlContainer = new Panel();
            pnlFooter = new Panel();
            pnlTitle = new Panel();
            btnMinimize = new Button();
            btnClose = new Button();
            lblRolesTitle = new Label();
            flpRoles = new FlowLayoutPanel();
            pnlList = new Panel();
            icardRoles1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardRoles();
            btnInsert = new Button();
            lblSep001 = new Label();
            lblList = new Label();
            lblIcon = new Label();
            pnlContainer.SuspendLayout();
            pnlTitle.SuspendLayout();
            pnlList.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.WhiteSmoke;
            pnlContainer.Controls.Add(lblSep001);
            pnlContainer.Controls.Add(lblList);
            pnlContainer.Controls.Add(pnlFooter);
            pnlContainer.Controls.Add(pnlTitle);
            pnlContainer.Controls.Add(flpRoles);
            pnlContainer.Controls.Add(pnlList);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(777, 265);
            pnlContainer.TabIndex = 27;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(15, 76, 129);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 261);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(777, 4);
            pnlFooter.TabIndex = 105;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.FromArgb(15, 76, 129);
            pnlTitle.Controls.Add(lblIcon);
            pnlTitle.Controls.Add(btnMinimize);
            pnlTitle.Controls.Add(btnClose);
            pnlTitle.Controls.Add(lblRolesTitle);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(777, 31);
            pnlTitle.TabIndex = 104;
            // 
            // btnMinimize
            // 
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Marlett", 8.25F);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Location = new Point(717, 0);
            btnMinimize.Margin = new Padding(4, 3, 4, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(30, 31);
            btnMinimize.TabIndex = 101;
            btnMinimize.Text = "0";
            btnMinimize.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Marlett", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(747, 0);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(30, 31);
            btnClose.TabIndex = 102;
            btnClose.Text = "r";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblRolesTitle
            // 
            lblRolesTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblRolesTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblRolesTitle.ForeColor = Color.White;
            lblRolesTitle.Location = new Point(315, 4);
            lblRolesTitle.Name = "lblRolesTitle";
            lblRolesTitle.Size = new Size(122, 23);
            lblRolesTitle.TabIndex = 0;
            lblRolesTitle.Text = "Roles";
            lblRolesTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpRoles
            // 
            flpRoles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpRoles.BackColor = Color.White;
            flpRoles.Location = new Point(147, 79);
            flpRoles.Margin = new Padding(0);
            flpRoles.Name = "flpRoles";
            flpRoles.Padding = new Padding(15, 20, 5, 5);
            flpRoles.Size = new Size(600, 160);
            flpRoles.TabIndex = 13;
            // 
            // pnlList
            // 
            pnlList.BackColor = Color.Transparent;
            pnlList.Controls.Add(icardRoles1);
            pnlList.Controls.Add(btnInsert);
            pnlList.Location = new Point(29, 79);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(104, 160);
            pnlList.TabIndex = 23;
            // 
            // icardRoles1
            // 
            icardRoles1.BackColor = Color.Transparent;
            icardRoles1.Location = new Point(0, 0);
            icardRoles1.Margin = new Padding(14, 0, 25, 15);
            icardRoles1.Name = "icardRoles1";
            icardRoles1.Size = new Size(104, 122);
            icardRoles1.TabIndex = 20;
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
            // lblSep001
            // 
            lblSep001.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSep001.BackColor = Color.Silver;
            lblSep001.Location = new Point(35, 67);
            lblSep001.Name = "lblSep001";
            lblSep001.Size = new Size(714, 2);
            lblSep001.TabIndex = 106;
            // 
            // lblList
            // 
            lblList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblList.BackColor = Color.Transparent;
            lblList.FlatStyle = FlatStyle.Flat;
            lblList.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblList.ForeColor = Color.FromArgb(64, 64, 64);
            lblList.Location = new Point(37, 46);
            lblList.Name = "lblList";
            lblList.Size = new Size(223, 17);
            lblList.TabIndex = 107;
            lblList.Text = " Listado de Roles de Aplicación";
            lblList.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIcon
            // 
            lblIcon.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIcon.ForeColor = Color.White;
            lblIcon.Location = new Point(29, 1);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(34, 30);
            lblIcon.TabIndex = 108;
            lblIcon.Text = "";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmRoles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(777, 265);
            Controls.Add(pnlContainer);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FrmRoles";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mantenimiento de Roles";
            pnlContainer.ResumeLayout(false);
            pnlTitle.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContainer;
        private FlowLayoutPanel flpRoles;
        private Panel pnlList;
        private Button btnInsert;
        private Controls.ItemCards.Admin.icardRoles icardRoles1;
        private Panel pnlTitle;
        private Button btnMinimize;
        private Button btnClose;
        private PictureBox pbIcon;
        private Label lblRolesTitle;
        private Panel pnlFooter;
        private Label lblSep001;
        private Label lblList;
        private Label lblIcon;
    }
}