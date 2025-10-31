namespace SQSWebAPIConsumer.Models
{
    public class Order
    {
        public Order()
        {
            Id = Guid.NewGuid();
        }
        public Guid Id { get; set; }
        public string OrderName { get; set; } = Guid.NewGuid().ToString();

        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public string ProductName { get; set; } = string.Empty;
    }
}