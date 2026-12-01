namespace ERP.Views.WinForms.UI.CardsControls
{
    partial class ItemCardControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemCardControl));
            lblTitle = new Label();
            lblSubtitle = new Label();
            picIcon = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 53);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(77, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "User";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Bottom;
            lblSubtitle.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(0, 74);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(77, 15);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Rol";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picIcon
            // 
            picIcon.BackColor = Color.White;
            picIcon.Dock = DockStyle.Top;
            picIcon.Image = (Image)resources.GetObject("picIcon.Image");
            picIcon.Location = new Point(0, 0);
            picIcon.Name = "picIcon";
            picIcon.Padding = new Padding(8);
            picIcon.Size = new Size(77, 53);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.TabIndex = 0;
            picIcon.TabStop = false;
            // 
            // ItemCardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(picIcon);
            Margin = new Padding(0, 0, 20, 15);
            Name = "ItemCardControl";
            Size = new Size(77, 89);
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lblTitle;
        private Label lblSubtitle;
        private PictureBox picIcon;
    }
}
