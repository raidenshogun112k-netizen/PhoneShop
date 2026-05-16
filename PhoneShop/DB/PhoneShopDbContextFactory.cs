using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PhoneShop.DB
{
    public class PhoneShopDbContextFactory : IDesignTimeDbContextFactory<PhoneShopDbContext>
    {
        public PhoneShopDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PhoneShopDbContext>();

            optionsBuilder.UseSqlServer(
    "Server=LAPTOP-HU1G5147\\SQLEXPRESS;Database=PhoneShop;Integrated Security=True;TrustServerCertificate=True;");

            return new PhoneShopDbContext(optionsBuilder.Options);
        }
    }
}