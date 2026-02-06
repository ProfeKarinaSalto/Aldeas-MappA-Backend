using System.ComponentModel.DataAnnotations;

namespace mapp.Entities;

/// <summary>
/// Entidad que representa una nota en la trayectoria de un USMYA
/// </summary>
public class NotaTrayectoriaEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IdActor { get; set; }

    [Required]
    public int IdUsmya { get; set; }

    [Required]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Observacion { get; set; }

    [Required]
    public DateOnly Fecha { get; set; }

    [Required]
    public TimeOnly Hora { get; set; }
}
