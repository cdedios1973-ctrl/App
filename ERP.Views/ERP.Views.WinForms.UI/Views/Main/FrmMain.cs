using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ERP.Views.Presenter.Modules.Main;

namespace ERP.Views.WinForms.UI.Views.Main;

public partial class FrmMain : Form, IMainView
{
    private readonly Dictionary<string, UserControl> _loadedViews = new();
    private string? _activeModuleKey;

    private bool _moving = false;
    private Point _initialPos;

    // Eventos de IMainView hacia MainPresenter
    public event EventHandler? OnLoadView;
    public event EventHandler<string>? OpenModuleRequested;
    public event EventHandler<string>? CloseModuleRequested;
    public event EventHandler? CloseApplicationRequested;

    public FrmMain()
    {
        InitializeComponent();

        // Eventos visuales de la ventana
        pnlTitle.MouseDown += pnlTitle_MouseDown;
        pnlTitle.MouseMove += pnlTitle_MouseMove;
        pnlTitle.MouseUp += pnlTitle_MouseUp;
        btnMinimize.Click += Btn_MinimizeClick;
        FormClosed += FrmMain_FormClosed;

        // Peticiones de usuario
        Load += (s, e) => OnLoadView?.Invoke(this, EventArgs.Empty);
        tsmClose.Click += (s, e) => CloseApplicationRequested?.Invoke(this, EventArgs.Empty);
        btnClose.Click += (s, e) => CloseApplicationRequested?.Invoke(this, EventArgs.Empty);

        // Botones del menú lateral
        btnDashboard.Click += BtnDashboard_Click;
        btnUsers.Click += (s, e) => OpenModuleRequested?.Invoke(this, "USERS");
        btnCompany.Click += (s, e) => OpenModuleRequested?.Invoke(this, "COMPANY");
        btnRoles.Click += (s, e) => OpenModuleRequested?.Invoke(this, "ROLES");

        // Tarjetas de navegación
        BindModuleCard(icardUser, "USERS");
        BindModuleCard(icardRoles, "ROLES");
        BindModuleCard(icardBussiness, "COMPANY");
    }

    private void BtnDashboard_Click(object? sender, EventArgs e)
    {
        this.pnlWorkZone.Height = 10;
        RefreshHeader("Inicio");
    }


    // =========================================================================
    // ÓRDENES DESDE EL PRESENTER (IMainView)
    // =========================================================================

    public void AddModuleView(string moduleKey, object moduleView)
    {
        if (moduleView is not UserControl control || _loadedViews.ContainsKey(moduleKey))
            return;

        //control.Dock = DockStyle.Fill;
        _loadedViews[moduleKey] = control;
        pnlWorkZone.Controls.Add(control);

        AddNavigationTab(moduleKey);
    }

    public void ShowModuleView(string moduleKey)
    {
        if (!_loadedViews.TryGetValue(moduleKey, out var viewToShow))
            return;

        // Ocultar la vista anterior
        if (!string.IsNullOrEmpty(_activeModuleKey) &&
            _activeModuleKey != moduleKey &&
            _loadedViews.TryGetValue(_activeModuleKey, out var currentView))
        {
            currentView.Hide();
        }

        _activeModuleKey = moduleKey;
        viewToShow.Show();
        viewToShow.BringToFront();

        UpdateNavigationTabsStyle(moduleKey);
        RefreshHeader("Inicio", GetModuleDisplayName(moduleKey));
        pnlWorkZone.Height = (pnlHome.Height - 27);
    }

    public void RemoveModuleView(string moduleKey)
    {
        if (!_loadedViews.Remove(moduleKey, out var viewToRemove))
            return;

        pnlWorkZone.Controls.Remove(viewToRemove);
        RemoveNavigationTab(moduleKey);

        if (_activeModuleKey == moduleKey)
            _activeModuleKey = null;
    }

    public bool CloseFormConfirmation(string message, string title)
    {
        return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public void CloseMainForm()
    {
        Close();
    }

    // =========================================================================
    // GESTIÓN VISUAL DE PESTAÑAS Y CABECERA (SOLO UI)
    // =========================================================================

    private void AddNavigationTab(string moduleKey)
    {
        var lbl = new Label
        {
            Text = GetModuleDisplayName(moduleKey),
            Tag = moduleKey,
            AutoSize = false,
            Size = new Size(110, 26),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 2, 5, 0),
            Font = new Font("Segoe UI", 9F, FontStyle.Regular)
        };

        lbl.Click += (s, e) => OpenModuleRequested?.Invoke(this, moduleKey);
        lbl.MouseEnter += (s, e) => { if (_activeModuleKey != moduleKey) lbl.BackColor = Color.FromArgb(242, 242, 242); };
        lbl.MouseLeave += (s, e) => { if (_activeModuleKey != moduleKey) lbl.BackColor = Color.Transparent; };

        flpNavigation.Controls.Add(lbl);
    }

    private void RemoveNavigationTab(string moduleKey)
    {
        var lbl = flpNavigation.Controls.OfType<Label>().FirstOrDefault(l => l.Tag?.ToString() == moduleKey);
        if (lbl != null)
        {
            flpNavigation.Controls.Remove(lbl);
            lbl.Dispose();
        }
    }

    private void UpdateNavigationTabsStyle(string activeKey)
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
        "DASHBOARD" => "Dashboard",
        "USERS" => "Usuarios",
        "COMPANY" => "Empresa",
        "ROLES" => "Roles",
        _ => moduleKey
    };

    // Si tienes el botón 'X' en el diseñador conectado a este método, lo mantenemos enganchado
    private void btnCerrarModulo_Click(object? sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_activeModuleKey))
        {
            CloseModuleRequested?.Invoke(this, _activeModuleKey);
        }
    }

    private void Btn_MinimizeClick(object? sender, EventArgs e)
    {
        WindowState = FormWindowState.Minimized;
    }

    private void mnuAdmin_Click(object? sender, EventArgs e)
    {
        pnlSubAdmin.Visible = !pnlSubAdmin.Visible;
    }

    private void mnuBill_Click(object? sender, EventArgs e)
    {
    }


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

    private void FrmMain_FormClosed(object? sender, FormClosedEventArgs e)
    {
        pnlTitle.MouseDown -= pnlTitle_MouseDown;
        pnlTitle.MouseMove -= pnlTitle_MouseMove;
        pnlTitle.MouseUp -= pnlTitle_MouseUp;
        btnMinimize.Click -= Btn_MinimizeClick;
        FormClosed -= FrmMain_FormClosed;

        _loadedViews.Clear();
    }

    #region Form Move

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

    private void pnlTitle_MouseUp(object? sender, MouseEventArgs e)
    {
        _moving = false;
    }

    #endregion

}
