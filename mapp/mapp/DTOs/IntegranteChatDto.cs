using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para agregar un integrante a un chat
/// </summary>
public class IntegranteChatRequest
{
    [Required(ErrorMessage = "El ID del chat es requerido")]
    public int IdChat { get; set; }

    [Required(ErrorMessage = "El ID del usuario es requerido")]
    public int IdUser { get; set; }
}

/// <summary>
/// DTO de respuesta para integrante de chat
/// </summary>
public class IntegranteChatResponse
{
    public int Id { get; set; }
    public int IdChat { get; set; }
    public int IdUser { get; set; }
}
