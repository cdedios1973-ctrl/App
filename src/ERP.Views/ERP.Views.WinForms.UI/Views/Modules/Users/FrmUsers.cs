using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Users;
using ERP.Application.Modules.Nas;
using ERP.Views.Presenter.Modules.Nas;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.WinForms.UI.Controls.ItemCards.Admin;

using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    public partial class FrmUsers : Form, IUsersView, INasModuleView
    {
        public event EventHandler? SelectDoubleClick;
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
        public UserDto? SelectedUser => _selectedUser;
        // Filtros de Busqueda
        public string FilterSurname => txtSearch.Text;
        public bool? FilterActive => _selectedStatus;

        private UserDto? _selectedUser;
        private List<RolesDto>? _roles;
        private bool _operationFailed;
        private FrmUserDetail? _currentModal; // <--
        private bool? _selectedStatus = true;
        private bool _moving = false;
        private Point _initialPos;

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
            this.btnClose.Click += BtnClose_Click;

            this.pnlTitle.MouseDown += PnlTitle_MouseDown;
            this.pnlTitle.MouseMove += PnlTitle_MouseMove;
            this.pnlTitle.MouseUp += PnlTitle_MouseUp;

            var buttons = new Dictionary<string, bool?>
            {
                { "Activos", true },
                { "Inactivos", false },
                { "Todos" , null }
            };
            UIHelper.CreatePillSelection(this.flpFilter, buttons, OnCboStatusSelectedIndexChanged);

            flpUsers.HorizontalScroll.Maximum = 0;
            flpUsers.AutoScroll = false;
            flpUsers.VerticalScroll.Visible = false;
            flpUsers.AutoScroll = true;
            
            UIHelper.RoundControl(this, 15);
        }

        private void OnControlLoad(object? sender, EventArgs e)
        {
            ViewLoaded?.Invoke(this, EventArgs.Empty);
        }

        private void OnFormClosing(object? sender, EventArgs e)
        {
            ViewClosed?.Invoke(this, EventArgs.Empty);

            this.Load -= OnControlLoad;

            this.btnFilter.Click -= OnBtnFilterClick;
            this.btnInsert.Click -= OnBtnInsertClick;
            this.btnClose.Click -= BtnClose_Click;

            this.pnlTitle.MouseDown -= PnlTitle_MouseDown;
            this.pnlTitle.MouseMove -= PnlTitle_MouseMove;
            this.pnlTitle.MouseUp -= PnlTitle_MouseUp;

            this.FormClosing -= OnFormClosing;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
        private void PnlTitle_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this._moving = true;
                this._initialPos = e.Location;
            }
        }
        private void PnlTitle_MouseMove(object? sender, MouseEventArgs e)
        {
            if (this._moving)
            {
                Point screenPos = this.pnlTitle.PointToScreen(e.Location);
                Point targetPos = this.Parent != null ? this.Parent.PointToClient(screenPos) : screenPos;
                this.Location = new Point(targetPos.X - this._initialPos.X, targetPos.Y - this._initialPos.Y);
            }
        }
        private void PnlTitle_MouseUp(object? sender, MouseEventArgs e)
        {
            this._moving = false;
        }

        private void OnBtnFilterClick(object? sender, EventArgs e) => ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        
        private void OnCboStatusSelectedIndexChanged(object? sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                this._selectedStatus = (bool?)lbl.Tag;
                foreach (Control c in this.flpFilter.Controls)
                {
                    c.ForeColor = (c == lbl) ? Color.FromArgb(0, 103, 192) : Color.Black;
                    c.Font = new Font(c.Font, (c == lbl) ? FontStyle.Bold : FontStyle.Regular);
                }
            }
            ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        }

        private void OnBtnInsertClick(object? sender, EventArgs e)
        {
            this._selectedUser = new UserDto(0, "", "", "", "", 0, true);
            ShowUserDetail(this._selectedUser);
        }
        public void SetNasDocuments(List<NasDocumentDto> documents)
        {
            this._currentModal?.SetDocuments(documents);
        }

        public void SetRoles(List<RolesDto>? roles)
        {
            this._roles = roles;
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
                card.DoubleClick += (s, e) =>
                {
                    this._selectedUser = user;
                    this.CountryIdentity = user.CountryIdentity; // <--
                    SelectDoubleClick?.Invoke(this, EventArgs.Empty); // <--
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

            var modal = new FrmUserDetail(this, _roles);

            modal.SaveRequested += (s, e) =>
            {
                this._operationFailed = false;
                SaveClick?.Invoke(this, EventArgs.Empty);
                if (!this._operationFailed)
                {
                    modal.Close();
                    ApplyFilterClick?.Invoke(this, EventArgs.Empty);
                }
            };
            modal.DeleteRequested += (s, e) =>
            {
                this._operationFailed = false;
                DeleteClick?.Invoke(this, EventArgs.Empty);
                if (!this._operationFailed)
                {
                    modal.Close();
                    ApplyFilterClick?.Invoke(this, EventArgs.Empty);
                }
            };
            modal.FormClosed += (s, e) =>
            {
                this.Enabled = true;
                modal.Dispose();
            };

            this._currentModal = modal;
            this.Enabled = false;
            modal.StartPosition = FormStartPosition.Manual;
            Point screenCenter = this.PointToScreen(new Point(this.Width / 2, this.Height / 2));
            modal.Location = new Point(screenCenter.X - (modal.Width / 2), screenCenter.Y - (modal.Height / 2));
            modal.Show(this);
        }

        public void DisplayErrors(List<string> errores)
        {
            this._operationFailed = true;
            MessageBox.Show("Han ocurrido los siguientes errores:\n" + string.Join("\n", errores),
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
