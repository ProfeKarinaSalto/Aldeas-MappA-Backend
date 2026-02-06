using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace mapp.Services;

public class EspacioService : IEspacioService
{
    private readonly ApplicationDbContext _context;

    public EspacioService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, EspacioResponseDto? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var espacio = await _context.Espacios
                .Include(e => e.PoblacionVinculada)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (espacio == null)
                return (false, null, "Espacio no encontrado");

            var dto = MapToResponseDto(espacio);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener el espacio: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<EspacioResponseDto> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var espacios = await _context.Espacios
                .Include(e => e.PoblacionVinculada)
                .ToListAsync();

            var dtos = espacios.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<EspacioResponseDto>(), $"Error al obtener los espacios: {ex.Message}");
        }
    }

    public async Task<(bool Success, EspacioResponseDto? Data, string? Error)> CreateAsync(CreateEspacioDto dto)
    {
        try
        {
            // Validate tipo organizacion
            if (!TipoOrganizacionHelper.TryParseTipoOrganizacion(dto.TipoOrganizacion, out var tipoOrg))
                return (false, null, "Tipo de organización inválido");

            // Validate poblacion vinculada
            var poblaciones = new List<PoblacionVinculadaEnum>();
            foreach (var pob in dto.PoblacionVinculada)
            {
                if (!PoblacionVinculadaHelper.TryParsePoblacion(pob, out var poblacionEnum))
                    return (false, null, $"Población vinculada inválida: {pob}");
                poblaciones.Add(poblacionEnum);
            }

            var espacio = new EspacioEntity
            {
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                TipoOrganizacion = tipoOrg,
                Direccion = dto.Direccion,
                Barrio = dto.Barrio,
                Encargado = dto.Encargado,
                DiasHorarios = dto.DiasHorarios,
                ActividadesPrincipales = dto.ActividadesPrincipales,
                ActividadesSecundarias = dto.ActividadesSecundarias,
                Coordenadas = dto.Coordenadas != null ? new Coordenadas
                {
                    Lat = dto.Coordenadas.Lat,
                    Lng = dto.Coordenadas.Lng
                } : null
            };

            _context.Espacios.Add(espacio);
            await _context.SaveChangesAsync();

            // Add poblacion vinculada
            foreach (var pob in poblaciones)
            {
                _context.EspacioPoblaciones.Add(new EspacioPoblacion
                {
                    EspacioId = espacio.Id,
                    Poblacion = pob
                });
            }
            await _context.SaveChangesAsync();

            // Reload with relations
            await _context.Entry(espacio).Collection(e => e.PoblacionVinculada).LoadAsync();

            var responseDto = MapToResponseDto(espacio);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al crear el espacio: {ex.Message}");
        }
    }

    public async Task<(bool Success, EspacioResponseDto? Data, string? Error)> UpdateAsync(int id, UpdateEspacioDto dto)
    {
        try
        {
            var espacio = await _context.Espacios
                .Include(e => e.PoblacionVinculada)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (espacio == null)
                return (false, null, "Espacio no encontrado");

            // Apply partial updates
            if (dto.Nombre != null)
                espacio.Nombre = dto.Nombre;

            if (dto.Telefono != null)
                espacio.Telefono = dto.Telefono;

            if (dto.TipoOrganizacion != null)
            {
                if (!TipoOrganizacionHelper.TryParseTipoOrganizacion(dto.TipoOrganizacion, out var tipoOrg))
                    return (false, null, "Tipo de organización inválido");
                espacio.TipoOrganizacion = tipoOrg;
            }

            if (dto.Direccion != null)
                espacio.Direccion = dto.Direccion;

            if (dto.Barrio != null)
                espacio.Barrio = dto.Barrio;

            if (dto.Encargado != null)
                espacio.Encargado = dto.Encargado;

            if (dto.DiasHorarios != null)
                espacio.DiasHorarios = dto.DiasHorarios;

            if (dto.ActividadesPrincipales != null)
                espacio.ActividadesPrincipales = dto.ActividadesPrincipales;

            if (dto.ActividadesSecundarias != null)
                espacio.ActividadesSecundarias = dto.ActividadesSecundarias;

            if (dto.Coordenadas != null)
            {
                espacio.Coordenadas = new Coordenadas
                {
                    Lat = dto.Coordenadas.Lat,
                    Lng = dto.Coordenadas.Lng
                };
            }

            // Update poblacion vinculada if provided
            if (dto.PoblacionVinculada != null)
            {
                var poblaciones = new List<PoblacionVinculadaEnum>();
                foreach (var pob in dto.PoblacionVinculada)
                {
                    if (!PoblacionVinculadaHelper.TryParsePoblacion(pob, out var poblacionEnum))
                        return (false, null, $"Población vinculada inválida: {pob}");
                    poblaciones.Add(poblacionEnum);
                }

                // Remove existing and add new
                _context.EspacioPoblaciones.RemoveRange(espacio.PoblacionVinculada);
                foreach (var pob in poblaciones)
                {
                    _context.EspacioPoblaciones.Add(new EspacioPoblacion
                    {
                        EspacioId = espacio.Id,
                        Poblacion = pob
                    });
                }
            }

            await _context.SaveChangesAsync();

            // Reload relations
            await _context.Entry(espacio).Collection(e => e.PoblacionVinculada).LoadAsync();

            var responseDto = MapToResponseDto(espacio);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al actualizar el espacio: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, bool force = false)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var espacio = await _context.Espacios
                .Include(e => e.Actividades)
                .Include(e => e.PoblacionVinculada)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (espacio == null)
                return (false, "Espacio no encontrado");

            // Check if has actividades
            if (espacio.Actividades.Any())
            {
                if (!force)
                    return (false, "El espacio tiene actividades asociadas. Use force=true para eliminar.");

                // Delete actividades first
                _context.Actividades.RemoveRange(espacio.Actividades);
            }

            // Delete poblacion vinculada
            _context.EspacioPoblaciones.RemoveRange(espacio.PoblacionVinculada);

            // Delete espacio
            _context.Espacios.Remove(espacio);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, $"Error al eliminar el espacio: {ex.Message}");
        }
    }

    private EspacioResponseDto MapToResponseDto(EspacioEntity espacio)
    {
        return new EspacioResponseDto
        {
            Id = espacio.Id,
            Nombre = espacio.Nombre,
            Telefono = espacio.Telefono,
            TipoOrganizacion = espacio.TipoOrganizacion.ToTipoOrganizacionString(),
            Direccion = espacio.Direccion,
            Barrio = espacio.Barrio,
            Encargado = espacio.Encargado,
            PoblacionVinculada = espacio.PoblacionVinculada
                .Select(p => p.Poblacion.ToPoblacionString())
                .ToList(),
            DiasHorarios = espacio.DiasHorarios,
            ActividadesPrincipales = espacio.ActividadesPrincipales,
            ActividadesSecundarias = espacio.ActividadesSecundarias,
            Coordenadas = espacio.Coordenadas != null ? new CoordenadasDto
            {
                Lat = espacio.Coordenadas.Lat,
                Lng = espacio.Coordenadas.Lng
            } : null
        };
    }
}
