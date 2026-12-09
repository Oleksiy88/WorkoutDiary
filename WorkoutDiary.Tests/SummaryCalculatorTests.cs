using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WorkoutDiary.Data;
using WorkoutDiary.Models;
using WorkoutDiary.Services;

namespace WorkoutDiary.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly WorkoutsContext db;

    public SummaryCalculatorTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<WorkoutsContext>()
            .UseSqlite(connection)
            .Options;

        db = new WorkoutsContext(options);
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private static Workout Make(
        string title, DateOnly date, int minutes, Sport sport, Exercise exercise) =>
        new()
        {
            Title = title,
            TitleSearch = title.ToLowerInvariant(),
            PerformedOn = date,
            DurationMinutes = minutes,
            DistanceKilometers = 5m,
            MinHeartRate = 70,
            MaxHeartRate = 150,
            Status = WorkoutStatus.Completed,
            Sport = sport,
            Exercise = exercise
        };

    [Fact]
    public async Task BySportForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator.BySportAsync(db.Workouts);

        Assert.Empty(result);
    }

    [Fact]
    public async Task TotalForEmptySetIsZero()
    {
        var total = await SummaryCalculator.TotalAsync(db.Workouts);

        Assert.Equal(0, total.Count);
        Assert.Equal(0, total.Minutes);
    }

    [Fact]
    public async Task SingleWorkoutGivesSingleRowWithCountOne()
    {
        var sport = new Sport { Name = "Біг" };
        var exercise = new Exercise { Name = "Інтервальний біг" };
        db.Workouts.Add(Make("Ранкова ПРОБІЖКА", new DateOnly(2026, 11, 1), 35, sport, exercise));
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.BySportAsync(db.Workouts);

        var row = Assert.Single(result);
        Assert.Equal("Біг", row.Name);
        Assert.Equal(1, row.Count);
        Assert.Equal(35, row.Minutes);
    }

    [Fact]
    public async Task WorkoutsOfOneSportMergeIntoSingleRow()
    {
        var sport = new Sport { Name = "Плавання" };
        var exercise = new Exercise { Name = "Планка" };
        db.Workouts.AddRange(
            Make("Вечірнє плавання", new DateOnly(2026, 11, 3), 45, sport, exercise),
            Make("Плавання БАСЕЙН", new DateOnly(2026, 11, 22), 55, sport, exercise));
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.BySportAsync(db.Workouts);

        var row = Assert.Single(result);
        Assert.Equal(2, row.Count);
        Assert.Equal(100, row.Minutes);
    }

    [Fact]
    public async Task TotalEqualsSumOfDurationsOfAllWorkouts()
    {
        var running = new Sport { Name = "Біг" };
        var yoga = new Sport { Name = "Йога" };
        var exercise = new Exercise { Name = "Планка" };
        db.Workouts.AddRange(
            Make("Біг 1", new DateOnly(2026, 11, 1), 30, running, exercise),
            Make("Біг 2", new DateOnly(2026, 11, 8), 45, running, exercise),
            Make("Йога 1", new DateOnly(2026, 11, 11), 60, yoga, exercise));
        await db.SaveChangesAsync();

        var total = await SummaryCalculator.TotalAsync(db.Workouts);

        Assert.Equal("Усього", total.Name);
        Assert.Equal(3, total.Count);
        Assert.Equal(135, total.Minutes);
    }

    [Fact]
    public async Task WorkoutsOfDifferentMonthsFallIntoDifferentRows()
    {
        var sport = new Sport { Name = "Біг" };
        var exercise = new Exercise { Name = "Інтервальний біг" };
        db.Workouts.AddRange(
            Make("Біг 1", new DateOnly(2026, 11, 5), 30, sport, exercise),
            Make("Біг 2", new DateOnly(2026, 11, 20), 40, sport, exercise),
            Make("Біг 3", new DateOnly(2026, 12, 1), 50, sport, exercise));
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByMonthAsync(db.Workouts);

        Assert.Equal(2, result.Count);
        Assert.Equal("11.2026", result[0].Name);
        Assert.Equal(2, result[0].Count);
        Assert.Equal(70, result[0].Minutes);
        Assert.Equal("12.2026", result[1].Name);
        Assert.Equal(1, result[1].Count);
        Assert.Equal(50, result[1].Minutes);
    }
}