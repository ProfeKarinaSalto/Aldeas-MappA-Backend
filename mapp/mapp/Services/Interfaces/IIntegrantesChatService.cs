using mapp.DTOs;

namespace mapp.Services.Interfaces;

/// <summary>
/// Interfaz de servicio para operaciones de IntegrantesChat
/// </summary>
public interface IIntegrantesChatService
{
    Task<(bool Success, IntegranteChatResponse? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<IntegranteChatResponse> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<IntegranteChatResponse> Data, string? Error)> GetByChatIdAsync(int chatId);
    Task<(bool Success, IEnumerable<IntegranteChatResponse> Data, string? Error)> GetByUserIdAsync(int userId);
    Task<(bool Success, bool Data, string? Error)> ExistsAsync(int chatId, int userId);
    Task<(bool Success, IntegranteChatResponse? Data, string? Error)> AddIntegranteAsync(IntegranteChatRequest dto);
    Task<(bool Success, string? Error)> RemoveIntegranteAsync(int chatId, int userId);
}
