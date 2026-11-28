using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;

namespace EduHub.Ch02.Services;

public interface IClubService
{
    Club CreateClub(string name, string description, string presidentEmail, NotificationChannel channel = NotificationChannel.Email);
    Member AddMember(Guid clubId, string name, string email);
    IReadOnlyList<Club> GetAllClubs();
}
