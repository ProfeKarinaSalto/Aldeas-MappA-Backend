using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

public class CreateActividadDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [MaxLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es requerida")]
    [MaxLength(2000, ErrorMessage = "La descripción no puede exceder 2000 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El día es requerido")]
    public string Dia { get; set; } = string.Empty;

    [Required(ErrorMessage = "La hora es requerida")]
    public string Hora { get; set; } = string.Empty;

    public string? HoraFin { get; set; }

    [Required(ErrorMessage = "El responsable es requerido")]
    [MaxLength(200, ErrorMessage = "El responsable no puede exceder 200 caracteres")]
    public string Responsable { get; set; } = string.Empty;

    [Required(ErrorMessage = "El espacio es requerido")]
    public int EspacioId { get; set; }

    [Required(ErrorMessage = "El lugar es requerido")]
    [MaxLength(300, ErrorMessage = "El lugar no puede exceder 300 caracteres")]
    public string Lugar { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo esFija es requerido")]
    public bool EsFija { get; set; }
}

public class UpdateActividadDto
{
    [MaxLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
    public string? Nombre { get; set; }

    [MaxLength(2000, ErrorMessage = "La descripción no puede exceder 2000 caracteres")]
    public string? Descripcion { get; set; }

    public string? Dia { get; set; }

    public string? Hora { get; set; }

    public string? HoraFin { get; set; }

    [MaxLength(200, ErrorMessage = "El responsable no puede exceder 200 caracteres")]
    public string? Responsable { get; set; }

    public int? EspacioId { get; set; }

    [MaxLength(300, ErrorMessage = "El lugar no puede exceder 300 caracteres")]
    public string? Lugar { get; set; }

    public bool? EsFija { get; set; }
}

public class ActividadResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Dia { get; set; } = string.Empty;
    public string Hora { get; set; } = string.Empty;
    public string? HoraFin { get; set; }
    public string Responsable { get; set; } = string.Empty;
    public int EspacioId { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public bool EsFija { get; set; }
}
