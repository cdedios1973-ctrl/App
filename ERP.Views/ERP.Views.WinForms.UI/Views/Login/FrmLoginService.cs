using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Text;
//using System.Threading.Tasks;
using ERP.Views.Presenter.Interfaces;

namespace ERP.Views.WinForms.UI;

public partial class FrmLoginService : Form, ILoginView
{
    public event EventHandler LoginClick;
    public event EventHandler CerrarClick;
    public event EventHandler MinimizarClick;

    public string Usuario => txtUser.Text;
    public string Password => txtPass.Text;

    private bool _moving = false;
    private Point _initialPos;

    public FrmLoginService()
    {
        InitializeComponent();
        btnClose.Click += (s, e) => CerrarClick?.Invoke(this, EventArgs.Empty);
        btnMinimize.Click += (s, e) => MinimizarClick?.Invoke(this, EventArgs.Empty);
        btnAccept.Click += (s, e) => LoginClick?.Invoke(this, EventArgs.Empty);

        this.pnlTitle.MouseDown += pnlTitle_MouseDown;
        this.pnlTitle.MouseMove += pnlTitle_MouseMove;
        this.pnlTitle.MouseUp += pnlTitle_MouseUp;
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
            Point posicionPantalla = PointToScreen(e.Location);
            this.Location = new Point(posicionPantalla.X - this._initialPos.X, posicionPantalla.Y - this._initialPos.Y);
        }
    }
    private void pnlTitle_MouseUp(object? sender, MouseEventArgs e)
    {
        this._moving = false;
    }

    private void BtnMinimize_Click(object? sender, EventArgs e)
    {
        this.WindowState = FormWindowState.Minimized;
    }


    private void BtnAccept_Click(object? sender, EventArgs e)
    {
        LoginClick?.Invoke(this, EventArgs.Empty);
    }

    private void FrmLoginService_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (this.DialogResult == DialogResult.OK || e.Cancel) return;
        DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas salir de la aplicación?",
            "Confirmar cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (resultado == DialogResult.No)
            e.Cancel = true;
    }

    public void MostrarErrores(List<string> errores)
    {
        MessageBox.Show(string.Join("\n", errores), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public void CerrarConExito()
    {
        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    public void MinimizarVentana() 
    {
        this.WindowState = FormWindowState.Minimized;
    }

    public void CerrarAplicacion()
    {
        this.Close();
    }

    public void Login()
    {
        LoginClick?.Invoke(this, EventArgs.Empty);
    }
}
