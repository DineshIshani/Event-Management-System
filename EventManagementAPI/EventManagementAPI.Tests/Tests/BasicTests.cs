using NUnit.Framework;
using EventManagementAPI.Models;

namespace EventManagementAPI.Tests;

[TestFixture]
public class BasicTests
{
    [Test]
    public void EventModel_AssignsPropertiesCorrectly()
    {
        var evt = new Event
        {
            Id = 1,
            Title = "Sample Event",
            Description = "A test event",
            Location = "Test Venue",
            StartDate = new DateTime(2026, 6, 10)
        };

        Assert.That(evt.Id, Is.EqualTo(1));
        Assert.That(evt.Title, Is.EqualTo("Sample Event"));
        Assert.That(evt.Description, Is.EqualTo("A test event"));
        Assert.That(evt.Location, Is.EqualTo("Test Venue"));
        Assert.That(evt.StartDate, Is.EqualTo(new DateTime(2026, 6, 10)));
        Assert.That(evt.Bookings, Is.Empty);
    }

    [Test]
    public void BookingModel_AssignsPropertiesCorrectly()
    {
        var user = new User { Id = 1, Username = "tester", Email = "tester@example.com", PasswordHash = "hash", RoleId = 1, Role = new Role { Id = 1, Name = "User" } };
        var evt = new Event { Id = 2, Title = "Event 2", Description = "Another event", Location = "Venue", StartDate = new DateTime(2026, 6, 11) };

        var booking = new Booking
        {
            Id = 10,
            EventId = evt.Id,
            Event = evt,
            UserId = user.Id,
            User = user,
            CreatedAt = new DateTime(2026, 6, 10, 12, 0, 0)
        };

        Assert.That(booking.Id, Is.EqualTo(10));
        Assert.That(booking.EventId, Is.EqualTo(evt.Id));
        Assert.That(booking.Event, Is.SameAs(evt));
        Assert.That(booking.UserId, Is.EqualTo(user.Id));
        Assert.That(booking.User, Is.SameAs(user));
        Assert.That(booking.CreatedAt, Is.EqualTo(new DateTime(2026, 6, 10, 12, 0, 0)));
    }
}
