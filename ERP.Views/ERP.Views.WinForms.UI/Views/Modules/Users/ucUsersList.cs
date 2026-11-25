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
        public string SurnameFilter => txtSurname.Text;
        public bool ActiveUsers => chkActive.Checked;

        private UserDto _selectedUser;
        public UserDto SelectedUser => _selectedUser;

        public ucUsersList()
        {
            InitializeComponent();
            btnFilter.Click += (s, e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler SaveClick;
        public event EventHandler DeleteClick;
        public event EventHandler CloseClick;
        public event EventHandler? ViewClosed;
        public event EventHandler ApplyFilterClick;

        public void SetUsersList(List<UserDto> users)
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
            
            /*
            foreach (var user in users)
            {
                var btn = new Button
                {
                    Text = $"{user.Name} {user.Surname}",
                    //Tag = user,
                    Width = 200,
                    Height = 35
                };
                btn.Click += (s, e) =>
                {
                    _selectedUser = user;
                    this.ShowUserDetail(user);
                };
                flpAdmin.Controls.Add(btn);
            }
*/
        }

        public void ShowUserDetail(UserDto dto)
        {
            // TODO : capturar el resultado y llamar a los metodos.
            var frm = new FrmUser(dto).ShowDialog();
        }

        public void LoadUserForm(UserDto userDto)
        {
            throw new NotImplementedException();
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