using ERP.Views.Presenter.Interfaces;
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ERP.Views.WinForms.UI.Views.Telemetry;

public partial class FrmTelemetryService : Form , ITelemetryView
{
    public event EventHandler? ViewClosed;
    public event EventHandler? CloseButtonClick;
    public event EventHandler<string>? CommandKeyPressed;

    public FrmTelemetryService()
    {
        InitializeComponent();

        txtTelemetry.ReadOnly = true;
        txtTelemetry.Enabled = true;

        this.KeyPreview = true;
        this.btnClose.Click += BtnClose_Click;

        this.StartPosition = FormStartPosition.Manual;
        Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
        int margin = 10;
        int posX = workingArea.Right - this.Width - margin;
        int posY = workingArea.Bottom - this.Height - margin;
        this.Location = new Point(posX, posY);

    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F2 || keyData == Keys.F3 || keyData == Keys.Enter || keyData == Keys.Escape)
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
        ViewClosed?.Invoke(this, EventArgs.Empty);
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
        txtTelemetry.SelectionStart = txtTelemetry.TextLength;
        txtTelemetry.ScrollToCaret();
    }

    public void CloseApplication()
    {
        if (MessageBox.Show("¿Seguro que desea finalizar la aplicación?", "Finalizar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            this.Close(); // Dispara OnFormClosed (limpia eventos)
            System.Windows.Forms.Application.Exit();
        }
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
