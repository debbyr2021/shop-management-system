using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ShopManager.DAL.Context
{
    public class ShopDbContextFactory : IDesignTimeDbContextFactory<ShopDbContext>
    {
        public ShopDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ShopDbContext>();

            optionsBuilder.UseSqlServer(
     "Server=(localdb)\\MSSQLLocalDB;Database=ShopDb;Trusted_Connection=True;"
 );

            return new ShopDbContext(optionsBuilder.Options);
        }
    }
}