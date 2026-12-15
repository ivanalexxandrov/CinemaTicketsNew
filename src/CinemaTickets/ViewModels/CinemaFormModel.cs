using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.ViewModels;

public sealed class CinemaFormModel
{
    public int Id { get; set; }
    [Display(Name = "Cinema Logo"), Required, StringLength(500)]
    [RegularExpression(@"^/images/[A-Za-z0-9._/-]+$", ErrorMessage = "Използвайте локално изображение от wwwroot/images/.")]
    public string Logo { get; set; } = "/images/placeholder.svg";
    [Display(Name = "Cinema Name"), Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "Description"), Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;
}
