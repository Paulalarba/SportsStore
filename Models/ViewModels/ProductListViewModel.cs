using SportsStore.Models.Entities;

namespace SportsStore.Models.ViewModels
{
    public class ProductListViewModel
    {
        public List<Product> Products { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int CategoryId { get; set; }
    }
}
