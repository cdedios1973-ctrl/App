using ERP.Application.Modules.Users;
using ERP.Views.Presenter.Modules.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ERP.Views.WinForms.UI.Controls.Entity
{
    public partial class ucUsersList : UserControl, IUserView
    {
        // Mapeo directo de los controles a las propiedades
        public string FilterText => txtFilter.Text;
        public bool OnlyActiveUsers => chkActive.Checked;

        public ucUsersList()
        {
            InitializeComponent();
            // Cuando pulsan el botón real, dispara el evento de la interfaz
            //btnFilter.Click += (s, e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        }

        public void SetUsersList(List<UserDto> users)
        {
            flpAdmin.Controls.Clear();
            foreach (var user in users)
            {
                //flpAdmin.Controls.Add();
            }
            //dgvUsers.DataSource = users;
        }


    }
}