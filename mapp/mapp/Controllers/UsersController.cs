using mapp.DTOs;
using mapp.DTOs.Registrations;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services;
using mapp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de usuarios
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IRegistrationService _registrationService;

    public UsersController(IUserService userService, IRegistrationService registrationService)
    {
        _userService = userService;
        _registrationService = registrationService;
    }

    /// <summary>
    /// Registra un nuevo Agente en el sistema
    /// </summary>
    /// <param name="dto">Datos de registro del agente</param>
    /// <returns>Confirmación del registro</returns>
    /// <response code="200">Agente registrado exitosamente</response>
    /// <response code="400">Error en los datos de registro o usuario ya existe</response>
    [HttpPost("register/agente")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterAgente([FromBody] RegisterAgenteDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.RegisterAgenteAsync(dto);
        if (!result.Success)
            return BadRequest(result.Error);

        return Ok("Agente registrado exitosamente. Pendiente de aprobación.");
    }

    /// <summary>
    /// Registra un nuevo Efector en el sistema
    /// </summary>
    /// <param name="dto">Datos de registro del efector</param>
    /// <returns>Confirmación del registro</returns>
    /// <response code="200">Efector registrado exitosamente</response>
    /// <response code="400">Error en los datos de registro o usuario ya existe</response>
    [HttpPost("register/efector")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterEfector([FromBody] RegisterEfectorDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.RegisterEfectorAsync(dto);
        if (!result.Success)
            return BadRequest(result.Error);

        return Ok("Efector registrado exitosamente. Pendiente de aprobación.");
    }

    /// <summary>
    /// Registra un nuevo Referente Afectivo en el sistema
    /// </summary>
    /// <param name="dto">Datos de registro del referente</param>
    /// <returns>Confirmación del registro</returns>
    /// <response code="200">Referente registrado exitosamente</response>
    /// <response code="400">Error en los datos de registro o usuario ya existe</response>
    [HttpPost("register/referente")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterReferente([FromBody] RegisterReferenteDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.RegisterReferenteAsync(dto);
        if (!result.Success)
            return BadRequest(result.Error);

        return Ok("Referente registrado exitosamente. Pendiente de aprobación.");
    }

    /// <summary>
    /// Registra un referente afectivo junto con la persona USMyA asociada en un único paso.
    /// </summary>
    /// <param name="request">Datos del referente y de la persona USMyA.</param>
    /// <returns>Resultado del registro conjunto.</returns>
    /// <response code="201">Referente y USMyA registrados correctamente.</response>
    /// <response code="400">Error de validación o datos duplicados.</response>
    [HttpPost("register/referente-usmya")]
    [ProducesResponseType(typeof(RegistrationResultDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterReferenteConUsmya([FromBody] ReferenteUsmyaRegistrationDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _registrationService.RegisterReferenteWithUsmyaAsync(request);
        if (!result.Success)
            return BadRequest(result.Message);

        return Created(string.Empty, result);
    }

    /// <summary>
    /// Registra un nuevo usuario USMYA en el sistema
    /// </summary>
    /// <param name="dto">Datos de registro del usuario USMYA</param>
    /// <returns>Confirmación del registro</returns>
    /// <response code="200">Usuario USMYA registrado exitosamente</response>
    /// <response code="400">Error en los datos de registro o usuario ya existe</response>
    [HttpPost("register/usmya")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterUsmya([FromBody] RegisterUsmyaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.RegisterUsmyaAsync(dto);
        if (!result.Success)
            return BadRequest(result.Error);

        return Ok("Usuario USMYA registrado exitosamente.");
    }

    
    /// <summary>
    /// Verifica la cuenta de un usuario mediante código de verificación
    /// </summary>
    /// <param name="verifyDto">Datos de verificación del usuario</param>
    /// <returns>Confirmación de la verificación del usuario</returns>
    /// <response code="200">Usuario verificado exitosamente</response>
    /// <response code="400">Error en los datos de verificación o usuario no encontrado</response>
    
    
    [HttpPost("verify")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Verify([FromBody] VerifyDto verifyDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.VerifyUserAsync(verifyDto);
        
        if (!result)
            return BadRequest("Usuario no encontrado");

        return Ok("Usuario verificado exitosamente");
    }

    
    /// <summary>
    /// Autentica un usuario en el sistema
    /// </summary>
    /// <param name="loginDto">Credenciales de inicio de sesión</param>
    /// <returns>Confirmación del inicio de sesión</returns>
    /// <response code="200">Inicio de sesión exitoso</response>
    /// <response code="400">Error en los datos de inicio de sesión</response>
    /// <response code="401">Credenciales inválidas o usuario no verificado</response>
    /// <response code="403">Usuario no verificado</response>
    
    
    [HttpPost("login")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _userService.LoginUserDetailedAsync(loginDto);
        if (!result.Success && result.Error == "Credenciales inválidas")
            return Unauthorized(result.Error);
        if (!result.Success && result.Error == "Usuario no verificado")
            return StatusCode(StatusCodes.Status403Forbidden, result.Error);

        var user = await _userService.GetUserByEmailAsync(loginDto.Email);
        var token = _userService.GenerateJwtToken(user);
        return Ok(new { mensaje = "Inicio de sesión exitoso", token });
    }

    /// <summary>
    /// Obtiene todos los usuarios registrados (solo admin)
    /// </summary>
    /// <returns>Lista de usuarios</returns>
    /// <response code="200">Lista de usuarios obtenida exitosamente</response>
    /// <response code="401">No autenticado - Token JWT requerido</response>
    /// <response code="403">No autorizado - Solo administradores</response>
    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<UserListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// Asigna un rol a un usuario (solo admin)
    /// </summary>
    /// <param name="assignRoleDto">Email del usuario y rol a asignar</param>
    /// <returns>Resultado de la asignación de rol</returns>
    /// <response code="200">Rol asignado exitosamente</response>
    /// <response code="400">Error: Usuario no encontrado, rol inválido o datos incorrectos</response>
    /// <response code="401">No autenticado - Token JWT requerido</response>
    /// <response code="403">No autorizado - Solo administradores pueden asignar roles</response>
    /// <remarks>
    /// Roles válidos: admin, agente, referente, efector, usmya, default_user
    /// 
    /// Ejemplo de uso:
    /// 
    ///     POST /api/Users/assign-role
    ///     {
    ///         "email": "usuario@ejemplo.com",
    ///         "role": "agente"
    ///     }
    /// 
    /// </remarks>
    [HttpPost("assign-role")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto assignRoleDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!UserRoleHelper.IsValidRole(assignRoleDto.Role))
            return BadRequest($"Rol inválido. Roles válidos: {string.Join(", ", UserRoleHelper.GetValidRoles())}");

        var result = await _userService.AssignRoleAsync(assignRoleDto.Email, assignRoleDto.Role);
        if (!result.Success)
            return BadRequest(result.Error);

        return Ok($"Rol '{assignRoleDto.Role}' asignado exitosamente al usuario '{assignRoleDto.Email}'");
    }


    /// <summary>
    /// Elimina completamente un usuario por su ID (solo admin)
    /// </summary>
    /// <param name="id">ID del usuario a eliminar</param>
    /// <returns>Resultado de la operación</returns>
    /// <response code="200">Usuario eliminado exitosamente</response>
    /// <response code="401">No autenticado - Token JWT requerido</response>
    /// <response code="403">No autorizado - Solo administradores</response>
    /// <response code="404">Usuario no encontrado</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _userService.DeleteUserByIdAsync(id);
        if (!result)
            return NotFound("Usuario no encontrado");
        return Ok("Usuario eliminado exitosamente");
    }

    /// <summary>
    /// Obtiene el perfil del usuario autenticado
    /// </summary>
    /// <returns>Perfil del usuario</returns>
    /// <response code="200">Perfil obtenido exitosamente</response>
    /// <response code="401">No autenticado - Token JWT requerido</response>
    /// <response code="404">Usuario no encontrado</response>
    [HttpGet("profile")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized("Token inválido");

        var user = await _userService.GetUserByIdAsync(userId);
        if (user == null)
            return NotFound("Usuario no encontrado");

        var profileDto = _userService.MapToProfileDto(user);
        return Ok(profileDto);
    }

    /// <summary>
    /// Actualiza el perfil del usuario autenticado según su rol
    /// </summary>
    /// <param name="updateDto">Datos a actualizar</param>
    /// <returns>Resultado de la actualización</returns>
    /// <response code="200">Perfil actualizado exitosamente</response>
    /// <response code="400">Error en los datos de actualización</response>
    /// <response code="401">No autenticado - Token JWT requerido</response>
    /// <response code="404">Usuario no encontrado</response>
    /// <remarks>
    /// Los campos que pueden actualizarse dependen del rol del usuario:
    /// 
    /// - **default_user**: Nombre, Teléfono, Alias, datos personales básicos
    /// - **agente, referente, efector, usmya**: Además de lo anterior, puede actualizar Geolocalización, Espacio, TipoProfesional
    /// - **efector, usmya**: Además de lo anterior, puede actualizar EsEfector, EsETratante
    /// - **admin**: Puede actualizar todos los campos, incluidos CreadoPor y RequiereAprobacion
    /// 
    /// </remarks>
    [HttpPut("profile/update")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto updateDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized("Token inválido");

        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        if (string.IsNullOrEmpty(roleClaim) || !UserRoleHelper.TryParseRole(roleClaim, out var userRole))
            return Unauthorized("Rol inválido en el token");

        var result = await _userService.UpdateProfileAsync(userId, updateDto, userRole);
        if (!result.Success)
            return BadRequest(result.Error);

        return Ok("Perfil actualizado exitosamente");
    }
}