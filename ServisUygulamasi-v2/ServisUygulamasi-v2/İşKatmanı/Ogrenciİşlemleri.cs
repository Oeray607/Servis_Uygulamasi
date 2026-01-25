using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ServisUygulamasi.Data;
using ServisUygulamasi.Modeller;
using System.Text.Json;

namespace ServisUygulamasi.İşKatmanı
{
    public class Ogrenciİşlemleri
    {
        private readonly OgrenciRepo _repo;

        public Ogrenciİşlemleri()
        {
            _repo = new OgrenciRepo(); 
        }
        public void OgrenciEkle(OgrenciBilgileri ogrenci)
        {
            /* var mevcutOgrenciler = _repo.OgrencileriGetir();
                ogrenci.ID = mevcutOgrenciler.Any() ? mevcutOgrenciler.Max(o => o.ID) + 1 : 1; */

            try
            {
                _repo.OgrenciEkle(ogrenci);
            }
            catch (Exception)
            {
                MessageBox.Show("Öğrenci eklenirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public List<OgrenciBilgileri> OgrencileriGetir()
        {
            try
            {
                return _repo.OgrencileriGetir();
            }
            catch (Exception)
            {
                MessageBox.Show("Öğrenciler getirilirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return new List<OgrenciBilgileri>();
            }
        }
        public void OgrenciSil(int id)
        {
            try
            {
                _repo.OgrenciSil(id);
            }
            catch (Exception)
            {
                MessageBox.Show("Öğrenci silinirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public void OgrenciGuncelle(OgrenciBilgileri ogrenci)
        {
            try
            {
                _repo.OgrenciGuncelle(ogrenci);
            }
            catch (Exception)
            {
                MessageBox.Show("Öğrenci güncellenirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public void TumOgrencileriTemizle()
        {

            try
            {
                _repo.TumOgrencileriTemizle();
            }
            catch (Exception)
            {
                MessageBox.Show("Tüm öğrenciler temizlenirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

