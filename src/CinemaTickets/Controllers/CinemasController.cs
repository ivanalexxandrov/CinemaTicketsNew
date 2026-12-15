using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public sealed class CinemasController : Controller
{
    private readonly ICinemasService _service;
    public CinemasController(ICinemasService service) => _service = service;

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _service.GetAllAsync(cancellationToken));

    [HttpGet]
    public IActionResult Create() => View(new CinemaFormModel());

    [HttpPost]
    public async Task<IActionResult> Create(CinemaFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var entity = new Cinema { Logo = model.Logo, Name = model.Name, Description = model.Description };
        await _service.AddAsync(entity, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var entity = await _service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var entity = await _service.GetByIdAsync(id, cancellationToken);
        if (entity is null) return NotFound();
        return View(new CinemaFormModel { Id = entity.Id, Logo = entity.Logo, Name = entity.Name, Description = entity.Description });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CinemaFormModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        if (await _service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        var entity = new Cinema { Id = model.Id, Logo = model.Logo, Name = model.Name, Description = model.Description };
        await _service.UpdateAsync(entity, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await _service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        if (await _service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        await _service.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
