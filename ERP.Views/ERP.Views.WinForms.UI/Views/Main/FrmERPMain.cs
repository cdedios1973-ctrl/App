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

public partial class FrmERPMain : Form
{
    // Importar funciones nativas de Windows
    [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
    private extern static void ReleaseCapture();

    [DllImport("user32.DLL", EntryPoint = "SendMessage")]
    private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

    public FrmERPMain()
    {
        InitializeComponent();

        this.pnlTitle.MouseDown += pnlTitle_MouseDown;
    }

    // Asigna este evento al Panel que hace de barra de título
    private void pnlTitle_MouseDown(object? sender, MouseEventArgs e)
    {
        ReleaseCapture();
        SendMessage(this.Handle, 0x112, 0xf012, 0);
    }

    // En el evento Paint de pnlHeaderModulo para darle un borde inferior limpio
    private void pnlHeaderModulo_Paint(object? sender, PaintEventArgs e)
    {
        using (Pen pen = new Pen(Color.FromArgb(220, 224, 230), 1))
        {
            e.Graphics.DrawLine(pen, 0, pnlHeaderModule.Height - 1, pnlHeaderModule.Width, pnlHeaderModule.Height - 1);
        }
    }

    public void RefreshHeaderModule(string module, string subWindow = "")
    {
        if (string.IsNullOrEmpty(subWindow))
            lblModulePath.Text = $"ERP  ➔  {module}";
        else
            lblModulePath.Text = $"ERP  ➔  {module}  ➔  {subWindow}";
    }



}

