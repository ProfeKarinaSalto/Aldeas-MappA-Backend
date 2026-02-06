using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace mapp.Services;

public class ActividadService : IActividadService
{
    private readonly ApplicationDbContext _context;

    public ActividadService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, ActividadResponseDto? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var actividad = await _context.Actividades.FindAsync(id);

            if (actividad == null)
                return (false, null, "Actividad no encontrada");

            var dto = MapToResponseDto(actividad);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener la actividad: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ActividadResponseDto> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var actividades = await _context.Actividades.ToListAsync();
            var dtos = actividades.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ActividadResponseDto>(), $"Error al obtener las actividades: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ActividadResponseDto> Data, string? Error)> GetByEspacioIdAsync(int espacioId)
    {
        try
        {
            var actividades = await _context.Actividades
                .Where(a => a.EspacioId == espacioId)
                .ToListAsync();

            var dtos = actividades.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ActividadResponseDto>(), $"Error al obtener las actividades: {ex.Message}");
        }
    }

    public async Task<(bool Success, ActividadResponseDto? Data, string? Error)> CreateAsync(CreateActividadDto dto)
    {
        try
        {
            // Validate espacio exists
            var espacioExists = await _context.Espacios.AnyAsync(e => e.Id == dto.EspacioId);
            if (!espacioExists)
                return (false, null, "El espacio especificado no existe");

            // Parse date
            if (!DateOnly.TryParseExact(dto.Dia, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dia))
                return (false, null, "Formato de fecha inválido. Use yyyy-MM-dd");

            // Parse hora
            if (!TimeOnly.TryParseExact(dto.Hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var hora))
                return (false, null, "Formato de hora inválido. Use HH:mm");

            TimeOnly? horaFin = null;
            if (!string.IsNullOrEmpty(dto.HoraFin))
            {
                if (!TimeOnly.TryParseExact(dto.HoraFin, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedHoraFin))
                    return (false, null, "Formato de hora fin inválido. Use HH:mm");

                horaFin = parsedHoraFin;

                // Validate horaFin >= hora
                if (horaFin < hora)
                    return (false, null, "La hora fin debe ser mayor o igual a la hora de inicio");
            }

            var actividad = new ActividadEntity
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Dia = dia,
                Hora = hora,
                HoraFin = horaFin,
                Responsable = dto.Responsable,
                EspacioId = dto.EspacioId,
                Lugar = dto.Lugar,
                EsFija = dto.EsFija
            };

            _context.Actividades.Add(actividad);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(actividad);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al crear la actividad: {ex.Message}");
        }
    }

    public async Task<(bool Success, ActividadResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateActividadDto dto)
    {
        try
        {
            var actividad = await _context.Actividades.FindAsync(id);

            if (actividad == null)
                return (false, null, "Actividad no encontrada");

            // Apply partial updates
            if (dto.Nombre != null)
                actividad.Nombre = dto.Nombre;

            if (dto.Descripcion != null)
                actividad.Descripcion = dto.Descripcion;

            if (dto.Dia != null)
            {
                if (!DateOnly.TryParseExact(dto.Dia, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dia))
                    return (false, null, "Formato de fecha inválido. Use yyyy-MM-dd");
                actividad.Dia = dia;
            }

            if (dto.Hora != null)
            {
                if (!TimeOnly.TryParseExact(dto.Hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var hora))
                    return (false, null, "Formato de hora inválido. Use HH:mm");
                actividad.Hora = hora;
            }

            if (dto.HoraFin != null)
            {
                if (!TimeOnly.TryParseExact(dto.HoraFin, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var horaFin))
                    return (false, null, "Formato de hora fin inválido. Use HH:mm");
                actividad.HoraFin = horaFin;
            }

            // Validate hora/horaFin if both are present
            if (actividad.HoraFin.HasValue && actividad.HoraFin < actividad.Hora)
                return (false, null, "La hora fin debe ser mayor o igual a la hora de inicio");

            if (dto.Responsable != null)
                actividad.Responsable = dto.Responsable;

            if (dto.EspacioId.HasValue)
            {
                var espacioExists = await _context.Espacios.AnyAsync(e => e.Id == dto.EspacioId.Value);
                if (!espacioExists)
                    return (false, null, "El espacio especificado no existe");
                actividad.EspacioId = dto.EspacioId.Value;
            }

            if (dto.Lugar != null)
                actividad.Lugar = dto.Lugar;

            if (dto.EsFija.HasValue)
                actividad.EsFija = dto.EsFija.Value;

            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(actividad);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al actualizar la actividad: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        try
        {
            var actividad = await _context.Actividades.FindAsync(id);

            if (actividad == null)
                return (false, "Actividad no encontrada");

            _context.Actividades.Remove(actividad);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar la actividad: {ex.Message}");
        }
    }

    private ActividadResponseDto MapToResponseDto(ActividadEntity actividad)
    {
        return new ActividadResponseDto
        {
            Id = actividad.Id,
            Nombre = actividad.Nombre,
            Descripcion = actividad.Descripcion,
            Dia = actividad.Dia.ToString("yyyy-MM-dd"),
            Hora = actividad.Hora.ToString("HH:mm"),
            HoraFin = actividad.HoraFin?.ToString("HH:mm"),
            Responsable = actividad.Responsable,
            EspacioId = actividad.EspacioId,
            Lugar = actividad.Lugar,
            EsFija = actividad.EsFija
        };
    }
}
