using ERP.Application.Modules.Rol;
using ERP.Views.Presenter.Modules.Rol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ERP.Views.WinForms.UI.Views.Modules.Rol
{
    public partial class FrmRoles : Form, IRolView
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long Role_Id { get; set; } = 0;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Role_Name { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Description { get; set; } = String.Empty;

        public RolesDto? SelectedRole => throw new NotImplementedException();

        public event EventHandler? SaveClick;
        public event EventHandler? DeleteClick;
        public event EventHandler? ViewLoaded;
        public event EventHandler? ViewClosed;


        public FrmRoles()
        {
            InitializeComponent();
        }

        public void DisplayErrors(List<string> errores)
        {
            throw new NotImplementedException();
        }

        public void SetRoles(List<RolesDto>? roles)
        {
            throw new NotImplementedException();
        }

    }
}