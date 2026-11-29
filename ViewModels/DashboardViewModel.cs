using UrunSatisPortali.Models;

namespace UrunSatisPortali.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCategories { get; set; }
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int LowStockCount { get; set; }
        public List<Product> RecentProducts { get; set; } = new();
    }
}