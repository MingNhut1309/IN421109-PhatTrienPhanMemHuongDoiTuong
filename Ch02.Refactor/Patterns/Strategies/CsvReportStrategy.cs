using System.Text;

namespace EduHub.Ch02.Patterns.Strategies;

public class CsvReportStrategy : IReportStrategy
{
    public string Format(IEnumerable<ClubStat> stats)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ClubName,MemberCount,EventCount");
        foreach (var s in stats)
        {
            var safeName = s.ClubName.Contains(',') ? $"\"{s.ClubName.Replace("\"", "\"\"")}\"" : s.ClubName;
            sb.AppendLine($"{safeName},{s.MemberCount},{s.EventCount}");
        }
        return sb.ToString().TrimEnd();
    }
}
