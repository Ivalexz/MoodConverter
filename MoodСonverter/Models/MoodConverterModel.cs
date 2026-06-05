using System.ComponentModel.DataAnnotations;
namespace MoodСonverter.Models;

public class MoodConverterModel
{
    [Required(ErrorMessage = "Будь ласка, введіть текст")]
    public string InputText { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Оберіть настрій")]
    public string SelectedMood { get; set; } = string.Empty;
 
    public string? ConvertedText { get; set; }
 
    public bool HasResult => !string.IsNullOrEmpty(ConvertedText);
}