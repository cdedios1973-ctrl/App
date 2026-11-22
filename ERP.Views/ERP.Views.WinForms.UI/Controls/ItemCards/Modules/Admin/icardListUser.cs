using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ERP.Views.WinForms.UI.Controls.ItemCards.Admin
{
    public partial class icardListUser : UserControl
    {
        private static readonly Image IconoCache = Properties.Resources.IconoUser;

        public icardListUser()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 1. Dibuja el recuadro gris suave con borde de 1px
            var rect = new Rectangle(10, 10, 48, 48);
            //var rect = new Rectangle(10, 10, 64, 64);
            using (var brush = new SolidBrush(Color.WhiteSmoke))
            using (var pen = new Pen(Color.LightGray, 1))
            {
                e.Graphics.FillRectangle(brush, rect);
                e.Graphics.DrawRectangle(pen, rect);
            }

            // 2. Dibuja el icono centrado (usando siempre la misma referencia en RAM)
            //e.Graphics.DrawImage(IconoCache, new Rectangle(18, 18, 32, 32));
            e.Graphics.DrawImage(IconoCache, new Rectangle(19, 14, 32, 42));
        }
    }
}
