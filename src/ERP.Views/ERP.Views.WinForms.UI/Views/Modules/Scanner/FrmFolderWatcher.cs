using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ERP.Views.WinForms.UI.Helper;

namespace ERP.Views.WinForms.UI.Views.Modules.Scanner
{
    public partial class FrmFolderWatcher : Form
    {
        public FrmFolderWatcher()
        {
            InitializeComponent();

            UIHelper.RoundControl(this, 20);
        }

        public FrmFolderWatcher(Form parent) : this()
        {
            this.StartPosition = FormStartPosition.Manual;
            this.Left = (parent.Width - this.Width - 10);
            this.Top = (parent.Height - this.Height - 10);

            this.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.TopLevel = false;
            this.Parent = parent;
            this.BringToFront();
            
            // TODO : Crear el presenter.
            this.SetFiles(TestCurrentVindow());
        }

        private List<string>? TestCurrentVindow()
        {
            return new List<string> { "archivo1.txt", "archivo2.txt", "archivo3.txt" };
        }

        // TODO : Presenter con la lista de archivos, crear clase con los datos.
        // TODO : Vigilar la cola de archivos .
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
                Size = new Size(110, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 5, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                BackColor = Color.FromArgb(230, 230, 230),
                ForeColor = Color.Black
            };

            lbl.Click += (s, e) => ShowUserDetail(fileName);
            return lbl;
        }

        private void ShowUserDetail(string file) 
        {
            // TODO: Presenter.
            if (MessageBox.Show("Archivo : " + file, "Procesar el archivo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                MessageBox.Show("Procesar archivo!");
            }
        }
    }
}
