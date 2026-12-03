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

        this.btnClose.Click += BtnClose_Click;
        this.btnCancel.Click += BtnClose_Click;
        this.FormClosed += FrmLoginService_FormClosing;

        this.btnLogin.Click += (s, e) => LoginButtonClick?.Invoke(this, EventArgs.Empty);
        this.FormClosed += (s, e) => ViewClosed?.Invoke(this, EventArgs.Empty);

        this.pnlTitle.MouseDown += pnlTitle_MouseDown;
        this.pnlTitle.MouseMove += pnlTitle_MouseMove;
        this.pnlTitle.MouseUp += pnlTitle_MouseUp;

        UIHelper.RoundControl(this, 20);

    }

    private void pnlTitle_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            this._moving = true;
            this._initialPos = new Point(e.X, e.Y);
        }
    }

    private void pnlTitle_MouseMove(object? sender, MouseEventArgs e)
    {
        if (this._moving)
        {
            Point windowsPos = PointToScreen(e.Location);
            this.Location = new Point(windowsPos.X - this._initialPos.X, windowsPos.Y - this._initialPos.Y);
        }
    }
    private void pnlTitle_MouseUp(object? sender, MouseEventArgs e)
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

    public bool CloseFormConfirmation(string mensaje, string titulo)
    {
        return MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public void CloseForm()
    {
        this.Close();
    }

    private void FrmLoginService_FormClosing(object? sender, FormClosedEventArgs e)
    {
        this.btnClose.Click -= BtnClose_Click;
        this.btnCancel.Click -= BtnClose_Click;
        this.FormClosed -= FrmLoginService_FormClosing;
    }
}
