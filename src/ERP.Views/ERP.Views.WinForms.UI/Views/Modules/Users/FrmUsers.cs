using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

//using ERP.Views.WinForms.UI.Helper;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Users;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.WinForms.UI.Controls.ItemCards.Admin;

namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    public partial class FrmUsers : Form, IUsersView
    {
        // Eventos del presenter
        public event EventHandler? SaveClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? ApplyFilterClick;
        public event EventHandler? ViewClosed;
        public event EventHandler? ViewLoaded;

        // Datos del formulario
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long UserId { get; set; } = 0;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string User_Name { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Surname { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Address { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CountryIdentity { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long SelectedRoleId { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsActive { get; set; }


        // Filtros de Busqueda
        public string FilterSurname => txtSearch.Text;
        public bool? FilterActive => (bool?)cboStatus.SelectedValue;

        // Listas de entrada
        private UserDto? _selectedUser;
        public UserDto? SelectedUser => _selectedUser;
        private List<RolesDto>? _roles;

        private bool _operationFailed;

        public FrmUsers()
        {
            InitializeComponent();
            this.InitializeForm();
        }

        private void InitializeForm()
        {
            this.Load += OnControlLoad;
            this.FormClosing += OnFormClosing;
            this.btnFilter.Click += OnBtnFilterClick;
            this.btnInsert.Click += OnBtnInsertClick;

            cboStatus.DataSource = new[]
            {
                new { Text = "Activos",   Value = (bool?)true },
                new { Text = "Eliminados", Value = (bool?)false },
                new { Text = "Todos",     Value = (bool?)null }
            };
            cboStatus.DisplayMember = "Text";
            cboStatus.ValueMember = "Value";

            flpUsers.HorizontalScroll.Maximum = 0;
            flpUsers.AutoScroll = false;
            flpUsers.VerticalScroll.Visible = false;
            flpUsers.AutoScroll = true;
        }

        //private void OnControlLoad(object? sender, EventArgs e) => ViewLoaded?.Invoke(this, EventArgs.Empty);
        private void OnControlLoad(object? sender, EventArgs e) 
        {
            //UIHelper.RoundControl(this, 20);
            ViewLoaded?.Invoke(this, EventArgs.Empty);
        } 
        private void OnBtnFilterClick(object? sender, EventArgs e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        private void OnCboStatusSelectedIndexChanged(object? sender, EventArgs e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);

        private void OnFormClosing(object? sender, EventArgs e)
        {
            ViewClosed?.Invoke(this, EventArgs.Empty);
            this.cboStatus.SelectedIndexChanged -= OnCboStatusSelectedIndexChanged;
            this.Load -= OnControlLoad;
        }

        private void OnBtnInsertClick(object? sender, EventArgs e)
        {
            this._selectedUser = new UserDto(0, "", "", "", "", 0, true);
            ShowUserDetail(this._selectedUser);
        }

        public void SetRoles(List<RolesDto>? roles)
        {
            this.cboStatus.SelectedIndexChanged -= OnCboStatusSelectedIndexChanged;
            this._roles = roles;
            this.cboStatus.SelectedIndexChanged += OnCboStatusSelectedIndexChanged;
        }

        public void SetUsers(List<UserDto>? users)
        {
            while (flpUsers.Controls.Count > 0) flpUsers.Controls[0].Dispose();
            flpUsers.Controls.Clear();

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
                flpUsers.Controls.Add(card);
            }
        }

        public void ShowUserDetail(UserDto dto)
        {
            this._selectedUser = dto;
            this.UserId = dto.Id;
            this.User_Name = dto.Name;
            this.Surname = dto.Surname;
            this.Address = dto.Address;
            this.CountryIdentity = dto.CountryIdentity;
            this.SelectedRoleId = dto.Fk_Role;
            this.IsActive = dto.IsActive;

            using var modal = new FrmUserDetail(this, _roles);
            modal.SaveRequested += (s, e) =>
            {
                this._operationFailed = false;
                SaveClick?.Invoke(this, EventArgs.Empty);
                if (!this._operationFailed)
                {
                    modal.DialogResult = DialogResult.OK;
                    modal.Close();
                }
            };
            modal.DeleteRequested += (s, e) =>
            {
                this._operationFailed = false;
                DeleteClick?.Invoke(this, EventArgs.Empty);

                if (!this._operationFailed)
                {
                    modal.DialogResult = DialogResult.Abort;
                    modal.Close();
                }
            };

            var result = modal.ShowDialog(this);
            if (result != DialogResult.Cancel)
                ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayErrors(List<string> errores)
        {
            this._operationFailed = true;
            MessageBox.Show("Han ocurrido los siguientes errores:\n" + string.Join("\n", errores),
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
