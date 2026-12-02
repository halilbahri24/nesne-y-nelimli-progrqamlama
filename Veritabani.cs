using System;
using System.Data;
using System.Data.SqlClient;

namespace KutuphaneOtomasyon
{
    // Veritabani islemlerini tek yerde toplayan yardimci sinif
    public static class Veritabani
    {
        private const string MasterBaglanti = "Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;";
        private const string Baglanti = "Server=(localdb)\\MSSQLLocalDB;Database=KutuphaneDB;Integrated Security=true;";

        // Program acilirken veritabani ve tablolar yoksa olusturur
        public static void Hazirla()
        {
            using (var con = new SqlConnection(MasterBaglanti))
            {
                con.Open();
                new SqlCommand("IF DB_ID('KutuphaneDB') IS NULL CREATE DATABASE KutuphaneDB", con).ExecuteNonQuery();
            }

            Calistir(@"
IF OBJECT_ID('Kitaplar') IS NULL
CREATE TABLE Kitaplar(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(150) NOT NULL,
    Yazar NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(60) NULL,
    Adet INT NOT NULL DEFAULT 1);

IF OBJECT_ID('Uyeler') IS NULL
CREATE TABLE Uyeler(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL);

IF OBJECT_ID('Oduncler') IS NULL
CREATE TABLE Oduncler(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    KitapId INT NOT NULL,
    UyeId INT NOT NULL,
    AlisTarihi DATETIME NOT NULL,
    SonTeslimTarihi DATETIME NOT NULL,
    IadeTarihi DATETIME NULL);");
        }

        public static SqlParameter P(string ad, object deger)
        {
            return new SqlParameter(ad, deger ?? DBNull.Value);
        }

        // INSERT / UPDATE / DELETE
        public static int Calistir(string sql, params SqlParameter[] prm)
        {
            using (var con = new SqlConnection(Baglanti))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(prm);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // SELECT -> DataTable
        public static DataTable Tablo(string sql, params SqlParameter[] prm)
        {
            using (var con = new SqlConnection(Baglanti))
            using (var da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddRange(prm);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Tek deger donen sorgular (COUNT gibi)
        public static object Deger(string sql, params SqlParameter[] prm)
        {
            using (var con = new SqlConnection(Baglanti))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(prm);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
