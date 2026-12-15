using cinemaTickets.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.ViewModels;

public sealed class MovieFormModel : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal Price { get; set; }

    
    [RegularExpression(@"^/images/[A-Za-z0-9._/-]+$", ErrorMessage = "Използвайте локално изображение от wwwroot/images/.")]
    public string ImageURL { get; set; } = "/images/placeholder.svg";

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public MovieCategory MovieCategory { get; set; }

    [Range(1, int.MaxValue)]
    public int CinemaId { get; set; }

    [Range(1, int.MaxValue)]
    public int ProducerId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
            yield return new ValidationResult("Крайната дата трябва да е след началната дата.", [nameof(EndDate)]);
    }
}
