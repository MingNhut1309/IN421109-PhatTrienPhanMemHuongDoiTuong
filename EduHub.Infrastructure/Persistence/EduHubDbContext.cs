using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(x => x.Id);
            b.Property(x => x.StudentId).HasMaxLength(20).IsRequired();
            b.HasIndex(x => x.StudentId).IsUnique();
            b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            b.Property(x => x.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(150).IsRequired();
            b.Property(x => x.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(2000);
            b.Property(x => x.Location).HasMaxLength(200);
            b.Property(x => x.Capacity).HasDefaultValue(100);
            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(x => x.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(x => x.Id);
            b.Property(x => x.Status).HasMaxLength(20).IsRequired();
            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(x => x.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => new { x.MemberId, x.EventId }).IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var techClub = Club.Create("CLB Lập trình", "Học tập và chia sẻ về .NET, Web và Cloud.");
        var aiClub = Club.Create("CLB Trí tuệ nhân tạo", "Nghiên cứu Machine Learning và dữ liệu.");
        var mediaClub = Club.Create("CLB Truyền thông", "Thiết kế, nhiếp ảnh và tổ chức sự kiện.");

        var workshop = Event.Create(
            "Workshop .NET 10 & Clean Architecture",
            techClub.Id,
            DateTime.UtcNow.AddDays(7),
            100,
            "Thực hành EF Core và PostgreSQL",
            "Phòng A101");

        var miniHackathon = Event.Create(
            "Mini Hackathon AI",
            aiClub.Id,
            DateTime.UtcNow.AddDays(14),
            2,
            "Sự kiện giới hạn 2 suất để thử nghiệp vụ đầy chỗ",
            "Phòng Lab B2");

        var m1 = Member.Create("SV001", "Nguyễn Văn An", "an.sv001@dthu.edu.vn");
        var m2 = Member.Create("SV002", "Trần Thị Bình", "binh.sv002@dthu.edu.vn");
        var m3 = Member.Create("SV003", "Lê Hoàng Cường", "cuong.sv003@dthu.edu.vn");

        Clubs.AddRange(techClub, aiClub, mediaClub);
        Events.AddRange(workshop, miniHackathon);
        Members.AddRange(m1, m2, m3);

        await SaveChangesAsync(ct);
    }
}
