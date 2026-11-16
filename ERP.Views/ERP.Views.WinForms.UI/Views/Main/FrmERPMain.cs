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
    public FrmERPMain()
    {
        InitializeComponent();
    }

    public void RefreshHeaderModule(string module, string subWindow = "")
    {
        if (string.IsNullOrEmpty(subWindow))
            lblModulePath.Text = $"ERP  ➔  {module}";
        else
            lblModulePath.Text = $"ERP  ➔  {module}  ➔  {subWindow}";
    }

}

