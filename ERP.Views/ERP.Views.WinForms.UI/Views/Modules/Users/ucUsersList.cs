using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Users;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.WinForms.UI.Controls.ItemCards.Admin;
using ERP.Views.WinForms.UI.Views.Users;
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
    // TODO : El boton añadir pasa al detalle ID = 0, para llamar despues a InsertService
    //          Si se ha editado una ficha UpdateService
    // TODO : pasar lista de dto de roles para el combo.

    public partial class ucUsersList : UserControl, IUsersView
    {

        public event EventHandler? SaveClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? CloseClick;
        public event EventHandler? ViewClosed;
        public event EventHandler? ApplyFilterClick;
        public event EventHandler? ViewLoaded;
        public string SurnameFilter => txtSurname.Text;
        public bool ActiveUsers => chkActive.Checked;

        private UserDto _selectedUser;
        public UserDto SelectedUser => _selectedUser;

        private List<RolesDto> _roles;

        public ucUsersList()
        {
            InitializeComponent();
            this.Load += (s, e) => ViewLoaded?.Invoke(this, EventArgs.Empty);
            this.btnFilter.Click += (s, e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        }

        public void SetUsers(List<UserDto> users)
        {
            while (flpAdmin.Controls.Count > 0) flpAdmin.Controls[0].Dispose();
            flpAdmin.Controls.Clear();

            if (users == null) return;

            foreach (var user in users)
            {
                var card = new icardListUser();
                card.SetUserData($"{user.Surname}\n{user.Name}", user);
                card.Click += (s, e) =>
                {
                    _selectedUser = user;
                    this.ShowUserDetail(user);
                };
                flpAdmin.Controls.Add(card);
            }
        }

        public void SetRoles(List<RolesDto> roles)
        {
            this._roles = roles;
        }

        public void ShowUserDetail(UserDto dto)
        {

            using var frm = new FrmUser(this._roles, dto)
            {
                
            };
            frm.ShowDialog();
            // TODO : capturar el resultado y llamar a los metodos.
            //var frm = new FrmUser(dto).ShowDialog();
        }

        public void DisplayErrors(List<string> errores)
        {
            throw new NotImplementedException();
        }

        public void CloseForm()
        {
            throw new NotImplementedException();
        }
    }
}