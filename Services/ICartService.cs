using SportsStore.Models.Entities;

namespace SportsStore.Services
{
    public interface ICartService
    {
        void AddItem(int productId, int quantity);
        void RemoveItem(int productId);
        List<CartItem> GetCart();
        decimal GetTotal();
        void ClearCart();
    }
}
