using Microsoft.EntityFrameworkCore;
using Products_CRUD_API.Models;

namespace Products_CRUD_API.Data
{
    public class AppDbContext : DbContext
    {
        public  AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<ProductsDB> ProductsDB { get; set; }
    }
}
