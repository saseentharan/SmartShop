namespace SmartShop.Domain.Entities.Products
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public int SellerId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        public Category Category { get; set; } = null!;
        public Auth.User Seller { get; set; } = null!;
        public ICollection<Cart.CartItem> CartItems { get; set; } = new List<Cart.CartItem>();
        public ICollection<Orders.OrderItem> OrderItems { get; set; } = new List<Orders.OrderItem>();
    }
}
