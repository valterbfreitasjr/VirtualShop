using VShop.ProductApi.Models;

namespace VShop.ProductApi.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAll();
    Task<Product> GetById(int id);
    Task<Product> Create(Category category);
    Task<Product> Update(Category category);
    Task<Product> Delete(int id);
}
