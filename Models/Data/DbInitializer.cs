using SportsStore.Models.Data;
using SportsStore.Models.Entities;

namespace SportsStore.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Already seeded
            if (context.Categories.Any()) return;

            var footwear = new Category { Name = "Footwear" };
            var apparel = new Category { Name = "Apparel" };
            var accessories = new Category { Name = "Accessories" };

            context.Categories.AddRange(footwear, apparel, accessories);
            context.SaveChanges();

            var products = new List<Product>
            {
                new() { Name = "Ultraboost Running Shoes",  Description = "High-performance running shoes with responsive cushioning.", Price = 6500, CategoryId = footwear.Id,    ImageUrl = "/Images/Products/shoes1.png" },
                new() { Name = "Classic White Sneakers",    Description = "Minimalist everyday sneakers with clean design.",           Price = 4200, CategoryId = footwear.Id,    ImageUrl = "/Images/Products/shoes2.jpg" },
                new() { Name = "Black Training Shoes",      Description = "Durable shoes designed for gym and training.",              Price = 4800, CategoryId = footwear.Id,    ImageUrl = "/Images/Products/shoes3.jpg" },
                new() { Name = "Running Shorts",            Description = "Lightweight and breathable shorts for running.",            Price = 1200, CategoryId = apparel.Id,     ImageUrl = "/Images/Products/apparel1.jpg" },
                new() { Name = "Sports T-Shirt",            Description = "Comfortable cotton t-shirt for everyday wear.",            Price =  900, CategoryId = apparel.Id,     ImageUrl = "/Images/Products/apparel2.jpg" },
                new() { Name = "Hooded Jacket",             Description = "Stylish hoodie for casual and sports use.",                Price = 2500, CategoryId = apparel.Id,     ImageUrl = "/Images/Products/apparel3.jpg" },
                new() { Name = "Gym Backpack",              Description = "Spacious backpack for gym and daily essentials.",          Price = 1800, CategoryId = accessories.Id, ImageUrl = "/Images/Products/accessory1.jpg" },
                new() { Name = "Sports Cap",                Description = "Lightweight cap with adjustable strap.",                  Price =  700, CategoryId = accessories.Id, ImageUrl = "/Images/Products/accessory2.jpg" },
                new() { Name = "Water Bottle",              Description = "Durable and reusable 1L sports water bottle.",            Price =  500, CategoryId = accessories.Id, ImageUrl = "/Images/Products/accessory3.jpg" },
                new() { Name = "Compression Leggings",      Description = "Flexible leggings for performance training.",             Price = 1600, CategoryId = apparel.Id,     ImageUrl = "/Images/Products/apparel4.jpg" },
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}