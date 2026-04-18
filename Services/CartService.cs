using System.Text.Json;
using Microsoft.AspNetCore.Http;
using SportsStore.Models.Entities;
using SportsStore.Models.Data;

namespace SportsStore.Services
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _db;

        public CartService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext db)
        {
            _httpContextAccessor = httpContextAccessor;
            _db = db;
        }

        public List<CartItem> GetCart()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cartJson = session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson)) return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        public void AddItem(int productId, int quantity)
        {
            var cart = GetCart();
            var product = _db.Products.Find(productId);

            var item = cart.FirstOrDefault(i => i.ProductId == productId);
            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    ProductName = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            _httpContextAccessor.HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        public decimal GetTotal() => GetCart().Sum(i => i.Price * i.Quantity);
        public void RemoveItem(int productId)
        {
            var cart = GetCart();
            cart.RemoveAll(i => i.ProductId == productId);
            _httpContextAccessor.HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }
        public void ClearCart() => _httpContextAccessor.HttpContext.Session.Remove("Cart");
    }
}
