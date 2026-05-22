namespace SmartShop.Domain.Entities.Orders
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;

        public Order Order { get; set; } = null!;
        public Products.Product Product { get; set; } = null!;
    }
}
