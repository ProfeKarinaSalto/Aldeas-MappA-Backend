using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace mapp.Services;

/// <summary>
/// Implementación del servicio para operaciones de Mensajes
/// </summary>
public class MensajesService : IMensajesService
{
    private readonly ApplicationDbContext _context;

    public MensajesService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, MensajeResponse? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _context.Mensajes.FindAsync(id);

            if (entity == null)
                return (false, null, "Mensaje no encontrado");

            var dto = MapToResponseDto(entity);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener el mensaje: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<MensajeResponse> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var entities = await _context.Mensajes.ToListAsync();
            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<MensajeResponse>(), $"Error al obtener los mensajes: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<MensajeResponse> Data, string? Error)> GetByChatIdAsync(int chatId)
    {
        try
        {
            var entities = await _context.Mensajes
                .Where(m => m.ChatId == chatId)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<MensajeResponse>(), $"Error al obtener los mensajes: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<MensajeResponse> Data, string? Error)> GetByChatIdOrdenadosAsync(int chatId)
    {
        try
        {
            var entities = await _context.Mensajes
                .Where(m => m.ChatId == chatId)
                .OrderByDescending(m => m.Fecha)
                .ThenByDescending(m => m.Hora)
                .ThenByDescending(m => m.Id)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<MensajeResponse>(), $"Error al obtener los mensajes: {ex.Message}");
        }
    }

    public async Task<(bool Success, MensajeResponse? Data, string? Error)> EnviarMensajeAsync(MensajeRequest dto)
    {
        try
        {
            // Validar que el chat existe
            var chatExists = await _context.Chats.AnyAsync(c => c.Id == dto.IdChat);
            if (!chatExists)
                return (false, null, "El chat especificado no existe");

            // Validar y parsear fecha
            if (!DateOnly.TryParseExact(dto.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
                return (false, null, "Fecha inválida. Use formato YYYY-MM-DD");

            // Validar y parsear hora
            if (!TimeOnly.TryParseExact(dto.Hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var hora))
                return (false, null, "Hora inválida. Use formato HH:mm");

            // Validar ID positivo
            if (dto.IdEmisor <= 0)
                return (false, null, "El ID del emisor debe ser un número positivo");

            var entity = new MensajeEntity
            {
                Descripcion = dto.Descripcion,
                IdEmisor = dto.IdEmisor,
                ChatId = dto.IdChat,
                Fecha = fecha,
                Hora = hora
            };

            _context.Mensajes.Add(entity);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al enviar el mensaje: {ex.Message}");
        }
    }

    private MensajeResponse MapToResponseDto(MensajeEntity entity)
    {
        return new MensajeResponse
        {
            Id = entity.Id,
            Descripcion = entity.Descripcion,
            IdEmisor = entity.IdEmisor,
            IdChat = entity.ChatId,
            Fecha = entity.Fecha.ToString("yyyy-MM-dd"),
            Hora = entity.Hora.ToString("HH:mm")
        };
    }
}
