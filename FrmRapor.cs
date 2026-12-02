using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class FrmRapor : Form
    {
        private ComboBox cmbRapor;
        private TextBox txtAra;
        private DateTimePicker dtBas, dtBit;
        private DataGridView dgv;

        public FrmRapor()
        {
            InitializeComponent();
            Text = "Raporlar";
            Width = 950; Height = 560;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Rapor", Left = 20, Top = 23, Width = 50 });
            cmbRapor = new ComboBox { Left = 75, Top = 20, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRapor.Items.AddRange(new object[]
            {
                "Tüm ödünç kayıtları",
                "İade edilmeyenler",
                "Geciken kitaplar",
                "En çok ödünç alınan kitaplar"
            });
            cmbRapor.SelectedIndex = 0;
            Controls.Add(cmbRapor);

            txtAra = UI.Alan(this, "Kitap/Üye", 350, 20, 150);

            // CheckBox'i isaretlenince tarih filtresi devreye girer
            Controls.Add(new Label { Text = "Başlangıç", Left = 20, Top = 63, Width = 60 });
            dtBas = new DateTimePicker { Left = 85, Top = 60, Width = 130, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            Controls.Add(dtBas);

            Controls.Add(new Label { Text = "Bitiş", Left = 240, Top = 63, Width = 40 });
            dtBit = new DateTimePicker { Left = 285, Top = 60, Width = 130, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            Controls.Add(dtBit);

            UI.Dugme(this, "Raporu Getir", 440, 58, (s, e) => Getir(), 120);

            dgv = UI.Grid(this, 20, 110, 890, 390);
            Getir();
        }

        private void Getir()
        {
            var prm = new List<SqlParameter>();
            string tarihFiltre = "";

            if (dtBas.Checked)
            {
                tarihFiltre += " AND o.AlisTarihi >= @bas";
                prm.Add(Veritabani.P("@bas", dtBas.Value.Date));
            }
            if (dtBit.Checked)
            {
                tarihFiltre += " AND o.AlisTarihi < @bit";
                prm.Add(Veritabani.P("@bit", dtBit.Value.Date.AddDays(1)));
            }

            string sql;
            if (cmbRapor.SelectedIndex == 3)
            {
                // En cok odunc alinan kitaplar (ilk 10)
                sql = @"SELECT TOP 10 k.Ad AS Kitap, k.Yazar, COUNT(*) AS OduncSayisi
                        FROM Oduncler o JOIN Kitaplar k ON k.Id=o.KitapId
                        WHERE 1=1 " + tarihFiltre + @"
                        GROUP BY k.Id, k.Ad, k.Yazar
                        ORDER BY COUNT(*) DESC";
            }
            else
            {
                sql = @"SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye, o.AlisTarihi, o.SonTeslimTarihi, o.IadeTarihi
                        FROM Oduncler o
                        JOIN Kitaplar k ON k.Id=o.KitapId
                        JOIN Uyeler u ON u.Id=o.UyeId
                        WHERE (k.Ad LIKE @m OR u.AdSoyad LIKE @m)" + tarihFiltre;
                prm.Add(Veritabani.P("@m", "%" + txtAra.Text.Trim() + "%"));

                if (cmbRapor.SelectedIndex == 1)
                    sql += " AND o.IadeTarihi IS NULL";
                else if (cmbRapor.SelectedIndex == 2)
                    sql += " AND o.IadeTarihi IS NULL AND o.SonTeslimTarihi < GETDATE()";

                sql += " ORDER BY o.AlisTarihi DESC";
            }

            dgv.DataSource = Veritabani.Tablo(sql, prm.ToArray());
        }
    }
}
