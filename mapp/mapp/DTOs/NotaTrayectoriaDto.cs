using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para crear una nueva nota de trayectoria
/// </summary>
public class NotaTrayectoriaRequest
{
    [Required(ErrorMessage = "El ID del actor es requerido")]
    public int IdActor { get; set; }

    [Required(ErrorMessage = "El ID de USMYA es requerido")]
    public int IdUsmya { get; set; }

    [Required(ErrorMessage = "El título es requerido")]
    [StringLength(200, ErrorMessage = "El título no puede exceder los 200 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "La observación no puede exceder los 1000 caracteres")]
    public string? Observacion { get; set; }

    [Required(ErrorMessage = "La fecha es requerida")]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe estar en formato YYYY-MM-DD")]
    public string Fecha { get; set; } = string.Empty;

    [Required(ErrorMessage = "La hora es requerida")]
    [RegularExpression(@"^([01]\d|2[0-3]):([0-5]\d)$", ErrorMessage = "La hora debe estar en formato HH:mm")]
    public string Hora { get; set; } = string.Empty;
}

/// <summary>
/// DTO de respuesta para nota de trayectoria
/// </summary>
public class NotaTrayectoriaResponse
{
    public int Id { get; set; }
    public int IdActor { get; set; }
    public int IdUsmya { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Observacion { get; set; }
    public string Fecha { get; set; } = string.Empty;
    public string Hora { get; set; } = string.Empty;
}

/// <summary>
/// DTO para actualización parcial de nota de trayectoria
/// </summary>
public class NotaTrayectoriaPartialRequest
{
    public int? IdActor { get; set; }

    public int? IdUsmya { get; set; }

    [StringLength(200, ErrorMessage = "El título no puede exceder los 200 caracteres")]
    public string? Titulo { get; set; }

    [StringLength(1000, ErrorMessage = "La observación no puede exceder los 1000 caracteres")]
    public string? Observacion { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe estar en formato YYYY-MM-DD")]
    public string? Fecha { get; set; }

    [RegularExpression(@"^([01]\d|2[0-3]):([0-5]\d)$", ErrorMessage = "La hora debe estar en formato HH:mm")]
    public string? Hora { get; set; }
}
