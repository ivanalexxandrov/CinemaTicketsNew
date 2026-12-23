using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models.ViewModels;

public sealed class ProducerFormModel
{
    public int Id { get; set; }

    [Display(Name = "Profile Picture")]
    [Required, Url]
    public string? ProfilePictureURL { get; set; }

    [Display(Name = "Full Name")]
    [Required, StringLength(50, MinimumLength = 3)]
    public string? FullName { get; set; }

    [Display(Name = "Biography")]
    [Required, StringLength(2000)]
    public string? Bio { get; set; }

    public Producer ToEntity() => new() { Id = Id, ProfilePictureURL = ProfilePictureURL, FullName = FullName, Bio = Bio };

    public static ProducerFormModel FromEntity(Producer producer) => new()
    {
        Id = producer.Id,
        ProfilePictureURL = producer.ProfilePictureURL,
        FullName = producer.FullName,
        Bio = producer.Bio
    };
}
