using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cinemaTickets.Models;

[NotMapped]
public abstract class Person
{
    public int Id { get; set; }

    [Display(Name = "Profile Picture")]
    [Required]
    [RegularExpression(@"^/images/[A-Za-z0-9._/-]+$", ErrorMessage = "Използвайте локално изображение от wwwroot/images/.")]
    public string ProfilePictureURL { get; set; } = "/images/placeholder.svg";

    [Display(Name = "Full Name")]
    [Required, StringLength(50, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Biography")]
    [Required]
    public string Bio { get; set; } = string.Empty;
}
