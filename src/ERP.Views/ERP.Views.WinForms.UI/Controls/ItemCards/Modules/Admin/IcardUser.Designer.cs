namespace ERP.Views.WinForms.UI.Controls.ItemCards
{
    partial class IcardUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IcardUser));
            lblSubtitle = new Label();
            lblTitle = new Label();
            picIcon = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            SuspendLayout();
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.FromArgb(224, 224, 224);
            lblSubtitle.Dock = DockStyle.Bottom;
            lblSubtitle.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(64, 64, 64);
            lblSubtitle.Location = new Point(0, 93);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(104, 25);
            lblSubtitle.TabIndex = 8;
            lblSubtitle.Text = "Administración";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(224, 224, 224);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(0, 68);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 2, 0, 0);
            lblTitle.Size = new Size(104, 25);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Usuarios";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picIcon
            // 
            picIcon.BackColor = Color.Transparent;
            picIcon.Dock = DockStyle.Top;
            picIcon.Image = (Image)resources.GetObject("picIcon.Image");
            picIcon.Location = new Point(0, 0);
            picIcon.Name = "picIcon";
            picIcon.Padding = new Padding(8);
            picIcon.Size = new Size(104, 68);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.TabIndex = 6;
            picIcon.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.FromArgb(164, 202, 238);
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(64, 64, 64);
            label1.Location = new Point(33, 24);
            label1.Name = "label1";
            label1.Size = new Size(36, 28);
            label1.TabIndex = 9;
            label1.Text = "";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // IcardUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(label1);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(picIcon);
            Margin = new Padding(14, 0, 25, 15);
            Name = "IcardUser";
            Size = new Size(104, 118);
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblSubtitle;
        private Label lblTitle;
        private PictureBox picIcon;
        private Label label1;
    }
}
