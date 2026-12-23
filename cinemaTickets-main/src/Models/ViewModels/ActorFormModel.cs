using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models.ViewModels;

public sealed class ActorFormModel
{
    public int Id { get; set; }

    [Display(Name = "Profile Picture")]
    [Required]
    [Url]
    public string? ProfilePictureURL { get; set; }

    [Display(Name = "Full Name")]
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string? FullName { get; set; }

    [Display(Name = "Biography")]
    [Required]
    [StringLength(2000)]
    public string? Bio { get; set; }

    public Actor ToEntity() => new()
    {
        Id = Id,
        ProfilePictureURL = ProfilePictureURL,
        FullName = FullName,
        Bio = Bio
    };

    public static ActorFormModel FromEntity(Actor actor) => new()
    {
        Id = actor.Id,
        ProfilePictureURL = actor.ProfilePictureURL,
        FullName = actor.FullName,
        Bio = actor.Bio
    };
}
