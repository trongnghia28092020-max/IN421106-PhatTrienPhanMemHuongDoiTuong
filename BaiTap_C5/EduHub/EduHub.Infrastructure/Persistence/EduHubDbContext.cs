using EduHub.Domain.Entities;
using EduHub.Infrastructure.Auth;
using EduHub.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options)
    : IdentityDbContext<AppUser, AppRole, Guid>(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();
    public DbSet<CheckIn> CheckIns => Set<CheckIn>();
    public DbSet<RefreshTokenRecord> RefreshTokens => Set<RefreshTokenRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(x => x.Id);
            b.Property(x => x.StudentId).HasMaxLength(20).IsRequired();
            b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            b.Property(x => x.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(x => x.StudentId).IsUnique();
            b.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(150).IsRequired();
            b.Property(x => x.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(1000);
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
            b.Property(x => x.Status).HasMaxLength(30).IsRequired();
            b.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(x => x.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => new { x.MemberId, x.EventId }).IsUnique();
        });

        modelBuilder.Entity<CheckIn>(b =>
        {
            b.ToTable("check_ins");
            b.HasKey(x => x.Id);
            b.Property(x => x.CheckedInAt).IsRequired();
            b.HasIndex(x => x.RegistrationId).IsUnique();
            b.HasOne<Registration>()
                .WithOne()
                .HasForeignKey<CheckIn>(x => x.RegistrationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var clubs = new[]
        {
            Club.Create("CLB Lập trình", "Sinh hoạt lập trình, thi đấu thuật toán"),
            Club.Create("CLB Trí tuệ nhân tạo", "Học máy, dữ liệu và ứng dụng AI"),
            Club.Create("CLB An toàn thông tin", "CTF, bảo mật ứng dụng web")
        };

        Clubs.AddRange(clubs);

        var utcNow = DateTime.UtcNow;
        Events.AddRange(
            Event.Create("Workshop .NET 10", clubs[0].Id, utcNow.AddDays(14), 100),
            Event.Create("Hackathon nhỏ", clubs[1].Id, utcNow.AddDays(30), 2));

        Members.AddRange(
            Member.Create("SV001", "Nguyễn Văn An", "sv001@dthu.edu.vn"),
            Member.Create("SV002", "Trần Thị Bình", "sv002@dthu.edu.vn"),
            Member.Create("SV003", "Lê Minh Châu", "sv003@dthu.edu.vn"));

        await SaveChangesAsync(ct);
    }
}