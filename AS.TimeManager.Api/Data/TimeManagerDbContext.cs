namespace AS.TimeManager.Api.Data;
using AS.TimeManager.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class TimeManagerDbContext : IdentityDbContext<ApplicationUser>
{
    public TimeManagerDbContext(DbContextOptions<TimeManagerDbContext> options) : base(options)
    {
    }

    public DbSet<TimeEntry> TimeEntries { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Project> Projects { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure ApplicationUser entity
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("datetime('now')");
        });

        // Configure TimeEntry entity
        modelBuilder.Entity<TimeEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("datetime('now')");

            // Configure relationship with Project
            entity.HasOne(e => e.Project)
                  .WithMany(p => p.TimeEntries)
                  .HasForeignKey(e => e.ProjectId)
                  .OnDelete(DeleteBehavior.SetNull);

            // Configure relationship with User
            entity.HasOne(e => e.User)
                  .WithMany(u => u.TimeEntries)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Index for better query performance
            entity.HasIndex(e => e.StartTime);
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.UserId);
        });

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Color).HasMaxLength(7);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("datetime('now')");

            // Unique constraint on category name
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Configure Project entity
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Color).HasMaxLength(7);
            entity.Property(e => e.ClientName).HasMaxLength(200);
            entity.Property(e => e.ProjectCode).HasMaxLength(100);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("datetime('now')");

            // Configure relationship with User
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Projects)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint on project code if specified (per user)
            entity.HasIndex(e => new { e.ProjectCode, e.UserId }).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.IsArchived);
            entity.HasIndex(e => e.UserId);
        });

        // Seed default categories with static dates
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", Description = "Work related activities", Color = "#2563eb", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 2, Name = "Personal", Description = "Personal activities", Color = "#16a34a", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 3, Name = "Learning", Description = "Learning and development", Color = "#dc2626", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 4, Name = "Break", Description = "Breaks and rest", Color = "#9333ea", CreatedAt = seedDate, UpdatedAt = seedDate }
        );
    }
}