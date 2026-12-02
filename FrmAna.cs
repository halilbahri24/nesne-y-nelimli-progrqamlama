using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class FrmAna : Form
    {
        private Label lblOzet;

        public FrmAna()
        {
            InitializeComponent();
            Text = "Kütüphane Otomasyonu";
            Width = 420; Height = 380;
            StartPosition = FormStartPosition.CenterScreen;

            lblOzet = new Label { Left = 30, Top = 20, Width = 340, Height = 60, Font = new System.Drawing.Font("Segoe UI", 10) };
            Controls.Add(lblOzet);

            UI.Dugme(this, "Kitap İşlemleri", 100, 100, (s, e) => new FrmKitap().ShowDialog(), 200);
            UI.Dugme(this, "Üye İşlemleri", 100, 150, (s, e) => new FrmUye().ShowDialog(), 200);
            UI.Dugme(this, "Ödünç İşlemleri", 100, 200, (s, e) => new FrmOdunc().ShowDialog(), 200);
            UI.Dugme(this, "Raporlar", 100, 250, (s, e) => new FrmRapor().ShowDialog(), 200);

            Activated += (s, e) => Ozet();
            Ozet();
        }

        private void Ozet()
        {
            int kitap = (int)Veritabani.Deger("SELECT COUNT(*) FROM Kitaplar");
            int uye = (int)Veritabani.Deger("SELECT COUNT(*) FROM Uyeler");
            int aktif = (int)Veritabani.Deger("SELECT COUNT(*) FROM Oduncler WHERE IadeTarihi IS NULL");
            lblOzet.Text = $"Toplam kitap çeşidi: {kitap}\nToplam üye: {uye}\nİade bekleyen ödünç: {aktif}";
        }
    }
}
