using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.dtos;

namespace api.Services
{
    public interface IShopServices
    {
        Task<List<ShopResponseDto>> GetAllAsync();
        Task<ShopResponseDto?> GetByIdAsync(int id);
        Task<ShopResponseDto> CreateAsync(CreateShopDto request);
        Task<ShopResponseDto?> UpdateAsync(int id, UpdateShopDto request);
        Task<bool> DeleteAsync(int id);
    }
}   