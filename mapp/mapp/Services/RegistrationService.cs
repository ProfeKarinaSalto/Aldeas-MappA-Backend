using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using mapp.Data;
using mapp.DTOs.Registrations;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services.Interfaces;
using mapp.Validation;

namespace mapp.Services;

public class RegistrationService : IRegistrationService
{
    private readonly ApplicationDbContext _context;

    public RegistrationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RegistrationResultDto> RegisterReferenteWithUsmyaAsync(ReferenteUsmyaRegistrationDto request)
    {
        if (request.Referente is null || request.Usmya is null)
        {
            return new RegistrationResultDto
            {
                Success = false,
                Message = "Los datos del referente y de la persona USMyA son obligatorios."
            };
        }

        var email = request.Referente.Email.Trim().ToLowerInvariant();
        var nombreReferente = request.Referente.Nombre.Trim();
        var telefonoReferente = ValidationHelpers.NormalizeArgentinaPhone(request.Referente.Telefono);
        var dniUsmya = request.Usmya.Dni.Trim();
        var telefonoUsmya = ValidationHelpers.NormalizeArgentinaPhone(request.Usmya.Telefono);
        var fechaNacimientoUsmya = request.Usmya.FechaNacimiento.Date;

        if (await _context.Usuarios.AnyAsync(u => u.Email == email))
        {
            return new RegistrationResultDto
            {
                Success = false,
                Message = "El email ingresado ya se encuentra registrado."
            };
        }

        if (await _context.Referentes.AnyAsync(r => r.Nombre == nombreReferente))
        {
            return new RegistrationResultDto
            {
                Success = false,
                Message = "El nombre del referente ya está en uso."
            };
        }

        if (await _context.Usmyas.AnyAsync(u => u.Dni == dniUsmya))
        {
            return new RegistrationResultDto
            {
                Success = false,
                Message = "El DNI de la persona USMyA ya está registrado."
            };
        }

        if (telefonoReferente.Length != 10)
        {
            return new RegistrationResultDto
            {
                Success = false,
                Message = "El teléfono del referente debe contener 10 dígitos válidos para Argentina."
            };
        }

        if (telefonoUsmya.Length != 10)
        {
            return new RegistrationResultDto
            {
                Success = false,
                Message = "El teléfono de la persona USMyA debe contener 10 dígitos válidos para Argentina."
            };
        }

        if (fechaNacimientoUsmya >= DateTime.UtcNow.Date)
        {
            return new RegistrationResultDto
            {
                Success = false,
                Message = "La fecha de nacimiento de la persona USMyA debe ser anterior a la fecha actual."
            };
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Referente.Password);

            var referenteUser = new UserEntity
            {
                Email = email,
                PasswordHash = passwordHash,
                Nombre = nombreReferente,
                Telefono = telefonoReferente,
                Role = UserRoleEnum.Referente,
                IsVerified = false,
                Aprobado = false,
                RegistroConUsmya = true,
                RequiereAprobacion = true
            };

            _context.Usuarios.Add(referenteUser);
            await _context.SaveChangesAsync();

            var referente = new ReferenteAfectivoEntity
            {
                UserId = referenteUser.Id,
                Nombre = nombreReferente,
                Telefono = telefonoReferente,
                Estado = ApprovalStatusEnum.Pendiente,
                CreatedAt = DateTime.UtcNow
            };

            _context.Referentes.Add(referente);
            await _context.SaveChangesAsync();

            var usmya = new UsmyaEntity
            {
                ReferenteId = referente.Id,
                Nombre = request.Usmya.Nombre.Trim(),
                Dni = dniUsmya,
                Telefono = telefonoUsmya,
                FechaNacimiento = fechaNacimientoUsmya,
                Estado = ApprovalStatusEnum.Pendiente,
                CreadoPorUserId = referenteUser.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.Usmyas.Add(usmya);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new RegistrationResultDto
            {
                Success = true,
                Message = "Referente y USMyA registrados correctamente. Ambos quedan en estado Pendiente de aprobación.",
                ReferenteUserId = referenteUser.Id,
                ReferenteId = referente.Id,
                UsmyaId = usmya.Id
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return new RegistrationResultDto
            {
                Success = false,
                Message = $"No se pudo completar el registro. {ex.Message}"
            };
        }
    }
}
