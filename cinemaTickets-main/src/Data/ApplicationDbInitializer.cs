using System;
using cinemaTickets.Data.Enums;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data
{
    public static class ApplicationDbInitializer
    {
        public static async Task SeedAsync(IApplicationBuilder applicationBuilder, CancellationToken cancellationToken = default)
        {
            using var serviceScope = applicationBuilder.ApplicationServices.CreateScope();
            var db = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.MigrateAsync(cancellationToken);

            if (serviceScope.ServiceProvider.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
            {
                await ApplicationDbSeeder.SeedAsync(applicationBuilder, cancellationToken);
            }
        }
    }

    public class ApplicationDbSeeder
    {
        public static async Task SeedAsync(IApplicationBuilder applicationBuilder, CancellationToken cancellationToken = default)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var db = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                //Cinema
                if (!await db.Cinemas.AnyAsync(cancellationToken))
                {
                    db.Cinemas.AddRange(new List<Cinema>()
                    {
                        new Cinema()
                        {
                            Name = "Cinema 1",
                            Logo = "/images/placeholder.svg",
                            Description = "This is the description of the first cinema"
                        },
                        new Cinema()
                        {
                            Name = "Cinema 2",
                            Logo = "/images/placeholder.svg",
                            Description = "This is the description of the first cinema"
                        },
                        new Cinema()
                        {
                            Name = "Cinema 3",
                            Logo = "/images/placeholder.svg",
                            Description = "This is the description of the first cinema"
                        },
                        new Cinema()
                        {
                            Name = "Cinema 4",
                            Logo = "/images/placeholder.svg",
                            Description = "This is the description of the first cinema"
                        },
                        new Cinema()
                        {
                            Name = "Cinema 5",
                            Logo = "/images/placeholder.svg",
                            Description = "This is the description of the first cinema"
                        },
                    });
                    await db.SaveChangesAsync(cancellationToken);
                }
                //Actors
                if (!await db.Actors.AnyAsync(cancellationToken))
                {
                    db.Actors.AddRange(new List<Actor>()
                    {
                        new Actor()
                        {
                            FullName = "Actor 1",
                            Bio = "This is the Bio of the first actor",
                            ProfilePictureURL = "/images/placeholder.svg"

                        },
                        new Actor()
                        {
                            FullName = "Actor 2",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        },
                        new Actor()
                        {
                            FullName = "Actor 3",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        },
                        new Actor()
                        {
                            FullName = "Actor 4",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        },
                        new Actor()
                        {
                            FullName = "Actor 5",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        }
                    });
                    await db.SaveChangesAsync(cancellationToken);
                }
                //Producers
                if (!await db.Producers.AnyAsync(cancellationToken))
                {
                    db.Producers.AddRange(new List<Producer>()
                    {
                        new Producer()
                        {
                            FullName = "Producer 1",
                            Bio = "This is the Bio of the first actor",
                            ProfilePictureURL = "/images/placeholder.svg"

                        },
                        new Producer()
                        {
                            FullName = "Producer 2",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        },
                        new Producer()
                        {
                            FullName = "Producer 3",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        },
                        new Producer()
                        {
                            FullName = "Producer 4",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        },
                        new Producer()
                        {
                            FullName = "Producer 5",
                            Bio = "This is the Bio of the second actor",
                            ProfilePictureURL = "/images/placeholder.svg"
                        }
                    });
                    await db.SaveChangesAsync(cancellationToken);
                }
                var cinemas = await db.Cinemas.OrderBy(cinema => cinema.Id).ToListAsync(cancellationToken);
                var producers = await db.Producers.OrderBy(producer => producer.Id).ToListAsync(cancellationToken);
                //Movies
                if (!await db.Movies.AnyAsync(cancellationToken))
                {
                    db.Movies.AddRange(new List<Movie>()
                    {
                        new Movie()
                        {
                            Name = "Life",
                            Description = "This is the Life movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(-10),
                            EndDate = DateTime.Now.AddDays(10),
                            Cinema = cinemas.Single(cinema => cinema.Name == "Cinema 3"),
                            Producer = producers.Single(producer => producer.FullName == "Producer 3"),
                            MovieCategory = MovieCategory.Documentary
                        },
                        new Movie()
                        {
                            Name = "The Shawshank Redemption",
                            Description = "This is the Shawshank Redemption description",
                            Price = 29.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now,
                            EndDate = DateTime.Now.AddDays(3),
                            Cinema = cinemas.Single(cinema => cinema.Name == "Cinema 1"),
                            Producer = producers.Single(producer => producer.FullName == "Producer 1"),
                            MovieCategory = MovieCategory.Action
                        },
                        new Movie()
                        {
                            Name = "Ghost",
                            Description = "This is the Ghost movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now,
                            EndDate = DateTime.Now.AddDays(7),
                            Cinema = cinemas.Single(cinema => cinema.Name == "Cinema 4"),
                            Producer = producers.Single(producer => producer.FullName == "Producer 4"),
                            MovieCategory = MovieCategory.Horror
                        },
                        new Movie()
                        {
                            Name = "Race",
                            Description = "This is the Race movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(-10),
                            EndDate = DateTime.Now.AddDays(-5),
                            Cinema = cinemas.Single(cinema => cinema.Name == "Cinema 1"),
                            Producer = producers.Single(producer => producer.FullName == "Producer 2"),
                            MovieCategory = MovieCategory.Documentary
                        },
                        new Movie()
                        {
                            Name = "Scoob",
                            Description = "This is the Scoob movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(-10),
                            EndDate = DateTime.Now.AddDays(-2),
                            Cinema = cinemas.Single(cinema => cinema.Name == "Cinema 1"),
                            Producer = producers.Single(producer => producer.FullName == "Producer 3"),
                            MovieCategory = MovieCategory.Cartoon
                        },
                        new Movie()
                        {
                            Name = "Cold Soles",
                            Description = "This is the Cold Soles movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(3),
                            EndDate = DateTime.Now.AddDays(20),
                            Cinema = cinemas.Single(cinema => cinema.Name == "Cinema 1"),
                            Producer = producers.Single(producer => producer.FullName == "Producer 5"),
                            MovieCategory = MovieCategory.Drama
                        }
                    });
                    await db.SaveChangesAsync(cancellationToken);
                }
                var actors = await db.Actors.OrderBy(actor => actor.Id).ToListAsync(cancellationToken);
                var movies = await db.Movies.OrderBy(movie => movie.Id).ToListAsync(cancellationToken);
                //Actors & Movies
                if (!await db.Actors_Movies.AnyAsync(cancellationToken))
                {
                    db.Actors_Movies.AddRange(new List<Actor_Movie>()
                    {
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 1"),
                            Movie = movies.Single(movie => movie.Name == "Life")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 3"),
                            Movie = movies.Single(movie => movie.Name == "Life")
                        },

                         new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 1"),
                            Movie = movies.Single(movie => movie.Name == "The Shawshank Redemption")
                        },
                         new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 4"),
                            Movie = movies.Single(movie => movie.Name == "The Shawshank Redemption")
                        },

                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 1"),
                            Movie = movies.Single(movie => movie.Name == "Ghost")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 2"),
                            Movie = movies.Single(movie => movie.Name == "Ghost")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 5"),
                            Movie = movies.Single(movie => movie.Name == "Ghost")
                        },


                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 2"),
                            Movie = movies.Single(movie => movie.Name == "Race")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 3"),
                            Movie = movies.Single(movie => movie.Name == "Race")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 4"),
                            Movie = movies.Single(movie => movie.Name == "Race")
                        },


                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 2"),
                            Movie = movies.Single(movie => movie.Name == "Scoob")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 3"),
                            Movie = movies.Single(movie => movie.Name == "Scoob")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 4"),
                            Movie = movies.Single(movie => movie.Name == "Scoob")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 5"),
                            Movie = movies.Single(movie => movie.Name == "Scoob")
                        },


                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 3"),
                            Movie = movies.Single(movie => movie.Name == "Cold Soles")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 4"),
                            Movie = movies.Single(movie => movie.Name == "Cold Soles")
                        },
                        new Actor_Movie()
                        {
                            Actor = actors.Single(actor => actor.FullName == "Actor 5"),
                            Movie = movies.Single(movie => movie.Name == "Cold Soles")
                        },
                    });
                    await db.SaveChangesAsync(cancellationToken);
                }
            }

        }

    }
}
