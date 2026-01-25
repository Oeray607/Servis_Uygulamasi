using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ServisUygulamasi.Modeller;

namespace ServisUygulamasi.Data
{
    internal class TarifeRepo
    {
        private readonly string dosyaYolu;

        public TarifeRepo()
        {

            dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "tarifeler.json");
        }

        public (List<Tarife> Tarifeler, decimal KmBasiUcret) TarifeleriGetir()
        {
            if (!File.Exists(dosyaYolu))
                throw new FileNotFoundException("Tarife dosyası bulunamadı!", dosyaYolu);

            string json = File.ReadAllText(dosyaYolu);

            var root = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var tarifeler = JsonSerializer.Deserialize<List<Tarife>>(
                root["Tarifeler"].GetRawText(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var kmBasiUcret = root.ContainsKey("25KmUzeriKmBasi")
                ? root["25KmUzeriKmBasi"].GetDecimal()
                : 0m;

            return (tarifeler ?? new List<Tarife>(), kmBasiUcret);
        }
    }
}

