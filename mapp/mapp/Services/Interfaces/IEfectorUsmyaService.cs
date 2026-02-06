using mapp.DTOs;

namespace mapp.Services.Interfaces;

/// <summary>
/// Interfaz de servicio para operaciones de EfectorUsmya
/// </summary>
public interface IEfectorUsmyaService
{
    Task<(bool Success, IEnumerable<EfectorUsmyaResponseDto> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<EfectorUsmyaResponseDto> Data, string? Error)> GetByUsmyaIdAsync(int usmyaId);
    Task<(bool Success, IEnumerable<EfectorUsmyaResponseDto> Data, string? Error)> GetByEfectorIdAsync(int efectorId);
    Task<(bool Success, IEnumerable<UsmyaDto> Data, string? Error)> GetUsmyaUsersByEfectorIdAsync(int efectorId);
    Task<(bool Success, EfectorUsmyaResponseDto? Data, string? Error)> CreateAsync(CreateEfectorUsmyaDto dto);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
    Task<(bool Success, string? Error)> DeleteByIdsAsync(int efectorId, int usmyaId);
}
