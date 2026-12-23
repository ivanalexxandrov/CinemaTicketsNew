using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models.ViewModels;

public sealed class CinemaFormModel
{
    public int Id { get; set; }

    [Display(Name = "Cinema Logo")]
    [Required]
    public string? Logo { get; set; }

    [Display(Name = "Cinema Name")]
    [Required, StringLength(120)]
    public string? Name { get; set; }

    [Display(Name = "Description")]
    [Required, StringLength(2000)]
    public string? Description { get; set; }

    public Cinema ToEntity() => new() { Id = Id, Logo = Logo, Name = Name, Description = Description };

    public static CinemaFormModel FromEntity(Cinema cinema) => new()
    {
        Id = cinema.Id,
        Logo = cinema.Logo,
        Name = cinema.Name,
        Description = cinema.Description
    };
}
