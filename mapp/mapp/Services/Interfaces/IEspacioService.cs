using mapp.DTOs;

namespace mapp.Services.Interfaces;

public interface IEspacioService
{
    Task<(bool Success, EspacioResponseDto? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<EspacioResponseDto> Data, string? Error)> GetAllAsync();
    Task<(bool Success, EspacioResponseDto? Data, string? Error)> CreateAsync(CreateEspacioDto dto);
    Task<(bool Success, EspacioResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateEspacioDto dto);
    Task<(bool Success, string? Error)> DeleteAsync(int id, bool force = false);
}
