using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de integrantes de chat
/// </summary>
[ApiController]
[Route("api/integrantes-chat")]
[Produces("application/json")]
// [Authorize] // Descomentar cuando la autenticación esté habilitada
public class IntegrantesChatController : ControllerBase
{
    private readonly IIntegrantesChatService _integrantesService;

    public IntegrantesChatController(IIntegrantesChatService integrantesService)
    {
        _integrantesService = integrantesService;
    }

    /// <summary>
    /// Obtiene todos los integrantes de chat
    /// </summary>
    /// <returns>Lista de integrantes</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<IntegranteChatResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _integrantesService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene un integrante por su ID
    /// </summary>
    /// <param name="id">ID del integrante</param>
    /// <returns>Datos del integrante</returns>
    /// <response code="200">Integrante encontrado</response>
    /// <response code="404">Integrante no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(IntegranteChatResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _integrantesService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todos los integrantes de un chat específico
    /// </summary>
    /// <param name="chatId">ID del chat</param>
    /// <returns>Lista de integrantes del chat</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("chat/{chatId}")]
    [ProducesResponseType(typeof(IEnumerable<IntegranteChatResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByChatId(int chatId)
    {
        var result = await _integrantesService.GetByChatIdAsync(chatId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todos los chats en los que participa un usuario
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    /// <returns>Lista de chats del usuario</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("usuario/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<IntegranteChatResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUserId(int userId)
    {
        var result = await _integrantesService.GetByUserIdAsync(userId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Verifica si un usuario es integrante de un chat
    /// </summary>
    /// <param name="chatId">ID del chat</param>
    /// <param name="userId">ID del usuario</param>
    /// <returns>True si el usuario es integrante, false en caso contrario</returns>
    /// <response code="200">Verificación exitosa</response>
    [HttpGet("existe")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Exists([FromQuery] int chatId, [FromQuery] int userId)
    {
        var result = await _integrantesService.ExistsAsync(chatId, userId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Agrega un integrante a un chat
    /// </summary>
    /// <param name="dto">Datos del integrante a agregar</param>
    /// <returns>Integrante agregado</returns>
    /// <response code="201">Integrante agregado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Chat no encontrado</response>
    /// <response code="409">El usuario ya es integrante del chat</response>
    [HttpPost]
    [ProducesResponseType(typeof(IntegranteChatResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddIntegrante([FromBody] IntegranteChatRequest dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _integrantesService.AddIntegranteAsync(dto);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("no existe") == true)
                return NotFound(new ProblemDetails 
                { 
                    Status = StatusCodes.Status404NotFound,
                    Detail = result.Error 
                });

            if (result.Error?.Contains("ya es integrante") == true)
                return Conflict(new ProblemDetails 
                { 
                    Status = StatusCodes.Status409Conflict,
                    Detail = result.Error 
                });

            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });
        }

        return CreatedAtAction(
            nameof(GetById), 
            new { id = result.Data!.Id }, 
            result.Data);
    }

    /// <summary>
    /// Elimina un integrante de un chat
    /// </summary>
    /// <param name="chatId">ID del chat (puede venir del query o body)</param>
    /// <param name="userId">ID del usuario (puede venir del query o body)</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Integrante eliminado exitosamente</response>
    /// <response code="404">Integrante no encontrado</response>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveIntegrante([FromQuery] int? chatId = null, [FromQuery] int? userId = null)
    {
        // Validar que se proporcionen ambos parámetros
        if (!chatId.HasValue || !userId.HasValue)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = "Debe proporcionar chatId y userId" 
            });

        var result = await _integrantesService.RemoveIntegranteAsync(chatId.Value, userId.Value);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }
}
