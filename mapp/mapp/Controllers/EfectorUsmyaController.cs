using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de relaciones EfectorUsmya
/// </summary>
[ApiController]
[Route("api/efectorusmya")]
[Produces("application/json")]
// [Authorize] // Descomentar cuando la autenticación esté habilitada
public class EfectorUsmyaController : ControllerBase
{
    private readonly IEfectorUsmyaService _efectorUsmyaService;

    public EfectorUsmyaController(IEfectorUsmyaService efectorUsmyaService)
    {
        _efectorUsmyaService = efectorUsmyaService;
    }

    /// <summary>
    /// Obtiene todas las relaciones EfectorUsmya
    /// </summary>
    /// <returns>Lista de relaciones</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EfectorUsmyaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _efectorUsmyaService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las relaciones por ID de Usmya
    /// </summary>
    /// <param name="usmyaId">ID del Usmya</param>
    /// <returns>Lista de relaciones del Usmya</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("usmya/{usmyaId}")]
    [ProducesResponseType(typeof(IEnumerable<EfectorUsmyaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUsmyaId(int usmyaId)
    {
        var result = await _efectorUsmyaService.GetByUsmyaIdAsync(usmyaId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las relaciones por ID de Efector
    /// </summary>
    /// <param name="efectorId">ID del Efector</param>
    /// <returns>Lista de relaciones del Efector</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("efector/{efectorId}")]
    [ProducesResponseType(typeof(IEnumerable<EfectorUsmyaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEfectorId(int efectorId)
    {
        var result = await _efectorUsmyaService.GetByEfectorIdAsync(efectorId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todos los usuarios Usmya asociados a un Efector
    /// </summary>
    /// <param name="efectorId">ID del Efector</param>
    /// <returns>Lista de usuarios Usmya</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("efector/{efectorId}/usmyausers")]
    [ProducesResponseType(typeof(IEnumerable<UsmyaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsmyaUsersByEfectorId(int efectorId)
    {
        var result = await _efectorUsmyaService.GetUsmyaUsersByEfectorIdAsync(efectorId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Crea una nueva relación EfectorUsmya
    /// </summary>
    /// <param name="dto">Datos de la relación a crear</param>
    /// <returns>Relación creada</returns>
    /// <response code="201">Relación creada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(EfectorUsmyaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEfectorUsmyaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _efectorUsmyaService.CreateAsync(dto);
        
        if (!result.Success)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });

        return Created($"/api/efectorusmya/{result.Data!.Id}", result.Data);
    }

    /// <summary>
    /// Elimina una relación EfectorUsmya por ID
    /// </summary>
    /// <param name="id">ID de la relación a eliminar</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Relación eliminada exitosamente</response>
    /// <response code="404">Relación no encontrada</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _efectorUsmyaService.DeleteAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }

    /// <summary>
    /// Elimina una relación EfectorUsmya por IDs de Efector y Usmya
    /// </summary>
    /// <param name="efectorId">ID del Efector</param>
    /// <param name="usmyaId">ID del Usmya</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Relación eliminada exitosamente</response>
    /// <response code="404">Relación no encontrada</response>
    [HttpDelete("efector/{efectorId}/usmya/{usmyaId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteByIds(int efectorId, int usmyaId)
    {
        var result = await _efectorUsmyaService.DeleteByIdsAsync(efectorId, usmyaId);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }
}
