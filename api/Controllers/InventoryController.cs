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
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryServices _services;
        public InventoryController (IInventoryServices services)
        {
        _services = services;
        } 

        [HttpGet]
        public async Task<ActionResult<List<InventoryResponseDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<InventoryResponseDto>> GetByID (int id)
        {
            InventoryResponseDto? inventory = await _services.GetByIdAsync(id);
            if (inventory is null)
            {
                return NotFound();
            }
            return Ok(inventory);
        }
                
        [HttpPost("AddInventory")]
        public async Task<ActionResult<InventoryResponseDto>> Create ([FromBody] CreateInventoryDto dto)
        {
            InventoryResponseDto inventory = await _services.CreateAsync(dto);

            return CreatedAtAction (nameof (GetByID), new {id = inventory.Id}, inventory);
        }
    }
}