using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Users;
using ERP.Views.Presenter.Modules.Rol;
using ERP.Views.WinForms.UI.Controls.ItemCards.Admin;
using ERP.Views.WinForms.UI.Views.Modules.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace ERP.Views.WinForms.UI.Views.Modules.Rol
{
    public partial class FrmRoles : Form, IRolView
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long RoleId { get; set; } = 0;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RoleName { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RoleDescription { get; set; } = String.Empty;

        public RolesDto? SelectedRole => throw new NotImplementedException();

        public event EventHandler? SaveClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? ViewLoaded;
        public event EventHandler? ViewClosed;

        private RolesDto _selectedRol;


        public FrmRoles()
        {
            InitializeComponent();
            this.InitializeForm();
        }

        private void InitializeForm()
        {
            this.Load += OnControlLoad;
            this.FormClosing += OnFormClosing;
            this.btnInsert.Click += OnBtnInsertClick;
            this.flpRoles.HorizontalScroll.Maximum = 0;
            this.flpRoles.AutoScroll = false;
            this.flpRoles.VerticalScroll.Visible = false;
            this.flpRoles.AutoScroll = true;
        }

        private void OnControlLoad(object? sender, EventArgs e)
        {
            ViewLoaded?.Invoke(this, EventArgs.Empty);
        }

        private void OnFormClosing(object? sender, EventArgs e)
        {
            ViewClosed?.Invoke(this, EventArgs.Empty);
            this.btnInsert.Click -= OnBtnInsertClick;
            this.Load -= OnControlLoad;
            this.FormClosing -= OnFormClosing;
        }

        private void OnBtnInsertClick(object? sender, EventArgs e)
        {
            this._selectedRol = new RolesDto(0, "", "");
            this.ShowRolDetail(this._selectedRol);
        }

        public void SetRoles(List<RolesDto>? roles)
        {
            this.flpRoles.SuspendLayout();
            try
            {
                while (this.flpRoles.Controls.Count > 0)
                {
                    var ctrl = flpRoles.Controls[flpRoles.Controls.Count - 1];
                    ctrl.Dispose();
                }
                if (roles != null)
                    foreach (var rol in roles)
                    {
                        var card = new icardListUser();
                        card.SetUserData($"{rol.Name}\n{rol.Description}", rol);
                        card.Click += (s, e) =>
                        {
                            this._selectedRol = rol;
                            this.ShowRolDetail(rol);
                        };
                        this.flpRoles.Controls.Add(card);
                    }
            }
            finally
            {
                this.flpRoles.ResumeLayout(true);
            }
        }

        private void ShowRolDetail(RolesDto rol)
        {
            MessageBox.Show("TODO : Pendiente de hacer la ficha del Rol Seleccionado:" + rol.ToString(), "...", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void DisplayErrors(List<string> errores)
        {
            //this._operationFailed = true;
            MessageBox.Show("Han ocurrido los siguientes errores:\n" + string.Join("\n", errores),
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}