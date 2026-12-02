using api.dtos;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
          private readonly IEventsServices _services;
        public EventController (IEventsServices services)
        {
        _services = services;
        } 

        [HttpGet]
        public async Task<ActionResult<List<EventResponseDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<EventResponseDto>> GetByID (int id)
        {
            EventResponseDto? events = await _services.GetByIdAsync(id);
            if (events is null)
            {
                return NotFound();
            }
            return Ok(events);
        }
                
        [HttpPost("AddEvent")]
        public async Task<ActionResult<EventResponseDto>> Create ([FromBody] CreateEventDto dto)
        {
            EventResponseDto events = await _services.CreateAsync(dto);

            return CreatedAtAction (nameof (GetByID), new {id = events.Id}, events);
        }

        [HttpPut("Update/{id}")]
       public async Task<ActionResult<EventResponseDto>> Update (int id, [FromBody] UpdateEventDto dto)
        {
            EventResponseDto? events = await _services.UpdateAsync(id,dto);

            if(events is null)
            {
                return NotFound();
            }

            return Ok(events);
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