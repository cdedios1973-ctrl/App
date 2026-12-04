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

        // 1. Eventos visuales y de ventana
        pnlTitle.MouseDown += pnlTitle_MouseDown;
        pnlTitle.MouseMove += pnlTitle_MouseMove;
        pnlTitle.MouseUp += pnlTitle_MouseUp;
        btnMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
        btnClose.Click += (s, e) => CloseApplicationRequested?.Invoke(this, EventArgs.Empty);
        tsmClose.Click += (s, e) => CloseApplicationRequested?.Invoke(this, EventArgs.Empty);
        FormClosed += FrmMain_FormClosed;
        // TODO : Presenter
        tsmScanner.Click += OpenScannerWindow;

        // 2. Sincronización automática cuando cambia el hijo MDI activo
        MdiChildActivate += OnMdiChildActivated;

        // 3. Navegación (Menú lateral y Dashboard)
        btnDashboard.Click += (s, e) => DashboardRequested?.Invoke(this, EventArgs.Empty);
        btnUsers.Click += (s, e) => OpenModuleRequested?.Invoke(this, "USERS");
        btnCompany.Click += (s, e) => OpenModuleRequested?.Invoke(this, "COMPANY");
        btnRoles.Click += (s, e) => OpenModuleRequested?.Invoke(this, "ROLES");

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

    // =========================================================================
    // ÓRDENES DESDE EL PRESENTER (IMainView)
    // =========================================================================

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
            // Clase auxiliar (NavigationTabItem)
            var tab = CreateNavigationTab(moduleKey, moduleKey == activeKey);
            flpNavigation.Controls.Add(tab);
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

    /*
    private void btnCerrarModulo_Click(object? sender, EventArgs e)
    {
        if (ActiveMdiChild?.Tag is string activeKey)
        {
            CloseModuleRequested?.Invoke(this, activeKey);
        }
    }
    */

    private Control CreateNavigationTab(string moduleKey, bool isActive)
    {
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
        return lbl;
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
        _ => moduleKey
    };

    private void mnuAdmin_Click(object? sender, EventArgs e) => pnlSubAdmin.Visible = !pnlSubAdmin.Visible;
    private void mnuBill_Click(object? sender, EventArgs e) => pnlSubBilling.Visible = !pnlSubBilling.Visible;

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

    #region Form Move & Cleanup

    private void FrmMain_FormClosed(object? sender, FormClosedEventArgs e)
    {
        this.tsmScanner.Click -= OpenScannerWindow;
        pnlTitle.MouseDown -= pnlTitle_MouseDown;
        pnlTitle.MouseMove -= pnlTitle_MouseMove;
        pnlTitle.MouseUp -= pnlTitle_MouseUp;
        MdiChildActivate -= OnMdiChildActivated;
    }

    private void pnlTitle_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _moving = true;
            _initialPos = new Point(e.X, e.Y);
        }
    }

    private void pnlTitle_MouseMove(object? sender, MouseEventArgs e)
    {
        if (_moving)
        {
            Point windowsPos = PointToScreen(e.Location);
            Location = new Point(windowsPos.X - _initialPos.X, windowsPos.Y - _initialPos.Y);
        }
    }

    private void pnlTitle_MouseUp(object? sender, MouseEventArgs e) => _moving = false;

    #endregion

}
