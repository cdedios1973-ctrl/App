using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ERP.Views.WinForms.UI.Controls.Breads
{

    public partial class ucAdmin : UserControl
    {
        public event EventHandler? UsersClick;
        public event EventHandler? RolesClick;
        public event EventHandler? CompanyClick;

        public ucAdmin()
        {
            InitializeComponent();

            btnUsers.Click += (s, e) => UsersClick?.Invoke(this, e);
            btnRoles.Click += (s, e) => RolesClick?.Invoke(this, e);
            btnCompany.Click += (s, e) => CompanyClick?.Invoke(this, e);

            this.DoubleBuffered = true;
        }
    }
}
