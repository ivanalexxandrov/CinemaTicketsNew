using System.Data.Common;
using System.Net;
using cinemaTickets.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CinemaTickets.Tests;

public sealed class MoviesEndpointTests : IClassFixture<MoviesApplicationFactory>
{
    private readonly HttpClient _client;

    public MoviesEndpointTests(MoviesApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Index_returns_success()
    {
        using var response = await _client.GetAsync("/Movies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_returns_success()
    {
        using var response = await _client.GetAsync("/Movies/Create");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Details_returns_not_found_for_missing_movie()
    {
        using var response = await _client.GetAsync("/Movies/Details/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

public sealed class MoviesApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            foreach (var descriptor in services
                         .Where(descriptor => descriptor.ServiceType.FullName?.Contains("DbContextOptionsConfiguration") == true)
                         .ToArray())
            {
                services.Remove(descriptor);
            }

            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<DbConnection>();
            services.AddSingleton<DbConnection>(_connection);
            services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
                options.UseSqlite(serviceProvider.GetRequiredService<DbConnection>()));

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;
            using var db = new ApplicationDbContext(options);
            db.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection.Dispose();
        }

        base.Dispose(disposing);
    }
}
