using ERP.Application.Modules.Users;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.WinForms.UI.Controls.ItemCards.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// TODO : quitar el dto de application por querydto.
namespace ERP.Views.WinForms.UI.Controls.Entity
{
    public partial class ucUsersList : UserControl, IUsersView
    {
        public string FilterText => txtFilter.Text;
        public int OnlyActiveUsers => chkActive.Checked ? 1 : 0; // Convierte el bool del CheckBox a int (1 o 0)

        private UserDto _selectedUser;
        public UserDto SelectedUser => _selectedUser;

        public ucUsersList()
        {
            InitializeComponent();
            // Cuando pulsan el botón real, dispara el evento de la interfaz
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
                    // Aquí luego dispararás el evento para abrir el detalle/edición si quieres
                };

                
                flpAdmin.Controls.Add(card);
            }

            /*
            foreach (var user in users)
            {
                var btn = new Button
                {
                    Text = $"{user.Name} {user.Surname}",
                    Tag = user, // Guardas el DTO completo en el botón para recuperarlo al hacer clic
                    Width = 200,
                    Height = 35
                };

                // Opcional: al hacer clic en un usuario, lo dejas seleccionado en la vista
                btn.Click += (s, e) => _selectedUser = user;

                flpAdmin.Controls.Add(btn);
            }
            */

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