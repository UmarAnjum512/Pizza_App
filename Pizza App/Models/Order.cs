namespace Pizza_App.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int UserId { get; set; }
        public Users User { get; set; }

        public int Quantity { get; set; }

        public string Address { get; set; }
        public string Phone { get; set; }

        public string Status { get; set; } = "Pending";  // Pending / Approved / Declined

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalPrice { get; set; }
    }


}
