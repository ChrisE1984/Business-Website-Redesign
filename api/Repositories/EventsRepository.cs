using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Models;

namespace api.Repositories
{
    public class EventsRepository : IEventsRepository
    {

        private readonly AppDbContext _db;

        public EventsRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Events> AddAsync(Events events)
        {
            _db.Events.Add(events);
            await _db.SaveChangesAsync();
            return events;
        }

        public async Task DeleteAsync(Events events)
        {
            _db.Events.Remove(events);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Events>> GetAllAsync()
        {
            return await _db.Events.ToListAsync();
        }

        public async Task<Events?> GetByIdAsync(int id)
        {
            return await _db.Events.FindAsync(id);
        }

        public async Task UpdateAsync(Events events)
        {
            _db.Events.Update(events);
            await _db.SaveChangesAsync();  
        }
    }
}