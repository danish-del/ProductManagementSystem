using CrudApi_xUnit.Model;
using Microsoft.EntityFrameworkCore;

namespace CrudApi_xUnit.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
    }
}
