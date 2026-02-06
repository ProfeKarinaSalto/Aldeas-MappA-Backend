using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs.Registrations;

public class ReferenteUsmyaRegistrationDto
{
    [Required]
    public ReferenteRegistrationDto Referente { get; set; } = new();

    [Required]
    public UsmyaRegistrationDto Usmya { get; set; } = new();
}
