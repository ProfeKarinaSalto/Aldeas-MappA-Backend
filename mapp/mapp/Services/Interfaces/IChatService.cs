using mapp.DTOs;

namespace mapp.Services.Interfaces;

/// <summary>
/// Interfaz de servicio para operaciones de Chat
/// </summary>
public interface IChatService
{
    Task<(bool Success, ChatResponse? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<ChatResponse> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<ChatResponse> Data, string? Error)> GetByUsmyaIdAsync(int usmyaId);
    Task<(bool Success, IEnumerable<ChatResponse> Data, string? Error)> GetByTipoAsync(string tipo);
    Task<(bool Success, ChatResponse? Data, string? Error)> GetChatExistsAsync(int usmyaId, string? tipo = null);
    Task<(bool Success, ChatResponse? Data, string? Error)> CreateAsync(ChatRequest dto);
    Task<(bool Success, ChatResponse? Data, string? Error)> UpdateAsync(int id, ChatPartialRequest dto);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}
