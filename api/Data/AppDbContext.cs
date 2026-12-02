using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class AppDbContext : DbContext
    {
         public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Categories> Categories {get;set;}
        public DbSet<Inventory> Inventory {get;set;}
        public DbSet<ShopInfo> ShopInfo {get;set;}
        public DbSet<Events> Events {get;set;}
    }
}