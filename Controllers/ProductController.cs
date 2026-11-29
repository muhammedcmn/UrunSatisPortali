using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly IWebHostEnvironment _env;

        public ProductController(
            IProductRepository productRepo,
            IGenericRepository<Category> categoryRepo,
            IWebHostEnvironment env)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepo.GetProductsWithCategoryAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new ProductViewModel
            {
                Categories = await GetCategorySelectListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await GetCategorySelectListAsync();
                return View(vm);
            }

            string imageUrl = "https://via.placeholder.com/150?text=Urun";
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                imageUrl = await SaveImageAsync(vm.ImageFile);
            }

            var product = new Product
            {
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                Stock = vm.Stock,
                CategoryId = vm.CategoryId,
                IsActive = vm.IsActive,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.Now
            };

            await _productRepo.AddAsync(product);
            TempData["Success"] = "Ürün başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();

            var vm = new ProductViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                IsActive = product.IsActive,
                ExistingImageUrl = product.ImageUrl,
                Categories = await GetCategorySelectListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await GetCategorySelectListAsync();
                return View(vm);
            }

            var product = await _productRepo.GetByIdAsync(vm.ProductId);
            if (product == null) return NotFound();

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                product.ImageUrl = await SaveImageAsync(vm.ImageFile);
            }

            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Price = vm.Price;
            product.Stock = vm.Stock;
            product.CategoryId = vm.CategoryId;
            product.IsActive = vm.IsActive;

            await _productRepo.UpdateAsync(product);
            TempData["Success"] = "Ürün güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            product.IsActive = !product.IsActive;
            await _productRepo.UpdateAsync(product);

            return Json(new { success = true, isActive = product.IsActive });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            await _productRepo.DeleteAsync(product);
            return Json(new { success = true, message = "Ürün silindi." });
        }

        private async Task<List<SelectListItem>> GetCategorySelectListAsync()
        {
            var categories = await _categoryRepo.GetAllAsync(c => c.IsActive);
            return categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Name
            }).ToList();
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/images/products/" + uniqueFileName;
        }
    }
}