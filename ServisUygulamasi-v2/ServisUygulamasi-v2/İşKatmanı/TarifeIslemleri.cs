using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServisUygulamasi.Data;
using ServisUygulamasi.Modeller;

namespace ServisUygulamasi.İşKatmanı
{
    public class TarifeIslemleri
    {
        private readonly List<Tarife> tarifeler;
        private readonly decimal kmBasiUcret;

        public TarifeIslemleri()
        {
            try
            {
                var repo = new TarifeRepo();
                var data = repo.TarifeleriGetir();
                tarifeler = data.Tarifeler;
                kmBasiUcret = data.KmBasiUcret;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tarife bilgileri alınırken bir hata oluştu: " + ex.Message,
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
        public decimal HesaplaAylikUcret(double mesafe)
        {
            decimal sonuc;

            if (mesafe > 25) 
            {
                var sonTarife = tarifeler.Last();
                decimal ekstraKm = (decimal)(mesafe - 25);
                sonuc = sonTarife.AylikUcret + (ekstraKm * kmBasiUcret);
            }
            else
            {
                var tarife = tarifeler.FirstOrDefault(t => mesafe >= t.MinKm && mesafe <= t.MaxKm);
                if (tarife == null) return -1;
                sonuc = tarife.AylikUcret;
            }
            return sonuc;
        }
        public decimal HesaplaYillikUcret(double mesafe)
        {
            decimal sonuc;

            if (mesafe > 25) 
            {
                int YillikEgitimSüreci = 10; /* Ay Olarak */
                var sonTarife = tarifeler.Last();
                decimal ekstraKm = (decimal)(mesafe - 25);
                sonuc = sonTarife.YillikUcret + (ekstraKm * kmBasiUcret * YillikEgitimSüreci);
            }
            else
            {
                var tarife = tarifeler.FirstOrDefault(t => mesafe >= t.MinKm && mesafe <= t.MaxKm);
                if (tarife == null) return -1;
                sonuc = tarife.YillikUcret;
            }
            return sonuc;
        }
    }
}
