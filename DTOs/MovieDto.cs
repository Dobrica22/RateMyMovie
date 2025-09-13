using System.ComponentModel.DataAnnotations;

namespace MovieCollectionAPI.DTOs
{
    public class CreateMovieDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(1900, 2100)]
        public int ReleaseYear { get; set; }

        [Required]
        [StringLength(50)]
        public string Director { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000)]
        public int DurationInMinutes { get; set; }

        [StringLength(50)]
        public string? Genre { get; set; }

        [Range(0, 10)]
        public double? Rating { get; set; }
    }

    public class UpdateMovieDto : CreateMovieDto
    {
        [Required]
        public int Id { get; set; }
    }

    public class MovieResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ReleaseYear { get; set; }
        public string Director { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
        public string? Genre { get; set; }
        public double? Rating { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public static MovieResponseDto FromMovie(Models.Movie movie)
        {
            return new MovieResponseDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                Director = movie.Director,
                DurationInMinutes = movie.DurationInMinutes,
                Genre = movie.Genre,
                Rating = movie.Rating,
                CreatedAt = movie.CreatedAt,
                UpdatedAt = movie.UpdatedAt
            };
        }
    }
}
