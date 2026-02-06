using mapp.DTOs;

namespace mapp.Services.Interfaces;

public interface IAsistenciaService
{
    Task<(bool Success, AsistenciaResponseDto? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<AsistenciaResponseDto> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<AsistenciaResponseDto> Data, string? Error)> GetByActividadIdAsync(int actividadId);
    Task<(bool Success, IEnumerable<AsistenciaResponseDto> Data, string? Error)> GetByUserIdAsync(int userId);
    Task<(bool Success, AsistenciaResponseDto? Data, string? Error)> CreateAsync(CreateAsistenciaDto dto);
    Task<(bool Success, AsistenciaResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateAsistenciaDto dto);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}
