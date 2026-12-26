using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using GunlukRutinOtomasyonu.Interfaces;
using GunlukRutinOtomasyonu.Models;

namespace GunlukRutinOtomasyonu.Repositories
{
    public class AliskanlikRepository : IRepository<Aliskanlik>
    {
        private readonly string _connectionString;

        public AliskanlikRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["RutinTakipBaglanti"].ConnectionString;
        }

        // LİSTELE (Read) - Bugünün tamamlanma durumuyla birlikte List<Aliskanlik> döndürür
        public List<Aliskanlik> TumunuGetir()
        {
            List<Aliskanlik> liste = new List<Aliskanlik>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                        SELECT 
                            a.AliskanlikID,
                            a.Baslik,
                            a.Kategori,
                            a.HedefSaat,
                            a.AktifMi,
                            ISNULL(g.TamamlandiMi, 0) AS BugunTamamlandiMi
                        FROM Aliskanliklar a
                        LEFT JOIN GunlukKayitlar g 
                            ON a.AliskanlikID = g.AliskanlikID 
                            AND g.Tarih = CAST(GETDATE() AS DATE)
                        WHERE a.AktifMi = 1
                        ORDER BY a.HedefSaat ASC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            liste.Add(new Aliskanlik
                            {
                                Id = Convert.ToInt32(dr["AliskanlikID"]),
                                Baslik = dr["Baslik"].ToString(),
                                Kategori = dr["Kategori"].ToString(),
                                HedefSaat = (TimeSpan)dr["HedefSaat"],
                                AktifMi = Convert.ToBoolean(dr["AktifMi"]),
                                BugunTamamlandiMi = Convert.ToBoolean(dr["BugunTamamlandiMi"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Alışkanlıklar listelenirken veritabanı hatası oluştu: " + ex.Message);
            }

            return liste;
        }

        // EKLE (Create)
        public void Ekle(Aliskanlik entity)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "INSERT INTO Aliskanliklar (Baslik, Kategori, HedefSaat) VALUES (@Baslik, @Kategori, @HedefSaat)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Baslik", entity.Baslik);
                    cmd.Parameters.AddWithValue("@Kategori", entity.Kategori);
                    cmd.Parameters.AddWithValue("@HedefSaat", entity.HedefSaat);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Alışkanlık eklenirken hata oluştu: " + ex.Message);
            }
        }

        // GÜNCELLE (Update)
        public void Guncelle(Aliskanlik entity)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE Aliskanliklar SET Baslik = @Baslik, Kategori = @Kategori, HedefSaat = @HedefSaat WHERE AliskanlikID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", entity.Id);
                    cmd.Parameters.AddWithValue("@Baslik", entity.Baslik);
                    cmd.Parameters.AddWithValue("@Kategori", entity.Kategori);
                    cmd.Parameters.AddWithValue("@HedefSaat", entity.HedefSaat);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Alışkanlık güncellenirken hata oluştu: " + ex.Message);
            }
        }

        // SİL (Delete - Soft Delete)
        public void Sil(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE Aliskanliklar SET AktifMi = 0 WHERE AliskanlikID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Alışkanlık silinirken hata oluştu: " + ex.Message);
            }
        }

        // BUGÜN TAMAMLANDI İŞARETLE (İlişkili Tablo İşlemi)
        public void BugunTamamlandiIsaretle(int aliskanlikId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                        IF EXISTS (SELECT 1 FROM GunlukKayitlar WHERE AliskanlikID = @ID AND Tarih = CAST(GETDATE() AS DATE))
                            UPDATE GunlukKayitlar SET TamamlandiMi = 1 WHERE AliskanlikID = @ID AND Tarih = CAST(GETDATE() AS DATE)
                        ELSE
                            INSERT INTO GunlukKayitlar (AliskanlikID, Tarih, TamamlandiMi) VALUES (@ID, CAST(GETDATE() AS DATE), 1)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", aliskanlikId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Tamamlama durumu kaydedilirken hata oluştu: " + ex.Message);
            }
        }
    }
}