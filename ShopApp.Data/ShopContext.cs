using System.Data.Entity;

namespace ShopApp.Data
{
    public class ShopContext : DbContext
    {
        public ShopContext() : base("name=ShopDbConn")
        {
            Database.SetInitializer<ShopContext>(null);
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}