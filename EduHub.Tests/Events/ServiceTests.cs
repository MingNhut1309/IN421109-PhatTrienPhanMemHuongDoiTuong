using EduHub.Application.Clubs;
using EduHub.Application.Common;
using EduHub.Application.Events;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Events;

public class ServiceTests
{
    [Fact]
    public async Task CreateEvent_WhenClubMissing_ThrowsBusinessRule()
    {
        // Arrange
        var clubs = new Mock<IClubRepository>();
        var events = new Mock<IEventRepository>();
        var regs = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();
        var clubId = Guid.NewGuid();
        clubs.Setup(c => c.ExistsAsync(clubId, default)).ReturnsAsync(false);

        var service = new EventService(events.Object, clubs.Object, regs.Object, uow.Object, NullLogger<EventService>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(new CreateEventCommand("Seminar", null, clubId, "Hội trường", DateTime.UtcNow.AddDays(2), 50)));
        uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task UpdateEvent_WhenCapacityBelowRegistered_ThrowsBusinessRule()
    {
        // Arrange
        var ev = Event.Create("Seminar", Guid.NewGuid(), DateTime.UtcNow.AddDays(2), 20);
        var clubs = new Mock<IClubRepository>();
        var events = new Mock<IEventRepository>();
        var regs = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();
        events.Setup(e => e.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        regs.Setup(r => r.CountActiveByEventIdAsync(ev.Id, default)).ReturnsAsync(10);

        var service = new EventService(events.Object, clubs.Object, regs.Object, uow.Object, NullLogger<EventService>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.UpdateAsync(ev.Id, new UpdateEventCommand("Seminar", null, null, DateTime.UtcNow.AddDays(3), 5)));
        uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task SearchClubs_NormalizesPagingAndMapsDtos()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Mô tả");
        var clubs = new Mock<IClubRepository>();
        var uow = new Mock<IUnitOfWork>();
        clubs.Setup(c => c.SearchAsync("tech", 0, 100, default))
            .ReturnsAsync(([club], 1));

        var service = new ClubService(clubs.Object, uow.Object);

        // Act
        var page = await service.SearchAsync(new SearchClubsQuery("tech", Page: 0, PageSize: 500));

        // Assert
        Assert.Equal(1, page.Page);
        Assert.Equal(100, page.PageSize);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);
        Assert.Equal("Tech Club", page.Items[0].Name);
    }

    [Fact]
    public async Task CancelRegistration_SetsStatusCancelledAndSaves()
    {
        // Arrange
        var reg = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        var regs = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();
        regs.Setup(r => r.GetAsync(reg.EventId, reg.Id, default)).ReturnsAsync(reg);

        var handler = new CancelRegistrationCommandHandler(regs.Object, uow.Object, NullLogger<CancelRegistrationCommandHandler>.Instance);

        // Act
        await handler.HandleAsync(reg.EventId, reg.Id);

        // Assert
        Assert.Equal("Cancelled", reg.Status);
        uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}
