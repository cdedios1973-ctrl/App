using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using ERP.Application.Modules.MasterData.Rol;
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

        public RolesDto? SelectedRole => _selectedRol;
        public event EventHandler? SaveClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? ViewLoaded;
        public event EventHandler? ViewClosed;

        private RolesDto? _selectedRol;
        private bool _operationFailed;
        private FrmRolesDetail? _currentModal; // <--
        private bool _moving = false;
        private Point _initialPos;

        public FrmRoles()
        {
            InitializeComponent();
            this.InitializeForm();
        }

        private void InitializeForm()
        {
            this.Load += OnControlLoad;
            this.FormClosing += OnFormClosing;
            this.btnInsert.Click += OnBtnInsertClick; // TODO : <-- presenter
            this.btnClose.Click += BtnClose_Click;
            this.pnlTitle.MouseDown += PnlTitle_MouseDown;
            this.pnlTitle.MouseMove += PnlTitle_MouseMove;
            this.pnlTitle.MouseUp += PnlTitle_MouseUp;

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

            this.Load -= OnControlLoad;
            this.btnInsert.Click -= OnBtnInsertClick; // TODO : <-- presenter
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

        private void OnBtnInsertClick(object? sender, EventArgs e) // TODO : <-- Presenter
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

        private void ShowRolDetail(RolesDto rol) // TODO : Refresco de registros (presenter)
        {
            this._selectedRol = rol;
            this.RolId = rol.Id;
            this.RolName = rol.Name;
            this.RolDescription = rol.Description;
            this.RolNasCanRead = rol.NasCanRead;
            this.RolNasCanWrite = rol.NasCanWrite;
            //this.RolIsActive = dto.IsActive;

            var modal = new FrmRolesDetail(this);
            modal.SaveRequested += (s, e) =>
            {
                this._operationFailed = false;
                SaveClick?.Invoke(this, EventArgs.Empty);
                if (!this._operationFailed)
                {
                    modal.Close();
                    //ApplyFilterClick?.Invoke(this, EventArgs.Empty);
                }
            };
            modal.DeleteRequested += (s, e) =>
            {
                this._operationFailed = false;
                DeleteClick?.Invoke(this, EventArgs.Empty);
                if (!this._operationFailed)
                {
                    modal.Close();
                    //ApplyFilterClick?.Invoke(this, EventArgs.Empty);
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