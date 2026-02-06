using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace mapp.DTOs;

public class AssignRoleDto
{
    /// <summary>
    /// Email del usuario al que se le asignará el rol
    /// </summary>
    /// <example>user@example.com</example>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Rol a asignar al usuario. Valores válidos: admin, agente, referente, efector, usmya, default_user
    /// </summary>
    /// <example>agente</example>
    [Required]
    public string Role { get; set; } = string.Empty;
}
