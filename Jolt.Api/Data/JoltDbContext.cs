using Jolt.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Jolt.Api.Data;

public class JoltDbContext : DbContext
{
    public JoltDbContext(DbContextOptions<JoltDbContext> options)
        : base(options)
    {
    }

    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
    public DbSet<ExerciseMuscleGroup> ExerciseMuscleGroups => Set<ExerciseMuscleGroup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ExerciseMuscleGroup>()
            .HasKey(x => new { x.ExerciseId, x.MuscleGroupId });

        modelBuilder.Entity<ExerciseMuscleGroup>()
            .HasOne(x => x.Exercise)
            .WithMany(x => x.MuscleGroups)
            .HasForeignKey(x => x.ExerciseId);

        modelBuilder.Entity<ExerciseMuscleGroup>()
            .HasOne(x => x.MuscleGroup)
            .WithMany(x => x.ExerciseMuscleGroups)
            .HasForeignKey(x => x.MuscleGroupId);

        modelBuilder.Entity<Exercise>()
            .Property(x => x.Category)
            .HasConversion<string>();

        modelBuilder.Entity<Exercise>()
            .Property(x => x.Equipment)
            .HasConversion<string>();

        modelBuilder.Entity<ExerciseMuscleGroup>()
            .Property(x => x.Role)
            .HasConversion<string>();
    }
}