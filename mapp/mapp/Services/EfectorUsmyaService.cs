using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace mapp.Services;

/// <summary>
/// Implementación del servicio para operaciones de EfectorUsmya
/// </summary>
public class EfectorUsmyaService : IEfectorUsmyaService
{
    private readonly ApplicationDbContext _context;

    public EfectorUsmyaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, IEnumerable<EfectorUsmyaResponseDto> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var entities = await _context.EfectorUsmyas.ToListAsync();
            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<EfectorUsmyaResponseDto>(), $"Error al obtener las relaciones: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<EfectorUsmyaResponseDto> Data, string? Error)> GetByUsmyaIdAsync(int usmyaId)
    {
        try
        {
            var entities = await _context.EfectorUsmyas
                .Where(e => e.IdUsmya == usmyaId)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<EfectorUsmyaResponseDto>(), $"Error al obtener las relaciones: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<EfectorUsmyaResponseDto> Data, string? Error)> GetByEfectorIdAsync(int efectorId)
    {
        try
        {
            var entities = await _context.EfectorUsmyas
                .Where(e => e.IdEfector == efectorId)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<EfectorUsmyaResponseDto>(), $"Error al obtener las relaciones: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<UsmyaDto> Data, string? Error)> GetUsmyaUsersByEfectorIdAsync(int efectorId)
    {
        try
        {
            // Une EfectorUsmya con Usmya para obtener las entidades Usmya asociadas al efector
            var efectorUsmyas = await _context.EfectorUsmyas
                .Where(e => e.IdEfector == efectorId)
                .ToListAsync();

            var usmyaIds = efectorUsmyas.Select(e => e.IdUsmya).ToList();
            
            var usmyas = await _context.Usmyas
                .Where(u => usmyaIds.Contains(u.Id))
                .ToListAsync();

            var dtos = usmyas.Select(MapUsmyaToDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<UsmyaDto>(), $"Error al obtener los usuarios Usmya: {ex.Message}");
        }
    }

    public async Task<(bool Success, EfectorUsmyaResponseDto? Data, string? Error)> CreateAsync(CreateEfectorUsmyaDto dto)
    {
        try
        {
            // Validar que Usmya existe
            var usmyaExists = await _context.Usmyas.AnyAsync(u => u.Id == dto.IdUsmya);
            if (!usmyaExists)
                return (false, null, "El Usmya especificado no existe");

            // TODO: [PENDIENTE - Requiere EfectorEntity] Validar que Efector existe
            // MOTIVO: Actualmente no existe la entidad EfectorEntity en el proyecto.
            // Los efectores se registran como UserEntity con Role = "efector", pero no tienen tabla dedicada.
            // CUANDO IMPLEMENTAR: Una vez que se cree EfectorEntity (similar a ReferenteAfectivoEntity o UsmyaEntity):
            //   1. Descomentar las siguientes líneas de validación
            //   2. Agregar DbSet<EfectorEntity> Efectores en ApplicationDbContext
            //   3. Actualizar la propiedad de navegación en EfectorUsmyaEntity
            //   4. Actualizar la configuración en ApplicationDbContext.OnModelCreating
            // CÓDIGO A DESCOMENTAR:
            // var efectorExists = await _context.Efectores.AnyAsync(e => e.Id == dto.IdEfector);
            // if (!efectorExists)
            //     return (false, null, "El Efector especificado no existe");

            // Verificar si la relación ya existe
            var existingRelation = await _context.EfectorUsmyas
                .FirstOrDefaultAsync(e => e.IdEfector == dto.IdEfector && e.IdUsmya == dto.IdUsmya);
            
            if (existingRelation != null)
                return (false, null, "La relación entre este Efector y Usmya ya existe");

            var entity = new EfectorUsmyaEntity
            {
                IdEfector = dto.IdEfector,
                IdUsmya = dto.IdUsmya
            };

            _context.EfectorUsmyas.Add(entity);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al crear la relación: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        try
        {
            var entity = await _context.EfectorUsmyas.FindAsync(id);

            if (entity == null)
                return (false, "Relación EfectorUsmya no encontrada");

            _context.EfectorUsmyas.Remove(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar la relación: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteByIdsAsync(int efectorId, int usmyaId)
    {
        try
        {
            var entity = await _context.EfectorUsmyas
                .FirstOrDefaultAsync(e => e.IdEfector == efectorId && e.IdUsmya == usmyaId);

            if (entity == null)
                return (false, "Relación EfectorUsmya no encontrada");

            _context.EfectorUsmyas.Remove(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar la relación: {ex.Message}");
        }
    }

    private EfectorUsmyaResponseDto MapToResponseDto(EfectorUsmyaEntity entity)
    {
        return new EfectorUsmyaResponseDto
        {
            Id = entity.Id,
            IdEfector = entity.IdEfector,
            IdUsmya = entity.IdUsmya
        };
    }

    private UsmyaDto MapUsmyaToDto(UsmyaEntity entity)
    {
        return new UsmyaDto
        {
            Id = entity.Id,
            Nombre = entity.Nombre,
            Dni = entity.Dni,
            Telefono = entity.Telefono
        };
    }
}
