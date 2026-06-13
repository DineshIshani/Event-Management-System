using EventManagementAPI.Models;

namespace EventManagementAPI.Repositories;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetAllEventsAsync();
    Task<Event?> GetEventByIdAsync(int id);
    Task<Event> CreateEventAsync(Event evt);
}
