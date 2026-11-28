using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private RegisterForEventCommandHandler CreateHandler() => new(
        _events.Object,
        _registrations.Object,
        _uow.Object,
        NullLogger<RegisterForEventCommandHandler>.Instance);

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        // Arrange
        var ev = Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(3), 10);
        var memberId = Guid.NewGuid();
        _events.Setup(e => e.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        _registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        _registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(false);
        _registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, default)).ReturnsAsync(2);

        // Act
        var dto = await CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        // Assert
        Assert.Equal(ev.Id, dto.EventId);
        Assert.Equal(memberId, dto.MemberId);
        Assert.Equal("Pending", dto.Status);
        _registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        _events.Setup(e => e.GetByIdAsync(eventId, default)).ReturnsAsync((Event?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(Guid.NewGuid(), eventId)));
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        // Arrange
        var ev = Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(3), 10);
        var memberId = Guid.NewGuid();
        _events.Setup(e => e.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        _registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        _registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        // Arrange
        var ev = Event.Create("Hackathon", Guid.NewGuid(), DateTime.UtcNow.AddDays(3), 2);
        var memberId = Guid.NewGuid();
        _events.Setup(e => e.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        _registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        _registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(false);
        _registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, default)).ReturnsAsync(2);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }
}
