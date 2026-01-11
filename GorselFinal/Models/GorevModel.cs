namespace GorselFinal.Models
{
    public class GorevModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Baslik { get; set; }
        public string Detay { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
        public TimeSpan Saat { get; set; } = DateTime.Now.TimeOfDay;
        public bool Tamamlandi { get; set; } = false;
    }
}
