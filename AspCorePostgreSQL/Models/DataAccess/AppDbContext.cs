using Microsoft.EntityFrameworkCore;

namespace AspCorePostgreSQL.Models.DataAccess
{
    public class AppDbContext : DbContext
    { 
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
    }
}
