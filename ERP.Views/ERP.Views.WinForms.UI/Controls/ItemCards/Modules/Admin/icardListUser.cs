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
            Cursor = Cursors.Hand;

            // Propagamos el clic del Label al UserControl padre para que toda la tarjeta sea clicable
            lblTitle.Click += (s, e) => OnClick(e);
        }

        public void SetUserData(string fullName, object userDto)
        {
            lblTitle.Text = fullName;
            Tag = userDto;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var rect = new Rectangle(10, 10, 48, 48);
            using (var brush = new SolidBrush(Color.WhiteSmoke))
            using (var pen = new Pen(Color.LightGray, 1))
            {
                e.Graphics.FillRectangle(brush, rect);
                e.Graphics.DrawRectangle(pen, rect);
            }

            e.Graphics.DrawImage(IconoCache, new Rectangle(19, 14, 32, 42));
        }
    }

}
