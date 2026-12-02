using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class FrmUye : Form
    {
        private TextBox txtAd, txtTel, txtEmail, txtAra;
        private DataGridView dgv;
        private int secilenId = 0;

        public FrmUye()
        {
            InitializeComponent();
            Text = "Üye İşlemleri";
            Width = 900; Height = 520;
            StartPosition = FormStartPosition.CenterScreen;

            txtAd = UI.Alan(this, "Ad Soyad", 20, 20);
            txtTel = UI.Alan(this, "Telefon", 20, 55);
            txtEmail = UI.Alan(this, "E-posta", 20, 90);

            UI.Dugme(this, "Kayıt Ekle", 300, 20, Ekle);
            UI.Dugme(this, "Güncelle", 300, 55, Guncelle);
            UI.Dugme(this, "Sil", 300, 90, Sil);
            UI.Dugme(this, "Temizle", 410, 20, (s, e) => Temizle());

            txtAra = UI.Alan(this, "Ara", 540, 20, 200);
            txtAra.TextChanged += (s, e) => Listele();

            dgv = UI.Grid(this, 20, 140, 840, 330);
            dgv.CellClick += Dgv_CellClick;

            Listele();
        }

        private void Listele()
        {
            dgv.DataSource = Uye.Ara(txtAra.Text.Trim());
        }

        private void Temizle()
        {
            secilenId = 0;
            txtAd.Clear(); txtTel.Clear(); txtEmail.Clear();
        }

        private void Ekle(object s, EventArgs e)
        {
            if (txtAd.Text.Trim() == "") { MessageBox.Show("Ad soyad boş olamaz."); return; }
            new Uye(0, txtAd.Text.Trim(), txtTel.Text.Trim(), txtEmail.Text.Trim()).Ekle();
            Temizle(); Listele();
        }

        private void Guncelle(object s, EventArgs e)
        {
            if (secilenId == 0) { MessageBox.Show("Önce listeden bir üye seçin."); return; }
            new Uye(secilenId, txtAd.Text.Trim(), txtTel.Text.Trim(), txtEmail.Text.Trim()).Guncelle();
            Temizle(); Listele();
        }

        private void Sil(object s, EventArgs e)
        {
            if (secilenId == 0) { MessageBox.Show("Önce listeden bir üye seçin."); return; }
            if (MessageBox.Show("Üye silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            if (!Uye.Sil(secilenId))
                MessageBox.Show("Üyenin iade etmediği kitap var, silinemez.");
            Temizle(); Listele();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgv.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(r.Cells["Id"].Value);
            txtAd.Text = r.Cells["AdSoyad"].Value.ToString();
            txtTel.Text = r.Cells["Telefon"].Value.ToString();
            txtEmail.Text = r.Cells["Email"].Value.ToString();
        }
    }
}
