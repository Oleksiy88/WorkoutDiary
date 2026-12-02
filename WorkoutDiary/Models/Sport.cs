using System.ComponentModel.DataAnnotations;
namespace WorkoutDiary.Models;

public class Sport
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву виду спорту")]
    [StringLength(100, ErrorMessage = "Назва занадто довга: не більше 100 символів")]
    public string Name { get; set; } = "";
}