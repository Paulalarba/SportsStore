using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsStore.Models.Data;
using SportsStore.Models.ViewModels;
using SportsStore.Services;

namespace SportsStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ICartService _cartService;

        public HomeController(ApplicationDbContext db, ICartService cartService)
        {
            _db = db;
            _cartService = cartService;
        }

        public async Task<IActionResult> Index(int categoryId = 0, int page = 1)
        {
            int pageSize = 8;
            var query = _db.Products.AsQueryable();

            // 1. Filter products by CategoryId if one is selected
            if (categoryId != 0)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            var totalItems = await query.CountAsync();
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            // 2. Populate ViewBags for the Layout and View
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.CartCount = _cartService.GetCart().Count;

            // Store the current category ID to highlight the navbar link
            ViewBag.CurrentCategoryId = categoryId;

            // Dynamic title based on selected category
            ViewBag.CategoryName = categoryId == 0
                ? "Featured Collection"
                : _db.Categories.Find(categoryId)?.Name + " Collection";

            return View(new ProductListViewModel
            {
                Products = products,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                CategoryId = categoryId
            });
        }
    }
}
