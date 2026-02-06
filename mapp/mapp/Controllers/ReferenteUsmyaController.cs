using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using mapp.DTOs;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

/// <summary>
/// Controlador para la gestión de relaciones ReferenteUsmya
/// </summary>
[ApiController]
[Route("api/referenteusmya")]
[Produces("application/json")]
// [Authorize] // Descomentar cuando la autenticación esté habilitada
public class ReferenteUsmyaController : ControllerBase
{
    private readonly IReferenteUsmyaService _referenteUsmyaService;

    public ReferenteUsmyaController(IReferenteUsmyaService referenteUsmyaService)
    {
        _referenteUsmyaService = referenteUsmyaService;
    }

    /// <summary>
    /// Obtiene todas las relaciones ReferenteUsmya
    /// </summary>
    /// <returns>Lista de relaciones</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ReferenteUsmyaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _referenteUsmyaService.GetAllAsync();
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene una relación ReferenteUsmya por su ID
    /// </summary>
    /// <param name="id">ID de la relación</param>
    /// <returns>Datos de la relación</returns>
    /// <response code="200">Relación encontrada</response>
    /// <response code="404">Relación no encontrada</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ReferenteUsmyaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _referenteUsmyaService.GetByIdAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las relaciones por ID de Referente
    /// </summary>
    /// <param name="idReferente">ID del Referente</param>
    /// <returns>Lista de relaciones del Referente</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("referente/{idReferente}")]
    [ProducesResponseType(typeof(IEnumerable<ReferenteUsmyaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByIdReferente(int idReferente)
    {
        var result = await _referenteUsmyaService.GetByIdReferenteAsync(idReferente);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtiene todas las relaciones por ID de Usmya (getByIdEfector endpoint)
    /// </summary>
    /// <param name="idUsmya">ID del Usmya</param>
    /// <returns>Lista de relaciones del Usmya</returns>
    /// <response code="200">Lista obtenida exitosamente</response>
    [HttpGet("usmya/{idUsmya}")]
    [ProducesResponseType(typeof(IEnumerable<ReferenteUsmyaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByIdEfector(int idUsmya)
    {
        var result = await _referenteUsmyaService.GetByIdUsmyaAsync(idUsmya);
        
        if (!result.Success)
            return Problem(detail: result.Error, statusCode: StatusCodes.Status500InternalServerError);

        return Ok(result.Data);
    }

    /// <summary>
    /// Crea una nueva relación ReferenteUsmya
    /// </summary>
    /// <param name="dto">Datos de la relación a crear</param>
    /// <returns>Relación creada</returns>
    /// <response code="201">Relación creada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(ReferenteUsmyaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateReferenteUsmyaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _referenteUsmyaService.CreateAsync(dto);
        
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
    /// Actualiza una relación ReferenteUsmya existente
    /// </summary>
    /// <param name="id">ID de la relación a actualizar</param>
    /// <param name="dto">Datos a actualizar (parciales)</param>
    /// <returns>Relación actualizada</returns>
    /// <response code="200">Relación actualizada exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Relación no encontrada</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ReferenteUsmyaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateReferenteUsmyaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var result = await _referenteUsmyaService.UpdateAsync(id, dto);
        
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
    /// Elimina una relación ReferenteUsmya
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
        var result = await _referenteUsmyaService.DeleteAsync(id);
        
        if (!result.Success)
            return NotFound(new ProblemDetails 
            { 
                Status = StatusCodes.Status404NotFound,
                Detail = result.Error 
            });

        return NoContent();
    }
}
