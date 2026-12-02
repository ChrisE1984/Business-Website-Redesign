using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using api.dtos;

namespace api.Services
{
    public interface IInventoryServices
    {
        Task<List<InventoryResponseDto>> GetAllAsync();
        Task<InventoryResponseDto?> GetByIdAsync(int id); 
        Task<InventoryResponseDto> CreateAsync(CreateInventoryDto request);
        Task<InventoryResponseDto?> UpdateAsync(int id, UpdateInventoryDto request);
        Task<bool> DeleteAsync(int id);
    }
}