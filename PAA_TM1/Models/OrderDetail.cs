namespace PAA_TM1.Models
{
    public class OrderDetail
    {
        public int id { get; set; }
        public int order_id { get; set; }
        public int ticket_id { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }

        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}