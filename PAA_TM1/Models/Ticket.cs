namespace PAA_TM1.Models
{
    public class Ticket
    {
        public int id { get; set; }
        public int event_id { get; set; }
        public string name { get; set; }
        public decimal price { get; set; }
        public int quota { get; set; }

        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}