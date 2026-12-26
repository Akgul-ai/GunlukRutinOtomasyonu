using System.Collections.Generic;
using GunlukRutinOtomasyonu.Models;

namespace GunlukRutinOtomasyonu.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> TumunuGetir();
        void Ekle(T entity);
        void Guncelle(T entity);
        void Sil(int id);
    }
}