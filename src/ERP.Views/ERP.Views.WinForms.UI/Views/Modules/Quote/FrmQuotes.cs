using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Application.Modules.Quote;
using ERP.Views.Presenter.Modules.Quote;
using ERP.Views.WinForms.UI.Helper;
using System.ComponentModel;

namespace ERP.Views.WinForms.UI.Views.Modules.Quote
{
    public partial class FrmQuote : Form , IQuoteView
    {

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long QuoteId { get; set; } = 0;
        public QuoteDto? SelectedQuote => throw new NotImplementedException();
        public event EventHandler? SelectClick;
        public event EventHandler? ViewLoaded;
        public event EventHandler? ViewClosed;

        private readonly QuoteDto? _selectedQuote;
        private bool _moving = false;
        private Point _initialPos;

        public FrmQuote()
        {
            InitializeComponent();
            this.InitializeForm();
        }

        private void InitializeForm()
        {
            this.Load += OnControlLoad;
            this.FormClosing += OnFormClosing;
            this.btnInsert.Click += OnBtnInsertClick; // TODO : <- presenter
            this.btnClose.Click += BtnClose_Click;
            this.pnlTitle.MouseDown += PnlTitle_MouseDown;
            this.pnlTitle.MouseMove += PnlTitle_MouseMove;
            this.pnlTitle.MouseUp += PnlTitle_MouseUp;

            var buttons = new Dictionary<string, bool?>
            {
                { "En curso", true },
                { "Rechazados", false },
                { "Todos" , null }
            };
            UIHelper.CreatePillSelection(this.flpFilter, buttons, OnStatusIndexChanged);
        }

        private void OnControlLoad(object? sender, EventArgs e)
        {
            UIHelper.RoundControl(this, 15);
        }

        private void OnFormClosing(object? sender, EventArgs e)
        {
            ViewClosed?.Invoke(this, EventArgs.Empty);
            
            this.Load -= OnControlLoad;
            this.btnInsert.Click -= OnBtnInsertClick; // TODO : <- presenter
            this.btnClose.Click -= BtnClose_Click;
            this.pnlTitle.MouseDown -= PnlTitle_MouseDown;
            this.pnlTitle.MouseMove -= PnlTitle_MouseMove;
            this.pnlTitle.MouseUp -= PnlTitle_MouseUp;
            this.FormClosing -= OnFormClosing;
        }

        private void OnStatusIndexChanged(object? sender, EventArgs e)
        { 
            // TODO : Los presupuestos ya aceptados tendran numero interno, aplicar ese filtro.
        }

        private void OnBtnInsertClick(object? sender, EventArgs e) // TODO : <- presenter
        {
            // POCO a 0
            var quoteDetail = new FrmQuoteDetail();
            quoteDetail.Show(this);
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
            this.Close();
        }

        public void DisplayErrors(List<string> errors)
        {
            //throw new NotImplementedException();
        }

        public void SetQuote(List<QuoteDto>? quotes)
        {
            //throw new NotImplementedException();
        }
    }
}
