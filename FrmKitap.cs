using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class FrmKitap : Form
    {
        private TextBox txtAd, txtYazar, txtKategori, txtAdet, txtAra;
        private DataGridView dgv;
        private int secilenId = 0;

        public FrmKitap()
        {
            InitializeComponent();
            Text = "Kitap İşlemleri";
            Width = 900; Height = 550;
            StartPosition = FormStartPosition.CenterScreen;

            txtAd = UI.Alan(this, "Kitap Adı", 20, 20);
            txtYazar = UI.Alan(this, "Yazar", 20, 55);
            txtKategori = UI.Alan(this, "Kategori", 20, 90);
            txtAdet = UI.Alan(this, "Adet", 20, 125, 60);

            UI.Dugme(this, "Ekle", 300, 20, Ekle);
            UI.Dugme(this, "Güncelle", 300, 55, Guncelle);
            UI.Dugme(this, "Sil", 300, 90, Sil);
            UI.Dugme(this, "Temizle", 300, 125, (s, e) => Temizle());

            txtAra = UI.Alan(this, "Ara", 450, 20, 200);
            txtAra.TextChanged += (s, e) => Listele();

            dgv = UI.Grid(this, 20, 170, 840, 330);
            dgv.CellClick += Dgv_CellClick;

            Listele();
        }

        private void Listele()
        {
            dgv.DataSource = Kitap.Ara(txtAra.Text.Trim());
        }

        private void Temizle()
        {
            secilenId = 0;
            txtAd.Clear(); txtYazar.Clear(); txtKategori.Clear(); txtAdet.Clear();
        }

        private bool Oku(out Kitap kitap)
        {
            kitap = null;
            int adet;
            if (txtAd.Text.Trim() == "" || txtYazar.Text.Trim() == "")
            {
                MessageBox.Show("Kitap adı ve yazar boş olamaz."); return false;
            }
            if (!int.TryParse(txtAdet.Text, out adet) || adet < 0)
            {
                MessageBox.Show("Adet geçerli bir sayı olmalı."); return false;
            }
            kitap = new Kitap(secilenId, txtAd.Text.Trim(), txtYazar.Text.Trim(), txtKategori.Text.Trim(), adet);
            return true;
        }

        private void Ekle(object s, EventArgs e)
        {
            Kitap k;
            if (!Oku(out k)) return;
            k.Ekle();
            Temizle(); Listele();
        }

        private void Guncelle(object s, EventArgs e)
        {
            if (secilenId == 0) { MessageBox.Show("Önce listeden bir kitap seçin."); return; }
            Kitap k;
            if (!Oku(out k)) return;
            k.Guncelle();
            Temizle(); Listele();
        }

        private void Sil(object s, EventArgs e)
        {
            if (secilenId == 0) { MessageBox.Show("Önce listeden bir kitap seçin."); return; }
            if (MessageBox.Show("Kitap silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            if (!Kitap.Sil(secilenId))
                MessageBox.Show("Bu kitabın ödünç kaydı var, silinemez.");
            Temizle(); Listele();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgv.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(r.Cells["Id"].Value);
            txtAd.Text = r.Cells["Ad"].Value.ToString();
            txtYazar.Text = r.Cells["Yazar"].Value.ToString();
            txtKategori.Text = r.Cells["Kategori"].Value.ToString();
            txtAdet.Text = r.Cells["Adet"].Value.ToString();
        }
    }
}
