using CrudApi_xUnit.DTOs;
using CrudApi_xUnit.Model;

namespace CrudApi_xUnit.Service
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAll();
        Task<Product> AddProductAsync(ProductDto productDto);
    }
}
