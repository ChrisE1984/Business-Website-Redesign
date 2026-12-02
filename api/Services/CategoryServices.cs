using api.dtos;
using api.Models;
using api.Repositories;

namespace api.Services
{
    public class CategoryServices : ICategoriesServices
    {

        private readonly ICategoriesRepository _repository;

        public CategoryServices(ICategoriesRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<CategoryResponseDto>> GetAllAsync()
        {
            List<Categories> categories = await _repository.GetAllAsync();
            return categories.Select(ToDto).ToList();
        }

        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            Categories? category = await _repository.GetByIdAsync(id);
            return category is null ? null : ToDto(category);
        }
        public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto request)
        {
                 Categories category = new Categories
            {
                
                Name = request.Name
            };

            Categories created = await _repository.AddAsync(category);
            return ToDto(created);
        }

        public async Task<CategoryResponseDto?> UpdateAsync(int id, UpdateCategoryDto request)
        {
               Categories? category = await _repository.GetByIdAsync(id);
            if (category is null)
            {
                return null;
            }

            category.Name = request.Name;
            await _repository.UpdateAsync(category);
            return ToDto(category);
        }
        public async Task<bool> DeleteAsync(int id)
        {
                      Categories? category = await _repository.GetByIdAsync(id);
            if (category is null)
            {
                return false;
            }

            await _repository.DeleteAsync(category);
            return true;
        }

        private static CategoryResponseDto ToDto(Categories category)
        {
            return new CategoryResponseDto
            {
               
                Name = category.Name
            };
        }

    }
}