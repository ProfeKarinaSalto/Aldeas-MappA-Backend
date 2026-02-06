using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mapp.Entities.Enums;

namespace mapp.Entities;

public class ReferenteAfectivoEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    public UserEntity User { get; set; } = null!;

    [Required]
    [MaxLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    public ApprovalStatusEnum Estado { get; set; } = ApprovalStatusEnum.Pendiente;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public UsmyaEntity? Usmya { get; set; }
}
