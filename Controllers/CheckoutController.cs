using Microsoft.AspNetCore.Mvc;
using SportsStore.Models.Data;
using SportsStore.Models.Entities;
using SportsStore.Models.ViewModels;
using SportsStore.Services;

namespace SportsStore.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ICartService _cartService;

        public CheckoutController(ApplicationDbContext db, ICartService cartService)
        {
            _db = db;
            _cartService = cartService;
        }

        // GET: /Checkout/Index
        public IActionResult Index()
        {
            // 1. Prevent users from accessing checkout if their cart is empty
            var cartItems = _cartService.GetCart();
            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty!";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: /Checkout/Confirm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(CheckoutViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            var cartItems = _cartService.GetCart();

            // Combine detailed form fields into the Order entity
            var order = new Order
            {
                CustomerName = $"{model.FirstName} {model.LastName}",
                Address = $"{model.AddressLine1}, {model.City}, {model.State} {model.ZipCode}",
                OrderDate = DateTime.Now,
                TotalAmount = _cartService.GetTotal(),
                OrderLines = cartItems.Select(i => new OrderLine
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            _cartService.ClearCart();

            return View("Success");
        }

    }
}
