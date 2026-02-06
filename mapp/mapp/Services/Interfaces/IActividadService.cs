using mapp.DTOs;

namespace mapp.Services.Interfaces;

public interface IActividadService
{
    Task<(bool Success, ActividadResponseDto? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<ActividadResponseDto> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<ActividadResponseDto> Data, string? Error)> GetByEspacioIdAsync(int espacioId);
    Task<(bool Success, ActividadResponseDto? Data, string? Error)> CreateAsync(CreateActividadDto dto);
    Task<(bool Success, ActividadResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateActividadDto dto);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}
