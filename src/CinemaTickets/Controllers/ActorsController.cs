using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public sealed class ActorsController : Controller
{
    private readonly IActorsService _service;
    public ActorsController(IActorsService service) => _service = service;

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _service.GetAllAsync(cancellationToken));

    [HttpGet]
    public IActionResult Create() => View(new ActorFormModel());

    [HttpPost]
    public async Task<IActionResult> Create(ActorFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var entity = new Actor { ProfilePictureURL = model.ProfilePictureURL, FullName = model.FullName, Bio = model.Bio };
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
        return View(new ActorFormModel { Id = entity.Id, ProfilePictureURL = entity.ProfilePictureURL, FullName = entity.FullName, Bio = entity.Bio });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ActorFormModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        if (await _service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        var entity = new Actor { Id = model.Id, ProfilePictureURL = model.ProfilePictureURL, FullName = model.FullName, Bio = model.Bio };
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
