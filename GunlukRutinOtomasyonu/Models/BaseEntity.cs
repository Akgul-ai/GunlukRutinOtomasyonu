using System;

namespace GunlukRutinOtomasyonu.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Polimorfizm (Çok biçimlilik) için soyut metot
        public abstract string OzetBilgiGetir();
    }
}