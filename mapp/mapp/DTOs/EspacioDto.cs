using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

public class CreateEspacioDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [MaxLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es requerido")]
    [MaxLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de organización es requerido")]
    public string TipoOrganizacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es requerida")]
    [MaxLength(300, ErrorMessage = "La dirección no puede exceder 300 caracteres")]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El barrio es requerido")]
    [MaxLength(200, ErrorMessage = "El barrio no puede exceder 200 caracteres")]
    public string Barrio { get; set; } = string.Empty;

    [Required(ErrorMessage = "El encargado es requerido")]
    [MaxLength(200, ErrorMessage = "El encargado no puede exceder 200 caracteres")]
    public string Encargado { get; set; } = string.Empty;

    [Required(ErrorMessage = "La población vinculada es requerida")]
    public List<string> PoblacionVinculada { get; set; } = new();

    [Required(ErrorMessage = "Los días y horarios son requeridos")]
    [MaxLength(500, ErrorMessage = "Los días y horarios no pueden exceder 500 caracteres")]
    public string DiasHorarios { get; set; } = string.Empty;

    [Required(ErrorMessage = "Las actividades principales son requeridas")]
    [MaxLength(1000, ErrorMessage = "Las actividades principales no pueden exceder 1000 caracteres")]
    public string ActividadesPrincipales { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Las actividades secundarias no pueden exceder 1000 caracteres")]
    public string ActividadesSecundarias { get; set; } = string.Empty;

    public CoordenadasDto? Coordenadas { get; set; }
}

public class UpdateEspacioDto
{
    public string? Nombre { get; set; }

    [MaxLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
    public string? Telefono { get; set; }

    public string? TipoOrganizacion { get; set; }

    [MaxLength(300, ErrorMessage = "La dirección no puede exceder 300 caracteres")]
    public string? Direccion { get; set; }

    [MaxLength(200, ErrorMessage = "El barrio no puede exceder 200 caracteres")]
    public string? Barrio { get; set; }

    [MaxLength(200, ErrorMessage = "El encargado no puede exceder 200 caracteres")]
    public string? Encargado { get; set; }

    public List<string>? PoblacionVinculada { get; set; }

    [MaxLength(500, ErrorMessage = "Los días y horarios no pueden exceder 500 caracteres")]
    public string? DiasHorarios { get; set; }

    [MaxLength(1000, ErrorMessage = "Las actividades principales no pueden exceder 1000 caracteres")]
    public string? ActividadesPrincipales { get; set; }

    [MaxLength(1000, ErrorMessage = "Las actividades secundarias no pueden exceder 1000 caracteres")]
    public string? ActividadesSecundarias { get; set; }

    public CoordenadasDto? Coordenadas { get; set; }
}

public class EspacioResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string TipoOrganizacion { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Barrio { get; set; } = string.Empty;
    public string Encargado { get; set; } = string.Empty;
    public List<string> PoblacionVinculada { get; set; } = new();
    public string DiasHorarios { get; set; } = string.Empty;
    public string ActividadesPrincipales { get; set; } = string.Empty;
    public string ActividadesSecundarias { get; set; } = string.Empty;
    public CoordenadasDto? Coordenadas { get; set; }
}

public class CoordenadasDto
{
    public double Lat { get; set; }
    public double Lng { get; set; }
}
