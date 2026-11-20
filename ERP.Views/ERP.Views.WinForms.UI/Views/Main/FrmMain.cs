using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Controls.Dashboard;
using ERP.Views.WinForms.UI.Controls.Entity;

namespace ERP.Views.WinForms.UI.Views.Main;

public partial class FrmMain : Form
{

    // Lista con las vistas (UserControls) actualmente abiertas
    private readonly List<UserControl> _vistasAbiertas = new List<UserControl>();
    private UserControl _vistaActual;
    // -----------------------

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

        this.btnDashboard.Click += btnForms_Click;
        this.btnCompany.Click += btnForms_Click;
        this.btnRoles.Click += btnForms_Click;
        this.btnUsers.Click += btnForms_Click;

        this.RefreshHeaderModule("Inicio", "Dashboard");

        // Al arrancar, cargamos el Dashboard como vista base
        AbrirVista<ucDashboard>("Dashboard");
        // -----------------------

    }

    // -------------------------------------------------------------------------------------

    // 1. MÉTODO PRINCIPAL PARA ABRIR O CAMBIAR A UN MÓDULO
    public void AbrirVista<T>(string tituloPestana) where T : UserControl, new()
    {
        // Buscamos si ya existe una instancia abierta de este tipo
        UserControl vista = _vistasAbiertas.OfType<T>().FirstOrDefault();

        if (vista == null)
        {
            // Si no existe, la creamos al vuelo
            vista = new T();
            vista.Dock = DockStyle.Fill;

            // AQUÍ ES DONDE LUEGO INYECTARÁS TU PRESENTER SEGÚN EL TIPO
            // Ej: if (vista is IUsersView v) new UsersPresenter(v, _engine);

            _vistasAbiertas.Add(vista);
            pnlDashboard.Controls.Add(vista);

            // Creamos su Label de navegación abajo
            CreateNavigationButton(vista, tituloPestana);
        }

        this.ActivarVista(vista);
    }

    // 2. OCULTA LA VISTA ACTUAL Y MUESTRA LA SELECCIONADA
    private void ActivarVista(UserControl vistaAactivar)
    {
        if (_vistaActual == vistaAactivar) return;

        // Ocultamos la anterior si existe
        if (_vistaActual != null)
        {
            _vistaActual.Hide();
        }
        _vistaActual = vistaAactivar;
        _vistaActual.Show();
        _vistaActual.BringToFront();

        // Actualizamos el estilo visual de los Labels inferiores
        //this.ActualizarEstiloPestanas();
        foreach (Label lbl in flpNavigation.Controls.OfType<Label>())
        {
            bool esActiva = (lbl.Tag == _vistaActual);

            lbl.BackColor = esActiva ? Color.FromArgb(230, 230, 230) : Color.Transparent;
            lbl.ForeColor = esActiva ? Color.Black : Color.DimGray;
            lbl.Font = new Font("Segoe UI", 9F, esActiva ? FontStyle.Regular : FontStyle.Regular);
        }
        // Opcional: Ocultar la 'X' superior derecha si estamos en el Dashboard
        //btnCerrarModulo.Visible = !(_vistaActual is ucDashboard);
    }

    // 3. CREA EL LABEL EN LA BARRA INFERIOR Y LO VINCULA AL USERCONTROL
    private void CreateNavigationButton(UserControl vista, string titulo)
    {
        Label lbl = new Label
        {
            Text = titulo,
            Tag = vista, // Guardamos la referencia directa al UserControl
            AutoSize = false,
            Size = new Size(110, 26),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 2, 5, 0),
            Font = new Font("Segoe UI", 9F, FontStyle.Regular)
        };

        // Al hacer clic en el Label, activamos su vista asociada
        lbl.Click += (s, e) => ActivarVista((UserControl)((Label)s).Tag);

        // Efecto hover sutil para pestañas inactivas
        lbl.MouseEnter += (s, e) => { if (lbl.Tag != _vistaActual) lbl.BackColor = Color.FromArgb(242, 242, 242); };
        lbl.MouseLeave += (s, e) => { if (lbl.Tag != _vistaActual) lbl.BackColor = Color.Transparent; };

        flpNavigation.Controls.Add(lbl);
    }

    // 4. RESALTA LA PESTAÑA ACTIVA Y APAGA LAS DEMÁS
    /*
    private void ActualizarEstiloPestanas()
    {
        foreach (Label lbl in flpNavigation.Controls.OfType<Label>())
        {
            bool esActiva = (lbl.Tag == _vistaActual);

            lbl.BackColor = esActiva ? Color.FromArgb(230, 230, 230) : Color.Transparent;
            lbl.ForeColor = esActiva ? Color.Black : Color.DimGray;
            lbl.Font = new Font("Segoe UI", 9F, esActiva ? FontStyle.Bold : FontStyle.Regular);
        }
    }
    */

    // 5. LLAMAR A ESTE MÉTODO DESDE EL BOTÓN 'X' SUPERIOR DERECHA
    private void btnCerrarModulo_Click(object sender, EventArgs e)
    {
        // TODO : Desuscribir eventos de botones creados


        // Nunca cerramos el Dashboard principal
        if (_vistaActual == null || _vistaActual is ucDashboard) return;

        UserControl vistaACerrar = _vistaActual;

        // Buscamos y eliminamos su Label inferior
        Label lblAsociado = flpNavigation.Controls.OfType<Label>().FirstOrDefault(l => l.Tag == vistaACerrar);

        if (lblAsociado != null)
        {
            flpNavigation.Controls.Remove(lblAsociado);
            lblAsociado.Dispose();
        }

        // Eliminamos el UserControl y liberamos memoria
        _vistasAbiertas.Remove(vistaACerrar);
        pnlDashboard.Controls.Remove(vistaACerrar);
        vistaACerrar.Dispose();

        _vistaActual = null;

        // Activamos la última vista que quedó en la lista (por defecto volverá al Dashboard)
        UserControl siguienteVista = _vistasAbiertas.LastOrDefault();
        if (siguienteVista != null)
        {
            ActivarVista(siguienteVista);
        }
    }

    //---------------------------------------------------------------------------------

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

        this.btnDashboard.Click -= btnForms_Click;
        this.btnCompany.Click -= btnForms_Click;
        this.btnRoles.Click -= btnForms_Click;
        this.btnUsers.Click -= btnForms_Click;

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

    private void mnuAdmin_Click(object sender, EventArgs e)
    {
        pnlSubAdmin.Visible = !pnlSubAdmin.Visible;
    }

    private void mnuBill_Click(object sender, EventArgs e)
    {
        // Desde el botón o carpeta de Facturación:
        //AbrirVista<ucFacturacion>("Facturación");
    }

    // TODO : desuscribir los botones 
    // TODO : cambiar los labels de navegacion por botones y hacerlos pasar por este metodo...
    private void btnForms_Click(object sender, EventArgs e)
    {

        if (sender.GetType() == typeof(Button))
        {
            Button btn = (Button)sender;
            switch (btn.Name.ToUpper())
            {
                case "BTNDASHBOARD":
                    AbrirVista<ucDashboard>("Dashboard");
                    this.RefreshHeaderModule("Inicio", "Dashboard");
                    break;
                case "BTNUSERS":
                    AbrirVista<ucUsersMaintenance>("Usuarios");
                    this.RefreshHeaderModule("Inicio", "Usuarios");
                    break;
                default:
                    break;
            };

            
        }

    }
}

