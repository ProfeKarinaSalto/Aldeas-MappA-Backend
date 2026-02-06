using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para crear una nueva relación ReferenteUsmya
/// </summary>
public class CreateReferenteUsmyaDto
{
    [Required(ErrorMessage = "El ID de Usmya es requerido")]
    public int IdUsmya { get; set; }

    [Required(ErrorMessage = "El ID de Referente es requerido")]
    public int IdReferente { get; set; }
}

/// <summary>
/// DTO para actualizar una relación ReferenteUsmya existente
/// </summary>
public class UpdateReferenteUsmyaDto
{
    public int? IdUsmya { get; set; }

    public int? IdReferente { get; set; }
}

/// <summary>
/// DTO de respuesta para ReferenteUsmya
/// </summary>
public class ReferenteUsmyaResponseDto
{
    public int Id { get; set; }
    public int IdUsmya { get; set; }
    public int IdReferente { get; set; }
}
