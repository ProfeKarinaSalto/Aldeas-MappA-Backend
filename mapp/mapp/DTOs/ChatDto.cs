using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para crear un nuevo chat
/// </summary>
public class ChatRequest
{
    [Required(ErrorMessage = "El ID de USMYA es requerido")]
    public int IdUsmya { get; set; }

    [Required(ErrorMessage = "El tipo de chat es requerido")]
    [RegularExpression("^(general|tratante)$", ErrorMessage = "El tipo debe ser 'general' o 'tratante'")]
    public string Tipo { get; set; } = string.Empty;
}

/// <summary>
/// DTO de respuesta para chat
/// </summary>
public class ChatResponse
{
    public int Id { get; set; }
    public int IdUsmya { get; set; }
    public string Tipo { get; set; } = string.Empty;
}

/// <summary>
/// DTO para actualización parcial de chat
/// </summary>
public class ChatPartialRequest
{
    public int? IdUsmya { get; set; }

    [RegularExpression("^(general|tratante)$", ErrorMessage = "El tipo debe ser 'general' o 'tratante'")]
    public string? Tipo { get; set; }
}
