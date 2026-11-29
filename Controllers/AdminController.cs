using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly IGenericRepository<Category> _categoryRepo;

        public AdminController(IProductRepository productRepo, IGenericRepository<Category> categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepo.GetProductsWithCategoryAsync();
            var categories = await _categoryRepo.GetAllAsync();

            var vm = new DashboardViewModel
            {
                TotalCategories = categories.Count,
                TotalProducts = products.Count,
                ActiveProducts = products.Count(p => p.IsActive),
                LowStockCount = products.Count(p => p.Stock < 10),
                RecentProducts = products.Take(5).ToList()
            };

            return View(vm);
        }
    }
}
