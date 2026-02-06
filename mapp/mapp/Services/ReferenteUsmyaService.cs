using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace mapp.Services;

/// <summary>
/// Implementación del servicio para operaciones de ReferenteUsmya
/// </summary>
public class ReferenteUsmyaService : IReferenteUsmyaService
{
    private readonly ApplicationDbContext _context;

    public ReferenteUsmyaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, ReferenteUsmyaResponseDto? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _context.ReferenteUsmyas.FindAsync(id);

            if (entity == null)
                return (false, null, "Relación ReferenteUsmya no encontrada");

            var dto = MapToResponseDto(entity);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener la relación: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ReferenteUsmyaResponseDto> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var entities = await _context.ReferenteUsmyas.ToListAsync();
            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ReferenteUsmyaResponseDto>(), $"Error al obtener las relaciones: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ReferenteUsmyaResponseDto> Data, string? Error)> GetByIdReferenteAsync(int idReferente)
    {
        try
        {
            var entities = await _context.ReferenteUsmyas
                .Where(r => r.IdReferente == idReferente)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ReferenteUsmyaResponseDto>(), $"Error al obtener las relaciones: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ReferenteUsmyaResponseDto> Data, string? Error)> GetByIdUsmyaAsync(int idUsmya)
    {
        try
        {
            var entities = await _context.ReferenteUsmyas
                .Where(r => r.IdUsmya == idUsmya)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ReferenteUsmyaResponseDto>(), $"Error al obtener las relaciones: {ex.Message}");
        }
    }

    public async Task<(bool Success, ReferenteUsmyaResponseDto? Data, string? Error)> CreateAsync(CreateReferenteUsmyaDto dto)
    {
        try
        {
            // Validar que Usmya existe
            var usmyaExists = await _context.Usmyas.AnyAsync(u => u.Id == dto.IdUsmya);
            if (!usmyaExists)
                return (false, null, "El Usmya especificado no existe");

            // Validar que Referente existe
            var referenteExists = await _context.Referentes.AnyAsync(r => r.Id == dto.IdReferente);
            if (!referenteExists)
                return (false, null, "El Referente especificado no existe");

            // Verificar si la relación ya existe
            var existingRelation = await _context.ReferenteUsmyas
                .FirstOrDefaultAsync(r => r.IdUsmya == dto.IdUsmya && r.IdReferente == dto.IdReferente);
            
            if (existingRelation != null)
                return (false, null, "La relación entre este Referente y Usmya ya existe");

            var entity = new ReferenteUsmyaEntity
            {
                IdUsmya = dto.IdUsmya,
                IdReferente = dto.IdReferente
            };

            _context.ReferenteUsmyas.Add(entity);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al crear la relación: {ex.Message}");
        }
    }

    public async Task<(bool Success, ReferenteUsmyaResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateReferenteUsmyaDto dto)
    {
        try
        {
            var entity = await _context.ReferenteUsmyas.FindAsync(id);

            if (entity == null)
                return (false, null, "Relación ReferenteUsmya no encontrada");

            // Aplicar actualizaciones parciales
            if (dto.IdUsmya.HasValue)
            {
                var usmyaExists = await _context.Usmyas.AnyAsync(u => u.Id == dto.IdUsmya.Value);
                if (!usmyaExists)
                    return (false, null, "El Usmya especificado no existe");

                // Verificar duplicados
                var duplicate = await _context.ReferenteUsmyas
                    .FirstOrDefaultAsync(r => r.Id != id && r.IdUsmya == dto.IdUsmya.Value && r.IdReferente == entity.IdReferente);
                
                if (duplicate != null)
                    return (false, null, "Ya existe una relación con estos datos");

                entity.IdUsmya = dto.IdUsmya.Value;
            }

            if (dto.IdReferente.HasValue)
            {
                var referenteExists = await _context.Referentes.AnyAsync(r => r.Id == dto.IdReferente.Value);
                if (!referenteExists)
                    return (false, null, "El Referente especificado no existe");

                // Verificar duplicados
                var duplicate = await _context.ReferenteUsmyas
                    .FirstOrDefaultAsync(r => r.Id != id && r.IdUsmya == entity.IdUsmya && r.IdReferente == dto.IdReferente.Value);
                
                if (duplicate != null)
                    return (false, null, "Ya existe una relación con estos datos");

                entity.IdReferente = dto.IdReferente.Value;
            }

            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al actualizar la relación: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        try
        {
            var entity = await _context.ReferenteUsmyas.FindAsync(id);

            if (entity == null)
                return (false, "Relación ReferenteUsmya no encontrada");

            _context.ReferenteUsmyas.Remove(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar la relación: {ex.Message}");
        }
    }

    private ReferenteUsmyaResponseDto MapToResponseDto(ReferenteUsmyaEntity entity)
    {
        return new ReferenteUsmyaResponseDto
        {
            Id = entity.Id,
            IdUsmya = entity.IdUsmya,
            IdReferente = entity.IdReferente
        };
    }
}
