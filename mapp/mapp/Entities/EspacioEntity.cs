using System.ComponentModel.DataAnnotations;
using mapp.Entities.Enums;

namespace mapp.Entities;

public class EspacioEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    public TipoOrganizacionEnum TipoOrganizacion { get; set; }

    [Required]
    [MaxLength(300)]
    public string Direccion { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Barrio { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Encargado { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string DiasHorarios { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string ActividadesPrincipales { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string ActividadesSecundarias { get; set; } = string.Empty;

    public Coordenadas? Coordenadas { get; set; }

    // Navigation property
    public ICollection<ActividadEntity> Actividades { get; set; } = new List<ActividadEntity>();
    
    public ICollection<EspacioPoblacion> PoblacionVinculada { get; set; } = new List<EspacioPoblacion>();
}

public class Coordenadas
{
    public double Lat { get; set; }
    public double Lng { get; set; }
}

public class EspacioPoblacion
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EspacioId { get; set; }

    [Required]
    public PoblacionVinculadaEnum Poblacion { get; set; }

    public EspacioEntity Espacio { get; set; } = null!;
}
