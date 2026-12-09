using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Quote
{
    public partial class FrmQuoteDetail : Form
    {
        private bool _moving = false;
        private Point _initialPos;

        public FrmQuoteDetail()
        {
            InitializeComponent();
            this.InitializeForm();
        }

        private void InitializeForm()
        {
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Load += FrmQuoteDetail_Load;
            this.FormClosing += FrmQuoteDetail_FormClosing;
            //this.btnMinimize.Click += BtnMinimize_Click;
            this.btnClose.Click += BtnClose_Click;
            this.pnlTitle.MouseDown += PnlTitle_MouseDown;
            this.pnlTitle.MouseMove += PnlTitle_MouseMove;
            this.pnlTitle.MouseUp += PnlTitle_MouseUp;
        }

        private void BtnMinimize_Click(object? sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void FrmQuoteDetail_FormClosing(object? sender, FormClosingEventArgs e)
        {
            this.Load -= FrmQuoteDetail_Load;
            this.FormClosing -= FrmQuoteDetail_FormClosing;
            //this.btnMinimize.Click -= BtnMinimize_Click;
            this.btnClose.Click -= BtnClose_Click;
            this.pnlTitle.MouseDown -= PnlTitle_MouseDown;
            this.pnlTitle.MouseMove -= PnlTitle_MouseMove;
            this.pnlTitle.MouseUp -= PnlTitle_MouseUp;
        }

        private void FrmQuoteDetail_Load(object? sender, EventArgs e)
        {
            UIHelper.RoundControl(this, 15);
        }
        private void PnlTitle_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this._moving = true;
                this._initialPos = e.Location;
            }
        }
        private void PnlTitle_MouseMove(object? sender, MouseEventArgs e)
        {
            if (this._moving)
            {
                Point screenPos = this.pnlTitle.PointToScreen(e.Location);
                Point targetPos = this.Parent != null ? this.Parent.PointToClient(screenPos) : screenPos;
                this.Location = new Point(targetPos.X - this._initialPos.X, targetPos.Y - this._initialPos.Y);
            }
        }
        private void PnlTitle_MouseUp(object? sender, MouseEventArgs e)
        {
            this._moving = false;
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
