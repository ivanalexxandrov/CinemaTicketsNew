using cinemaTickets.Data.Services;
using cinemaTickets.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace cinemaTickets.Controllers;

public class MoviesController(
    IMoviesService service,
    ICinemasService cinemasService,
    IProducersService producersService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await service.GetAllAsync(cancellationToken));

    public async Task<IActionResult> Filter(string? searchString, CancellationToken cancellationToken) =>
        View("Index", await service.SearchAsync(searchString, cancellationToken));

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateListsAsync(cancellationToken);
        return View(new MovieFormModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(MovieFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(cancellationToken, model);
            return View(model);
        }

        await service.AddAsync(model.ToEntity(), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        if (movie is null) return NotFound();

        await PopulateListsAsync(cancellationToken, MovieFormModel.FromEntity(movie));
        return View(MovieFormModel.FromEntity(movie));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, MovieFormModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(cancellationToken, model);
            return View(model);
        }

        var updated = await service.UpdateAsync(id, model.ToEntity(), cancellationToken);
        return updated is null ? NotFound() : RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateListsAsync(CancellationToken cancellationToken, MovieFormModel? model = null)
    {
        var cinemas = await cinemasService.GetAllAsync(cancellationToken);
        var producers = await producersService.GetAllAsync(cancellationToken);
        ViewData["Cinemas"] = new SelectList(cinemas, "Id", "Name", model?.CinemaId);
        ViewData["Producers"] = new SelectList(producers, "Id", "FullName", model?.ProducerId);
        ViewData["Categories"] = new SelectList(
            Enum.GetValues<cinemaTickets.Data.Enums.MovieCategory>(), model?.MovieCategory);
    }
}
