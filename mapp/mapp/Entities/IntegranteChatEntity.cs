using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mapp.Entities;

/// <summary>
/// Entidad de tabla intermedia que representa la relación entre Chat y User
/// </summary>
public class IntegranteChatEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ChatId { get; set; }

    [Required]
    public int UserId { get; set; }

    // Propiedades de navegación
    [ForeignKey(nameof(ChatId))]
    public ChatEntity Chat { get; set; } = null!;

    // Nota: Navegación opcional a UserEntity si existe
    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }
}
