using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace mapp.Services;

/// <summary>
/// Implementación del servicio para operaciones de Chat
/// </summary>
public class ChatService : IChatService
{
    private readonly ApplicationDbContext _context;

    public ChatService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, ChatResponse? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _context.Chats.FindAsync(id);

            if (entity == null)
                return (false, null, "Chat no encontrado");

            var dto = MapToResponseDto(entity);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener el chat: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ChatResponse> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var entities = await _context.Chats.ToListAsync();
            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ChatResponse>(), $"Error al obtener los chats: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ChatResponse> Data, string? Error)> GetByUsmyaIdAsync(int usmyaId)
    {
        try
        {
            var entities = await _context.Chats
                .Where(c => c.IdUsmya == usmyaId)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ChatResponse>(), $"Error al obtener los chats: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<ChatResponse> Data, string? Error)> GetByTipoAsync(string tipo)
    {
        try
        {
            if (!ChatTipoHelper.TryParseTipo(tipo, out var tipoEnum))
                return (false, Enumerable.Empty<ChatResponse>(), "Tipo de chat inválido. Use 'general' o 'tratante'");

            var entities = await _context.Chats
                .Where(c => c.Tipo == tipoEnum)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<ChatResponse>(), $"Error al obtener los chats: {ex.Message}");
        }
    }

    public async Task<(bool Success, ChatResponse? Data, string? Error)> GetChatExistsAsync(int usmyaId, string? tipo = null)
    {
        try
        {
            IQueryable<ChatEntity> query = _context.Chats.Where(c => c.IdUsmya == usmyaId);

            if (!string.IsNullOrWhiteSpace(tipo))
            {
                if (!ChatTipoHelper.TryParseTipo(tipo, out var tipoEnum))
                    return (false, null, "Tipo de chat inválido. Use 'general' o 'tratante'");

                query = query.Where(c => c.Tipo == tipoEnum);
            }

            var entity = await query.FirstOrDefaultAsync();

            if (entity == null)
                return (true, null, null); // No existe, pero no es error

            var dto = MapToResponseDto(entity);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al verificar la existencia del chat: {ex.Message}");
        }
    }

    public async Task<(bool Success, ChatResponse? Data, string? Error)> CreateAsync(ChatRequest dto)
    {
        try
        {
            // Validar y parsear tipo
            if (!ChatTipoHelper.TryParseTipo(dto.Tipo, out var tipoEnum))
                return (false, null, "Tipo de chat inválido. Use 'general' o 'tratante'");

            // Validar ID positivo
            if (dto.IdUsmya <= 0)
                return (false, null, "El ID de USMYA debe ser un número positivo");

            // Verificar si ya existe un chat con el mismo usmya y tipo (unicidad opcional)
            var existingChat = await _context.Chats
                .FirstOrDefaultAsync(c => c.IdUsmya == dto.IdUsmya && c.Tipo == tipoEnum);

            if (existingChat != null)
                return (false, null, $"Ya existe un chat {dto.Tipo} para este USMYA");

            var entity = new ChatEntity
            {
                IdUsmya = dto.IdUsmya,
                Tipo = tipoEnum
            };

            _context.Chats.Add(entity);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al crear el chat: {ex.Message}");
        }
    }

    public async Task<(bool Success, ChatResponse? Data, string? Error)> UpdateAsync(int id, ChatPartialRequest dto)
    {
        try
        {
            var entity = await _context.Chats.FindAsync(id);

            if (entity == null)
                return (false, null, "Chat no encontrado");

            // Aplicar actualizaciones parciales
            if (dto.IdUsmya.HasValue)
            {
                if (dto.IdUsmya.Value <= 0)
                    return (false, null, "El ID de USMYA debe ser un número positivo");
                entity.IdUsmya = dto.IdUsmya.Value;
            }

            if (dto.Tipo != null)
            {
                if (!ChatTipoHelper.TryParseTipo(dto.Tipo, out var tipoEnum))
                    return (false, null, "Tipo de chat inválido. Use 'general' o 'tratante'");
                entity.Tipo = tipoEnum;
            }

            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al actualizar el chat: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        try
        {
            var entity = await _context.Chats.FindAsync(id);

            if (entity == null)
                return (false, "Chat no encontrado");

            _context.Chats.Remove(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar el chat: {ex.Message}");
        }
    }

    private ChatResponse MapToResponseDto(ChatEntity entity)
    {
        return new ChatResponse
        {
            Id = entity.Id,
            IdUsmya = entity.IdUsmya,
            Tipo = entity.Tipo.ToTipoString()
        };
    }
}
