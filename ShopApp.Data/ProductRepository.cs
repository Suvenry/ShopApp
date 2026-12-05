using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ShopApp.Data
{
    public class ProductRepository : IProductRepository
    {
        public List<Product> GetAll()
        {
            using (var db = new ShopContext())
            {
                return db.Products
                    .Include(p => p.Category)
                    .ToList();
            }
        }

        public void Add(Product p)
        {
            using (var db = new ShopContext())
            {
                db.Products.Add(p);
                db.SaveChanges();
            }
        }

        public void Update(Product p)
        {
            using (var db = new ShopContext())
            {
                var existing = db.Products.FirstOrDefault(x => x.ProductId == p.ProductId);
                if (existing != null)
                {
                    existing.Name = p.Name;
                    existing.Price = p.Price;
                    existing.Stock = p.Stock;
                    existing.CategoryId = p.CategoryId;
                    db.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (var db = new ShopContext())
            {
                var existing = db.Products.FirstOrDefault(x => x.ProductId == id);
                if (existing != null)
                {
                    db.Products.Remove(existing);
                    db.SaveChanges();
                }
            }
        }

        public List<Category> GetCategories()
        {
            using (var db = new ShopContext())
            {
                return db.Categories.ToList();
            }
        }
    }
}