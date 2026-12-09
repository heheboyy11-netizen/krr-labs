using Microsoft.EntityFrameworkCore;
namespace Part2_Repository;
public interface IRepository<T> where T:class,IEntity{
T? GetById(int id); IEnumerable<T> GetAll(); void Add(T e); void Update(T e); void Delete(int id);
Task<T?> GetByIdAsync(int id,CancellationToken ct=default); Task<IEnumerable<T>> GetAllAsync(CancellationToken ct=default);
Task AddAsync(T e,CancellationToken ct=default); Task UpdateAsync(T e,CancellationToken ct=default); Task DeleteAsync(int id,CancellationToken ct=default);}
public interface IProductRepository:IRepository<Product>{IEnumerable<Product> FindByPriceRange(decimal min,decimal max);Task<IEnumerable<Product>> FindByPriceRangeAsync(decimal min,decimal max,CancellationToken ct=default);}
public interface ICustomerRepository:IRepository<Customer>{Customer? FindByEmail(string email);}
public class GenericRepository<T>(StoreDbContext db):IRepository<T> where T:class,IEntity{
protected readonly DbSet<T> Set=db.Set<T>();
public T? GetById(int id)=>Set.Find(id); public IEnumerable<T> GetAll()=>Set.AsNoTracking().ToList();
public void Add(T e)=>Set.Add(e); public void Update(T e)=>Set.Update(e);
public void Delete(int id){var e=Set.Find(id);if(e!=null)Set.Remove(e);}
public Task<T?> GetByIdAsync(int id,CancellationToken ct=default)=>Set.FindAsync([id],ct).AsTask();
public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct=default)=>await Set.AsNoTracking().ToListAsync(ct);
public async Task AddAsync(T e,CancellationToken ct=default)=>await Set.AddAsync(e,ct);
public Task UpdateAsync(T e,CancellationToken ct=default){Set.Update(e);return Task.CompletedTask;}
public async Task DeleteAsync(int id,CancellationToken ct=default){var e=await Set.FindAsync([id],ct);if(e!=null)Set.Remove(e);}}
public sealed class ProductRepository(StoreDbContext db):GenericRepository<Product>(db),IProductRepository{
public IEnumerable<Product> FindByPriceRange(decimal min,decimal max)=>Set.AsNoTracking().Where(p=>p.Price>=min&&p.Price<=max).ToList();
public async Task<IEnumerable<Product>> FindByPriceRangeAsync(decimal min,decimal max,CancellationToken ct=default)=>await Set.AsNoTracking().Where(p=>p.Price>=min&&p.Price<=max).ToListAsync(ct);}
public sealed class CustomerRepository(StoreDbContext db):GenericRepository<Customer>(db),ICustomerRepository{public Customer? FindByEmail(string email)=>Set.AsNoTracking().SingleOrDefault(c=>c.Email==email);}
public interface IUnitOfWork:IDisposable{IProductRepository Products{get;} ICustomerRepository Customers{get;} int SaveChanges();Task<int> SaveChangesAsync(CancellationToken ct=default);}
public sealed class UnitOfWork(StoreDbContext db):IUnitOfWork{public IProductRepository Products{get;}=new ProductRepository(db);public ICustomerRepository Customers{get;}=new CustomerRepository(db);public int SaveChanges()=>db.SaveChanges();public Task<int> SaveChangesAsync(CancellationToken ct=default)=>db.SaveChangesAsync(ct);public void Dispose()=>db.Dispose();}
