using EventManagementAPI.Models;
using EventManagementAPI.Repositories;

namespace EventManagementAPI.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IEventRepository _eventRepository;

    public BookingService(IBookingRepository bookingRepository, IEventRepository eventRepository)
    {
        _bookingRepository = bookingRepository;
        _eventRepository = eventRepository;
    }

    public async Task<(bool Success, string Message, Booking? Booking)> BookEventAsync(int userId, int eventId)
    {
        var existingEvent = await _eventRepository.GetEventByIdAsync(eventId);
        if (existingEvent == null)
            return (false, "Event not found.", null);

        if (await _bookingRepository.BookingExistsAsync(eventId, userId))
            return (false, "You have already booked this event.", null);

        var booking = new Booking
        {
            EventId = eventId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var createdBooking = await _bookingRepository.CreateBookingAsync(booking);
        createdBooking.Event = existingEvent;
        return (true, "Booking created successfully.", createdBooking);
    }

    public async Task<IEnumerable<Booking>> GetBookingsForUserAsync(int userId)
    {
        return await _bookingRepository.GetBookingsByUserIdAsync(userId);
    }
}
