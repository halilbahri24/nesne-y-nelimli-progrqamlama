using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    // Formlardaki kontrolleri kodla olusturmak icin kucuk yardimci sinif
    public static class UI
    {
        public static TextBox Alan(Control kap, string etiket, int x, int y, int w = 160)
        {
            kap.Controls.Add(new Label { Text = etiket, Left = x, Top = y + 3, Width = 75 });
            var t = new TextBox { Left = x + 80, Top = y, Width = w };
            kap.Controls.Add(t);
            return t;
        }

        public static Button Dugme(Control kap, string yazi, int x, int y, EventHandler olay, int w = 100)
        {
            var b = new Button { Text = yazi, Left = x, Top = y, Width = w, Height = 28 };
            b.Click += olay;
            kap.Controls.Add(b);
            return b;
        }

        public static DataGridView Grid(Control kap, int x, int y, int w, int h)
        {
            var g = new DataGridView
            {
                Left = x, Top = y, Width = w, Height = h,
                ReadOnly = true,
                AllowUserToAddRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            kap.Controls.Add(g);
            return g;
        }
    }
}
