namespace EventManagementAPI.Models;

public class BookingResponse
{
    public int Id { get; set; }
    public EventResponse Event { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public static BookingResponse FromBooking(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            Event = EventResponse.FromEvent(booking.Event),
            CreatedAt = booking.CreatedAt
        };
    }
}
