using GurukulPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GurukulPro.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<School> Schools => Set<School>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentDocument> StudentDocuments => Set<StudentDocument>();
    public DbSet<StudentMark> StudentMarks => Set<StudentMark>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<StaffExperience> StaffExperiences => Set<StaffExperience>();
    public DbSet<StaffAchievement> StaffAchievements => Set<StaffAchievement>();
    public DbSet<StaffSchedule> StaffSchedules => Set<StaffSchedule>();
    public DbSet<StaffAccess> StaffAccesses => Set<StaffAccess>();
    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<FeeType> FeeTypes => Set<FeeType>();
    public DbSet<FeeRecord> FeeRecords => Set<FeeRecord>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<BusRoute> BusRoutes => Set<BusRoute>();
    public DbSet<RouteStop> RouteStops => Set<RouteStop>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<AgendaEvent> AgendaEvents => Set<AgendaEvent>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Admission> Admissions => Set<Admission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<School>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.SchoolName).IsRequired().HasMaxLength(200);
            e.Property(x => x.AdminEmail).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.AdminEmail).IsUnique();
        });

        modelBuilder.Entity<Profile>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.School)
                .WithMany(s => s.Profiles)
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Student>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            e.Property(x => x.AdmissionNumber).IsRequired().HasMaxLength(50);
            e.Property(x => x.Class).IsRequired().HasMaxLength(50);
            e.Property(x => x.Section).IsRequired().HasMaxLength(10);
            e.HasOne(x => x.School)
                .WithMany(s => s.Students)
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<StudentDocument>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Student)
                .WithMany(s => s.Documents)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudentMark>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Student)
                .WithMany(s => s.Marks)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Staff>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            e.Property(x => x.EmployeeId).IsRequired().HasMaxLength(50);
            e.HasOne(x => x.School)
                .WithMany(s => s.Staff)
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<StaffExperience>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Staff)
                .WithMany(s => s.Experiences)
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffAchievement>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Staff)
                .WithMany(s => s.Achievements)
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffSchedule>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Staff)
                .WithMany(s => s.Schedule)
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FeeRecord>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.AmountDue).HasColumnType("decimal(18,2)");
            e.Property(x => x.AmountPaid).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Student)
                .WithMany(s => s.FeeRecords)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.FeeType)
                .WithMany(f => f.FeeRecords)
                .HasForeignKey(x => x.FeeTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FeeType>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Expense>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<BusRoute>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.BusNumber).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<RouteStop>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Route)
                .WithMany(r => r.Stops)
                .HasForeignKey(x => x.RouteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notice>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(500);
        });
    }
}
