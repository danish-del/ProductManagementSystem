using CrudApi_xUnit.DTOs;
using CrudApi_xUnit.Model;
using CrudApi_xUnit.Repository.cs;
using Microsoft.EntityFrameworkCore;

namespace CrudApi_xUnit.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository Repo)
        {
            this._repo = Repo;
        }
        public async Task<IEnumerable<Product>> GetAll()
        {
            return await _repo.GetAll();
        }
        public async Task<Product> AddProductAsync(ProductDto dto)
        {
            var pro = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };
            return await _repo.AddProductAsync(pro);

        }
    }
}

