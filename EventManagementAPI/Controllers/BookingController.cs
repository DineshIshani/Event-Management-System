using EventManagementAPI.Models;
using EventManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] BookingRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Invalid user token." });

        var (success, message, booking) = await _bookingService.BookEventAsync(userId, request.EventId);
        if (!success)
            return BadRequest(new { message });

        var response = BookingResponse.FromBooking(booking!);
        return CreatedAtAction(nameof(GetUserBookings), new { }, response);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetUserBookings()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Invalid user token." });

        var bookings = await _bookingService.GetBookingsForUserAsync(userId);
        var response = bookings.Select(BookingResponse.FromBooking);
        return Ok(response);
    }
}
