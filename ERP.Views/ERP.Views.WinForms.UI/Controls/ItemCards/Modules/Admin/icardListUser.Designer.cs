namespace ERP.Views.WinForms.UI.Controls.ItemCards.Admin
{
    partial class icardListUser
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
            lblTitle = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.White;
            lblTitle.Dock = DockStyle.Bottom;
            lblTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(0, 59);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 2, 0, 0);
            lblTitle.Size = new Size(69, 54);
            lblTitle.TabIndex = 8;
            lblTitle.Text = "Apellidos, Nombre";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // icardListUser
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Controls.Add(lblTitle);
            Name = "icardListUser";
            Size = new Size(69, 113);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
    }
}
