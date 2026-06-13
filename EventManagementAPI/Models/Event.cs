namespace EventManagementAPI.Models;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public string Location { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
