using ERP.Views.Presenter.Interfaces;
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ERP.Views.WinForms.UI.Views.Telemetry;
public partial class FrmTelemetryService : Form , ITelemetryView
{

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    private const int WM_VSCROLL = 0x115; // Mensaje de scroll vertical
    private const int SB_LINEUP = 0;      // Mover una línea arriba
    private const int SB_LINEDOWN = 1;    // Mover una línea abajo

    public FrmTelemetryService()
    {
        InitializeComponent();

        txtTelemetry.ReadOnly = true;
        txtTelemetry.Enabled = true;
        txtTelemetry.ScrollBars = ScrollBars.None;

        this.KeyPreview = true;
        this.btnClose.Click += BtnClose_Click;
        this.btnScrollUp.Click += BtnScrollUp_Click;
        this.btnScrollDown.Click += BtnScrollDown_Click;

        this.ApplyScrollButtonsStyle();

        this.StartPosition = FormStartPosition.Manual;
        Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
        int margin = 10;
        int posX = workingArea.Right - this.Width - margin;
        int posY = workingArea.Bottom - this.Height - margin;
        this.Location = new Point(posX, posY);

    }

    public event EventHandler? CloseButtonClick;
    public event EventHandler<string>? CommandKeyPressed;

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F2 || keyData == Keys.F3 || keyData == Keys.Enter)
        {
            CommandKeyPressed?.Invoke(this, keyData.ToString());
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        CloseButtonClick?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        this.btnClose.Click -= BtnClose_Click;
        base.OnFormClosed(e);
    }

    public void ShowMessage(string message)
    {
        if (txtTelemetry.InvokeRequired)
        {
            txtTelemetry.Invoke(() => ShowMessage(message));
            return;
        }

        txtTelemetry.AppendText(message + Environment.NewLine);
        txtTelemetry.Refresh();
    }

    public void CloseApplication()
    {
        if (MessageBox.Show("¿ Seguro que desea finalizar la aplicacion ? ", "Finalizar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            System.Windows.Forms.Application.Exit();
    }

    private void BtnScrollUp_Click(object? sender, EventArgs e)
    {
        SendMessage(txtTelemetry.Handle, WM_VSCROLL, (IntPtr)SB_LINEUP, IntPtr.Zero);
    }

    private void BtnScrollDown_Click(object? sender, EventArgs e)
    {
        SendMessage(txtTelemetry.Handle, WM_VSCROLL, (IntPtr)SB_LINEDOWN, IntPtr.Zero);
    }

    private void ApplyScrollButtonsStyle()
    {
        btnScrollUp.FlatStyle = FlatStyle.Flat;
        btnScrollUp.FlatAppearance.BorderSize = 0;
        btnScrollUp.BackColor = Color.FromArgb(20, 20, 40); // Ajusta al azul de tu fondo
        btnScrollUp.ForeColor = Color.White;
        btnScrollUp.Text = "▲";

        btnScrollDown.FlatStyle = FlatStyle.Flat;
        btnScrollDown.FlatAppearance.BorderSize = 0;
        btnScrollDown.BackColor = Color.FromArgb(20, 20, 40);
        btnScrollDown.ForeColor = Color.White;
        btnScrollDown.Text = "▼";
    }



    //private readonly AppMessageHandler _messageHandler;
    //private bool _instalacionCompletada = false;
    //private bool _instalando = false;
    //public event EventHandler MinimizeClick;
    // Aquí le enchufas desde Program.cs la acción síncrona que quieras ejecutar al pulsar F2
    //[Browsable(false)]
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    //public Action? AccionInstalacion { get; set; }
    //public FrmTelemetryService(AppMessageHandler messageHandler)
    /*
    _messageHandler = messageHandler;
    // Suscripción al evento del dominio
    _messageHandler.UpdateStatus += OnAppStatusUpdated;
    */
    /*
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // F2: Lanzar instalación (solo si no se está ejecutando ni ha terminado ya)
        if (keyData == Keys.F2) //&& !_instalando && !_instalacionCompletada && AccionInstalacion != null)
        {
            // Llamar a presenter con la accion

            //_instalando = true;
            //EscribirLog("");
            //AccionInstalacion.Invoke();
            //_instalando = false;
            return true;
        }
        // ENTER: Solo deja continuar si la instalación ya terminó
        if (keyData == Keys.Enter) // && _instalacionCompletada)
        {
            this.DialogResult = DialogResult.OK;
            return true;
        }
        // F3 o ESC: Abortar y salir
        if (keyData == Keys.F3 || keyData == Keys.Escape)
        {
            this.DialogResult = DialogResult.Cancel;
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
    */
    /*
    private void EscribirLog(string mensaje)
    {
        txtTelemetry.AppendText(mensaje + Environment.NewLine);
    }
    */
}
