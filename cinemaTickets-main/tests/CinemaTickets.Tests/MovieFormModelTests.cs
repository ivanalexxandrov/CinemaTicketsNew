using System.ComponentModel.DataAnnotations;
using cinemaTickets.Data.Enums;
using cinemaTickets.Models.ViewModels;

namespace CinemaTickets.Tests;

public sealed class MovieFormModelTests
{
    [Fact]
    public void Validate_rejects_end_date_before_start_date()
    {
        var model = new MovieFormModel
        {
            Name = "Example",
            Description = "Example movie",
            Price = 10m,
            ImageURL = "/images/placeholder.svg",
            StartDate = new DateTime(2026, 12, 10),
            EndDate = new DateTime(2026, 12, 10),
            MovieCategory = MovieCategory.Action,
            CinemaId = 1,
            ProducerId = 1
        };
        var errors = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(MovieFormModel.EndDate)));
    }
}
