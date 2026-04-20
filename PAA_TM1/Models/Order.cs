namespace PAA_TM1.Models
{
    public class Order
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public decimal total_price { get; set; }
        public string status { get; set; }

        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}