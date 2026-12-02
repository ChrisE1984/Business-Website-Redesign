using api.dtos;
using api.Models;
using api.Repositories;

namespace api.Services
{
    public class ShopServices : IShopServices
    {
        private readonly IShopRepository _repository;

        public ShopServices(IShopRepository repository)
        {
            _repository = repository;
        }
        public async Task<ShopResponseDto> CreateAsync(CreateShopDto request)
        {
                ShopInfo shop = new ShopInfo
            {
                Address = request.Address,
                Hours = request.Hours,
                Phone = request.Phone
            };

            ShopInfo created = await _repository.AddAsync(shop);
            return ToDto(created);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            ShopInfo? shop = await _repository.GetByIdAsync(id);
            if (shop is null)
            {
                return false;
            }

            await _repository.DeleteAsync(shop);
            return true;
        }

        public async Task<List<ShopResponseDto>> GetAllAsync()
        {
            List<ShopInfo> shop = await _repository.GetAllAsync();
            return shop.Select(ToDto).ToList();
        }

        public async Task<ShopResponseDto?> GetByIdAsync(int id)
        {
            ShopInfo? shop = await _repository.GetByIdAsync(id);
            return shop is null ? null : ToDto(shop);
        }

        public async Task<ShopResponseDto?> UpdateAsync(int id, UpdateShopDto request)
        {
            ShopInfo? shop = await _repository.GetByIdAsync(id);
            if (shop == null)
            {
                return null!;
            }

            shop.Address = request.Address;
            shop.Hours = request.Hours;
            shop.Phone = request.Phone;

            await _repository.UpdateAsync(shop);
            return ToDto(shop);
        }


             private static ShopResponseDto ToDto(ShopInfo shop)
        {
            return new ShopResponseDto
            {
                Id = shop.Id,
                Address = shop.Address,
                Hours = shop.Hours,
                Phone = shop.Phone
            };
        }
    }
}