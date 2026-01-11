namespace GorselFinal.Models
{
    public class HaberModel
    {
        public string title { get; set; }
        public string pubDate { get; set; }
        public string link { get; set; }
        public string guid { get; set; }
        public string author { get; set; }
        public string thumbnail { get; set; }
        public string description { get; set; }
        public string content { get; set; }
    }

    public class RssResult
    {
        public List<HaberModel> items { get; set; }
    }
}