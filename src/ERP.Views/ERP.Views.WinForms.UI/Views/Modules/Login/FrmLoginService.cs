using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Helper;
using ERP.Views.Presenter.Modules.Login;

namespace ERP.Views.WinForms.UI;

public partial class FrmLoginService : Form, ILoginServiceView
{
    public event EventHandler? LoginButtonClick;
    public event EventHandler? CloseButtonClick;
    public event EventHandler? ViewClosed;

    public string User => txtUser.Text;
    public string Pass => txtPass.Text;

    private bool _moving = false;
    private Point _initialPos;

    public FrmLoginService()
    {
        InitializeComponent();
        this.InitializeForm();
        this.AcceptButton = this.btnLogin;
    }

    private void InitializeForm()
    {
        this.Load += FrmLoginService_Load;
        this.Shown += FrmLoginService_Shown;
        this.FormClosed += FrmLoginService_FormClosed;
        this.btnClose.Click += BtnClose_Click;
        this.btnCancel.Click += BtnClose_Click;
        this.pnlTitle.MouseDown += PnlTitle_MouseDown;
        this.pnlTitle.MouseMove += PnlTitle_MouseMove;
        this.pnlTitle.MouseUp += PnlTitle_MouseUp;
        this.btnLogin.Click += (s, e) => LoginButtonClick?.Invoke(this, EventArgs.Empty);
    }

    private void FrmLoginService_FormClosed(object? sender, FormClosedEventArgs e)
    {
        ViewClosed?.Invoke(this, EventArgs.Empty);

        this.Load -= FrmLoginService_Load;
        this.Shown -= FrmLoginService_Shown;
        this.pnlTitle.MouseDown -= PnlTitle_MouseDown;
        this.pnlTitle.MouseMove -= PnlTitle_MouseMove;
        this.pnlTitle.MouseUp -= PnlTitle_MouseUp;
        this.btnClose.Click -= BtnClose_Click;
        this.btnCancel.Click -= BtnClose_Click;
        this.FormClosed -= FrmLoginService_FormClosed;
    }

    private void FrmLoginService_Load(object? sender, EventArgs e)
    {
        UIHelper.RoundControl(this, 20);
    }
    private void FrmLoginService_Shown(object? sender, EventArgs e)
    {
        this.ActiveControl = txtUser;
        this.txtUser.Focus();
    }

    private void PnlTitle_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            this._moving = true;
            this._initialPos = new Point(e.X, e.Y);
        }
    }
    private void PnlTitle_MouseMove(object? sender, MouseEventArgs e)
    {
        if (this._moving)
        {
            Point windowsPos = PointToScreen(e.Location);
            this.Location = new Point(windowsPos.X - this._initialPos.X, windowsPos.Y - this._initialPos.Y);
        }
    }
    private void PnlTitle_MouseUp(object? sender, MouseEventArgs e)
    {
        this._moving = false;
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        CloseButtonClick?.Invoke(this, EventArgs.Empty);
    }

    public void DisplayErrors(List<string> errores)
    {
        MessageBox.Show(string.Join("\n", errores), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public void Login()
    {
        LoginButtonClick?.Invoke(this, EventArgs.Empty);
    }

    public bool CloseFormConfirmation(string message, string title)
    {
        return MessageBox.Show(this, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public void CloseForm()
    {
        this.Close();
    }
}
