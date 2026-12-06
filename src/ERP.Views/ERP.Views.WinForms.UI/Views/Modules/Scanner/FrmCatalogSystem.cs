using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Helper;


// TODO : Prototipando.

namespace ERP.Views.WinForms.UI.Views.Modules.Scanner
{
    public partial class FrmCatalogSystem : Form
    {
        private readonly string _fileName;

        public FrmCatalogSystem()
        {
            InitializeComponent();
        }

        public FrmCatalogSystem(Form parent, string fileName) : this()
        {
            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentNullException(nameof(fileName));
            this._fileName = fileName;
            this.InitilizeForm(parent);
        }

        private void InitilizeForm(Form parent)
        {
            this.Load += FrmCatalogSystem_Load;
            this.FormClosed += FrmCatalogSystem_FormClosed;
            this.btnClose.Click += BtnClose_Click;
            this.TopLevel = false;
            this.Parent = parent;
        }

        private void FrmCatalogSystem_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.Load -= FrmCatalogSystem_Load;
            this.btnClose.Click -= BtnClose_Click;
            this.FormClosed -= FrmCatalogSystem_FormClosed;
        }

        private void FrmCatalogSystem_Load(object? sender, EventArgs e)
        {
            UIHelper.RoundControl(this, 15);
            this.txtFileName.Text = this._fileName;

            if (this.Parent != null)
            {
                this.Location = new Point(
                    (this.Parent.ClientSize.Width - this.Width) / 2,
                    (this.Parent.ClientSize.Height - this.Height) / 2
                );
            }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
