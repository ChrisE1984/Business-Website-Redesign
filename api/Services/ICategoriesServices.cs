using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.dtos;

namespace api.Services
{
    public interface ICategoriesServices
    {
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<CategoryResponseDto> CreateAsync(CreateCategoryDto request);
    Task<CategoryResponseDto?> UpdateAsync(int id, UpdateCategoryDto request);
    Task<bool> DeleteAsync(int id); 
    }
}