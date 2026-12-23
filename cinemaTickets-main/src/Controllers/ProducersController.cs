using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public class ProducersController(IProducersService service) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await service.GetAllAsync(cancellationToken));

    public IActionResult Create() => View(new ProducerFormModel());

    [HttpPost]
    public async Task<IActionResult> Create(ProducerFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        await service.AddAsync(model.ToEntity(), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var producer = await service.GetByIdAsync(id, cancellationToken);
        return producer is null ? NotFound() : View(producer);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var producer = await service.GetByIdAsync(id, cancellationToken);
        return producer is null ? NotFound() : View(ProducerFormModel.FromEntity(producer));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProducerFormModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        var updated = await service.UpdateAsync(id, model.ToEntity(), cancellationToken);
        return updated is null ? NotFound() : RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var producer = await service.GetByIdAsync(id, cancellationToken);
        return producer is null ? NotFound() : View(producer);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
