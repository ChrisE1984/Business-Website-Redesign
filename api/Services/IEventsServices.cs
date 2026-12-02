using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.dtos;

namespace api.Services
{
    public interface IEventsServices
    {
    Task<List<EventResponseDto>> GetAllAsync();
    Task<EventResponseDto?> GetByIdAsync(int id);
    Task<EventResponseDto> CreateAsync(CreateEventDto request);
    Task<EventResponseDto?> UpdateAsync(int id, UpdateEventDto request);
    Task<bool> DeleteAsync(int id);  
    }
}