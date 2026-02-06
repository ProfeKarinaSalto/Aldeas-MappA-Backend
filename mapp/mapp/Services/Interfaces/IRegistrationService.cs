using mapp.DTOs.Registrations;

namespace mapp.Services.Interfaces;

public interface IRegistrationService
{
    Task<RegistrationResultDto> RegisterReferenteWithUsmyaAsync(ReferenteUsmyaRegistrationDto request);
}
