using Microsoft.EntityFrameworkCore;
using MovieCollectionAPI.Models;

namespace MovieCollectionAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed some initial data
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "The Shawshank Redemption",
                    Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                    ReleaseYear = 1994,
                    Director = "Frank Darabont",
                    DurationInMinutes = 142,
                    Genre = "Drama",
                    Rating = 9.3,
                    CreatedAt = DateTime.UtcNow
                },
                new Movie
                {
                    Id = 2,
                    Title = "The Godfather",
                    Description = "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                    ReleaseYear = 1972,
                    Director = "Francis Ford Coppola",
                    DurationInMinutes = 175,
                    Genre = "Crime, Drama",
                    Rating = 9.2,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
