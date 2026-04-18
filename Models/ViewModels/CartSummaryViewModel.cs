using SportsStore.Models.Entities;

namespace SportsStore.Models.ViewModels
{
    public class CartSummaryViewModel
    {
        public List<CartItem> Items { get; set; } = [];
        public decimal Total { get; set; }
        public int Count { get; set; }
    }
}
