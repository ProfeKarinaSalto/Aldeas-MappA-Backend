using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mapp.Entities.Enums;

namespace mapp.Entities;

public class UsmyaEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(Referente))]
    public int ReferenteId { get; set; }

    public ReferenteAfectivoEntity Referente { get; set; } = null!;

    [Required]
    [MaxLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string Dni { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    public DateTime FechaNacimiento { get; set; }

    [Required]
    public ApprovalStatusEnum Estado { get; set; } = ApprovalStatusEnum.Pendiente;

    [Required]
    [ForeignKey(nameof(CreadoPorUser))]
    public int CreadoPorUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public UserEntity? CreadoPorUser { get; set; }
}
