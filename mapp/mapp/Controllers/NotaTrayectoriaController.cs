using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;
using System.Globalization;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de notas de trayectoria
/// </summary>
[ApiController]
[Route("api/notas-trayectoria")]
[Produces("application/json")]
// [Authorize] // Descomentar cuando la autenticación esté habilitada
public class NotaTrayectoriaController : ControllerBase
{
    private readonly INotaTrayectoriaService _notaTrayectoriaService;

    public NotaTrayectoriaController(INotaTrayectoriaService notaTrayectoriaService)
    {
        _notaTrayectoriaService = notaTrayectoriaService;
    }

    /// <summary>
    /// Obtiene todas las notas de trayectoria
    /// </summary>
    /// <returns>Lista de notas</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<NotaTrayectoriaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _notaTrayectoriaService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene una nota de trayectoria por su ID
    /// </summary>
    /// <param name="id">ID de la nota</param>
    /// <returns>Datos de la nota</returns>
    /// <response code="200">Nota encontrada</response>
    /// <response code="404">Nota no encontrada</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(NotaTrayectoriaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _notaTrayectoriaService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las notas de un USMYA específico
    /// </summary>
    /// <param name="usmyaId">ID del USMYA</param>
    /// <returns>Lista de notas del USMYA</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("usmya/{usmyaId}")]
    [ProducesResponseType(typeof(IEnumerable<NotaTrayectoriaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUsmyaId(int usmyaId)
    {
        var result = await _notaTrayectoriaService.GetByUsmyaIdAsync(usmyaId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las notas de un actor específico
    /// </summary>
    /// <param name="actorId">ID del actor</param>
    /// <returns>Lista de notas del actor</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("actor/{actorId}")]
    [ProducesResponseType(typeof(IEnumerable<NotaTrayectoriaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByActorId(int actorId)
    {
        var result = await _notaTrayectoriaService.GetByActorIdAsync(actorId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene notas de un USMYA en un rango de fechas
    /// </summary>
    /// <param name="usmyaId">ID del USMYA</param>
    /// <param name="startDate">Fecha de inicio (YYYY-MM-DD)</param>
    /// <param name="endDate">Fecha de fin (YYYY-MM-DD)</param>
    /// <returns>Lista de notas en el rango de fechas</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="400">Fechas inválidas</response>
    [HttpGet("rango-fechas/{usmyaId}")]
    [ProducesResponseType(typeof(IEnumerable<NotaTrayectoriaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByRangoFechas(int usmyaId, [FromQuery] string startDate, [FromQuery] string endDate)
    {
        if (!DateOnly.TryParseExact(startDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = "Fecha de inicio inválida. Use formato YYYY-MM-DD" 
            });

        if (!DateOnly.TryParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = "Fecha de fin inválida. Use formato YYYY-MM-DD" 
            });

        var result = await _notaTrayectoriaService.GetByRangoFechasAsync(usmyaId, start, end);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene las notas más recientes de un USMYA
    /// </summary>
    /// <param name="usmyaId">ID del USMYA</param>
    /// <param name="limit">Cantidad máxima de notas a retornar (default: 5)</param>
    /// <returns>Lista de notas recientes</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("recientes/{usmyaId}")]
    [ProducesResponseType(typeof(IEnumerable<NotaTrayectoriaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecientes(int usmyaId, [FromQuery] int limit = 5)
    {
        var result = await _notaTrayectoriaService.GetRecientesAsync(usmyaId, limit);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Crea una nueva nota de trayectoria
    /// </summary>
    /// <param name="dto">Datos de la nota a crear</param>
    /// <returns>Nota creada</returns>
    /// <response code="201">Nota creada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(NotaTrayectoriaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] NotaTrayectoriaRequest dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _notaTrayectoriaService.CreateAsync(dto);
        
        if (!result.Success)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });

        return CreatedAtAction(
            nameof(GetById), 
            new { id = result.Data!.Id }, 
            result.Data);
    }

    /// <summary>
    /// Actualiza una nota de trayectoria existente
    /// </summary>
    /// <param name="id">ID de la nota a actualizar</param>
    /// <param name="dto">Datos a actualizar (parciales)</param>
    /// <returns>Nota actualizada</returns>
    /// <response code="200">Nota actualizada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Nota no encontrada</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(NotaTrayectoriaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] NotaTrayectoriaPartialRequest dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _notaTrayectoriaService.UpdateAsync(id, dto);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("no encontrad") == true)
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
    /// Elimina una nota de trayectoria
    /// </summary>
    /// <param name="id">ID de la nota a eliminar</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Nota eliminada exitosamente</response>
    /// <response code="404">Nota no encontrada</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _notaTrayectoriaService.DeleteAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }
}
