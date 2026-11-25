using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Users;

namespace ERP.Views.WinForms.UI.Views.Users
{
    public partial class FrmUser : Form
    {
        public UserDto? ResultDto { get; private set; }
        //private readonly long? _userId;

        private readonly List<RolesDto>? _roles;
        private readonly UserDto? _selectedUser;

        public FrmUser()
        {
            InitializeComponent();
        }

        public FrmUser(List<RolesDto>? roles, UserDto? userData = null) : this()
        {
            this._roles = roles;
            this._selectedUser = userData;

            this.cboRol.DisplayMember = "Name";
            this.cboRol.ValueMember = "Id";
            this.cboRol.DataSource = roles;

            this.Load += FrmUser_Load;
            this.FormClosing += FrmUser_FormClosed;
            this.btnClose.Click += BtnClose_Click;
        }
        private void FrmUser_Load(object? sender, EventArgs e)
        {
            if (this._selectedUser != null)
            {
                this.txtCountryIdentity.Text = this._selectedUser.CountryIdentity;
                this.txtName.Text = this._selectedUser.Name;
                this.txtSurname.Text = this._selectedUser.Surname;
                this.txtAddress.Text = this._selectedUser.Address;
                this.chkActive.Checked = this._selectedUser.Active == 1;
                this.cboRol.SelectedValue = Convert.ToInt64(this._selectedUser.Fk_Role);
            }
        }


        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmUser_FormClosed(object? sender, FormClosingEventArgs e)
        {
            this.Load -= FrmUser_Load;
            this.btnClose.Click -= BtnClose_Click;
            this.FormClosing -= FrmUser_FormClosed;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle,
                Color.FromArgb(200, 200, 200), ButtonBorderStyle.Solid);
        }

    }
}
