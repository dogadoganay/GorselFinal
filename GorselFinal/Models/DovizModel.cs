using Newtonsoft.Json;

namespace GorselFinal.Models
{
    public class DovizVerisi
    {
        public string Isim { get; set; }

        [JsonProperty("Alış")]
        public string Alis { get; set; }

        [JsonProperty("Satış")]
        public string Satis { get; set; }

        [JsonProperty("Değişim")]
        public string Degisim { get; set; }

        // Değişim içinde "-" varsa aşağı ok, yoksa yukarı ok
        public string Yon => Degisim?.Contains("-") == true ? "▼" : "▲";
        public Color YonRenk => Degisim?.Contains("-") == true ? Colors.Red : Colors.Green;
    }
}