using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ServisUygulamasi.Modeller
{
    internal class Tarife
    {
        [JsonProperty("MinKm")]
        public double MinKm { get; set; }

        [JsonProperty("MaxKm")]
        public double? MaxKm { get; set; }

        [JsonProperty("AylikUcret")]
        public decimal AylikUcret { get; set; }

        [JsonProperty("YillikUcret")]
        public decimal YillikUcret { get; set; }
    }
}
