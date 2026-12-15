using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public sealed class ProducersController : Controller
{
    private readonly IProducersService _service;
    public ProducersController(IProducersService service) => _service = service;

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _service.GetAllAsync(cancellationToken));

    [HttpGet]
    public IActionResult Create() => View(new ProducerFormModel());

    [HttpPost]
    public async Task<IActionResult> Create(ProducerFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var entity = new Producer { ProfilePictureURL = model.ProfilePictureURL, FullName = model.FullName, Bio = model.Bio };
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
        return View(new ProducerFormModel { Id = entity.Id, ProfilePictureURL = entity.ProfilePictureURL, FullName = entity.FullName, Bio = entity.Bio });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProducerFormModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        if (await _service.GetByIdAsync(id, cancellationToken) is null) return NotFound();
        var entity = new Producer { Id = model.Id, ProfilePictureURL = model.ProfilePictureURL, FullName = model.FullName, Bio = model.Bio };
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
