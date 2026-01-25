using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServisUygulamasi.Modeller
{
    public class OgrenciBilgileri
    {
        /* */
            public int ID { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string VeliAd { get; set; }
            public string VeliTel { get; set; }
            public string OgrenciTel { get; set; }
            public string Sinif { get; set; }
            public string Adres { get; set; }
            public string Okul {  get; set; }
            public decimal Fiyat { get; set; }
            public DateTime KayitTarihi { get; set; }

    }
}
