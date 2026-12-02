using System;
using System.Data;
using static KutuphaneOtomasyon.Veritabani;

namespace KutuphaneOtomasyon
{
    public class Kitap
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string Kategori { get; set; }
        public int Adet { get; set; }

        public Kitap() { }

        // Constructor
        public Kitap(int id, string ad, string yazar, string kategori, int adet)
        {
            Id = id; Ad = ad; Yazar = yazar; Kategori = kategori; Adet = adet;
        }

        public void Ekle()
        {
            Calistir("INSERT INTO Kitaplar(Ad,Yazar,Kategori,Adet) VALUES(@a,@y,@k,@s)",
                P("@a", Ad), P("@y", Yazar), P("@k", Kategori), P("@s", Adet));
        }

        public void Guncelle()
        {
            Calistir("UPDATE Kitaplar SET Ad=@a,Yazar=@y,Kategori=@k,Adet=@s WHERE Id=@i",
                P("@a", Ad), P("@y", Yazar), P("@k", Kategori), P("@s", Adet), P("@i", Id));
        }

        // Odunc kaydi olan kitap silinmez
        public static bool Sil(int id)
        {
            int kayit = (int)Deger("SELECT COUNT(*) FROM Oduncler WHERE KitapId=@i", P("@i", id));
            if (kayit > 0) return false;
            Calistir("DELETE FROM Kitaplar WHERE Id=@i", P("@i", id));
            return true;
        }

        public static DataTable Ara(string metin)
        {
            return Tablo(@"SELECT Id, Ad, Yazar, Kategori, Adet FROM Kitaplar
                           WHERE Ad LIKE @m OR Yazar LIKE @m OR Kategori LIKE @m ORDER BY Ad",
                         P("@m", "%" + metin + "%"));
        }
    }

    public class Uye
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        public Uye() { }

        public Uye(int id, string adSoyad, string telefon, string email)
        {
            Id = id; AdSoyad = adSoyad; Telefon = telefon; Email = email;
        }

        public void Ekle()
        {
            Calistir("INSERT INTO Uyeler(AdSoyad,Telefon,Email) VALUES(@a,@t,@e)",
                P("@a", AdSoyad), P("@t", Telefon), P("@e", Email));
        }

        public void Guncelle()
        {
            Calistir("UPDATE Uyeler SET AdSoyad=@a,Telefon=@t,Email=@e WHERE Id=@i",
                P("@a", AdSoyad), P("@t", Telefon), P("@e", Email), P("@i", Id));
        }

        // Iade edilmemis kitabi olan uye silinmez
        public static bool Sil(int id)
        {
            int aktif = (int)Deger("SELECT COUNT(*) FROM Oduncler WHERE UyeId=@i AND IadeTarihi IS NULL", P("@i", id));
            if (aktif > 0) return false;
            Calistir("DELETE FROM Oduncler WHERE UyeId=@i", P("@i", id));
            Calistir("DELETE FROM Uyeler WHERE Id=@i", P("@i", id));
            return true;
        }

        public static DataTable Ara(string metin)
        {
            return Tablo(@"SELECT Id, AdSoyad, Telefon, Email FROM Uyeler
                           WHERE AdSoyad LIKE @m OR Telefon LIKE @m OR Email LIKE @m ORDER BY AdSoyad",
                         P("@m", "%" + metin + "%"));
        }
    }

    public class Odunc
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public int UyeId { get; set; }
        public DateTime AlisTarihi { get; set; }
        public DateTime SonTeslimTarihi { get; set; }

        public Odunc() { }

        // Constructor: kac gun sureyle verilecegini alir
        public Odunc(int kitapId, int uyeId, int gun)
        {
            KitapId = kitapId;
            UyeId = uyeId;
            AlisTarihi = DateTime.Now;
            SonTeslimTarihi = DateTime.Now.AddDays(gun);
        }

        // Stokta varsa odunc verir ve stogu 1 azaltir
        public bool OduncVer()
        {
            int stok = (int)Deger("SELECT Adet FROM Kitaplar WHERE Id=@k", P("@k", KitapId));
            if (stok <= 0) return false;

            Calistir("INSERT INTO Oduncler(KitapId,UyeId,AlisTarihi,SonTeslimTarihi) VALUES(@k,@u,@a,@s)",
                P("@k", KitapId), P("@u", UyeId), P("@a", AlisTarihi), P("@s", SonTeslimTarihi));
            Calistir("UPDATE Kitaplar SET Adet=Adet-1 WHERE Id=@k", P("@k", KitapId));
            return true;
        }

        // Iade alir ve stogu 1 artirir
        public static void IadeAl(int oduncId)
        {
            int kitapId = (int)Deger("SELECT KitapId FROM Oduncler WHERE Id=@i", P("@i", oduncId));
            Calistir("UPDATE Oduncler SET IadeTarihi=GETDATE() WHERE Id=@i", P("@i", oduncId));
            Calistir("UPDATE Kitaplar SET Adet=Adet+1 WHERE Id=@k", P("@k", kitapId));
        }

        public static DataTable AktifOduncler()
        {
            return Tablo(@"SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye, o.AlisTarihi, o.SonTeslimTarihi
                           FROM Oduncler o
                           JOIN Kitaplar k ON k.Id=o.KitapId
                           JOIN Uyeler u ON u.Id=o.UyeId
                           WHERE o.IadeTarihi IS NULL ORDER BY o.AlisTarihi DESC");
        }
    }
}
