using System.Collections.Generic;
using System.Threading.Tasks;
using mapp.Entities;

namespace mapp.Services.Interfaces;

public interface IEventRepository
{
    Task<EventEntity?> GetByIdAsync(int id);
    Task<IEnumerable<EventEntity>> GetAllAsync();
    Task AddAsync(EventEntity entity);
    Task UpdateAsync(EventEntity entity);
    Task DeleteAsync(int id);
}