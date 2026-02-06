using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace mapp.Services;

/// <summary>
/// Implementación del servicio para operaciones de NotaTrayectoria
/// </summary>
public class NotaTrayectoriaService : INotaTrayectoriaService
{
    private readonly ApplicationDbContext _context;

    public NotaTrayectoriaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, NotaTrayectoriaResponse? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _context.NotasTrayectoria.FindAsync(id);

            if (entity == null)
                return (false, null, "Nota de trayectoria no encontrada");

            var dto = MapToResponseDto(entity);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener la nota: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var entities = await _context.NotasTrayectoria.ToListAsync();
            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<NotaTrayectoriaResponse>(), $"Error al obtener las notas: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetByUsmyaIdAsync(int usmyaId)
    {
        try
        {
            var entities = await _context.NotasTrayectoria
                .Where(n => n.IdUsmya == usmyaId)
                .OrderByDescending(n => n.Fecha)
                .ThenByDescending(n => n.Hora)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<NotaTrayectoriaResponse>(), $"Error al obtener las notas: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetByActorIdAsync(int actorId)
    {
        try
        {
            var entities = await _context.NotasTrayectoria
                .Where(n => n.IdActor == actorId)
                .OrderByDescending(n => n.Fecha)
                .ThenByDescending(n => n.Hora)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<NotaTrayectoriaResponse>(), $"Error al obtener las notas: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetByRangoFechasAsync(
        int usmyaId, DateOnly startDate, DateOnly endDate)
    {
        try
        {
            var entities = await _context.NotasTrayectoria
                .Where(n => n.IdUsmya == usmyaId && n.Fecha >= startDate && n.Fecha <= endDate)
                .OrderByDescending(n => n.Fecha)
                .ThenByDescending(n => n.Hora)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<NotaTrayectoriaResponse>(), $"Error al obtener las notas: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<NotaTrayectoriaResponse> Data, string? Error)> GetRecientesAsync(
        int usmyaId, int limit = 5)
    {
        try
        {
            var entities = await _context.NotasTrayectoria
                .Where(n => n.IdUsmya == usmyaId)
                .OrderByDescending(n => n.Fecha)
                .ThenByDescending(n => n.Hora)
                .ThenByDescending(n => n.Id)
                .Take(limit)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<NotaTrayectoriaResponse>(), $"Error al obtener las notas: {ex.Message}");
        }
    }

    public async Task<(bool Success, NotaTrayectoriaResponse? Data, string? Error)> CreateAsync(NotaTrayectoriaRequest dto)
    {
        try
        {
            // Validar y parsear fecha
            if (!DateOnly.TryParseExact(dto.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
                return (false, null, "Fecha inválida. Use formato YYYY-MM-DD");

            // Validar y parsear hora
            if (!TimeOnly.TryParseExact(dto.Hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var hora))
                return (false, null, "Hora inválida. Use formato HH:mm");

            // Validar IDs positivos
            if (dto.IdActor <= 0)
                return (false, null, "El ID del actor debe ser un número positivo");

            if (dto.IdUsmya <= 0)
                return (false, null, "El ID de USMYA debe ser un número positivo");

            var entity = new NotaTrayectoriaEntity
            {
                IdActor = dto.IdActor,
                IdUsmya = dto.IdUsmya,
                Titulo = dto.Titulo,
                Observacion = dto.Observacion,
                Fecha = fecha,
                Hora = hora
            };

            _context.NotasTrayectoria.Add(entity);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al crear la nota: {ex.Message}");
        }
    }

    public async Task<(bool Success, NotaTrayectoriaResponse? Data, string? Error)> UpdateAsync(
        int id, NotaTrayectoriaPartialRequest dto)
    {
        try
        {
            var entity = await _context.NotasTrayectoria.FindAsync(id);

            if (entity == null)
                return (false, null, "Nota de trayectoria no encontrada");

            // Aplicar actualizaciones parciales
            if (dto.IdActor.HasValue)
            {
                if (dto.IdActor.Value <= 0)
                    return (false, null, "El ID del actor debe ser un número positivo");
                entity.IdActor = dto.IdActor.Value;
            }

            if (dto.IdUsmya.HasValue)
            {
                if (dto.IdUsmya.Value <= 0)
                    return (false, null, "El ID de USMYA debe ser un número positivo");
                entity.IdUsmya = dto.IdUsmya.Value;
            }

            if (dto.Titulo != null)
                entity.Titulo = dto.Titulo;

            if (dto.Observacion != null)
                entity.Observacion = dto.Observacion;

            if (dto.Fecha != null)
            {
                if (!DateOnly.TryParseExact(dto.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
                    return (false, null, "Fecha inválida. Use formato YYYY-MM-DD");
                entity.Fecha = fecha;
            }

            if (dto.Hora != null)
            {
                if (!TimeOnly.TryParseExact(dto.Hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var hora))
                    return (false, null, "Hora inválida. Use formato HH:mm");
                entity.Hora = hora;
            }

            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al actualizar la nota: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        try
        {
            var entity = await _context.NotasTrayectoria.FindAsync(id);

            if (entity == null)
                return (false, "Nota de trayectoria no encontrada");

            _context.NotasTrayectoria.Remove(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar la nota: {ex.Message}");
        }
    }

    private NotaTrayectoriaResponse MapToResponseDto(NotaTrayectoriaEntity entity)
    {
        return new NotaTrayectoriaResponse
        {
            Id = entity.Id,
            IdActor = entity.IdActor,
            IdUsmya = entity.IdUsmya,
            Titulo = entity.Titulo,
            Observacion = entity.Observacion,
            Fecha = entity.Fecha.ToString("yyyy-MM-dd"),
            Hora = entity.Hora.ToString("HH:mm")
        };
    }
}
