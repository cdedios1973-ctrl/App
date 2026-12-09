using System.Runtime.InteropServices;

namespace ERP.Views.WinForms.UI.Helper;

public static class UIHelper
{

    private static readonly Font _pillFont = new("Segoe UI", 9.5F, FontStyle.Bold);
    private static readonly Color _pillTextColor = Color.FromArgb(0, 103, 192);
    private static readonly Color _pillBackColor = Color.FromArgb(232, 234, 237);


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
        int height = container.Height - 2;
        var items = options.ToList();
        //var margin = new Padding(0);

        var lblPrev = CreateLabel("<", 30);
        var lblNext = CreateLabel(">", 30);
        var lblCenter = CreateLabel(items[0].Key, (container.Width - 66));
        lblCenter.Tag = items[0].Value;
        lblCenter.ForeColor = _pillTextColor;

        Label CreateLabel(string text, int width)
        {
            var label = new Label
            {
                Text = text,
                AutoSize = false,
                Width = width,
                Height = height,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Margin = Padding.Empty,
                Font = _pillFont
            };
            return label;
        }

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