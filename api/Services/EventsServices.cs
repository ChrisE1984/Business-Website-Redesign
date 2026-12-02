using api.dtos;
using api.Models;
using api.Repositories;

namespace api.Services
{
    public class EventsServices : IEventsServices
    {
        private readonly IEventsRepository _repository;

        public EventsServices(IEventsRepository repository)
        {
            _repository = repository;
        }

        public async Task<EventResponseDto> CreateAsync(CreateEventDto request)
        {
            Events events = new Events
            {
                Name = request.Name,
                ImageUrl = request.ImageUrl,
                Price = request.Price

            };

            Events created = await _repository.AddAsync(events);
            return ToDto(created);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Events? events = await _repository.GetByIdAsync(id);
            if (events is null)
            {
                return false;
            }

            await _repository.DeleteAsync(events);
            return true;
        }

        public async Task<List<EventResponseDto>> GetAllAsync()
        {
            List<Events> events = await _repository.GetAllAsync();
            return events.Select(ToDto).ToList();
        }

        public async Task<EventResponseDto?> GetByIdAsync(int id)
        {
            Events? events = await _repository.GetByIdAsync(id);
            return events is null ? null : ToDto(events);
        }

        public async Task<EventResponseDto?> UpdateAsync(int id, UpdateEventDto request)
        {
            Events? events = await _repository.GetByIdAsync(id);
            if (events is null)
            {
                return null;
            }

            events.Name = request.Name;
            events.ImageUrl = request.ImageUrl;
            events.Price = request.Price;
            await _repository.UpdateAsync(events);
            return ToDto(events);
        }

        private static EventResponseDto ToDto(Events events)
        {
            return new EventResponseDto
            {
                Id = events.Id,
                Name = events.Name,
                ImageUrl = events.ImageUrl,
                Price = events.Price
            };
        }
    }
}