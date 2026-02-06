using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mapp.Entities;

/// <summary>
/// Entidad de tabla intermedia que representa la relación entre Efector y Usmya
/// </summary>
public class EfectorUsmyaEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IdEfector { get; set; }

    [Required]
    public int IdUsmya { get; set; }

    // Propiedades de navegación
    [ForeignKey(nameof(IdUsmya))]
    public UsmyaEntity Usmya { get; set; } = null!;

    // TODO: [PENDIENTE - Requiere EfectorEntity] Agregar propiedad de navegación para Efector
    // MOTIVO: Actualmente no existe la entidad EfectorEntity en el proyecto.
    // CUANDO IMPLEMENTAR: Una vez que se cree EfectorEntity con su DbSet en ApplicationDbContext:
    //   1. Descomentar la siguiente propiedad de navegación
    //   2. Verificar que EfectorEntity tenga una propiedad Id (clave primaria)
    // CÓDIGO A DESCOMENTAR:
    // [ForeignKey(nameof(IdEfector))]
    // public EfectorEntity Efector { get; set; } = null!;
}
