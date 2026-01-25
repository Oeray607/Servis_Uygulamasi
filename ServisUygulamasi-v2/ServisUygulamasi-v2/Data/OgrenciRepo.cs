using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ServisUygulamasi.Modeller;

namespace ServisUygulamasi.Data
{
    internal class OgrenciRepo
    {
        private readonly string dosyaYolu;
        public OgrenciRepo()
        {
            try
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var dataKlasoru = Path.Combine(appData, "ServisUygulamasi", "Data");

                Directory.CreateDirectory(dataKlasoru);
                dosyaYolu = Path.Combine(dataKlasoru, "ogrenciler.json");

                if (!File.Exists(dosyaYolu))
                {
                    File.WriteAllText(dosyaYolu, "[]");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<OgrenciBilgileri> OgrencileriGetir()
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                    return new List<OgrenciBilgileri>();

                string json = File.ReadAllText(dosyaYolu);

                return JsonSerializer.Deserialize<List<OgrenciBilgileri>>(json)
                       ?? new List<OgrenciBilgileri>();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void OgrenciEkle(OgrenciBilgileri ogrenci)
        {
            try { 
            var liste = OgrencileriGetir();

            ogrenci.ID = liste.Any() ? liste.Max(o => o.ID) + 1 : 1;
            liste.Add(ogrenci);
            DosyayaKaydet(liste);
            }
            catch (Exception) 
            {
                throw;
            }
        }
        public void OgrenciSil(int id)
        {
            var liste = OgrencileriGetir();
            var ogrenci = liste.FirstOrDefault(o => o.ID == id);
            if (ogrenci != null)
            {
                liste.Remove(ogrenci);
                DosyayaKaydet(liste);
            }
        }
        public void OgrenciGuncelle(OgrenciBilgileri ogrenci)
        {
            var liste = OgrencileriGetir();
            var mevcut = liste.FirstOrDefault(o => o.ID == ogrenci.ID);
            if (mevcut != null)
            {

                liste.Remove(mevcut);
                liste.Add(ogrenci);
                DosyayaKaydet(liste);
            }
        }
        public void TumOgrencileriTemizle()
        {
            DosyayaKaydet(new List<OgrenciBilgileri>());
        }
        private void DosyayaKaydet(List<OgrenciBilgileri> ogrenciler)
        {
            try
            {
                string json = JsonSerializer.Serialize(ogrenciler, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
