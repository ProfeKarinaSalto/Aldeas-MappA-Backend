using System.ComponentModel.DataAnnotations;
using mapp.Entities.Enums;

namespace mapp.Entities;

/// <summary>
/// Entidad que representa un chat asociado a un USMYA
/// </summary>
public class ChatEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IdUsmya { get; set; }

    [Required]
    public ChatTipoEnum Tipo { get; set; }

    // Propiedades de navegación
    public ICollection<MensajeEntity> Mensajes { get; set; } = new List<MensajeEntity>();
    public ICollection<IntegranteChatEntity> Integrantes { get; set; } = new List<IntegranteChatEntity>();
}
