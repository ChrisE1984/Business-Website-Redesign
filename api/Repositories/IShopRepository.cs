using api.Models;

namespace api.Repositories
{
    public interface IShopRepository
    {
        Task<List<ShopInfo>> GetAllAsync();
        Task <ShopInfo?> GetByIdAsync(int id);
        Task <ShopInfo> AddAsync(ShopInfo shop);
        Task UpdateAsync (ShopInfo shop);
        Task DeleteAsync (ShopInfo shop);
    }
}