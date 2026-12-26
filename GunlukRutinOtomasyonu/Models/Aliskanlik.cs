using System;

namespace GunlukRutinOtomasyonu.Models
{
    public class Aliskanlik : BaseEntity
    {
        private string _baslik;

        public string Baslik
        {
            get => _baslik;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Alışkanlık başlığı boş bırakılamaz.");
                _baslik = value.Trim();
            }
        }

        public string Kategori { get; set; }
        public TimeSpan HedefSaat { get; set; }
        public bool AktifMi { get; set; } = true;
        public bool BugunTamamlandiMi { get; set; }
        public int Seri { get; set; } // Üst üste tamamlanan gün sayısı

        public override string OzetBilgiGetir()
        {
            return $"[{Kategori}] {Baslik} - Hedef: {HedefSaat:hh\\:mm}";
        }
    }
}
