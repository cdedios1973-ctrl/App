using ERP.Application.Modules.Nas;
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
        private bool _moving = false;
        private Point _initialPos;
        private const string TITLE = "Ficha de: ";

        public FrmUserDetail()
        {
            InitializeComponent();
        }

        public FrmUserDetail(IUsersView parentView, List<RolesDto>? roles) : this()
        {
            this._parentView = parentView ?? throw new ArgumentNullException(nameof(parentView));
            this.InitializeForm();
            this.cboRol.DataSource = roles;
        }

        private void InitializeForm()
        {
            this.Load += FrmUserDetail_Load;
            
            this.pnlTitle.MouseDown += PnlTitle_MouseDown;
            this.pnlTitle.MouseMove += PnlTitle_MouseMove;
            this.pnlTitle.MouseUp += PnlTitle_MouseUp;

            this.cboRol.DisplayMember = "Name";
            this.cboRol.ValueMember = "Id";

            this.txtId.Text = this._parentView.UserId.ToString();
            this.txtName.Text = this._parentView.User_Name;
            this.txtSurname.Text = this._parentView.Surname;
            this.txtAddress.Text = this._parentView.Address;
            this.txtCountryIdentity.Text = this._parentView.CountryIdentity;
            this.chkUserActive.Checked = this._parentView.IsActive;

            this.lblTitle.Text = TITLE + this._parentView.Surname + ", " + this._parentView.User_Name;   

            this.btnDelete.Enabled = (this._parentView.UserId > 0);
            this.btnSave.Click += BtnSave_Click;
            this.btnDelete.Click += BtnDelete_Click;
            this.btnClose.Click += BtnClose_Click;
            this.FormClosed += FrmUserDetail_FormClosed;
        }

        private void FrmUserDetail_Load(object? sender, EventArgs e)
        {
            UIHelper.RoundControl(this, 20);
            this.cboRol.SelectedValue = this._parentView.SelectedRoleId;
        }

        private void FrmUserDetail_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.Load -= FrmUserDetail_Load;
            this.btnSave.Click -= BtnSave_Click;
            this.btnDelete.Click -= BtnDelete_Click;
            this.btnClose.Click -= BtnClose_Click;
            this.FormClosed -= FrmUserDetail_FormClosed;

            this.pnlTitle.MouseDown -= PnlTitle_MouseDown;
            this.pnlTitle.MouseMove -= PnlTitle_MouseMove;
            this.pnlTitle.MouseUp -= PnlTitle_MouseUp;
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

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            this.SetUserData();
            SaveRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show( "¿Seguro que deseas eliminar este usuario?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
                DeleteRequested?.Invoke(this, EventArgs.Empty);
        }
        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public void SetDocuments(List<NasDocumentDto> documents) // <-- cambiar la operativa a mostrar numero documentos relacionados y al hacer click mostrar pantalla del NAS
        {
            if (documents != null && documents.Count > 0)
            { 
                this.flpDocuments.Controls.Clear();
                foreach (NasDocumentDto document in documents) 
                {
                    var doc = new Label()
                    {
                        Width = 100,
                        Height = 30,
                        Text = document.Name,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.None,
                        BackColor = Color.Transparent
                    };
                    this.flpDocuments.Controls.Add(doc);
                }
            }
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
