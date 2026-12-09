using Microsoft.EntityFrameworkCore;
using StoreApp.Data;
using StoreApp.Entities;

namespace StoreApp.Repositories;

// Репозиторий отделяет бизнес-логику от конкретного способа хранения данных.
public sealed class ProductRepository(StoreDbContext db) : IProductRepository
{
    public Product? GetById(int id) => db.Products.Find(id);

    public IReadOnlyList<Product> GetAll() =>
        db.Products.AsNoTracking().OrderBy(x => x.Id).ToList();

    public IReadOnlyList<Product> FindByPriceRange(decimal min, decimal max) =>
        db.Products.AsNoTracking()
            .Where(x => x.Price >= min && x.Price <= max)
            .OrderBy(x => x.Price)
            .ToList();

    public void Add(Product product) => db.Products.Add(product);

    public void Update(Product product) => db.Products.Update(product);

    public void Delete(int id)
    {
        var product = db.Products.Find(id);
        if (product is not null)
            db.Products.Remove(product);
    }

    public int SaveChanges() => db.SaveChanges();
}
