using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Enums;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        Product? GetProductById(int id);
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
        List<ProductCategory> GetAllCategories();
    }
}
