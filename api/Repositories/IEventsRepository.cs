using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Repositories
{
    public interface IEventsRepository
    {
        Task<List<Events>> GetAllAsync();
        Task <Events?> GetByIdAsync(int id);
        Task <Events> AddAsync(Events events);
        Task UpdateAsync (Events events);
        Task DeleteAsync (Events events);
    }
}