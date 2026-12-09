using Moq;
using StoreApp.Entities;
using StoreApp.Repositories;
using StoreApp.Services;
using Xunit;

namespace StoreApp.Tests;

public sealed class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new(MockBehavior.Strict);
    private ProductService CreateService() => new(_repository.Object);

    [Fact]
    public void GetAll_ReturnsRepositoryItems()
    {
        var products = new List<Product> { new() { Id = 1, Name = "Mouse", Price = 100, CategoryId = 1 } };
        _repository.Setup(x => x.GetAll()).Returns(products);
        Assert.Same(products, CreateService().GetAll());
    }

    [Fact]
    public void GetById_ReturnsProduct()
    {
        var product = new Product { Id = 1, Name = "Mouse", Price = 100, CategoryId = 1 };
        _repository.Setup(x => x.GetById(1)).Returns(product);
        Assert.Same(product, CreateService().GetById(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetById_RejectsNonPositiveId(int id) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService().GetById(id));

    [Fact]
    public void GetById_ThrowsWhenMissing()
    {
        _repository.Setup(x => x.GetById(7)).Returns((Product?)null);
        Assert.Throws<KeyNotFoundException>(() => CreateService().GetById(7));
    }

    [Fact]
    public void FindByPriceRange_ReturnsMatches()
    {
        var products = new List<Product> { new() { Id = 1, Name = "Mouse", Price = 100, CategoryId = 1 } };
        _repository.Setup(x => x.FindByPriceRange(50, 150)).Returns(products);
        Assert.Same(products, CreateService().FindByPriceRange(50, 150));
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(0, -1)]
    public void FindByPriceRange_RejectsNegativePrice(decimal min, decimal max) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService().FindByPriceRange(min, max));

    [Fact]
    public void FindByPriceRange_RejectsReversedRange() =>
        Assert.Throws<ArgumentException>(() => CreateService().FindByPriceRange(20, 10));

    [Fact]
    public void Create_TrimsNameAndPersistsProduct()
    {
        Product? added = null;
        _repository.Setup(x => x.Add(It.IsAny<Product>())).Callback<Product>(x => added = x);
        _repository.Setup(x => x.SaveChanges()).Returns(1);
        var result = CreateService().Create("  Mouse  ", 100, 2);
        Assert.Equal("Mouse", result.Name);
        Assert.Same(result, added);
        _repository.Verify(x => x.SaveChanges(), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsEmptyName(string? name) =>
        Assert.Throws<ArgumentException>(() => CreateService().Create(name!, 100, 1));

    [Fact]
    public void Create_RejectsZeroPrice() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService().Create("Mouse", 0, 1));

    [Fact]
    public void Create_RejectsInvalidCategory() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService().Create("Mouse", 100, 0));

    [Fact]
    public void Update_UpdatesExistingProduct()
    {
        var product = new Product { Id = 1, Name = "Old", Price = 10, CategoryId = 1 };
        _repository.Setup(x => x.GetById(1)).Returns(product);
        _repository.Setup(x => x.Update(product));
        _repository.Setup(x => x.SaveChanges()).Returns(1);
        Assert.True(CreateService().Update(1, " New ", 20, 2));
        Assert.Equal("New", product.Name);
        Assert.Equal(20, product.Price);
        Assert.Equal(2, product.CategoryId);
    }

    [Fact]
    public void Update_ReturnsFalseWhenMissing()
    {
        _repository.Setup(x => x.GetById(5)).Returns((Product?)null);
        Assert.False(CreateService().Update(5, "Mouse", 100, 1));
    }

    [Fact]
    public void Update_RejectsInvalidId() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService().Update(0, "Mouse", 10, 1));

    [Fact]
    public void Update_RejectsInvalidProductData() =>
        Assert.Throws<ArgumentException>(() => CreateService().Update(1, " ", 10, 1));

    [Fact]
    public void Delete_RemovesExistingProduct()
    {
        var product = new Product { Id = 3, Name = "Keyboard", Price = 200, CategoryId = 1 };
        _repository.Setup(x => x.GetById(3)).Returns(product);
        _repository.Setup(x => x.Delete(3));
        _repository.Setup(x => x.SaveChanges()).Returns(1);
        Assert.True(CreateService().Delete(3));
    }

    [Fact]
    public void Delete_ReturnsFalseWhenMissing()
    {
        _repository.Setup(x => x.GetById(4)).Returns((Product?)null);
        Assert.False(CreateService().Delete(4));
    }

    [Fact]
    public void Delete_RejectsInvalidId() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService().Delete(0));
}
