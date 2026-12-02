using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.dtos;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShopController : ControllerBase
    {
                private readonly IShopServices _services;
        public ShopController (IShopServices services)
        {
        _services = services;
        } 

        [HttpGet]
        public async Task<ActionResult<List<ShopResponseDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ShopResponseDto>> GetByID (int id)
        {
            ShopResponseDto? shop = await _services.GetByIdAsync(id);
            if (shop is null)
            {
                return NotFound();
            }
            return Ok(shop);
        }
                
        [HttpPost("AddShop")]
        public async Task<ActionResult<ShopResponseDto>> Create ([FromBody] CreateShopDto dto)
        {
            ShopResponseDto shop = await _services.CreateAsync(dto);

            return CreatedAtAction (nameof (GetByID), new {id = shop.Id}, shop);
        }

        [HttpPut("Update/{id}")]
       public async Task<ActionResult<ShopResponseDto>> Update (int id, [FromBody] UpdateShopDto dto)
        {
            ShopResponseDto? shop = await _services.UpdateAsync(id,dto);

            if(shop is null)
            {
                return NotFound();
            }

            return Ok(shop);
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