using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de mensajes de chat
/// </summary>
[ApiController]
[Route("api/mensajes")]
[Produces("application/json")]
// [Authorize] // Descomentar cuando la autenticación esté habilitada
public class MensajesController : ControllerBase
{
    private readonly IMensajesService _mensajesService;

    public MensajesController(IMensajesService mensajesService)
    {
        _mensajesService = mensajesService;
    }

    /// <summary>
    /// Obtiene todos los mensajes
    /// </summary>
    /// <returns>Lista de mensajes</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MensajeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mensajesService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene un mensaje por su ID
    /// </summary>
    /// <param name="id">ID del mensaje</param>
    /// <returns>Datos del mensaje</returns>
    /// <response code="200">Mensaje encontrado</response>
    /// <response code="404">Mensaje no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MensajeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mensajesService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todos los mensajes de un chat
    /// </summary>
    /// <param name="chatId">ID del chat</param>
    /// <returns>Lista de mensajes del chat</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("chat/{chatId}")]
    [ProducesResponseType(typeof(IEnumerable<MensajeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByChatId(int chatId)
    {
        var result = await _mensajesService.GetByChatIdAsync(chatId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todos los mensajes de un chat ordenados por fecha y hora descendente
    /// </summary>
    /// <param name="chatId">ID del chat</param>
    /// <returns>Lista de mensajes ordenados (más recientes primero)</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("chat/{chatId}/ordenados")]
    [ProducesResponseType(typeof(IEnumerable<MensajeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByChatIdOrdenados(int chatId)
    {
        var result = await _mensajesService.GetByChatIdOrdenadosAsync(chatId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Envía un nuevo mensaje a un chat
    /// </summary>
    /// <param name="dto">Datos del mensaje a enviar</param>
    /// <returns>Mensaje enviado</returns>
    /// <response code="201">Mensaje enviado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Chat no encontrado</response>
    [HttpPost]
    [ProducesResponseType(typeof(MensajeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EnviarMensaje([FromBody] MensajeRequest dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _mensajesService.EnviarMensajeAsync(dto);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("no existe") == true)
                return NotFound(new ProblemDetails 
                { 
                    Status = StatusCodes.Status404NotFound,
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
}
