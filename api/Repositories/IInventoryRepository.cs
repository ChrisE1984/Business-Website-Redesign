using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Repositories
{
    public interface IInventoryRepository
    {
        Task<List<Inventory>> GetAllAsync();
        Task <Inventory?> GetByIdAsync(int id);
        Task <Inventory> AddAsync(Inventory inventory);
        Task UpdateAsync (Inventory inventory);
        Task DeleteAsync (Inventory inventory);
    }
}