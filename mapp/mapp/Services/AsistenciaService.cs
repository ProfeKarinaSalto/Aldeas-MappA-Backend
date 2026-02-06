using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace mapp.Services;

public class AsistenciaService : IAsistenciaService
{
    private readonly ApplicationDbContext _context;

    public AsistenciaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, AsistenciaResponseDto? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var asistencia = await _context.Asistencias.FindAsync(id);

            if (asistencia == null)
                return (false, null, "Asistencia no encontrada");

            var dto = MapToResponseDto(asistencia);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener la asistencia: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<AsistenciaResponseDto> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var asistencias = await _context.Asistencias.ToListAsync();
            var dtos = asistencias.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<AsistenciaResponseDto>(), $"Error al obtener las asistencias: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<AsistenciaResponseDto> Data, string? Error)> GetByActividadIdAsync(int actividadId)
    {
        try
        {
            var asistencias = await _context.Asistencias
                .Where(a => a.IdActividad == actividadId)
                .ToListAsync();

            var dtos = asistencias.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<AsistenciaResponseDto>(), $"Error al obtener las asistencias: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<AsistenciaResponseDto> Data, string? Error)> GetByUserIdAsync(int userId)
    {
        try
        {
            var asistencias = await _context.Asistencias
                .Where(a => a.IdUser == userId)
                .ToListAsync();

            var dtos = asistencias.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<AsistenciaResponseDto>(), $"Error al obtener las asistencias: {ex.Message}");
        }
    }

    public async Task<(bool Success, AsistenciaResponseDto? Data, string? Error)> CreateAsync(CreateAsistenciaDto dto)
    {
        try
        {
            // Validate actividad exists
            var actividadExists = await _context.Actividades.AnyAsync(a => a.Id == dto.IdActividad);
            if (!actividadExists)
                return (false, null, "La actividad especificada no existe");

            // Validate user exists
            var userExists = await _context.Usuarios.AnyAsync(u => u.Id == dto.IdUser);
            if (!userExists)
                return (false, null, "El usuario especificado no existe");

            // Validate estado
            if (!EstadoAsistenciaHelper.TryParseEstado(dto.Estado, out var estado))
                return (false, null, "Estado de asistencia inválido");

            var asistencia = new AsistenciaEntity
            {
                IdActividad = dto.IdActividad,
                IdUser = dto.IdUser,
                Estado = estado,
                Observacion = dto.Observacion
            };

            _context.Asistencias.Add(asistencia);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(asistencia);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al crear la asistencia: {ex.Message}");
        }
    }

    public async Task<(bool Success, AsistenciaResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateAsistenciaDto dto)
    {
        try
        {
            var asistencia = await _context.Asistencias.FindAsync(id);

            if (asistencia == null)
                return (false, null, "Asistencia no encontrada");

            // Apply partial updates
            if (dto.IdActividad.HasValue)
            {
                var actividadExists = await _context.Actividades.AnyAsync(a => a.Id == dto.IdActividad.Value);
                if (!actividadExists)
                    return (false, null, "La actividad especificada no existe");
                asistencia.IdActividad = dto.IdActividad.Value;
            }

            if (dto.IdUser.HasValue)
            {
                var userExists = await _context.Usuarios.AnyAsync(u => u.Id == dto.IdUser.Value);
                if (!userExists)
                    return (false, null, "El usuario especificado no existe");
                asistencia.IdUser = dto.IdUser.Value;
            }

            if (dto.Estado != null)
            {
                if (!EstadoAsistenciaHelper.TryParseEstado(dto.Estado, out var estado))
                    return (false, null, "Estado de asistencia inválido");
                asistencia.Estado = estado;
            }

            if (dto.Observacion != null)
                asistencia.Observacion = dto.Observacion;

            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(asistencia);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al actualizar la asistencia: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        try
        {
            var asistencia = await _context.Asistencias.FindAsync(id);

            if (asistencia == null)
                return (false, "Asistencia no encontrada");

            _context.Asistencias.Remove(asistencia);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar la asistencia: {ex.Message}");
        }
    }

    private AsistenciaResponseDto MapToResponseDto(AsistenciaEntity asistencia)
    {
        return new AsistenciaResponseDto
        {
            Id = asistencia.Id,
            IdActividad = asistencia.IdActividad,
            IdUser = asistencia.IdUser,
            Estado = asistencia.Estado.ToEstadoString(),
            Observacion = asistencia.Observacion
        };
    }
}
