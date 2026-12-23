using System.ComponentModel.DataAnnotations;
using cinemaTickets.Data.Enums;

namespace cinemaTickets.Models.ViewModels;

public sealed class MovieFormModel : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string? Name { get; set; }

    [Required, StringLength(2000)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; set; }

    [Required]
    public string? ImageURL { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [EnumDataType(typeof(MovieCategory))]
    public MovieCategory MovieCategory { get; set; }

    [Range(1, int.MaxValue)]
    public int CinemaId { get; set; }

    [Range(1, int.MaxValue)]
    public int ProducerId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "The end date must be after the start date.",
                [nameof(EndDate)]);
        }
    }

    public Movie ToEntity() => new()
    {
        Id = Id,
        Name = Name,
        Description = Description,
        Price = Price,
        ImageURL = ImageURL,
        StartDate = StartDate,
        EndDate = EndDate,
        MovieCategory = MovieCategory,
        CinemaId = CinemaId,
        ProducerId = ProducerId
    };

    public static MovieFormModel FromEntity(Movie movie) => new()
    {
        Id = movie.Id,
        Name = movie.Name,
        Description = movie.Description,
        Price = movie.Price,
        ImageURL = movie.ImageURL,
        StartDate = movie.StartDate,
        EndDate = movie.EndDate,
        MovieCategory = movie.MovieCategory,
        CinemaId = movie.CinemaId,
        ProducerId = movie.ProducerId
    };
}
