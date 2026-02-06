using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mapp.Entities;

/// <summary>
/// Entidad que representa un mensaje en un chat
/// </summary>
public class MensajeEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(2000)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    public int IdEmisor { get; set; }

    [Required]
    public int ChatId { get; set; }

    [Required]
    public DateOnly Fecha { get; set; }

    [Required]
    public TimeOnly Hora { get; set; }

    // Propiedades de navegación
    [ForeignKey(nameof(ChatId))]
    public ChatEntity Chat { get; set; } = null!;
}
