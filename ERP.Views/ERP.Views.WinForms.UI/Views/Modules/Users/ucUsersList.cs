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

        public event EventHandler? InsertClick;
        //public event EventHandler? UpdateClick;
        //public event EventHandler? DeleteClick;
        public event EventHandler? CloseClick;
        public event EventHandler? ApplyFilterClick;
        public event EventHandler? ViewClosed;
        public event EventHandler? ViewLoaded;

        //public event EventHandler<UserDto>? InsertClick;
        public event EventHandler<UserDto>? UpdateClick;
        public event EventHandler<UserDto>? DeleteClick;


        public string SurnameFilter => txtSearch.Text;
        public bool ActiveUsers => chkFilterActive.Checked;

        private UserDto _selectedUser;
        public UserDto SelectedUser => _selectedUser;

        private List<RolesDto> _roles;

        public ucUsersList()
        {
            InitializeComponent();
            this.SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            this.Load += OnControlLoad;
            this.btnFilter.Click += OnBtnFilterClick;
            this.btnCancelDetail.Click += OnBtnCancelClick;
            this.btnSaveInsert.Click += OnBtnSaveInsertClick;
            this.btnSaveUpdate.Click += OnBtnSaveUpdateClick;
            this.btnDelete.Click += OnBtnDeleteClick;
        }

        // Como eesta dentro de un control de usuario no es necesario dessuscribirlo aqui, SI en el presenter
        /*
        private void UnSubscribeEvents()
        {
            this.Load -= OnControlLoad;
            this.btnFilter.Click -= OnBtnFilterClick;
            this.btnCancelDetail.Click -= OnBtnCancelClick;
            this.btnSaveInsert.Click -= OnBtnSaveInsertClick;
            this.btnSaveUpdate.Click -= OnBtnSaveUpdateClick;
            this.btnDelete.Click -= OnBtnDeleteClick;
        }
        */
        private void OnControlLoad(object? sender, EventArgs e) => ViewLoaded?.Invoke(this, EventArgs.Empty);
        private void OnBtnFilterClick(object? sender, EventArgs e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        private void OnBtnCancelClick(object? sender, EventArgs e) => HideUserDetail();

        private void OnBtnInsertClick(object? sender, EventArgs e)
        {
            _selectedUser = new UserDto(0, "", "", "", "", 0, true);
            ShowUserDetail(_selectedUser);
        }

        private UserDto GetUserFromForm()
        {
            long currentId = _selectedUser?.Id ?? 0;
            long roleId = cboRol.SelectedValue != null ? Convert.ToInt64(cboRol.SelectedValue) : 0;

            return new UserDto(
                currentId,
                txtName.Text.Trim(),
                txtSurname.Text.Trim(),
                txtAddress.Text.Trim(),
                txtCountryIdentity.Text.Trim(),
                roleId,
                chkUserActive.Checked );
        }

        private void OnBtnSaveInsertClick(object? sender, EventArgs e)
        {
            //InsertClick?.Invoke(this, GetUserFromForm());
            HideUserDetail();
        }

        private void OnBtnSaveUpdateClick(object? sender, EventArgs e)
        {
            UpdateClick?.Invoke(this, GetUserFromForm());
            HideUserDetail();
        }

        private void OnBtnDeleteClick(object? sender, EventArgs e)
        {
            if (_selectedUser != null)
            {
                DeleteClick?.Invoke(this, _selectedUser);
                HideUserDetail();
            }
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
            this.chkUserActive.Checked = this._selectedUser.Active;
            this.cboRol.SelectedValue = Convert.ToInt64(this._selectedUser.Fk_Role);

            bool isEditing = dto.Id > 0;

            btnSaveInsert.Enabled = !isEditing; // Visible solo si es nuevo (Id == 0)
            btnSaveUpdate.Enabled = isEditing;  // Visible solo si ya existe (Id > 0)
            btnDelete.Enabled = isEditing;      // Visible solo si ya existe (Id > 0)

            //btnSaveInsert.Visible = !isEditing; // Visible solo si es nuevo (Id == 0)
            //btnSaveUpdate.Visible = isEditing;  // Visible solo si ya existe (Id > 0)
            //btnDelete.Visible = isEditing;      // Visible solo si ya existe (Id > 0)


            pnlList.Visible = false;
            pnlDetail.Visible = true;
        }

        private void HideUserDetail()
        {
            pnlDetail.Visible = false;
            pnlList.Visible = true;
        }
    }
}