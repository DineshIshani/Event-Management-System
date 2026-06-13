using EventManagementAPI.Models;
using EventManagementAPI.Repositories;
using EventManagementAPI.Services;
using Moq;
using NUnit.Framework;

namespace EventManagementAPI.Tests;

[TestFixture]
public class BookingServiceTests
{
    private Mock<IBookingRepository> _bookingRepository = null!;
    private Mock<IEventRepository> _eventRepository = null!;
    private BookingService _bookingService = null!;

    [SetUp]
    public void SetUp()
    {
        _bookingRepository = new Mock<IBookingRepository>();
        _eventRepository = new Mock<IEventRepository>();
        _bookingService = new BookingService(_bookingRepository.Object, _eventRepository.Object);
    }

    [Test]
    public async Task BookEventAsync_ReturnsSuccess_WhenEventExistsAndNotAlreadyBooked()
    {
        var eventId = 3;
        var userId = 4;
        var existingEvent = new Event { Id = eventId, Title = "Event A", Description = "Test", Location = "Venue", StartDate = DateTime.UtcNow };
        var createdBooking = new Booking { Id = 12, EventId = eventId, UserId = userId, CreatedAt = DateTime.UtcNow, Event = existingEvent };

        _eventRepository.Setup(x => x.GetEventByIdAsync(eventId)).ReturnsAsync(existingEvent);
        _bookingRepository.Setup(x => x.BookingExistsAsync(eventId, userId)).ReturnsAsync(false);
        _bookingRepository.Setup(x => x.CreateBookingAsync(It.IsAny<Booking>())).ReturnsAsync(createdBooking);

        var result = await _bookingService.BookEventAsync(userId, eventId);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Booking, Is.Not.Null);
        Assert.That(result.Booking?.Event, Is.SameAs(existingEvent));
        Assert.That(result.Message, Is.EqualTo("Booking created successfully."));
    }

    [Test]
    public async Task BookEventAsync_ReturnsFailure_WhenEventDoesNotExist()
    {
        _eventRepository.Setup(x => x.GetEventByIdAsync(It.IsAny<int>())).ReturnsAsync((Event?)null);

        var result = await _bookingService.BookEventAsync(1, 99);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Is.EqualTo("Event not found."));
        Assert.That(result.Booking, Is.Null);
    }

    [Test]
    public async Task BookEventAsync_ReturnsFailure_WhenBookingAlreadyExists()
    {
        var eventId = 5;
        var userId = 7;

        _eventRepository.Setup(x => x.GetEventByIdAsync(eventId)).ReturnsAsync(new Event { Id = eventId, Title = "Event B", Description = "Test", Location = "Venue", StartDate = DateTime.UtcNow });
        _bookingRepository.Setup(x => x.BookingExistsAsync(eventId, userId)).ReturnsAsync(true);

        var result = await _bookingService.BookEventAsync(userId, eventId);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Is.EqualTo("You have already booked this event."));
        Assert.That(result.Booking, Is.Null);
    }
}
