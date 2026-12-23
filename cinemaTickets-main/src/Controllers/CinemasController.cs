using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public class CinemasController(ICinemasService service) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await service.GetAllAsync(cancellationToken));

    public IActionResult Create() => View(new CinemaFormModel());

    [HttpPost]
    public async Task<IActionResult> Create(CinemaFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        await service.AddAsync(model.ToEntity(), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var cinema = await service.GetByIdAsync(id, cancellationToken);
        return cinema is null ? NotFound() : View(cinema);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var cinema = await service.GetByIdAsync(id, cancellationToken);
        return cinema is null ? NotFound() : View(CinemaFormModel.FromEntity(cinema));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CinemaFormModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        var updated = await service.UpdateAsync(id, model.ToEntity(), cancellationToken);
        return updated is null ? NotFound() : RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var cinema = await service.GetByIdAsync(id, cancellationToken);
        return cinema is null ? NotFound() : View(cinema);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
