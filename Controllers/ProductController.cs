using CrudApi_xUnit.DTOs;
using CrudApi_xUnit.Model;
using CrudApi_xUnit.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudApi_xUnit.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService service;
        public ProductController(IProductService Service)
        {
            this.service = Service;
        }
        [HttpGet]
        public async Task<IEnumerable<Product>> GetAll()
        {
            return await service.GetAll();
        }
        [HttpPost]
        public async Task<Product> AddProductAsync(ProductDto dto)
        {
            return await service.AddProductAsync(dto);
        }
          
    }
}
