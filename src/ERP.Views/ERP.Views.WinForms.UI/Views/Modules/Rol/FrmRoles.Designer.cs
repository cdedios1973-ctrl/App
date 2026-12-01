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
            flpRoles = new FlowLayoutPanel();
            pnlList = new Panel();
            icardRoles1 = new ERP.Views.WinForms.UI.Controls.ItemCards.Admin.icardRoles();
            btnInsert = new Button();
            pnlContainer.SuspendLayout();
            pnlList.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContainer
            // 
            pnlContainer.Controls.Add(flpRoles);
            pnlContainer.Controls.Add(pnlList);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(777, 241);
            pnlContainer.TabIndex = 27;
            // 
            // flpRoles
            // 
            flpRoles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpRoles.Location = new Point(143, 24);
            flpRoles.Margin = new Padding(0);
            flpRoles.Name = "flpRoles";
            flpRoles.Padding = new Padding(15, 20, 5, 5);
            flpRoles.Size = new Size(600, 185);
            flpRoles.TabIndex = 13;
            // 
            // pnlList
            // 
            pnlList.BackColor = Color.Transparent;
            pnlList.Controls.Add(icardRoles1);
            pnlList.Controls.Add(btnInsert);
            pnlList.Location = new Point(25, 24);
            pnlList.Name = "pnlList";
            pnlList.Size = new Size(104, 160);
            pnlList.TabIndex = 23;
            // 
            // icardRoles1
            // 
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
            // FrmRoles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(777, 241);
            Controls.Add(pnlContainer);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmRoles";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mantenimiento de Roles";
            pnlContainer.ResumeLayout(false);
            pnlList.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContainer;
        private TextBox txtSearch;
        private Label lblSep001;
        private FlowLayoutPanel flpRoles;
        private Panel pnlList;
        private Controls.ItemCards.IcardUser icardUser1;
        private Button btnInsert;
        private Controls.ItemCards.Admin.icardRoles icardRoles1;
        private Label lblSearch;
        private Button btnFilter;
    }
}