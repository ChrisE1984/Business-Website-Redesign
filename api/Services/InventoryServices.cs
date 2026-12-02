
using api.dtos;
using api.Models;
using api.Repositories;

namespace api.Services
{
    public class InventoryServices : IInventoryServices
    {
        private readonly IInventoryRepository _repository;

        public InventoryServices(IInventoryRepository repository)
        {
            _repository = repository;
        }
        public async Task<InventoryResponseDto> CreateAsync(CreateInventoryDto request)
        {
                Inventory inventory = new Inventory
            {
                Name = request.Name,
                CategoryId = request.CategoryId,
                ImageUrl = request.ImageUrl,
                Price = request.Price

            };

            Inventory created = await _repository.AddAsync(inventory);
            return ToDto(created);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Inventory? inventory = await _repository.GetByIdAsync(id);
            if (inventory is null)
            {
                return false;
            }

            await _repository.DeleteAsync(inventory);
            return true;
        }

        public async Task<List<InventoryResponseDto>> GetAllAsync()
        {
            List<Inventory> inventory = await _repository.GetAllAsync();
            return inventory.Select(ToDto).ToList();
        }

        public async Task<InventoryResponseDto?> GetByIdAsync(int id)
        {
            Inventory? inventory = await _repository.GetByIdAsync(id);
            return inventory is null ? null : ToDto(inventory);
        }

        public async Task<InventoryResponseDto?> UpdateAsync(int id, UpdateInventoryDto request)
        {
            Inventory? inventory = await _repository.GetByIdAsync(id);
            if (inventory is null)
            {
                return null;
            }
            
            inventory.Name = request.Name;
            inventory.CategoryId = request.CategoryId;
            inventory.ImageUrl = request.ImageUrl;
            inventory.Price = request.Price;
            await _repository.UpdateAsync(inventory);
            return ToDto(inventory);
        }
            private static InventoryResponseDto ToDto(Inventory inventory)
        {
            return new InventoryResponseDto
            {
                Id = inventory.Id,
                Name = inventory.Name,
                CategoryId = inventory.CategoryId,
                ImageUrl = inventory.ImageUrl,
                Price = inventory.Price
            };
        }
    
    }
}