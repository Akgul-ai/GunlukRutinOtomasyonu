using System;

namespace GunlukRutinOtomasyonu.Models
{
    public class GunlukKayit : BaseEntity
    {
        public int AliskanlikID { get; set; }
        public DateTime Tarih { get; set; }
        public bool TamamlandiMi { get; set; }

        public override string OzetBilgiGetir()
        {
            return $"Kayıt #{Id} - Tarih: {Tarih:dd.MM.yyyy} - Durum: {(TamamlandiMi ? "Tamamlandı" : "Bekliyor")}";
        }
    }
}