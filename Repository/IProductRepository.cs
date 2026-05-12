using CrudApi_xUnit.Model;

namespace CrudApi_xUnit.Repository.cs
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAll();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task Delete(int Id);
        Task Save();
    }
}
