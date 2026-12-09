using StoreApp.Entities;

namespace StoreApp.Repositories;

public interface IProductRepository
{
    Product? GetById(int id);
    IReadOnlyList<Product> GetAll();
    IReadOnlyList<Product> FindByPriceRange(decimal min, decimal max);
    void Add(Product product);
    void Update(Product product);
    void Delete(int id);
    int SaveChanges();
}
