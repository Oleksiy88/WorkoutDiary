using Microsoft.EntityFrameworkCore;
using WorkoutDiary.Models;


namespace WorkoutDiary.Data;


public class WorkoutsContext : DbContext
{
    public WorkoutsContext(DbContextOptions<WorkoutsContext> options)
        : base(options) { }


    public DbSet<Workout> Workouts => Set<Workout>();


    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Workout>().Property(x => x.DistanceKilometers).HasConversion<double>();

        b.Entity<Workout>()
            .HasIndex(x => new { x.Title, x.PerformedOn })
            .IsUnique();
    }
}