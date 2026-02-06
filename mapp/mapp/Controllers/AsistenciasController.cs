using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de asistencias
/// </summary>
[ApiController]
[Route("api/asistencias")]
[Produces("application/json")]
public class AsistenciasController : ControllerBase
{
    private readonly IAsistenciaService _asistenciaService;

    public AsistenciasController(IAsistenciaService asistenciaService)
    {
        _asistenciaService = asistenciaService;
    }

    /// <summary>
    /// Obtiene todas las asistencias
    /// </summary>
    /// <returns>Lista de asistencias</returns>
    /// <response code="200">Lista de asistencias obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AsistenciaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAsistencias()
    {
        var result = await _asistenciaService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene una asistencia por su ID
    /// </summary>
    /// <param name="id">ID de la asistencia</param>
    /// <returns>Datos de la asistencia</returns>
    /// <response code="200">Asistencia encontrada</response>
    /// <response code="404">Asistencia no encontrada</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AsistenciaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsistenciaById(int id)
    {
        var result = await _asistenciaService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las asistencias de una actividad específica
    /// </summary>
    /// <param name="actividadId">ID de la actividad</param>
    /// <returns>Lista de asistencias de la actividad</returns>
    /// <response code="200">Lista de asistencias obtenida exitosamente</response>
    [HttpGet("actividad/{actividadId}")]
    [ProducesResponseType(typeof(IEnumerable<AsistenciaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsistenciasByActividadId(int actividadId)
    {
        var result = await _asistenciaService.GetByActividadIdAsync(actividadId);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las asistencias de un usuario específico
    /// </summary>
    /// <param name="idUser">ID del usuario</param>
    /// <returns>Lista de asistencias del usuario</returns>
    /// <response code="200">Lista de asistencias obtenida exitosamente</response>
    [HttpGet("user/{idUser}")]
    [ProducesResponseType(typeof(IEnumerable<AsistenciaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsistenciasByUserId(int idUser)
    {
        var result = await _asistenciaService.GetByUserIdAsync(idUser);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Crea una nueva asistencia
    /// </summary>
    /// <param name="dto">Datos de la asistencia a crear</param>
    /// <returns>Asistencia creada</returns>
    /// <response code="201">Asistencia creada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(AsistenciaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsistencia([FromBody] CreateAsistenciaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _asistenciaService.CreateAsync(dto);
        
        if (!result.Success)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });

        return CreatedAtAction(
            nameof(GetAsistenciaById), 
            new { id = result.Data!.Id }, 
            result.Data);
    }

    /// <summary>
    /// Actualiza una asistencia existente
    /// </summary>
    /// <param name="id">ID de la asistencia a actualizar</param>
    /// <param name="dto">Datos a actualizar (parciales)</param>
    /// <returns>Asistencia actualizada</returns>
    /// <response code="200">Asistencia actualizada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Asistencia no encontrada</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AsistenciaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsistencia(int id, [FromBody] UpdateAsistenciaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _asistenciaService.UpdateAsync(id, dto);
        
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
    /// Elimina una asistencia
    /// </summary>
    /// <param name="id">ID de la asistencia a eliminar</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Asistencia eliminada exitosamente</response>
    /// <response code="404">Asistencia no encontrada</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsistencia(int id)
    {
        var result = await _asistenciaService.DeleteAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }
}
