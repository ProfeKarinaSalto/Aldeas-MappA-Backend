using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para enviar un nuevo mensaje
/// </summary>
public class MensajeRequest
{
    [Required(ErrorMessage = "La descripción es requerida")]
    [StringLength(2000, ErrorMessage = "La descripción no puede exceder los 2000 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El ID del emisor es requerido")]
    public int IdEmisor { get; set; }

    [Required(ErrorMessage = "El ID del chat es requerido")]
    public int IdChat { get; set; }

    [Required(ErrorMessage = "La fecha es requerida")]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe estar en formato YYYY-MM-DD")]
    public string Fecha { get; set; } = string.Empty;

    [Required(ErrorMessage = "La hora es requerida")]
    [RegularExpression(@"^([01]\d|2[0-3]):([0-5]\d)$", ErrorMessage = "La hora debe estar en formato HH:mm")]
    public string Hora { get; set; } = string.Empty;
}

/// <summary>
/// DTO de respuesta para mensaje
/// </summary>
public class MensajeResponse
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int IdEmisor { get; set; }
    public int IdChat { get; set; }
    public string Fecha { get; set; } = string.Empty;
    public string Hora { get; set; } = string.Empty;
}
