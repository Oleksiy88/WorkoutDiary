using WorkoutDiary.Models;

namespace WorkoutDiary.Api;

public record WorkoutDto(
    int Id,
    string Title,
    string Sport,
    string Exercise,
    DateOnly PerformedOn,
    int DurationMinutes,
    decimal DistanceKilometers,
    WorkoutStatus Status);