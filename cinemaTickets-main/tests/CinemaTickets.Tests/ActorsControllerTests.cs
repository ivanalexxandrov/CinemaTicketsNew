using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTickets.Tests;

public sealed class ActorsControllerTests
{
    [Fact]
    public async Task Details_returns_not_found_for_missing_actor()
    {
        var controller = new ActorsController(new EmptyActorsService());

        var result = await controller.Details(404, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_returns_form_when_model_state_is_invalid()
    {
        var service = new EmptyActorsService();
        var controller = new ActorsController(service);
        controller.ModelState.AddModelError(nameof(ActorFormModel.FullName), "Required");
        var model = new ActorFormModel { FullName = "" };

        var result = await controller.Create(model, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(model, view.Model);
        Assert.False(controller.ModelState.IsValid);
        Assert.Equal(0, service.AddCount);
    }

    private sealed class EmptyActorsService : IActorsService
    {
        public int AddCount { get; private set; }

        public Task<IEnumerable<Actor>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IEnumerable<Actor>>([]);

        public Task<Actor?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult<Actor?>(null);

        public Task AddAsync(Actor actor, CancellationToken cancellationToken = default)
        {
            AddCount++;
            return Task.CompletedTask;
        }

        public Task<Actor?> UpdateAsync(int id, Actor newActor, CancellationToken cancellationToken = default) =>
            Task.FromResult<Actor?>(null);

        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
