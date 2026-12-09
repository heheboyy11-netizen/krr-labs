using Microsoft.EntityFrameworkCore;
namespace Part2_Repository;
class Program{static async Task Main(){Console.OutputEncoding=System.Text.Encoding.UTF8;var opt=new DbContextOptionsBuilder<StoreDbContext>().UseSqlite("Data Source=store.db").Options;await using var db=new StoreDbContext(opt);await db.Database.EnsureCreatedAsync();using var u=new UnitOfWork(db);
if(!db.Categories.Any()){var c=new Category{Name="Электроника"};db.Categories.Add(c);await db.SaveChangesAsync();await u.Products.AddAsync(new Product{Name="Наушники",Price=3490m,CategoryId=c.Id});await u.Products.AddAsync(new Product{Name="Мышь",Price=1290m,CategoryId=c.Id});await u.Customers.AddAsync(new Customer{Name="Иван Петров",Email="ivan@example.com"});await u.SaveChangesAsync();}
Console.WriteLine("Товары:");foreach(var x in await u.Products.GetAllAsync())Console.WriteLine($"{x.Id}: {x.Name} — {x.Price} руб.");
Console.WriteLine("Поиск 1000–2000 руб.:");foreach(var x in await u.Products.FindByPriceRangeAsync(1000,2000))Console.WriteLine(x.Name);
var customer=u.Customers.FindByEmail("ivan@example.com");Console.WriteLine(customer==null?"Клиент не найден":$"Клиент: {customer.Name}");
var first=await u.Products.GetByIdAsync(1);if(first!=null){first.Price=3590;await u.Products.UpdateAsync(first);await u.SaveChangesAsync();Console.WriteLine("Обновление товара выполнено.");}}}
