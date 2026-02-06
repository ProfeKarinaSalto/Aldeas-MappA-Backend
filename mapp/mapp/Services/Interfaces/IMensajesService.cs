using mapp.DTOs;

namespace mapp.Services.Interfaces;

/// <summary>
/// Interfaz de servicio para operaciones de Mensajes
/// </summary>
public interface IMensajesService
{
    Task<(bool Success, MensajeResponse? Data, string? Error)> GetByIdAsync(int id);
    Task<(bool Success, IEnumerable<MensajeResponse> Data, string? Error)> GetAllAsync();
    Task<(bool Success, IEnumerable<MensajeResponse> Data, string? Error)> GetByChatIdAsync(int chatId);
    Task<(bool Success, IEnumerable<MensajeResponse> Data, string? Error)> GetByChatIdOrdenadosAsync(int chatId);
    Task<(bool Success, MensajeResponse? Data, string? Error)> EnviarMensajeAsync(MensajeRequest dto);
}
