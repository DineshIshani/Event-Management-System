using EventManagementAPI.Models;
using EventManagementAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventRepository _eventRepository;

    public EventsController(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents()
    {
        var events = await _eventRepository.GetAllEventsAsync();
        return Ok(events.Select(EventResponse.FromEvent));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEvent(int id)
    {
        var evt = await _eventRepository.GetEventByIdAsync(id);
        if (evt == null)
            return NotFound(new { message = "Event not found." });

        return Ok(EventResponse.FromEvent(evt));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> CreateEvent([FromBody] EventResponse request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var evt = new Event
        {
            Title = request.Title,
            Description = request.Description,
            StartDate = request.StartDate,
            Location = request.Location
        };

        var createdEvent = await _eventRepository.CreateEventAsync(evt);
        return CreatedAtAction(nameof(GetEvent), new { id = createdEvent.Id }, EventResponse.FromEvent(createdEvent));
    }
}
