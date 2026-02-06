namespace mapp.DTOs.Registrations;

public class RegistrationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? ReferenteUserId { get; set; }
    public int? ReferenteId { get; set; }
    public int? UsmyaId { get; set; }
}
