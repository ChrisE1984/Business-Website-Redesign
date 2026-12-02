using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Models;


namespace api.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {

        private readonly AppDbContext _db;

        public InventoryRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<List<Inventory>> GetAllAsync()
        {
            return await _db.Inventory.ToListAsync();
        }

        public async Task<Inventory?> GetByIdAsync(int id)
        {
            return await _db.Inventory.FindAsync();
        }

        public async Task UpdateAsync(Inventory inventory)
        {
            _db.Inventory.Update(inventory);
            await _db.SaveChangesAsync();
        }
        public async Task<Inventory> AddAsync(Inventory inventory)
        {
            _db.Inventory.Add(inventory);
            await _db.SaveChangesAsync();
            return inventory;
        }

        public async Task DeleteAsync(Inventory inventory)
        {
            _db.Inventory.Remove(inventory);
            await _db.SaveChangesAsync();
        }

    }
}