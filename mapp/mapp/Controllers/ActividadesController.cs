using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de actividades
/// </summary>
[ApiController]
[Route("api/actividades")]
[Produces("application/json")]
public class ActividadesController : ControllerBase
{
    private readonly IActividadService _actividadService;

    public ActividadesController(IActividadService actividadService)
    {
        _actividadService = actividadService;
    }

    /// <summary>
    /// Obtiene todas las actividades
    /// </summary>
    /// <returns>Lista de actividades</returns>
    /// <response code="200">Lista de actividades obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ActividadResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllActividades()
    {
        var result = await _actividadService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene una actividad por su ID
    /// </summary>
    /// <param name="id">ID de la actividad</param>
    /// <returns>Datos de la actividad</returns>
    /// <response code="200">Actividad encontrada</response>
    /// <response code="404">Actividad no encontrada</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ActividadResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActividadById(int id)
    {
        var result = await _actividadService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las actividades de un espacio específico
    /// </summary>
    /// <param name="espacioId">ID del espacio</param>
    /// <returns>Lista de actividades del espacio</returns>
    /// <response code="200">Lista de actividades obtenida exitosamente</response>
    [HttpGet("espacio/{espacioId}")]
    [ProducesResponseType(typeof(IEnumerable<ActividadResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActividadesByEspacioId(int espacioId)
    {
        var result = await _actividadService.GetByEspacioIdAsync(espacioId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Crea una nueva actividad
    /// </summary>
    /// <param name="dto">Datos de la actividad a crear</param>
    /// <returns>Actividad creada</returns>
    /// <response code="201">Actividad creada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(ActividadResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateActividad([FromBody] CreateActividadDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _actividadService.CreateAsync(dto);
        
        if (!result.Success)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });

        return CreatedAtAction(
            nameof(GetActividadById), 
            new { id = result.Data!.Id }, 
            result.Data);
    }

    /// <summary>
    /// Actualiza una actividad existente
    /// </summary>
    /// <param name="id">ID de la actividad a actualizar</param>
    /// <param name="dto">Datos a actualizar (parciales)</param>
    /// <returns>Actividad actualizada</returns>
    /// <response code="200">Actividad actualizada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Actividad no encontrada</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ActividadResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateActividad(int id, [FromBody] UpdateActividadDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _actividadService.UpdateAsync(id, dto);
        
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
    /// Elimina una actividad
    /// </summary>
    /// <param name="id">ID de la actividad a eliminar</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Actividad eliminada exitosamente</response>
    /// <response code="404">Actividad no encontrada</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteActividad(int id)
    {
        var result = await _actividadService.DeleteAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }
}
