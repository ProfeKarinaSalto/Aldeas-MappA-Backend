using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de espacios
/// </summary>
[ApiController]
[Route("api/espacios")]
[Produces("application/json")]
public class EspaciosController : ControllerBase
{
    private readonly IEspacioService _espacioService;

    public EspaciosController(IEspacioService espacioService)
    {
        _espacioService = espacioService;
    }

    /// <summary>
    /// Obtiene todos los espacios
    /// </summary>
    /// <returns>Lista de espacios</returns>
    /// <response code="200">Lista de espacios obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EspacioResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllEspacios()
    {
        var result = await _espacioService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene un espacio por su ID
    /// </summary>
    /// <param name="id">ID del espacio</param>
    /// <returns>Datos del espacio</returns>
    /// <response code="200">Espacio encontrado</response>
    /// <response code="404">Espacio no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EspacioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEspacioById(int id)
    {
        var result = await _espacioService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Crea un nuevo espacio
    /// </summary>
    /// <param name="dto">Datos del espacio a crear</param>
    /// <returns>Espacio creado</returns>
    /// <response code="201">Espacio creado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(EspacioResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEspacio([FromBody] CreateEspacioDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _espacioService.CreateAsync(dto);
        
        if (!result.Success)
            return BadRequest(new ProblemDetails 
            { 
                Status = StatusCodes.Status400BadRequest,
                Detail = result.Error 
            });

        return CreatedAtAction(
            nameof(GetEspacioById), 
            new { id = result.Data!.Id }, 
            result.Data);
    }

    /// <summary>
    /// Actualiza un espacio existente
    /// </summary>
    /// <param name="id">ID del espacio a actualizar</param>
    /// <param name="dto">Datos a actualizar (parciales)</param>
    /// <returns>Espacio actualizado</returns>
    /// <response code="200">Espacio actualizado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Espacio no encontrado</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(EspacioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEspacio(int id, [FromBody] UpdateEspacioDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _espacioService.UpdateAsync(id, dto);
        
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
    /// Elimina un espacio
    /// </summary>
    /// <param name="id">ID del espacio a eliminar</param>
    /// <param name="force">Si es true, elimina las actividades asociadas</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="204">Espacio eliminado exitosamente</response>
    /// <response code="404">Espacio no encontrado</response>
    /// <response code="409">El espacio tiene actividades asociadas</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteEspacio(int id, [FromQuery] bool force = false)
    {
        var result = await _espacioService.DeleteAsync(id, force);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("no encontrado") == true)
                return NotFound(new ProblemDetails 
                { 
                    Status = StatusCodes.Status404NotFound,
                    Detail = result.Error 
                });

            return Conflict(new ProblemDetails 
            { 
                Status = StatusCodes.Status409Conflict,
                Detail = result.Error 
            });
        }

        return NoContent();
    }
}
