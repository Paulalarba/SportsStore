using Microsoft.AspNetCore.Mvc;
using SportsStore.Services;
using SportsStore.Models.ViewModels;

namespace SportsStore.Models.ViewComponents // FIXED: Matches folder structure
{
    // FIXED: Using Primary Constructor (C# 12)
    public class CartSummaryViewComponent(ICartService cartService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = cartService.GetCart();

            // FIXED: Using the strong ViewModel instead of dynamic
            var model = new CartSummaryViewModel
            {
                Items = items,
                Total = cartService.GetTotal(),
                Count = items.Count
            };

            return View(model);
        }
    }
}
