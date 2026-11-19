using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Runtime.InteropServices;

namespace ERP.Views.WinForms.UI.Views.Main;

public partial class FrmMain : Form
{
    private bool _moving = false;
    private Point _initialPos;

    public FrmMain()
    {
        InitializeComponent();

        this.pnlTitle.MouseDown += pnlTitle_MouseDown;
        this.pnlTitle.MouseMove += pnlTitle_MouseMove;
        this.pnlTitle.MouseUp += pnlTitle_MouseUp;
        this.FormClosed += FrmMain_FormClosed;

        this.tsmClose.Click += ApplicationClosePetition;
        this.btnClose.Click += ApplicationClosePetition;
        this.btnMinimize.Click += Btn_MinimizeClick;

        this.RefreshHeaderModule("Inicio", "Dashboard");
    }

    private void ApplicationClosePetition(object? sender, EventArgs e)
    {
        if (MessageBox.Show("¿ Seguro que desea salir de la aplicación ?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            //TODO : Avisar al presenter que se cierra la aplicacion
            this.Close();
        }
    }

    private void Btn_MinimizeClick(object? sender, EventArgs e)
    {
        MessageBox.Show("No implementado.", "En progreso...");
    }

    private void FrmMain_FormClosed(object? sender, FormClosedEventArgs e)
    {
        this.tsmClose.Click -= ApplicationClosePetition;
        this.btnClose.Click -= ApplicationClosePetition;
        this.btnMinimize.Click -= Btn_MinimizeClick;
        this.pnlTitle.MouseDown -= pnlTitle_MouseDown;
        this.pnlTitle.MouseMove -= pnlTitle_MouseMove;
        this.pnlTitle.MouseUp -= pnlTitle_MouseUp;
        this.FormClosed -= FrmMain_FormClosed;
    }

    public void RefreshHeaderModule(string module, string subWindow = "")
    {
        if (string.IsNullOrEmpty(subWindow))
            lblModulePath.Text = $"ERP  ➔  {module}";
        else
            lblModulePath.Text = $"ERP  ➔  {module}  ➔  {subWindow}";
    }

    #region Form Move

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

    #endregion

    private void FrmMain_MdiChildActivate(object sender, EventArgs e)
    {
        this.pnlDashboard.Visible = (this.MdiChildren.Length == 0 || this.MdiChildren.All(f => f.WindowState == FormWindowState.Minimized));
    }

}

