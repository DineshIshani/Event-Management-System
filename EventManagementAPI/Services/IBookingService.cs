using EventManagementAPI.Models;

namespace EventManagementAPI.Services;

public interface IBookingService
{
    Task<(bool Success, string Message, Booking? Booking)> BookEventAsync(int userId, int eventId);
    Task<IEnumerable<Booking>> GetBookingsForUserAsync(int userId);
}
