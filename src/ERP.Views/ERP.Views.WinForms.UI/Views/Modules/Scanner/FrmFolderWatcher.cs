using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Scanner;

public partial class FrmFolderWatcher : Form
{

    private readonly Form _parent;

    public FrmFolderWatcher()
    {
        InitializeComponent();
    }

    public FrmFolderWatcher(Form parent) : this()
    {
        // TODO : Crear el presenter. Pasar interface del padre, Implementar el watcher en la carpeta
        this._parent = parent;
        this.InitilizeForm();
        this.BringToFront();
        this.SetFiles(TestCurrentVindow());
    }

    private void InitilizeForm()
    {
        this.Load += FrmFolderWatcher_Load;
        this.FormClosed += FrmFolderWatcher_FormClosed;
        this.StartPosition = FormStartPosition.Manual;
        this.Left = (this._parent.Width - this.Width - 10);
        this.Top = (this._parent.Height - this.Height - 10);
        this.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.TopLevel = false;
        this.Parent = this._parent;
    }

    private void FrmFolderWatcher_FormClosed(object? sender, FormClosedEventArgs e)
    {
        this.Load -= FrmFolderWatcher_Load;
        this.FormClosed -= FrmFolderWatcher_FormClosed;
    }

    private void FrmFolderWatcher_Load(object? sender, EventArgs e)
    {
        UIHelper.RoundControl(this, 20);
    }

    private static List<string>? TestCurrentVindow()
    {
        return ["archivo1.txt", "archivo2.txt", "archivo3.txt", "archivo4.txt"];
    }

    public void SetFiles(List<string>? files)
    {
        flpFiles.SuspendLayout();
        try
        {
            while (flpFiles.Controls.Count > 0)
            {
                var ctrl = flpFiles.Controls[flpFiles.Controls.Count - 1];
                ctrl.Dispose();
            }

            if (files != null)
                foreach (var file in files)
                    flpFiles.Controls.Add(CreateFileTab(file));
        }
        finally
        {
            flpFiles.ResumeLayout(true);
        }
    }

    private Label CreateFileTab(string fileName)
    {
        var lbl = new Label
        {
            Text = fileName,
            Tag = fileName,
            AutoSize = false,
            Size = new Size(100, 26),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 1, 5, 0),
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            BackColor = Color.FromArgb(230, 230, 230),
            ForeColor = Color.Black
        };

        lbl.Click += (s, e) => ShowCatalogSysten(fileName);
        return lbl;
    }

    private void ShowCatalogSysten(string fileName) 
    {
        //if (MessageBox.Show("Archivo : " + file, "Procesar el archivo", MessageBoxButtons.YesNo) == DialogResult.Yes)
        new FrmCatalogSystem(this._parent, fileName).Show();
    }
}