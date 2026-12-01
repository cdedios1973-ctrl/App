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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsers));
            pnlContainer = new Panel();
            lblActive = new Label();
            cboStatus = new ComboBox();
            txtSearch = new TextBox();
            lblSep001 = new Label();
            flpUsers = new FlowLayoutPanel();
            pnlList = new Panel();
            icardUser1 = new ERP.Views.WinForms.UI.Controls.ItemCards.IcardUser();
            btnInsert = new Button();
            lblSearch = new Label();
            btnFilter = new Button();
            pnlContainer.SuspendLayout();
            pnlList.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContainer
            // 
            pnlContainer.Controls.Add(lblActive);
            pnlContainer.Controls.Add(cboStatus);
            pnlContainer.Controls.Add(txtSearch);
            pnlContainer.Controls.Add(lblSep001);
            pnlContainer.Controls.Add(flpUsers);
            pnlContainer.Controls.Add(pnlList);
            pnlContainer.Controls.Add(lblSearch);
            pnlContainer.Controls.Add(btnFilter);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(777, 241);
            pnlContainer.TabIndex = 26;
            // 
            // lblActive
            // 
            lblActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblActive.BackColor = Color.Transparent;
            lblActive.FlatStyle = FlatStyle.Flat;
            lblActive.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActive.ForeColor = Color.DimGray;
            lblActive.Location = new Point(25, 14);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(127, 17);
            lblActive.TabIndex = 26;
            lblActive.Text = "Estado";
            lblActive.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboStatus
            // 
            cboStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.BackColor = Color.White;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FlatStyle = FlatStyle.Flat;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(158, 12);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(109, 23);
            cboStatus.TabIndex = 0;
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
            // flpUsers
            // 
            flpUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpUsers.Location = new Point(143, 47);
            flpUsers.Margin = new Padding(0);
            flpUsers.Name = "flpUsers";
            flpUsers.Padding = new Padding(15, 20, 5, 5);
            flpUsers.Size = new Size(605, 185);
            flpUsers.TabIndex = 13;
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
            // FrmUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(777, 241);
            Controls.Add(pnlContainer);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmUsers";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mantenimiento de Usuarios";
            pnlContainer.ResumeLayout(false);
            pnlContainer.PerformLayout();
            pnlList.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlContainer;
        private TextBox txtSearch;
        private Label lblSep001;
        private FlowLayoutPanel flpUsers;
        private Panel pnlList;
        private Controls.ItemCards.IcardUser icardUser1;
        private Button btnInsert;
        private Label lblSearch;
        private Button btnFilter;
        private Label lblActive;
        private ComboBox cboStatus;
    }
}