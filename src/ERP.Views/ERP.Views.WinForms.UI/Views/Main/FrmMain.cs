using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Helper;
using ERP.Views.WinForms.UI.Views.Modules.Scanner; // <---
using ERP.Views.Presenter.Modules.Main;

namespace ERP.Views.WinForms.UI.Views.Main;

public partial class FrmMain : Form, IMainView
{
    private const int MenuExpandedWidth = 220;
    private const int MenuCollapsedWidth = 45; 
    private bool _isMenuCollapsed = false; 
    private bool _moving = false;
    private Point _initialPos;

    // Eventos de IMainView hacia MainPresenter
    public event EventHandler<string>? OpenModuleRequested;
    public event EventHandler<string>? CloseModuleRequested;
    public event EventHandler? DashboardRequested;
    public event EventHandler? CloseApplicationRequested;

    public FrmMain()
    {
        InitializeComponent();

        this.FormClosed += FrmMain_FormClosed;
        this.pnlTitle.MouseDown += PnlTitle_MouseDown;
        this.pnlTitle.MouseMove += PnlTitle_MouseMove;
        this.pnlTitle.MouseUp += PnlTitle_MouseUp;
        this.btnMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
        this.btnClose.Click += (s, e) => CloseApplicationRequested?.Invoke(this, EventArgs.Empty);
        this.tsmClose.Click += (s, e) => CloseApplicationRequested?.Invoke(this, EventArgs.Empty);

        this.tsmScanner.Click += OpenScannerWindow; // TODO : Presenter
        this.MdiChildActivate += OnMdiChildActivated;

        this.btnDashboard.Click += (s, e) => DashboardRequested?.Invoke(this, EventArgs.Empty);
        this.btnUsers.Click += (s, e) => OpenModuleRequested?.Invoke(this, "USERS");
        this.btnCompany.Click += (s, e) => OpenModuleRequested?.Invoke(this, "COMPANY");
        this.btnRoles.Click += (s, e) => OpenModuleRequested?.Invoke(this, "ROLES");

        this.btnQuote.Click += (s, e) => OpenModuleRequested?.Invoke(this, "QUOTES");
        this.btnToggleMenu.Click += BtnToggleMenu_Click;

        UIHelper.RoundControl(this, 20);

        BindModuleCard(icardUser, "USERS");
        BindModuleCard(icardRoles, "ROLES");
        BindModuleCard(icardBussiness, "COMPANY");

    }

    // TODO : Crear su presenter, esto es demo
    private void OpenScannerWindow(object? sender, EventArgs e)
    {
        this.tsmScanner.Enabled = false;
        var scanner = new FrmFolderWatcher(this);
        scanner.FormClosed += (s, args) => this.tsmScanner.Enabled = true;
        scanner.Show();
    }

    public void UpdateNavigationButtons(IReadOnlyList<string> openedModules)
    {
        flpNavigation.SuspendLayout();

        while (flpNavigation.Controls.Count > 0)
        {
            var ctrl = flpNavigation.Controls[0];
            flpNavigation.Controls.RemoveAt(0);
            ctrl.Dispose();
        }

        string? activeKey = ActiveMdiChild?.Tag?.ToString();

        foreach (var moduleKey in openedModules)
        {
            bool isActive = moduleKey == activeKey;
            var lbl = new Label
            {
                Text = GetModuleDisplayName(moduleKey),
                Tag = moduleKey,
                AutoSize = false,
                Size = new Size(110, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 5, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                BackColor = isActive ? Color.FromArgb(230, 230, 230) : Color.Transparent,
                ForeColor = isActive ? Color.Black : Color.DimGray
            };

            lbl.Click += (s, e) => OpenModuleRequested?.Invoke(this, moduleKey);

            flpNavigation.Controls.Add(lbl);
        }

        flpNavigation.ResumeLayout();
    }

    public void ShowDashboard()
    {
        RefreshHeader("Inicio");
        UpdateActiveTabVisual(null);
    }

    public bool CloseFormConfirmation(string message, string title) =>
        MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public void CloseMainForm() => Close();

    // =========================================================================
    // SINCRONIZACIÓN VISUAL MDI (SOLO UI)
    // =========================================================================
    private void OnMdiChildActivated(object? sender, EventArgs e)
    {
        if (ActiveMdiChild?.Tag is string activeKey)
        {
            pnlDashboard.Visible = false;
            RefreshHeader("Inicio", GetModuleDisplayName(activeKey));
            UpdateActiveTabVisual(activeKey);
        }
        else
        {
            pnlDashboard.Visible = true;
            RefreshHeader("Inicio");
            UpdateActiveTabVisual(null);
        }
    }

    private void UpdateActiveTabVisual(string? activeKey)
    {
        foreach (Label lbl in flpNavigation.Controls.OfType<Label>())
        {
            bool isActive = lbl.Tag?.ToString() == activeKey;
            lbl.BackColor = isActive ? Color.FromArgb(230, 230, 230) : Color.Transparent;
            lbl.ForeColor = isActive ? Color.Black : Color.DimGray;
        }
    }

    private void RefreshHeader(string module, string subWindow = "")
    {
        lblModulePath.Text = string.IsNullOrEmpty(subWindow)
            ? $"ERP  ➔  {module}"
            : $"ERP  ➔  {module}  ➔  {subWindow}";
    }

    private static string GetModuleDisplayName(string moduleKey) => moduleKey switch
    {
        "USERS" => "Usuarios",
        "COMPANY" => "Empresa",
        "ROLES" => "Roles",
        "QUOTES" => "Presupuestos",
        _ => moduleKey
    };

    private void MnuAdmin_Click(object? sender, EventArgs e) => pnlSubAdmin.Visible = !pnlSubAdmin.Visible;
    private void MnuBill_Click(object? sender, EventArgs e) => pnlSubBilling.Visible = !pnlSubBilling.Visible;

    private void BindModuleCard(Control cardContainer, string moduleKey)
    {
        void OnCardClick(object? sender, EventArgs e) => OpenModuleRequested?.Invoke(this, moduleKey);
        cardContainer.Click += OnCardClick;
        cardContainer.Cursor = Cursors.Hand;

        foreach (Control child in cardContainer.Controls)
        {
            child.Click += OnCardClick;
            child.Cursor = Cursors.Hand;
        }
    }

    private void BtnToggleMenu_Click(object? sender, EventArgs e)
    {
        this._isMenuCollapsed = !this._isMenuCollapsed;

        this.pnlMenu.SuspendLayout();
        this.flpMainMenu.Visible = !this._isMenuCollapsed;
        pnlMenu.Width = this._isMenuCollapsed ? MenuCollapsedWidth : MenuExpandedWidth;
        pnlMenu.ResumeLayout();
    }

    #region Form Move & Cleanup

    private void FrmMain_FormClosed(object? sender, FormClosedEventArgs e)
    {
        this.btnToggleMenu.Click -= BtnToggleMenu_Click;
        this.tsmScanner.Click -= OpenScannerWindow;
        this.pnlTitle.MouseDown -= PnlTitle_MouseDown;
        this.pnlTitle.MouseMove -= PnlTitle_MouseMove;
        this.pnlTitle.MouseUp -= PnlTitle_MouseUp;
        this.MdiChildActivate -= OnMdiChildActivated;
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
        if (_moving)
        {
            Point windowsPos = PointToScreen(e.Location);
            Location = new Point(windowsPos.X - this._initialPos.X, windowsPos.Y - this._initialPos.Y);
        }
    }

    private void PnlTitle_MouseUp(object? sender, MouseEventArgs e) => this._moving = false;

    #endregion

}
