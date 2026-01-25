using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using GMap.NET;
using Newtonsoft.Json;
using System.Diagnostics;
using GMap.NET.MapProviders;

namespace ServisUygulamasi.İşKatmanı
{
    internal class Konumİşlemleri
    {
        
        private const string GlobalUserAgent = "Proje_TakipApp/2.0 (eray@mail.com)";
        private static readonly HttpClient client = new HttpClient();

        public Konumİşlemleri()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

            if (!client.DefaultRequestHeaders.UserAgent.TryParseAdd(GlobalUserAgent))
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(GlobalUserAgent);
            }
        }

        public class NominatimResult
        {
            [JsonProperty("display_name")]
            public string DisplayName { get; set; }

            [JsonProperty("lat")]
            public string Lat { get; set; }

            [JsonProperty("lon")]
            public string Lon { get; set; }
        }
        public async Task<List<PointLatLng>> RotaNoktalariniAlAsync(PointLatLng baslangic, PointLatLng bitis)
        {
            try
            {
                string url = $"https://router.project-osrm.org/route/v1/driving/" +
                             $"{baslangic.Lng.ToString(CultureInfo.InvariantCulture)}," +
                             $"{baslangic.Lat.ToString(CultureInfo.InvariantCulture)};" +
                             $"{bitis.Lng.ToString(CultureInfo.InvariantCulture)}," +
                             $"{bitis.Lat.ToString(CultureInfo.InvariantCulture)}" +
                             $"?overview=full&geometries=geojson";

                string json = await client.GetStringAsync(url);
                dynamic data = JsonConvert.DeserializeObject(json);

                if (data.routes != null && data.routes.Count > 0)
                {
                    var coordinates = data.routes[0].geometry.coordinates;
                    var points = new List<PointLatLng>();
                    foreach (var coord in coordinates)
                    {
                        double lon = (double)coord[0];
                        double lat = (double)coord[1];
                        points.Add(new PointLatLng(lat, lon));
                    }
                    return points;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Rota bilgisi alınırken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return new List<PointLatLng>();
        }
        public PointLatLng GetCoordinates(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return new PointLatLng(0, 0);

            try
            {
                string encodedQuery = Uri.EscapeDataString(address);
                string url = "https://nominatim.openstreetmap.org/search" +
                             "?format=json&limit=1&countrycodes=tr" +
                             "&viewbox=28.4,41.3,29.4,40.8&bounded=1" +
                             $"&q={encodedQuery}";

                string json = Task.Run(() => client.GetStringAsync(url)).Result;

                var results = JsonConvert.DeserializeObject<List<NominatimResult>>(json);

                if (results != null && results.Count > 0 &&
                    double.TryParse(results[0].Lat, NumberStyles.Any, CultureInfo.InvariantCulture, out double lat) &&
                    double.TryParse(results[0].Lon, NumberStyles.Any, CultureInfo.InvariantCulture, out double lon))
                {
                    return new PointLatLng(lat, lon);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Adres konumu alınamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new PointLatLng(0, 0);
            }

            return new PointLatLng(0, 0);
        }
        public async Task<double> MesafeHesaplaAsync(PointLatLng baslangic, PointLatLng bitis)
        {
            try
            {
                string url = $"https://router.project-osrm.org/route/v1/driving/" +
                             $"{baslangic.Lng.ToString(CultureInfo.InvariantCulture)}," +
                             $"{baslangic.Lat.ToString(CultureInfo.InvariantCulture)};" +
                             $"{bitis.Lng.ToString(CultureInfo.InvariantCulture)}," +
                             $"{bitis.Lat.ToString(CultureInfo.InvariantCulture)}" +
                             $"?overview=false";

                string json = await client.GetStringAsync(url);
                dynamic data = JsonConvert.DeserializeObject(json);

                if (data.routes != null && data.routes.Count > 0)
                {
                    return (double)data.routes[0].distance / 1000.0;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Mesafe hesaplanırken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return 0;
        }
        public async Task<List<NominatimResult>> GetSuggestionsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<NominatimResult>();

            try
            {
                string encodedQuery = Uri.EscapeDataString(query);
                string url = "https://nominatim.openstreetmap.org/search" +
                             "?format=json&limit=1&countrycodes=tr" +
                             "&viewbox=28.4,41.3,29.4,40.8&bounded=1" +
                             $"&q={encodedQuery}";

                string response = await client.GetStringAsync(url);
                return JsonConvert.DeserializeObject<List<NominatimResult>>(response) ?? new List<NominatimResult>();

            }
            catch (Exception)
            {
                MessageBox.Show("Adres önerileri alınamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<NominatimResult>();
            }
        }
        public async Task<List<string>> GetAddressSuggestionsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<string>();

            try
            {
                string encodedQuery = Uri.EscapeDataString(query);
                string url = "https://nominatim.openstreetmap.org/search" +
                             "?format=json&limit=5&countrycodes=tr" +
                             "&viewbox=28.4,41.3,29.4,40.8&bounded=1" +
                             $"&q={encodedQuery}";

                string response = await client.GetStringAsync(url);

                var results = JsonConvert.DeserializeObject<List<NominatimResult>>(response);

                return results?
                    .Select(r => r.DisplayName)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .ToList()
                    ?? new List<string>();
            }
            catch (Exception)
            {
                MessageBox.Show("Adres önerileri alınamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<string>();
            }
        }
    }
}

