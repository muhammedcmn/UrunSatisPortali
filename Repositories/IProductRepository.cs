using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetProductsWithCategoryAsync();
    }
}