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

namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    public partial class FrmUsers : Form, IUsersView
    {
        // Eventos del presenter
        public event EventHandler? InsertClick;
        public event EventHandler? UpdateClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? CloseClick;
        public event EventHandler? ApplyFilterClick;
        public event EventHandler? ViewClosed;
        public event EventHandler? ViewLoaded;

        // Datos del formulario
        public long UserId => Convert.ToInt64(txtId.Text);
        public string User_Name => txtName.Text;
        public string Surname => txtSurname.Text;
        public string Address => txtAddress.Text;
        public string CountryIdentity => txtCountryIdentity.Text;
        public long SelectedRoleId => Convert.ToInt64(cboRol.SelectedValue);
        public bool Active => chkUserActive.Checked;

        // Filtros de Busqueda
        public string FilterSurname => txtSearch.Text;
        public bool FilterActive => chkFilterActive.Checked;

        // Listas de entrada
        private UserDto _selectedUser;
        public UserDto SelectedUser => _selectedUser;

        private List<RolesDto> _roles;


        public FrmUsers()
        {
            InitializeComponent();
            this.SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            this.Load += OnControlLoad;
            this.FormClosing += OnFormClosing;
            this.btnFilter.Click += OnBtnFilterClick;
            this.btnInsert.Click += OnBtnInsertClick;
            this.btnSaveInsert.Click += OnBtnSaveInsertClick;
            this.btnSaveUpdate.Click += OnBtnSaveUpdateClick;
            this.btnDelete.Click += OnBtnDeleteClick;
        }

        private void OnControlLoad(object? sender, EventArgs e) => ViewLoaded?.Invoke(this, EventArgs.Empty);
        private void OnBtnFilterClick(object? sender, EventArgs e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        private void OnFormClosing(object? sender, EventArgs e) => ViewClosed?.Invoke(this, EventArgs.Empty);
        private void OnBtnInsertClick(object? sender, EventArgs e)
        {
            _selectedUser = new UserDto(0, "", "", "", "", 0, true);
            ShowUserDetail(_selectedUser);
        }

        private void OnBtnSaveInsertClick(object? sender, EventArgs e)
        {
            InsertClick?.Invoke(this, EventArgs.Empty);
        }

        private void OnBtnSaveUpdateClick(object? sender, EventArgs e)
        {
            UpdateClick?.Invoke(this, EventArgs.Empty);
        }

        // TODO : Ventana de confirmacion de eliminacion
        private void OnBtnDeleteClick(object? sender, EventArgs e)
        {
            if (_selectedUser != null)
                DeleteClick?.Invoke(this, EventArgs.Empty);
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

        public void ShowUserDetail(UserDto dto)
        {
            this._selectedUser = dto;
            this.txtId.Text = this._selectedUser.Id.ToString();
            this.txtCountryIdentity.Text = this._selectedUser.CountryIdentity;
            this.txtName.Text = this._selectedUser.Name;
            this.txtSurname.Text = this._selectedUser.Surname;
            this.txtAddress.Text = this._selectedUser.Address;
            this.chkUserActive.Checked = this._selectedUser.Active;
            this.cboRol.SelectedValue = Convert.ToInt64(this._selectedUser.Fk_Role);

            bool isEditing = dto.Id > 0;

            btnSaveInsert.Enabled = !isEditing;
            btnSaveUpdate.Enabled = isEditing;
            btnDelete.Enabled = isEditing;
        }
    }
}
