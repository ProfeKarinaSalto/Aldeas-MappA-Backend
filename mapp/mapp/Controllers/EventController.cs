using Microsoft.AspNetCore.Mvc;
using mapp.Entities;
using mapp.Services.Interfaces;

namespace mapp.Controllers;

[ApiController]
[Route("api/events")]
public class EventController : ControllerBase
{
    private readonly IEventRepository _eventRepository;
    public EventController(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    [HttpGet]
    [Route("get_all_events")]
    public async Task<IActionResult> GetAllEvents()
    {
        var events = await _eventRepository.GetAllAsync();
        return Ok(events);
    }

    [HttpGet]
    [Route("get_event_by_id/{id}")]
    public async Task<IActionResult> GetEventById(int id)
    {
        var ev = await _eventRepository.GetByIdAsync(id);
        if (ev == null) return NotFound();
        return Ok(ev);
    }

    [HttpPost]
    [Route("create_event")]
    public async Task<IActionResult> CreateEvent([FromBody] EventEntity entity)
    {
        await _eventRepository.AddAsync(entity);
        return CreatedAtAction(nameof(GetEventById), new { id = entity.Id }, entity);
    }

    [HttpPut]
    [Route("update_event/{id}")]
    public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventEntity entity)
    {
        if (id != entity.Id) return BadRequest();
        await _eventRepository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete]
    [Route("delete_event/{id}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        await _eventRepository.DeleteAsync(id);
        return NoContent();
    }
}
