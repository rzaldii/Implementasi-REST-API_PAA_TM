namespace PAA_TM1.Models
{
    public class Event
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public DateTime date { get; set; }
        public string location { get; set; }
        public int created_by { get; set; }

        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}