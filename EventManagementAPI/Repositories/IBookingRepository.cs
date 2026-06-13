using EventManagementAPI.Models;

namespace EventManagementAPI.Repositories;

public interface IBookingRepository
{
    Task<Booking> CreateBookingAsync(Booking booking);
    Task<bool> BookingExistsAsync(int eventId, int userId);
    Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(int userId);
}
