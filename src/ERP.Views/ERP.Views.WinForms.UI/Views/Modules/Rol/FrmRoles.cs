using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

using ERP.Application.Modules.Rol;
using ERP.Views.Presenter.Modules.Rol;
using ERP.Views.WinForms.UI.Controls.ItemCards.Admin;
using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Rol
{
    public partial class FrmRoles : Form, IRolView
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long RolId { get; set; } = 0;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RolName { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RolDescription { get; set; } = String.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RolNasCanRead { get; set; } = false;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RolNasCanWrite { get; set; } = false;


        public RolesDto? SelectedRole => throw new NotImplementedException();

        public event EventHandler? SaveClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? ViewLoaded;
        public event EventHandler? ViewClosed;

        private RolesDto? _selectedRol;

        private bool _operationFailed;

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
            
            UIHelper.RoundControl(this,15);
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
            this._selectedRol = new RolesDto(0, "", "", false, false);
            ShowRolDetail(this._selectedRol);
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
                            ShowRolDetail(rol);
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
            this._selectedRol = rol;
            this.RolId = rol.Id;
            this.RolName = rol.Name;
            this.RolDescription = rol.Description;
            this.RolNasCanRead = rol.NasCanRead;
            this.RolNasCanWrite = rol.NasCanWrite;
            //this.RolIsActive = dto.IsActive;

            using var modal = new FrmRolesDetail(this);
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
                MessageBox.Show("Implementar el refresh.");
                //ApplyFilterClick?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayErrors(List<string> errores)
        {
            this._operationFailed = true;
            MessageBox.Show("Han ocurrido los siguientes errores:\n" + string.Join("\n", errores),
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}