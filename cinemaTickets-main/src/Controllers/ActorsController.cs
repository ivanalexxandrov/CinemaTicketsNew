using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public class ActorsController(IActorsService service) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await service.GetAllAsync(cancellationToken));

    public IActionResult Create() => View(new ActorFormModel());

    [HttpPost]
    public async Task<IActionResult> Create(ActorFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        await service.AddAsync(model.ToEntity(), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var actor = await service.GetByIdAsync(id, cancellationToken);
        return actor is null ? NotFound() : View(actor);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var actor = await service.GetByIdAsync(id, cancellationToken);
        return actor is null ? NotFound() : View(ActorFormModel.FromEntity(actor));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ActorFormModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        var updated = await service.UpdateAsync(id, model.ToEntity(), cancellationToken);
        return updated is null ? NotFound() : RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var actor = await service.GetByIdAsync(id, cancellationToken);
        return actor is null ? NotFound() : View(actor);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
