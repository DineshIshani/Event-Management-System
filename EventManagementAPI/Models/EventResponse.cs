namespace EventManagementAPI.Models;

public class EventResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public string Location { get; set; } = null!;

    public static EventResponse FromEvent(Event evt)
    {
        return new EventResponse
        {
            Id = evt.Id,
            Title = evt.Title,
            Description = evt.Description,
            StartDate = evt.StartDate,
            Location = evt.Location
        };
    }
}
