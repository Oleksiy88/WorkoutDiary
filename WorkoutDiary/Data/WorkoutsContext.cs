using Microsoft.EntityFrameworkCore;
using WorkoutDiary.Models;


namespace WorkoutDiary.Data;


public class WorkoutsContext : DbContext
{
    public WorkoutsContext(DbContextOptions<WorkoutsContext> options)
        : base(options) { }


    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<Sport> Sports => Set<Sport>();
    public DbSet<Exercise> Exercises => Set<Exercise>();


    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Workout>().Property(x => x.DistanceKilometers).HasConversion<double>();

        b.Entity<Workout>()
            .HasIndex(x => new { x.Title, x.PerformedOn })
            .IsUnique();

        b.Entity<Workout>()
            .HasOne(x => x.Sport)
            .WithMany()
            .HasForeignKey(x => x.SportId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Workout>()
            .HasOne(x => x.Exercise)
            .WithMany()
            .HasForeignKey(x => x.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}