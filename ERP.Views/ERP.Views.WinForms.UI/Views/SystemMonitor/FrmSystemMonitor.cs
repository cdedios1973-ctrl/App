using ERP.Views.Presenter.Interfaces;
using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

namespace ERP.Views.WinForms.UI.Views.Telemetry;

public partial class FrmSystemMonitor : Form , ISystemMonitorView
{
    public event EventHandler? ViewClosed;
    public event EventHandler? CloseButtonClick;
    public event EventHandler<string>? CommandKeyPress;

    public FrmSystemMonitor()
    {
        InitializeComponent();

        this.KeyPreview = true;
        this.btnClose.Click += BtnClose_Click;

        this.ApplyStyle();
    }

    private void ApplyStyle()
    {
        txtSystemMonitor.ReadOnly = true;
        txtSystemMonitor.Enabled = true;

        this.StartPosition = FormStartPosition.Manual;
        Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
        int margin = 10;
        int posX = workingArea.Right - this.Width - margin;
        int posY = workingArea.Bottom - this.Height - margin;
        this.Location = new Point(posX, posY);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F1 || keyData == Keys.F2 || keyData == Keys.F3 || keyData == Keys.Enter || keyData == Keys.Escape)
        {
            CommandKeyPress?.Invoke(this, keyData.ToString());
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
        if (txtSystemMonitor.InvokeRequired)
        {
            txtSystemMonitor.Invoke(() => ShowMessage(message));
            return;
        }
        txtSystemMonitor.AppendText(message + Environment.NewLine);
        txtSystemMonitor.SelectionStart = txtSystemMonitor.TextLength;
        txtSystemMonitor.ScrollToCaret();
    }

    public bool CloseFormConfirmation(string mensaje, string titulo)
    {
        return MessageBox.Show(this, mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public void CloseFormInstance()
    {
        this.Close(); // Cierra la ventana; ERPManager escuchará el cierre para matar el hilo
    }
}
