using Microsoft.EntityFrameworkCore;
namespace Part2_Repository;
public sealed class StoreDbContext(DbContextOptions<StoreDbContext> options):DbContext(options){
public DbSet<Product> Products=>Set<Product>(); public DbSet<Category> Categories=>Set<Category>(); public DbSet<Customer> Customers=>Set<Customer>();
protected override void OnModelCreating(ModelBuilder b){b.Entity<Product>().Property(x=>x.Price).HasPrecision(12,2);b.Entity<Category>().HasIndex(x=>x.Name).IsUnique();b.Entity<Customer>().HasIndex(x=>x.Email).IsUnique();b.Entity<Product>().HasOne(x=>x.Category).WithMany(x=>x.Products).HasForeignKey(x=>x.CategoryId);}}
