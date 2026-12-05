using ERP.Application.Modules.Rol;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Users
{
    public partial class FrmUserDetail : Form
    {
        private readonly IUsersView _parentView;
        public event EventHandler? SaveRequested;
        public event EventHandler? DeleteRequested;

        public FrmUserDetail()
        {
            InitializeComponent();
        }

        public FrmUserDetail(IUsersView parentView) : this()
        {
            this._parentView = parentView ?? throw new ArgumentNullException(nameof(parentView));
        }

        private void FrmUserDetail_Load(object? sender, EventArgs e)
        {
            UIHelper.RoundControl(this, 20);
        }

        public FrmUserDetail(IUsersView parentView, List<RolesDto>? roles) : this(parentView)
        {
            this.InitializeForm();
            this.cboRol.DataSource = roles;
        }

        private void InitializeForm()
        {
            this.Load += FrmUserDetail_Load;

            this.cboRol.DisplayMember = "Name";
            this.cboRol.ValueMember = "Id";

            this.txtId.Text = this._parentView.UserId.ToString();
            this.txtName.Text = this._parentView.User_Name;
            this.txtSurname.Text = this._parentView.Surname;
            this.txtAddress.Text = this._parentView.Address;
            this.txtCountryIdentity.Text = this._parentView.CountryIdentity;
            this.cboRol.SelectedValue = this._parentView.SelectedRoleId;
            this.chkUserActive.Checked = this._parentView.IsActive;

            if (this._parentView.UserId == 0 && this.cboRol.Items.Count > 0)
                this.cboRol.SelectedIndex = 0;

            this.btnDelete.Enabled = (this._parentView.UserId > 0);
            this.btnSave.Click += btnSave_Click;
            this.btnDelete.Click += btnDelete_Click;
            this.btnClose.Click += btnClose_Click;
            this.FormClosed += FrmUserDetail_FormClosed;
        }

        private void FrmUserDetail_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.Load -= FrmUserDetail_Load;
            this.btnSave.Click -= btnSave_Click;
            this.btnDelete.Click -= btnDelete_Click;
            this.btnClose.Click -= btnClose_Click;
            this.FormClosed -= FrmUserDetail_FormClosed;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            this.SetUserData();
            SaveRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show( "¿Seguro que deseas eliminar este usuario?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
                DeleteRequested?.Invoke(this, EventArgs.Empty);
        }
        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void SetUserData()
        {
            this._parentView.UserId = Convert.ToInt64(this.txtId.Text);
            this._parentView.User_Name = this.txtName.Text;
            this._parentView.Surname = this.txtSurname.Text;
            this._parentView.Address = this.txtAddress.Text;
            this._parentView.CountryIdentity = this.txtCountryIdentity.Text;
            this._parentView.SelectedRoleId = Convert.ToInt64(this.cboRol.SelectedValue);
            this._parentView.IsActive = this.chkUserActive.Checked;
        }
    }
}
