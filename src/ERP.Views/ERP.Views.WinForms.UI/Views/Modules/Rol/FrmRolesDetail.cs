using System;
using System.Windows.Forms;

using ERP.Views.Presenter.Modules.Rol;
using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Rol
{
    public partial class FrmRolesDetail : Form
    {
        private readonly IRolView _view;
        public event EventHandler? SaveRequested;
        public event EventHandler? DeleteRequested;
        public FrmRolesDetail()
        {
            InitializeComponent();
        }

        public FrmRolesDetail(IRolView parentView) : this()
        {
            this._view = parentView;
            this.InitializeForm();
        }

        private void InitializeForm()
        {
            this.Load += FrmRolesDetail_Load;
            this.txtId.Text = this._view.RolId.ToString();
            this.txtName.Text = this._view.RolName;
            this.txtDescription.Text = this._view.RolDescription;
            this.chkNasRead.Checked = this._view.RolNasCanRead;
            this.chkNasWrite.Checked = this._view.RolNasCanWrite;

            this.btnDelete.Enabled = (this._view.RolId > 0);
            this.btnSave.Click += BtnSave_Click;
            this.btnDelete.Click += BtnDelete_Click;
            this.btnClose.Click += BtnClose_Click;
            this.FormClosed += FrmRolesDetail_FormClosed;
        }

        private void FrmRolesDetail_Load(object? sender, EventArgs e)
        {
            UIHelper.RoundControl(this, 20);
        }

        private void FrmRolesDetail_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.Load -= FrmRolesDetail_Load;
            this.btnSave.Click -= BtnSave_Click;
            this.btnDelete.Click -= BtnDelete_Click;
            this.btnClose.Click -= BtnClose_Click;
            this.FormClosed -= FrmRolesDetail_FormClosed;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            this.SetRolData();
            SaveRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            this.SetRolData();
            var confirm = MessageBox.Show("¿Seguro que deseas eliminar este usuario?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
                DeleteRequested?.Invoke(this, EventArgs.Empty);
        }
        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void SetRolData()
        {
            this._view.RolId = Convert.ToInt64(this.txtId.Text);
            this._view.RolName = this.txtName.Text;
            this._view.RolDescription = this.txtDescription.Text;
            this._view.RolNasCanRead = this.chkNasRead.Checked;
            this._view.RolNasCanWrite = this.chkNasWrite.Checked;
        }
    }
}
