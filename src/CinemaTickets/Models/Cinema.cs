using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models;

public class Cinema
{
    public int Id { get; set; }

    [Display(Name = "Cinema Logo"), Required]
    [RegularExpression(@"^/images/[A-Za-z0-9._/-]+$", ErrorMessage = "Използвайте локално изображение от wwwroot/images/.")]
    public string Logo { get; set; } = "/images/placeholder.svg";

    [Display(Name = "Cinema Name"), Required]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Description"), Required]
    public string Description { get; set; } = string.Empty;

    public List<Movie> Movies { get; set; } = [];
}
