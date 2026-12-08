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

    public static void CreatePillSelection(Panel container, Dictionary<string, bool?> options, EventHandler ev)
    {
        container.Controls.Clear();

        if (options.Count == 0) return;

        int index = 0;
        int height = container.Height;
        var items = options.ToList();

        var lblPrev = new Label
        {
            Text = "<",
            AutoSize = false,
            Width = 30,
            Height = height,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0),
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };

        var lblCenter = new Label
        {
            Text = items[0].Key,
            Tag = items[0].Value,
            AutoSize = false,
            Width = 85,
            Height = height,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0),
            Cursor = Cursors.Hand,
            ForeColor = Color.FromArgb(0, 103, 192),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };

        var lblNext = new Label
        {
            Text = ">",
            AutoSize = false,
            Width = 30,
            Height = height,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0),
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };

        void ChangeOption(int paso, EventArgs e)
        {
            index = (index + paso + items.Count) % items.Count;
            lblCenter.Text = items[index].Key;
            lblCenter.Tag = items[index].Value;
            ev?.Invoke(lblCenter, e);
        }

        lblPrev.Click += (s, e) => ChangeOption(-1, e);
        lblNext.Click += (s, e) => ChangeOption(+1, e);
        lblCenter.Click += (s, e) => ChangeOption(+1, e);

        container.Controls.Add(lblPrev);
        container.Controls.Add(lblCenter);
        container.Controls.Add(lblNext);

        container.BackColor = Color.FromArgb(232, 234, 237);

        RoundControl(container, container.Height);
    }
}