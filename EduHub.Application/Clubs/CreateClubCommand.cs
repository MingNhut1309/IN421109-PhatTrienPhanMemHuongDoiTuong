using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

public record CreateClubCommand(string Name, string Description);

public class CreateClubCommandHandler
{
    private const int MaxNameLength = 50;
    private readonly IClubRepository _repository;

    public CreateClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public async Task<Club> HandleAsync(CreateClubCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Tên CLB không được để trống.", nameof(command));

        var trimmedName = command.Name.Trim();
        if (trimmedName.Length > MaxNameLength)
            throw new ArgumentException($"Tên CLB tối đa {MaxNameLength} ký tự.", nameof(command));

        var club = Club.Create(trimmedName, command.Description?.Trim() ?? string.Empty);
        await _repository.AddAsync(club, ct);
        return club;
    }
}
