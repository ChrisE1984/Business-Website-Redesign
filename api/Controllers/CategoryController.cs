using api.dtos;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoriesServices _services;
        public CategoryController (ICategoriesServices services)
        {
        _services = services;
        } 

        [HttpGet]
        public async Task<ActionResult<List<CategoryResponseDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<CategoryResponseDto>> GetByID (int id)
        {
            CategoryResponseDto? category = await _services.GetByIdAsync(id);
            if (category is null)
            {
                return NotFound();
            }
            return Ok(category);
        }
                
        [HttpPost("AddCategory")]
        public async Task<ActionResult<CategoryResponseDto>> Create ([FromBody] CreateCategoryDto dto)
        {
            CategoryResponseDto category = await _services.CreateAsync(dto);

            return CreatedAtAction (nameof (GetByID), new {id = category.Id}, category);
        }

        [HttpPut("Update/{id}")]
       public async Task<ActionResult<CategoryResponseDto>> Update (int id, [FromBody] UpdateCategoryDto dto)
        {
            CategoryResponseDto? category = await _services.UpdateAsync(id,dto);

            if(category is null)
            {
                return NotFound();
            }

            return Ok(category);
        }
                [HttpDelete("Delete/{id}")]

        public async Task<IActionResult> Delete (int id)
        {
            bool isDeleted = await _services.DeleteAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}