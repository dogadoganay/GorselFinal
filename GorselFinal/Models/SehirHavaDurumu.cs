namespace GorselFinal.Models
{
    public class SehirHavaDurumu
    {
        private string _name;
        public string Name
        {
            get => _name;
            // wttr.in için de Türkçe karakterleri temizlemek ve küçük harf yapmak en sağlıklısıdır
            set => _name = TurkceKarakterDuzenle(value);
        }

        // Yeni Modern Hava Durumu Kaynağı: Wttr.in
        // _0pq parametreleri: 0 (güncel durum), p (yağış), q (sessiz/temiz mod)
        public string Source => $"https://wttr.in/{Name}_0pq_lang=tr.png";

        private string TurkceKarakterDuzenle(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return metin;
            string sonuc = metin.ToLower(); // Küçük harfe çevirerek hataları önle
            return sonuc.Replace("ğ", "g").Replace("ü", "u").Replace("ş", "s")
                        .Replace("ı", "i").Replace("ö", "o").Replace("ç", "c");
        }
    }
}