using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de chats
/// </summary>
[ApiController]
[Route("api/chats")]
[Produces("application/json")]
// [Authorize] // Descomentar cuando la autenticación esté habilitada
public class ChatsController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatsController(IChatService chatService)
    {
        _chatService = chatService;
    }

    /// <summary>
    /// Obtiene todos los chats
    /// </summary>
    /// <returns>Lista de chats</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ChatResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _chatService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene un chat por su ID
    /// </summary>
    /// <param name="id">ID del chat</param>
    /// <returns>Datos del chat</returns>
    /// <response code="200">Chat encontrado</response>
    /// <response code="404">Chat no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _chatService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todos los chats de un USMYA específico
    /// </summary>
    /// <param name="usmyaId">ID del USMYA</param>
    /// <returns>Lista de chats del USMYA</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("usmya/{usmyaId}")]
    [ProducesResponseType(typeof(IEnumerable<ChatResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUsmyaId(int usmyaId)
    {
        var result = await _chatService.GetByUsmyaIdAsync(usmyaId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todos los chats de un tipo específico
    /// </summary>
    /// <param name="tipo">Tipo de chat (general o tratante)</param>
    /// <returns>Lista de chats del tipo especificado</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="400">Tipo inválido</response>
    [HttpGet("tipo/{tipo}")]
    [ProducesResponseType(typeof(IEnumerable<ChatResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByTipo(string tipo)
    {
        var result = await _chatService.GetByTipoAsync(tipo);
        
        if (!result.Success)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Verifica si existe un chat para un USMYA y tipo específico
    /// </summary>
    /// <param name="usmyaId">ID del USMYA</param>
    /// <param name="tipo">Tipo de chat (opcional: general o tratante)</param>
    /// <returns>Chat si existe, null si no existe</returns>
    /// <response code="200">Verificación exitosa</response>
    /// <response code="400">Tipo inválido</response>
    [HttpGet("existe/{usmyaId}")]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetChatExists(int usmyaId, [FromQuery] string? tipo = null)
    {
        var result = await _chatService.GetChatExistsAsync(usmyaId, tipo);
        
        if (!result.Success)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Crea un nuevo chat
    /// </summary>
    /// <param name="dto">Datos del chat a crear</param>
    /// <returns>Chat creado</returns>
    /// <response code="201">Chat creado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="409">Ya existe un chat con estos datos</response>
    [HttpPost]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] ChatRequest dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _chatService.CreateAsync(dto);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("Ya existe") == true)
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
    /// Actualiza un chat existente
    /// </summary>
    /// <param name="id">ID del chat a actualizar</param>
    /// <param name="dto">Datos a actualizar (parciales)</param>
    /// <returns>Chat actualizado</returns>
    /// <response code="200">Chat actualizado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Chat no encontrado</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] ChatPartialRequest dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _chatService.UpdateAsync(id, dto);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("no encontrado") == true)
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

        return Ok(result.Data);
    }

    /// <summary>
    /// Elimina un chat
    /// </summary>
    /// <param name="id">ID del chat a eliminar</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Chat eliminado exitosamente</response>
    /// <response code="404">Chat no encontrado</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _chatService.DeleteAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }
}
