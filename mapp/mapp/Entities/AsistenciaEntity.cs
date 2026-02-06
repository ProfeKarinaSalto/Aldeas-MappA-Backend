using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mapp.Entities.Enums;

namespace mapp.Entities;

public class AsistenciaEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IdActividad { get; set; }

    [Required]
    public int IdUser { get; set; }

    [Required]
    public EstadoAsistenciaEnum Estado { get; set; }

    [MaxLength(1000)]
    public string Observacion { get; set; } = string.Empty;

    // Navigation properties
    [ForeignKey(nameof(IdActividad))]
    public ActividadEntity Actividad { get; set; } = null!;

    [ForeignKey(nameof(IdUser))]
    public UserEntity User { get; set; } = null!;
}
