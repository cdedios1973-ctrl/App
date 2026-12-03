using System.Runtime.InteropServices;

namespace ERP.Views.WinForms.UI.Helper;

public static class UIHelper
{
    [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
    private static extern IntPtr CreateRoundRectRgn(
        int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
        int nWidthEllipse, int nHeightEllipse);

    public static void RoundControl(Control control, int radio = 15)
    {
        control.Region = Region.FromHrgn(
            CreateRoundRectRgn(0, 0, control.Width, control.Height, radio, radio)
        );
    }
}