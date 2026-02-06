using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace mapp.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public UserService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<(bool Success, string Error)> RegisterAgenteAsync(RegisterAgenteDto dto)
    {
        var existingUser = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existingUser != null)
            return (false, "El usuario ya existe");

        if (!ValidatePassword(dto.Password))
            return (false, "La contraseña no cumple con los requisitos de seguridad");

        try
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new UserEntity
            {
                Email = dto.Email,
                PasswordHash = passwordHash,
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                Espacio = dto.Espacio,
                Role = UserRoleEnum.Agente,
                IsVerified = true, // Auto-verificado
                Aprobado = false // Requiere aprobación de admin
            };
            _context.Usuarios.Add(user);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            return (false, $"El registro falló: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Error)> RegisterEfectorAsync(RegisterEfectorDto dto)
    {
        var existingUser = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existingUser != null)
            return (false, "El usuario ya existe");

        if (!ValidatePassword(dto.Password))
            return (false, "La contraseña no cumple con los requisitos de seguridad");

        try
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new UserEntity
            {
                Email = dto.Email,
                PasswordHash = passwordHash,
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                Espacio = dto.Espacio,
                TipoProfesional = dto.TipoProfesional,
                EsEfector = true,
                EsETratante = dto.EsETratante,
                Role = UserRoleEnum.Efector,
                IsVerified = true,
                Aprobado = false
            };
            _context.Usuarios.Add(user);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            return (false, $"El registro falló: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Error)> RegisterReferenteAsync(RegisterReferenteDto dto)
    {
        var existingUser = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existingUser != null)
            return (false, "El usuario ya existe");

        if (!ValidatePassword(dto.Password))
            return (false, "La contraseña no cumple con los requisitos de seguridad");

        try
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new UserEntity
            {
                Email = dto.Email,
                PasswordHash = passwordHash,
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                RegistroConUsmya = dto.RegistroConUsmya,
                Role = UserRoleEnum.Referente,
                IsVerified = true,
                Aprobado = false
            };
            _context.Usuarios.Add(user);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            return (false, $"El registro falló: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Error)> RegisterUsmyaAsync(RegisterUsmyaDto dto)
    {
        // Si no se proporciona email, generarlo a partir del DNI
        string email = dto.Email ?? $"usmya_{dto.Dni}@mapp.system";

        var existingUser = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null)
            return (false, "El usuario ya existe");

        if (!ValidatePassword(dto.Password))
            return (false, "La contraseña no cumple con los requisitos de seguridad");

        try
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new UserEntity
            {
                Email = email,
                PasswordHash = passwordHash,
                Nombre = dto.Nombre,
                Dni = dto.Dni,
                FechaNacimiento = dto.FechaNacimiento,
                Telefono = dto.Telefono,
                DireccionResidencia = dto.DireccionResidencia,
                Alias = dto.Alias,
                GeneroAutoPercibido = dto.GeneroAutoPercibido,
                EstadoCivil = dto.EstadoCivil,
                ObraSocial = dto.ObraSocial,
                Geolocalizacion = dto.Geolocalizacion,
                CreadoPor = dto.CreadoPor,
                RequiereAprobacion = dto.RequiereAprobacion,
                Role = UserRoleEnum.Usmya,
                IsVerified = true,
                Aprobado = !dto.RequiereAprobacion // Si no requiere aprobación, se aprueba automáticamente
            };
            _context.Usuarios.Add(user);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            return (false, $"El registro falló: {ex.Message}");
        }
    }

    public async Task<bool> VerifyUserAsync(VerifyDto verifyDto)
    {
        var user = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == verifyDto.Id);

        if (user == null)
            return false;

        user.IsVerified = true;
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> LoginUserAsync(LoginDto loginDto)
    {
        var user = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == loginDto.Email);
        
        if (user == null || !user.IsVerified)
            return false;

        // verificamos por hash
        return BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
    }

    public async Task<(bool Success, string Error)> LoginUserDetailedAsync(LoginDto loginDto)
    {
        var user = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            return (false, "Credenciales inválidas");
        if (!user.IsVerified)
            return (false, "Usuario no verificado");
        return (true, string.Empty);
    }

    public async Task<UserEntity?> GetUserByEmailAsync(string email)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<UserEntity?> GetUserByIdAsync(int id)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
    }

    public static bool ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password)) return false;
        if (password.Length < 8 || password.Length > 16) return false;
        if (!password.Any(char.IsUpper)) return false;
        if (!password.Any(char.IsLower)) return false;
        if (!password.Any(ch => !char.IsLetterOrDigit(ch))) return false;
        return true;
    }

    public string GenerateJwtToken(UserEntity user)
    {
        var jwtConfig = _configuration.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtConfig["Key"]);
        
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Email),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToRoleString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(jwtConfig["ExpireHours"])),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = jwtConfig["Issuer"],
            Audience = jwtConfig["Audience"]
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public async Task<List<UserListDto>> GetAllUsersAsync()
    {
        var users = await _context.Usuarios.ToListAsync();
        return users.Select(u => MapToListDto(u)).ToList();
    }

    public async Task<(bool Success, string Error)> AssignRoleAsync(string email, string role)
    {
        if (!UserRoleHelper.IsValidRole(role))
            return (false, $"Rol inválido. Roles válidos: {string.Join(", ", UserRoleHelper.GetValidRoles())}");

        if (!UserRoleHelper.TryParseRole(role, out var roleEnum))
            return (false, "Error al parsear el rol");

        var user = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
            return (false, "Usuario no encontrado");

        user.Role = roleEnum;
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<bool> DeleteUserByIdAsync(int id)
    {
        var user = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
            return false;
        _context.Usuarios.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Error)> UpdateProfileAsync(int userId, UpdateProfileDto updateDto, UserRoleEnum userRole)
    {
        var user = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            return (false, "Usuario no encontrado");

        // Todos los usuarios pueden actualizar campos básicos
        if (updateDto.Nombre != null) user.Nombre = updateDto.Nombre;
        if (updateDto.Telefono != null) user.Telefono = updateDto.Telefono;
        if (updateDto.Alias != null) user.Alias = updateDto.Alias;

        // default_user y superiores: datos personales
        if (userRole >= UserRoleEnum.DefaultUser)
        {
            if (updateDto.Dni.HasValue) user.Dni = updateDto.Dni;
            if (updateDto.FechaNacimiento.HasValue) user.FechaNacimiento = updateDto.FechaNacimiento;
            if (updateDto.DireccionResidencia != null) user.DireccionResidencia = updateDto.DireccionResidencia;
            if (updateDto.GeneroAutoPercibido != null) user.GeneroAutoPercibido = updateDto.GeneroAutoPercibido;
            if (updateDto.EstadoCivil != null) user.EstadoCivil = updateDto.EstadoCivil;
            if (updateDto.ObraSocial != null) user.ObraSocial = updateDto.ObraSocial;
        }

        // agente, referente, efector, usmya, admin: datos de gestión y geolocalización
        if (userRole >= UserRoleEnum.Agente || userRole == UserRoleEnum.Referente || 
            userRole == UserRoleEnum.Efector || userRole == UserRoleEnum.Usmya || userRole == UserRoleEnum.Admin)
        {
            if (updateDto.Geolocalizacion != null) user.Geolocalizacion = updateDto.Geolocalizacion;
            if (updateDto.Espacio != null) user.Espacio = updateDto.Espacio;
            if (updateDto.TipoProfesional != null) user.TipoProfesional = updateDto.TipoProfesional;
        }

        // efector, usmya, admin: campos institucionales
        if (userRole == UserRoleEnum.Efector || userRole == UserRoleEnum.Usmya || userRole == UserRoleEnum.Admin)
        {
            if (updateDto.EsEfector.HasValue) user.EsEfector = updateDto.EsEfector;
            if (updateDto.EsETratante.HasValue) user.EsETratante = updateDto.EsETratante;
        }

        // Solo admin: campos administrativos
        if (userRole == UserRoleEnum.Admin)
        {
            if (updateDto.CreadoPor != null) user.CreadoPor = updateDto.CreadoPor;
            if (updateDto.RequiereAprobacion.HasValue) user.RequiereAprobacion = updateDto.RequiereAprobacion;
        }

        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public UserProfileDto MapToProfileDto(UserEntity user)
    {
        return new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role.ToRoleString(),
            IsVerified = user.IsVerified,
            Nombre = user.Nombre,
            Dni = user.Dni,
            FechaNacimiento = user.FechaNacimiento,
            Telefono = user.Telefono,
            DireccionResidencia = user.DireccionResidencia,
            Alias = user.Alias,
            GeneroAutoPercibido = user.GeneroAutoPercibido,
            EstadoCivil = user.EstadoCivil,
            ObraSocial = user.ObraSocial,
            Geolocalizacion = user.Geolocalizacion,
            CreadoPor = user.CreadoPor,
            RequiereAprobacion = user.RequiereAprobacion,
            Espacio = user.Espacio,
            TipoProfesional = user.TipoProfesional,
            EsEfector = user.EsEfector,
            EsETratante = user.EsETratante,
            RegistroConUsmya = user.RegistroConUsmya,
            Aprobado = user.Aprobado
        };
    }

    public UserListDto MapToListDto(UserEntity user)
    {
        return new UserListDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role.ToRoleString(), // Convertir enum a string
            IsVerified = user.IsVerified,
            Aprobado = user.Aprobado,
            Nombre = user.Nombre,
            Dni = user.Dni,
            FechaNacimiento = user.FechaNacimiento,
            Telefono = user.Telefono,
            DireccionResidencia = user.DireccionResidencia,
            Alias = user.Alias,
            GeneroAutoPercibido = user.GeneroAutoPercibido,
            EstadoCivil = user.EstadoCivil,
            ObraSocial = user.ObraSocial,
            Geolocalizacion = user.Geolocalizacion,
            CreadoPor = user.CreadoPor,
            RequiereAprobacion = user.RequiereAprobacion,
            Espacio = user.Espacio,
            TipoProfesional = user.TipoProfesional,
            EsEfector = user.EsEfector,
            EsETratante = user.EsETratante,
            RegistroConUsmya = user.RegistroConUsmya
        };
    }
}