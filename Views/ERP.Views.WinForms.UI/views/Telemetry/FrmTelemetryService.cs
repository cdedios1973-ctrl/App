using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

using ERP.Domain.Events;
using ERP.Views.Presenter.Interfaces;



namespace ERP.Views.WinForms.UI.views.Telemetry
{
    public partial class FrmTelemetryService : Form , ITelemetry
    {

        //private readonly AppMessageHandler _messageHandler;
        //private bool _instalacionCompletada = false;
        //private bool _instalando = false;
        //public event EventHandler MinimizeClick;
        // Aquí le enchufas desde Program.cs la acción síncrona que quieras ejecutar al pulsar F2
        //[Browsable(false)]
        //[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        //public Action? AccionInstalacion { get; set; }

        //public FrmTelemetryService(AppMessageHandler messageHandler)
        public FrmTelemetryService()
        {
            InitializeComponent();
            this.KeyPreview = true;
            /*
            _messageHandler = messageHandler;
            // Suscripción al evento del dominio
            _messageHandler.UpdateStatus += OnAppStatusUpdated;
            */
            this.btnClose.Click += BtnClose_Click;

        }

        public event EventHandler CloseButtonClick;

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            CloseButtonClick?.Invoke(this, EventArgs.Empty);
        }

        //TODO: pasar al presenter
        /*
        private void OnAppStatusUpdated(object? sender, EventArgs e)
        {
            if (e is not UpdateStatusEventArgs args) return;

            string hora = args.TimeReached.ToString("HH:mm:ss");
            //EscribirLog($"[{hora}] {args.Sender} {args.Message} : [{args.Status}]");

            // Fuerza a Windows Forms a pintar la línea al instante en pantalla
            txtTelemetry.Refresh();

            if (args.Confirmation)
            {
                //_instalacionCompletada = true;
                //EscribirLog("");
                //EscribirLog("Pulse [ENTER] para continuar o [F3] para salir...");
                txtTelemetry.Refresh();
            }
        }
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            this.btnClose.Click -= BtnClose_Click;
            base.OnFormClosed(e);
        }

        /*
        private void EscribirLog(string mensaje)
        {
            txtTelemetry.AppendText(mensaje + Environment.NewLine);
        }
        */

        public void ProcessCommandKey(string keyData)
        {
            throw new NotImplementedException();
        }

        public void ShowMessage(string message)
        {
            txtTelemetry.AppendText(message + Environment.NewLine);
            txtTelemetry.Refresh();
        }

        public void CloseApplication()
        {
            if (MessageBox.Show("¿ Seguro que desea finalizar la aplicacion ? ", "Finalizar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                MessageBox.Show("pues tengo que comprobar todo antes de cerrar.");
                System.Windows.Forms.Application.Exit();
            }
        }
    }
}
