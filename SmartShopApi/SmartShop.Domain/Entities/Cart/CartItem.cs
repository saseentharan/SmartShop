namespace SmartShop.Domain.Entities.Cart
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public Cart Cart { get; set; } = null!;
        public Products.Product Product { get; set; } = null!;
    }
}
