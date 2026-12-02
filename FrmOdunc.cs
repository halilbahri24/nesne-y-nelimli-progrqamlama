using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class FrmOdunc : Form
    {
        private ComboBox cmbKitap, cmbUye;
        private NumericUpDown numGun;
        private DataGridView dgv;

        public FrmOdunc()
        {
            InitializeComponent();
            Text = "Ödünç İşlemleri";
            Width = 900; Height = 520;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Kitap", Left = 20, Top = 23, Width = 60 });
            cmbKitap = new ComboBox { Left = 85, Top = 20, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(cmbKitap);

            Controls.Add(new Label { Text = "Üye", Left = 20, Top = 58, Width = 60 });
            cmbUye = new ComboBox { Left = 85, Top = 55, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(cmbUye);

            Controls.Add(new Label { Text = "Gün", Left = 20, Top = 93, Width = 60 });
            numGun = new NumericUpDown { Left = 85, Top = 90, Width = 60, Minimum = 1, Maximum = 60, Value = 15 };
            Controls.Add(numGun);

            UI.Dugme(this, "Ödünç Ver", 380, 20, OduncVer, 130);
            UI.Dugme(this, "İade Al (seçili)", 380, 55, IadeAl, 130);

            dgv = UI.Grid(this, 20, 140, 840, 330);

            Yukle();
        }

        private void Yukle()
        {
            cmbKitap.DataSource = Veritabani.Tablo("SELECT Id, Ad + ' (' + CAST(Adet AS NVARCHAR) + ' adet)' AS Ad FROM Kitaplar WHERE Adet>0 ORDER BY Ad");
            cmbKitap.DisplayMember = "Ad"; cmbKitap.ValueMember = "Id";

            cmbUye.DataSource = Veritabani.Tablo("SELECT Id, AdSoyad FROM Uyeler ORDER BY AdSoyad");
            cmbUye.DisplayMember = "AdSoyad"; cmbUye.ValueMember = "Id";

            dgv.DataSource = Odunc.AktifOduncler();
        }

        private void OduncVer(object s, EventArgs e)
        {
            if (cmbKitap.SelectedValue == null || cmbUye.SelectedValue == null)
            {
                MessageBox.Show("Kitap ve üye seçmelisiniz."); return;
            }

            var odunc = new Odunc((int)cmbKitap.SelectedValue, (int)cmbUye.SelectedValue, (int)numGun.Value);
            if (!odunc.OduncVer())
                MessageBox.Show("Bu kitap stokta yok.");
            Yukle();
        }

        private void IadeAl(object s, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Listeden bir kayıt seçin."); return; }
            Odunc.IadeAl(Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value));
            MessageBox.Show("Kitap iade alındı.");
            Yukle();
        }
    }
}
