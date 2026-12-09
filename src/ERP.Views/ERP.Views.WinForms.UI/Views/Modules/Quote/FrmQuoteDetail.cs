using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Views.WinForms.UI;
using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Quote
{
    public partial class FrmQuoteDetail : Form
    {
        public FrmQuoteDetail()
        {
            InitializeComponent();
            this.InitializeForm();
        }

        private void InitializeForm()
        {
            this.Load += FrmQuoteDetail_Load;
            this.FormClosing += FrmQuoteDetail_FormClosing;
            this.btnClose.Click += BtnClose_Click;
            this.btnCloseB.Click += BtnClose_Click;
        }

        private void FrmQuoteDetail_Load(object? sender, EventArgs e)
        {
            UIHelper.RoundControl(this, 15);
        }

        private void FrmQuoteDetail_FormClosing(object? sender, FormClosingEventArgs e)
        {
            this.Load -= FrmQuoteDetail_Load;
            this.FormClosing -= FrmQuoteDetail_FormClosing;
            this.btnClose.Click -= BtnClose_Click;
            this.btnCloseB.Click -= BtnClose_Click;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("¿ Seguro que desea cerrar el pedido ?  los cambios no se guardaran!", "Atencion", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { 
                this.Close();
            }
        }
    }
}
