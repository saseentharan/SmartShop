namespace SmartShop.Application.DTOs.Admin
{
    public class RevenueByDateDto
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }
}
