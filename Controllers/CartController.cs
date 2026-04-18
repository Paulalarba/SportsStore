using Microsoft.AspNetCore.Mvc;
using SportsStore.Models.ViewModels;
using SportsStore.Services;

namespace SportsStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            var items = _cartService.GetCart();
            decimal subtotal = _cartService.GetTotal();
            decimal shipping = 10.00m;
            decimal tax = subtotal * 0.07m; // 7% Tax

            var model = new CartViewModel
            {
                Items = items,
                Subtotal = subtotal,
                Shipping = shipping,
                Tax = tax,
                GrandTotal = subtotal + shipping + tax
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Add(int productId, int quantity, string returnUrl = null)
        {
            _cartService.AddItem(productId, quantity);

            // If a returnUrl is provided (like /Checkout/Index), go there.
            // Otherwise, go back to the Home page.
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        public IActionResult Remove(int productId)
        {
            _cartService.RemoveItem(productId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            if (quantity <= 0)
            {
                _cartService.RemoveItem(productId);
            }
            else
            {
                _cartService.RemoveItem(productId);
                _cartService.AddItem(productId, quantity);
            }
            return RedirectToAction("Index");
        }
    }
}
