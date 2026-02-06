using mapp.DTOs;

namespace mapp.Services.Interfaces;

/// <summary>
/// Interfaz de servicio para operaciones de ReferenteUsmya
/// </summary>
public interface IReferenteUsmyaService
{
    Task<(bool Success, ReferenteUsmyaResponseDto? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<ReferenteUsmyaResponseDto> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<ReferenteUsmyaResponseDto> Data, string? Error)> GetByIdReferenteAsync(int idReferente);
    Task<(bool Success, IEnumerable<ReferenteUsmyaResponseDto> Data, string? Error)> GetByIdUsmyaAsync(int idUsmya);
    Task<(bool Success, ReferenteUsmyaResponseDto? Data, string? Error)> CreateAsync(CreateReferenteUsmyaDto dto);
    Task<(bool Success, ReferenteUsmyaResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateReferenteUsmyaDto dto);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}
