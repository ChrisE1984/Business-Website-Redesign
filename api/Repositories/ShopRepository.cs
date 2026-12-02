using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Models;

namespace api.Repositories
{
    public class ShopRepository : IShopRepository
    {
               private readonly AppDbContext _db;

        public ShopRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<List<ShopInfo>> GetAllAsync()
        {
            return await _db.ShopInfo.ToListAsync();
        }

        public async Task<ShopInfo?> GetByIdAsync(int id)
        {
            return await _db.ShopInfo.FindAsync(id);
        }

        public async Task UpdateAsync(ShopInfo shop)
        {
            _db.ShopInfo.Update(shop);
            await _db.SaveChangesAsync();
        }
        public async Task<ShopInfo> AddAsync(ShopInfo shop)
        {
            _db.ShopInfo.Add(shop);
            await _db.SaveChangesAsync();
            return shop;
        }

        public async Task DeleteAsync(ShopInfo shop)
        {
            _db.ShopInfo.Remove(shop);
            await _db.SaveChangesAsync();
        }
    }
}