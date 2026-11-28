using System.Text;

namespace EduHub.Ch02.Patterns.Strategies;

public class ConsoleReportStrategy : IReportStrategy
{
    public string Format(IEnumerable<ClubStat> stats)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== BÁO CÁO CÂU LẠC BỘ ===");
        foreach (var s in stats)
        {
            sb.AppendLine($"- {s.ClubName} | Thành viên: {s.MemberCount} | Sự kiện: {s.EventCount}");
        }
        return sb.ToString().TrimEnd();
    }
}
