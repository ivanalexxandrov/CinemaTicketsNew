using cinemaTickets.Data.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cinemaTickets.Models;

public class Movie
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999999.99")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    
    [RegularExpression(@"^/images/[A-Za-z0-9._/-]+$", ErrorMessage = "Използвайте локално изображение от wwwroot/images/.")]
    public string ImageURL { get; set; } = "/images/placeholder.svg";

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public MovieCategory MovieCategory { get; set; }

    public List<Actor_Movie> Actors_Movies { get; set; } = [];

    public int CinemaId { get; set; }
    public Cinema Cinema { get; set; } = null!;

    public int ProducerId { get; set; }
    public Producer Producer { get; set; } = null!;
}
