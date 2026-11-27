using ERP.Application.Modules.Users;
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
using ERP.Views.Presenter.Modules.Users;
using ERP.Application.Modules.Rol;

namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    public partial class FrmUserDetail : Form
    {
        private readonly IUsersView _parentView;

        public FrmUserDetail()
        {
            InitializeComponent();
        }

        public FrmUserDetail(IUsersView parentView, List<RolesDto> roles) : this()
        {
            this._parentView = parentView;
            this.cboRol.DisplayMember = "Name";
            this.cboRol.ValueMember = "Id";
            this.cboRol.DataSource = roles;

            this.txtId.Text = _parentView.UserId.ToString();
            this.txtName.Text = _parentView.User_Name;
            this.txtSurname.Text = _parentView.Surname;
            this.txtAddress.Text = _parentView.Address;
            this.txtCountryIdentity.Text = _parentView.CountryIdentity;
            this.cboRol.SelectedValue = _parentView.SelectedRoleId;
            this.chkUserActive.Checked = _parentView.Active;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this._parentView.UserId = Convert.ToInt64(txtId.Text);
            this._parentView.User_Name = txtName.Text;
            this._parentView.Surname = txtSurname.Text;
            this._parentView.Address = txtAddress.Text;
            this._parentView.CountryIdentity = txtCountryIdentity.Text;
            this._parentView.SelectedRoleId = Convert.ToInt64(this.cboRol.SelectedValue);
            this._parentView.Active = this.chkUserActive.Checked;
            DialogResult = DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
