using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public sealed class MoviesController : Controller
{
    private readonly IMoviesService _service;
    public MoviesController(IMoviesService service) => _service = service;

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _service.GetAllAsync(cancellationToken));

    public async Task<IActionResult> Filter(string? searchString, CancellationToken cancellationToken) =>
        View("Index", await _service.SearchAsync(searchString ?? string.Empty, cancellationToken));

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var movie = await _service.GetByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }
}
