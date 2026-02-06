using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mapp.Entities;

/// <summary>
/// Entidad de tabla intermedia que representa la relación entre Referente y Usmya
/// </summary>
public class ReferenteUsmyaEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IdUsmya { get; set; }

    [Required]
    public int IdReferente { get; set; }

    // Propiedades de navegación
    [ForeignKey(nameof(IdUsmya))]
    public UsmyaEntity Usmya { get; set; } = null!;

    [ForeignKey(nameof(IdReferente))]
    public ReferenteAfectivoEntity Referente { get; set; } = null!;
}
