using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace mapp.Services;

/// <summary>
/// Implementación del servicio para operaciones de IntegrantesChat
/// </summary>
public class IntegrantesChatService : IIntegrantesChatService
{
    private readonly ApplicationDbContext _context;

    public IntegrantesChatService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, IntegranteChatResponse? Data, string? Error)> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _context.IntegrantesChat.FindAsync(id);

            if (entity == null)
                return (false, null, "Integrante no encontrado");

            var dto = MapToResponseDto(entity);
            return (true, dto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al obtener el integrante: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<IntegranteChatResponse> Data, string? Error)> GetAllAsync()
    {
        try
        {
            var entities = await _context.IntegrantesChat.ToListAsync();
            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<IntegranteChatResponse>(), $"Error al obtener los integrantes: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<IntegranteChatResponse> Data, string? Error)> GetByChatIdAsync(int chatId)
    {
        try
        {
            var entities = await _context.IntegrantesChat
                .Where(i => i.ChatId == chatId)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<IntegranteChatResponse>(), $"Error al obtener los integrantes: {ex.Message}");
        }
    }

    public async Task<(bool Success, IEnumerable<IntegranteChatResponse> Data, string? Error)> GetByUserIdAsync(int userId)
    {
        try
        {
            var entities = await _context.IntegrantesChat
                .Where(i => i.UserId == userId)
                .ToListAsync();

            var dtos = entities.Select(MapToResponseDto);
            return (true, dtos, null);
        }
        catch (Exception ex)
        {
            return (false, Enumerable.Empty<IntegranteChatResponse>(), $"Error al obtener los integrantes: {ex.Message}");
        }
    }

    public async Task<(bool Success, bool Data, string? Error)> ExistsAsync(int chatId, int userId)
    {
        try
        {
            var exists = await _context.IntegrantesChat
                .AnyAsync(i => i.ChatId == chatId && i.UserId == userId);

            return (true, exists, null);
        }
        catch (Exception ex)
        {
            return (false, false, $"Error al verificar la existencia del integrante: {ex.Message}");
        }
    }

    public async Task<(bool Success, IntegranteChatResponse? Data, string? Error)> AddIntegranteAsync(IntegranteChatRequest dto)
    {
        try
        {
            // Validar que el chat existe
            var chatExists = await _context.Chats.AnyAsync(c => c.Id == dto.IdChat);
            if (!chatExists)
                return (false, null, "El chat especificado no existe");

            // Verificar si el integrante ya está en el chat
            var existingIntegrante = await _context.IntegrantesChat
                .FirstOrDefaultAsync(i => i.ChatId == dto.IdChat && i.UserId == dto.IdUser);

            if (existingIntegrante != null)
                return (false, null, "El usuario ya es integrante de este chat");

            var entity = new IntegranteChatEntity
            {
                ChatId = dto.IdChat,
                UserId = dto.IdUser
            };

            _context.IntegrantesChat.Add(entity);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(entity);
            return (true, responseDto, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error al agregar el integrante: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> RemoveIntegranteAsync(int chatId, int userId)
    {
        try
        {
            var entity = await _context.IntegrantesChat
                .FirstOrDefaultAsync(i => i.ChatId == chatId && i.UserId == userId);

            if (entity == null)
                return (false, "Integrante no encontrado en este chat");

            _context.IntegrantesChat.Remove(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar el integrante: {ex.Message}");
        }
    }

    private IntegranteChatResponse MapToResponseDto(IntegranteChatEntity entity)
    {
        return new IntegranteChatResponse
        {
            Id = entity.Id,
            IdChat = entity.ChatId,
            IdUser = entity.UserId
        };
    }
}
