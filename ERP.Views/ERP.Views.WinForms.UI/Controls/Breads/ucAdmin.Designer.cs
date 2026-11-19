namespace ERP.Views.WinForms.UI.Controls.Breads
{
    partial class ucAdmin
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
            btnCompany = new Button();
            btnRoles = new Button();
            btnUsers = new Button();
            SuspendLayout();
            // 
            // btnCompany
            // 
            btnCompany.BackColor = Color.LightGray;
            btnCompany.FlatAppearance.BorderColor = Color.Gray;
            btnCompany.FlatAppearance.BorderSize = 0;
            btnCompany.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnCompany.FlatStyle = FlatStyle.Flat;
            btnCompany.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCompany.Location = new Point(227, 1);
            btnCompany.Name = "btnCompany";
            btnCompany.Size = new Size(106, 30);
            btnCompany.TabIndex = 8;
            btnCompany.Tag = "btnCompany";
            btnCompany.Text = "📊 Empresa";
            btnCompany.UseVisualStyleBackColor = false;
            // 
            // btnRoles
            // 
            btnRoles.BackColor = Color.LightGray;
            btnRoles.FlatAppearance.BorderColor = Color.Gray;
            btnRoles.FlatAppearance.BorderSize = 0;
            btnRoles.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnRoles.FlatStyle = FlatStyle.Flat;
            btnRoles.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRoles.Location = new Point(115, 1);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(106, 30);
            btnRoles.TabIndex = 7;
            btnRoles.Tag = "btnRoles";
            btnRoles.Text = "🔐 Roles ";
            btnRoles.UseVisualStyleBackColor = false;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.LightGray;
            btnUsers.FlatAppearance.BorderColor = Color.Gray;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUsers.Location = new Point(3, 1);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(106, 30);
            btnUsers.TabIndex = 6;
            btnUsers.Tag = "btnUsers";
            btnUsers.Text = "\U0001f9d1 Usuarios";
            btnUsers.UseVisualStyleBackColor = false;
            // 
            // ucAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnCompany);
            Controls.Add(btnRoles);
            Controls.Add(btnUsers);
            Name = "ucAdmin";
            Size = new Size(337, 32);
            ResumeLayout(false);
        }

        #endregion

        private Button btnCompany;
        private Button btnRoles;
        private Button btnUsers;
    }
}
