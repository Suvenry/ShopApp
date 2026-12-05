using System.Collections.Generic;

namespace ShopApp.Data
{
    public interface IProductRepository
    {
        List<Product> GetAll();
        void Add(Product p);
        void Update(Product p);
        void Delete(int id);
        List<Category> GetCategories();
    }
}