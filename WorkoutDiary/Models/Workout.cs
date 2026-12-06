using System.ComponentModel.DataAnnotations;
namespace WorkoutDiary.Models;

public class Workout
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву тренування")]
    [StringLength(200, ErrorMessage = "Назва занадто довга: не більше 200 символів")]
    public string Title { get; set; } = "";

    public DateOnly PerformedOn { get; set; }

    [Range(1, 1440, ErrorMessage = "Тривалість має бути від 1 до 1440 хвилин")]
    public int DurationMinutes { get; set; }

    [Range(0, 1000, ErrorMessage = "Дистанція має бути від 0 до 1000 км")]
    public decimal DistanceKilometers { get; set; }

    [Range(30, 250, ErrorMessage = "Мінімальний пульс має бути від 30 до 250")]
    public int MinHeartRate { get; set; }

    [Range(30, 250, ErrorMessage = "Максимальний пульс має бути від 30 до 250")]
    public int MaxHeartRate { get; set; }

    [StringLength(1000, ErrorMessage = "Нотатка занадто довга: не більше 1000 символів")]
    public string? Notes { get; set; }
    public string TitleSearch { get; set; } = "";
    public WorkoutStatus Status { get; set; }
    public int SportId { get; set; }
    public Sport? Sport { get; set; }

    public int ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
}