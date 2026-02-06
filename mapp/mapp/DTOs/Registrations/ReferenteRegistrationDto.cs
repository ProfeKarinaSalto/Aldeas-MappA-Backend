using System.ComponentModel.DataAnnotations;
using mapp.Validation.Attributes;

namespace mapp.DTOs.Registrations;

public class ReferenteRegistrationDto
{
    [Required]
    [MaxLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    [GmailEmail]
    public string Email { get; set; } = string.Empty;

    [Required]
    [ArgentinaPhone]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [StrongPassword]
    public string Password { get; set; } = string.Empty;
}
