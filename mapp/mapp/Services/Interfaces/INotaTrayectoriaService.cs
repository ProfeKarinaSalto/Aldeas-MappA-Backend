using mapp.DTOs;

namespace mapp.Services.Interfaces;

/// <summary>
/// Interfaz de servicio para operaciones de NotaTrayectoria
/// </summary>
public interface INotaTrayectoriaService
{
    Task<(bool Success, NotaTrayectoriaResponse? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetByUsmyaIdAsync(int usmyaId);
    Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetByActorIdAsync(int actorId);
    Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetByRangoFechasAsync(int usmyaId, DateOnly startDate, DateOnly endDate);
    Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetRecientesAsync(int usmyaId, int limit = 5);
    Task<(bool Success, NotaTrayectoriaResponse? Data, string? Error)> CreateAsync(NotaTrayectoriaRequest dto);
    Task<(bool Success, NotaTrayectoriaResponse? Data, string? Error)> UpdateAsync(int id, NotaTrayectoriaPartialRequest dto);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}
