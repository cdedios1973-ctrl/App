using ERP.Application.Modules.Rol;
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

namespace ERP.Views.WinForms.UI.Controls.Entity
{
    public partial class ucUsersList : UserControl, IUsersView
    {

        public event EventHandler? SaveClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? CloseClick;
        public event EventHandler? ViewClosed;
        public event EventHandler? ApplyFilterClick;
        public event EventHandler? ViewLoaded;
        public string SurnameFilter => txtSearch.Text;
        public bool ActiveUsers => chkActive.Checked;

        private UserDto _selectedUser;
        public UserDto SelectedUser => _selectedUser;

        private List<RolesDto> _roles;

        public ucUsersList()
        {
            InitializeComponent();

            this.Load += (s, e) => ViewLoaded?.Invoke(this, EventArgs.Empty);
            this.btnFilter.Click += (s, e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);

            this.btnAdd.Click += (s, e) =>
            {
                _selectedUser = new UserDto(0, "", "","", "", 0, true);
                ShowUserDetail(_selectedUser);
            };

            this.btnSave.Click += (s, e) =>
            {
                SaveClick?.Invoke(this, EventArgs.Empty);
                OcultarDetalle();
            };

            this.btnDelete.Click += (s, e) =>
            {
                DeleteClick?.Invoke(this, EventArgs.Empty);
                OcultarDetalle();
            };

            this.btnCancelDetail.Click += (s, e) => OcultarDetalle();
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
            this.cboRol.DisplayMember = "Name";
            this.cboRol.ValueMember = "Id";
            this.cboRol.DataSource = roles;
        }

        public void DisplayErrors(List<string> errores)
        {
            throw new NotImplementedException();
        }

        public void CloseForm()
        {
            throw new NotImplementedException();
        }

        public void ShowUserDetail(UserDto dto)
        {
            this._selectedUser = dto;

            this.txtCountryIdentity.Text = this._selectedUser.CountryIdentity;
            this.txtName.Text = this._selectedUser.Name;
            this.txtSurname.Text = this._selectedUser.Surname;
            this.txtAddress.Text = this._selectedUser.Address;
            this.chkActive.Checked = this._selectedUser.Active;
            this.cboRol.SelectedValue = Convert.ToInt64(this._selectedUser.Fk_Role);

            btnDelete.Visible = dto.Id > 0;

            pnlList.Visible = false;
            pnlDetail.Visible = true;
        }

        private void OcultarDetalle()
        {
            pnlDetail.Visible = false;
            pnlList.Visible = true;
        }
    }
}