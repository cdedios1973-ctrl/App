using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Application.Modules.Users;

namespace ERP.Views.WinForms.UI.Views.Users
{
    public partial class FrmUser : Form
    {
        public UserDto? ResultDto { get; private set; }
        private readonly long? _userId;

        public FrmUser(UserDto? userData = null)
        {
            InitializeComponent();

            if (userData != null)
            {
                this._userId = userData.Id;
                txtCountryIdentity.Text = userData.CountryIdentity;
                txtName.Text = userData.Name;
                txtSurname.Text = userData.Surname;
                txtAddress.Text = userData.Address;
            }
            this.btnClose.Click += BtnClose_Click;
            this.FormClosing += FrmUser_FormClosed;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmUser_FormClosed(object? sender, FormClosingEventArgs e)
        {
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
