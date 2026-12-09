using StoreApp.Entities;
using StoreApp.Repositories;

namespace StoreApp.Services;

// Сервис содержит бизнес-правила и зависит от интерфейса, а не от EF Core.
public sealed class ProductService(IProductRepository repository)
{
    public IReadOnlyList<Product> GetAll() => repository.GetAll();

    public Product GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Идентификатор должен быть положительным.");

        return repository.GetById(id)
            ?? throw new KeyNotFoundException($"Товар с идентификатором {id} не найден.");
    }

    public IReadOnlyList<Product> FindByPriceRange(decimal min, decimal max)
    {
        if (min < 0)
            throw new ArgumentOutOfRangeException(nameof(min), "Минимальная цена не может быть отрицательной.");
        if (max < 0)
            throw new ArgumentOutOfRangeException(nameof(max), "Максимальная цена не может быть отрицательной.");
        if (min > max)
            throw new ArgumentException("Минимальная цена не может превышать максимальную.");

        return repository.FindByPriceRange(min, max);
    }

    public Product Create(string name, decimal price, int categoryId)
    {
        ValidateProduct(name, price, categoryId);
        var product = new Product
        {
            Name = name.Trim(),
            Price = price,
            CategoryId = categoryId
        };
        repository.Add(product);
        repository.SaveChanges();
        return product;
    }

    public bool Update(int id, string name, decimal price, int categoryId)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Идентификатор должен быть положительным.");

        ValidateProduct(name, price, categoryId);
        var product = repository.GetById(id);
        if (product is null)
            return false;

        product.Name = name.Trim();
        product.Price = price;
        product.CategoryId = categoryId;
        repository.Update(product);
        repository.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Идентификатор должен быть положительным.");

        if (repository.GetById(id) is null)
            return false;

        repository.Delete(id);
        repository.SaveChanges();
        return true;
    }

    private static void ValidateProduct(string name, decimal price, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название товара обязательно.", nameof(name));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Цена должна быть больше нуля.");
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId), "Категория должна быть указана.");
    }
}
