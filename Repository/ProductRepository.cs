using CrudApi_xUnit.Data;
using CrudApi_xUnit.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CrudApi_xUnit.Repository.cs
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext Context)
        {
            this._context = Context;
        }
        public async Task<List<Product>> GetAll()
        {
            return await _context.Products.ToListAsync();
        }
        public async Task<Product?> GetProductByIdAsync(int Id)
        {
            return await _context.Products.FindAsync(Id);
        }
        public async Task<Product> AddProductAsync(Product product)
        {
          await _context.Products.AddAsync(product);
          await  _context.SaveChangesAsync();
            return product;
        }
        public async Task UpdateProductAsync( Product product)
        {
            var existingproduct = _context.Products.Find(product.Id);
            if (existingproduct != null)
            {
                existingproduct.Name = product.Name;
                existingproduct.Price = product.Price;

                await _context.SaveChangesAsync();

            }

        }
        public async Task Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
                if (product == null)
                return;
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

        }
         public  async Task Save()
         {
           await _context.SaveChangesAsync();
         }
    }   
}
