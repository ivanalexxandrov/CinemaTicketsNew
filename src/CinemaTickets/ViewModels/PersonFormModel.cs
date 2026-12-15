using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.ViewModels;

public abstract class PersonFormModel
{
    public int Id { get; set; }

    [Display(Name = "Profile Picture")]
    [Required, StringLength(500)]
    [RegularExpression(@"^/images/[A-Za-z0-9._/-]+$", ErrorMessage = "Използвайте локално изображение от wwwroot/images/.")]
    public string ProfilePictureURL { get; set; } = "/images/placeholder.svg";

    [Display(Name = "Full Name")]
    [Required, StringLength(50, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Biography")]
    [Required, StringLength(2000)]
    public string Bio { get; set; } = string.Empty;
}
public sealed class ActorFormModel : PersonFormModel { }
public sealed class ProducerFormModel : PersonFormModel { }
