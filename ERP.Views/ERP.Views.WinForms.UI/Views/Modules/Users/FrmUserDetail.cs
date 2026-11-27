using ERP.Application.Modules.Rol;
using ERP.Views.Presenter.Modules.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    public partial class FrmUserDetail : Form
    {
        private readonly IUsersView _parentView;

        public FrmUserDetail(IUsersView parentView)
        {
            InitializeComponent();
            this._parentView = parentView ?? throw new ArgumentNullException(nameof(parentView));
        }

        public FrmUserDetail(IUsersView parentView, List<RolesDto>? roles) : this(parentView)
        {
            
            this.InitializeForm();
            this.cboRol.DataSource = roles;
        }

        private void InitializeForm()
        {
            this.cboRol.DisplayMember = "Name";
            this.cboRol.ValueMember = "Id";

            this.txtId.Text = this._parentView.UserId.ToString();
            this.txtName.Text = this._parentView.User_Name;
            this.txtSurname.Text = this._parentView.Surname;
            this.txtAddress.Text = this._parentView.Address;
            this.txtCountryIdentity.Text = this._parentView.CountryIdentity;
            this.cboRol.SelectedValue = this._parentView.SelectedRoleId;
            this.chkUserActive.Checked = this._parentView.Active;

            if (this._parentView.UserId == 0 && this.cboRol.Items.Count > 0)
                this.cboRol.SelectedIndex = 0;

            this.btnDelete.Enabled = (this._parentView.UserId > 0);

            this.btnSaveUpdate.Click += BtnSave_Click;
            this.btnDelete.Click += BtnDelete_Click;
            this.btnClose.Click += BtnClose_Click;
            this.FormClosed += FrmUserDetail_FormClosed;
        }

        private void FrmUserDetail_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.btnSaveUpdate.Click -= BtnSave_Click;
            this.btnDelete.Click -= BtnDelete_Click;
            this.btnClose.Click -= BtnClose_Click;
            this.FormClosed -= FrmUserDetail_FormClosed;
        }

        private void SetUserData()
        {
            this._parentView.UserId = Convert.ToInt64(this.txtId.Text);
            this._parentView.User_Name = this.txtName.Text;
            this._parentView.Surname = this.txtSurname.Text;
            this._parentView.Address = this.txtAddress.Text;
            this._parentView.CountryIdentity = this.txtCountryIdentity.Text;
            this._parentView.SelectedRoleId = Convert.ToInt64(this.cboRol.SelectedValue);
            this._parentView.Active = this.chkUserActive.Checked;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            this.SetUserData();
            this.DialogResult = DialogResult.OK;
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "¿Seguro que deseas eliminar este usuario?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
                this.DialogResult = DialogResult.Abort;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
