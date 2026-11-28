namespace EduHub.Ch02.Domain;

/// <summary>Sự kiện của CLB, kèm danh sách đăng ký và check-in.</summary>
public class Event
{
    public Guid Id { get; set; }
    public Guid ClubId { get; set; }
    public required string Title { get; set; }
    public DateTime Date { get; set; }

    public HashSet<Guid> RegisteredMemberIds { get; } = new();
    public HashSet<Guid> CheckedInMemberIds { get; } = new();

    public static Event Create(Guid clubId, string title, DateTime date)
    {
        if (clubId == Guid.Empty)
            throw new ArgumentException("Thiếu mã CLB.", nameof(clubId));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tiêu đề sự kiện không được để trống.", nameof(title));

        return new Event
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Title = title.Trim(),
            Date = date
        };
    }

    public bool Register(Guid memberId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("Thiếu mã thành viên.", nameof(memberId));

        return RegisteredMemberIds.Add(memberId);
    }

    public void CheckIn(Guid memberId)
    {
        if (!RegisteredMemberIds.Contains(memberId))
            throw new InvalidOperationException("Thành viên chưa đăng ký sự kiện này.");

        CheckedInMemberIds.Add(memberId);
    }

    public double AttendanceRate()
        => RegisteredMemberIds.Count == 0
            ? 0
            : (double)CheckedInMemberIds.Count / RegisteredMemberIds.Count * 100.0;
}
