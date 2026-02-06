using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mapp.Entities;

public class ActividadEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    public DateOnly Dia { get; set; }

    [Required]
    public TimeOnly Hora { get; set; }

    public TimeOnly? HoraFin { get; set; }

    [Required]
    [MaxLength(200)]
    public string Responsable { get; set; } = string.Empty;

    [Required]
    public int EspacioId { get; set; }

    [Required]
    [MaxLength(300)]
    public string Lugar { get; set; } = string.Empty;

    [Required]
    public bool EsFija { get; set; }

    // Navigation properties
    [ForeignKey(nameof(EspacioId))]
    public EspacioEntity Espacio { get; set; } = null!;

    public ICollection<AsistenciaEntity> Asistencias { get; set; } = new List<AsistenciaEntity>();
}
