using Microsoft.EntityFrameworkCore;using Part3_UserApi.Models;
namespace Part3_UserApi.Data;
public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options):DbContext(options){public DbSet<User> Users=>Set<User>();protected override void OnModelCreating(ModelBuilder b){b.Entity<User>().HasIndex(x=>x.Login).IsUnique();b.Entity<User>().Property(x=>x.Login).IsRequired().HasMaxLength(50);b.Entity<User>().Property(x=>x.PassHash).IsRequired().HasMaxLength(256);}}
