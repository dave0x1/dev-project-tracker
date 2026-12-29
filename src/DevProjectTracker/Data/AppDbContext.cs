using DevProjectTracker.Domain;
using Microsoft.EntityFrameworkCore;

namespace DevProjectTracker.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Phase> Phases => Set<Phase>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(project => project.Id);
            entity.Property(project => project.Name).IsRequired();
            entity.Property(project => project.Status).HasConversion<int>().IsRequired();
            entity.Property(project => project.CreatedAt).IsRequired();
            entity.Property(project => project.UpdatedAt).IsRequired();
        });

        modelBuilder.Entity<Phase>(entity =>
        {
            entity.HasKey(phase => phase.Id);
            entity.Property(phase => phase.Name).IsRequired();
            entity.Property(phase => phase.CreatedAt).IsRequired();
            entity.Property(phase => phase.UpdatedAt).IsRequired();

            entity.HasOne(phase => phase.Project)
                .WithMany(project => project.Phases)
                .HasForeignKey(phase => phase.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Supports loading a project's phases in creation order.
            entity.HasIndex(phase => new { phase.ProjectId, phase.CreatedAt });
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(task => task.Id);
            entity.Property(task => task.Title).IsRequired();
            entity.Property(task => task.Priority).HasConversion<int>().IsRequired();
            entity.Property(task => task.CreatedAt).IsRequired();
            entity.Property(task => task.UpdatedAt).IsRequired();

            entity.HasOne(task => task.Project)
                .WithMany(project => project.Tasks)
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(task => task.Phase)
                .WithMany(phase => phase.Tasks)
                .HasForeignKey(task => task.PhaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(task => task.ProjectId);
            entity.HasIndex(task => task.PhaseId);
        });
    }
}
