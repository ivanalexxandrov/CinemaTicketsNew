using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CinemaTickets.Tests;

public sealed class ProducersServiceTests
{
    [Fact]
    public async Task Delete_removes_producer_without_removing_actor_with_same_id()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Actors.Add(new Actor
        {
            Id = 17,
            FullName = "Test Actor",
            Bio = "Actor biography",
            ProfilePictureURL = "/images/actor.png"
        });
        db.Producers.Add(new Producer
        {
            Id = 17,
            FullName = "Test Producer",
            Bio = "Producer biography",
            ProfilePictureURL = "/images/producer.png"
        });
        await db.SaveChangesAsync();

        var service = new ProducersService(db);
        await service.DeleteAsync(17);

        Assert.NotNull(await db.Actors.FindAsync(17));
        Assert.Null(await db.Producers.FindAsync(17));
    }
}
