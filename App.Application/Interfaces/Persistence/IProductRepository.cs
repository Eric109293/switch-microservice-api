using App.Domain.Products;

namespace App.Application.Interfaces.Persistence;

public interface IProductRepository
{
    Task Add(Product product);
    Task<IEnumerable<Product>> GetAll();
    Task<Product?> GetById(int id);
}
