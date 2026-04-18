using SportsStore.Models.Entities;

namespace SportsStore.Models.ViewModels
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal Shipping { get; set; } = 10.00m;
        public decimal Tax { get; set; }
        public decimal GrandTotal { get; set; }
    }
}
