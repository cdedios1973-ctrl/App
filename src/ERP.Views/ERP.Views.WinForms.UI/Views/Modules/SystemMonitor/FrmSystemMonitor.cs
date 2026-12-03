using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Helper;
using ERP.Views.Presenter.Modules.SystemMonitor;

namespace ERP.Views.WinForms.UI.Views.SystemMonitor;

public partial class FrmSystemMonitor : Form, ISystemMonitorView
{
    public event EventHandler? ViewClosed;
    public event EventHandler? CloseButtonClick;
    public event EventHandler<string>? CommandKeyPress;

    public FrmSystemMonitor()
    {
        InitializeComponent();

        this.KeyPreview = true;
        this.btnClose.Click += BtnClose_Click;
        this.FormClosed += (s, e) => ViewClosed?.Invoke(this, EventArgs.Empty);
        txtSystemMonitor.ReadOnly = true;
        txtSystemMonitor.Enabled = true;

        UIHelper.RoundControl(this, 20);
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

    public void CloseForm()
    { 
        this.Close();
    }

}
