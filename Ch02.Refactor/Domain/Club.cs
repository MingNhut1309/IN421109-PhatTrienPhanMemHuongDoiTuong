namespace EduHub.Ch02.Domain;

/// <summary>Câu lạc bộ sinh viên kèm các luật nghiệp vụ cơ bản.</summary>
public class Club
{
    public const int MaxMembers = 50;
    public const int MaxNameLength = 100;

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }

    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên CLB không được để trống.", nameof(name));

        var trimmedName = name.Trim();
        if (trimmedName.Length > MaxNameLength)
            throw new ArgumentException($"Tên CLB không được vượt quá {MaxNameLength} ký tự.", nameof(name));

        return new Club
        {
            Id = Guid.NewGuid(),
            Name = trimmedName,
            Description = description?.Trim() ?? string.Empty
        };
    }

    public bool HasRoom(int currentMemberCount)
        => currentMemberCount >= 0 && currentMemberCount < MaxMembers;
}
