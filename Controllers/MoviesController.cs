using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCollectionAPI.Data;
using MovieCollectionAPI.DTOs;
using MovieCollectionAPI.Interfaces;
using MovieCollectionAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MovieCollectionAPI.Controllers
{
    /// <summary>
    /// The MoviesController handles all HTTP requests related to movie operations.
    /// It provides endpoints for managing movie data including CRUD operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _movieRepository;
        private readonly ILogger<MoviesController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="MoviesController"/> class.
        /// </summary>
        /// <param name="movieRepository">The movie repository for data operations.</param>
        /// <param name="logger">The logger for logging information and errors.</param>
        public MoviesController(IMovieRepository movieRepository, ILogger<MoviesController> logger)
        {
            _movieRepository = movieRepository;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all movies from the database.
        /// </summary>
        /// <returns>A list of all movies.</returns>
        /// <response code="200">Returns the list of movies.</response>
        /// <response code="500">If there was an error retrieving the movies.</response>
        [HttpGet]
        public async Task<ActionResult<BaseResponse<IEnumerable<MovieResponseDto>>>> GetMovies()
        {
            try
            {
                var movies = await _movieRepository.GetAllMoviesAsync();
                var movieDtos = new List<MovieResponseDto>();
                
                foreach (var movie in movies)
                {
                    movieDtos.Add(MovieResponseDto.FromMovie(movie));
                }

                return BaseResponse<IEnumerable<MovieResponseDto>>.SuccessResponse(movieDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all movies");
                return StatusCode(500, BaseResponse<IEnumerable<MovieResponseDto>>.ErrorResponse("An error occurred while retrieving movies."));
            }
        }

        /// <summary>
        /// Retrieves a specific movie by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the movie.</param>
        /// <returns>The movie with the specified ID.</returns>
        /// <response code="200">Returns the requested movie.</response>
        /// <response code="404">If the movie with the specified ID is not found.</response>
        /// <response code="500">If there was an error retrieving the movie.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseResponse<MovieResponseDto>>> GetMovie(int id)
        {
            try
            {
                var movie = await _movieRepository.GetMovieByIdAsync(id);

                if (movie == null)
                {
                    return NotFound(BaseResponse<MovieResponseDto>.ErrorResponse("Movie not found."));
                }

                return BaseResponse<MovieResponseDto>.SuccessResponse(MovieResponseDto.FromMovie(movie));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting movie with id {id}");
                return StatusCode(500, BaseResponse<MovieResponseDto>.ErrorResponse($"An error occurred while retrieving the movie with id {id}."));
            }
        }

        /// <summary>
        /// Creates a new movie in the database.
        /// </summary>
        /// <param name="createMovieDto">The movie data transfer object containing movie details.</param>
        /// <returns>A newly created movie.</returns>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /api/Movies
        ///     {
        ///        "title": "Inception",
        ///        "description": "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
        ///        "releaseYear": 2010,
        ///        "director": "Christopher Nolan",
        ///        "durationInMinutes": 148,
        ///        "genre": "Sci-Fi",
        ///        "rating": 8.8
        ///     }
        ///
        /// </remarks>
        /// <response code="201">Returns the newly created movie.</response>
        /// <response code="400">If the movie data is invalid.</response>
        /// <response code="500">If there was an error creating the movie.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseResponse<MovieResponseDto>>> PostMovie(CreateMovieDto createMovieDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(BaseResponse<MovieResponseDto>.ErrorResponse("Invalid model state", errors));
                }

                var movie = new Movie
                {
                    Title = createMovieDto.Title,
                    Description = createMovieDto.Description,
                    ReleaseYear = createMovieDto.ReleaseYear,
                    Director = createMovieDto.Director,
                    DurationInMinutes = createMovieDto.DurationInMinutes,
                    Genre = createMovieDto.Genre,
                    Rating = createMovieDto.Rating,
                    CreatedAt = DateTime.UtcNow
                };

                var createdMovie = await _movieRepository.AddMovieAsync(movie);
                
                return CreatedAtAction(nameof(GetMovie), new { id = createdMovie.Id }, 
                    BaseResponse<MovieResponseDto>.SuccessResponse(MovieResponseDto.FromMovie(createdMovie), "Movie created successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating movie");
                return StatusCode(500, BaseResponse<MovieResponseDto>.ErrorResponse("An error occurred while creating the movie."));
            }
        }

        /// <summary>
        /// Updates an existing movie with the specified ID.
        /// </summary>
        /// <param name="id">The unique identifier of the movie to update.</param>
        /// <param name="updateMovieDto">The movie data transfer object containing updated movie details.</param>
        /// <returns>No content if the update was successful.</returns>
        /// <response code="204">If the movie was updated successfully.</response>
        /// <response code="400">If the ID in the URL doesn't match the ID in the request body.</response>
        /// <response code="404">If the movie with the specified ID is not found.</response>
        /// <response code="500">If there was an error updating the movie.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutMovie(int id, UpdateMovieDto updateMovieDto)
        {
            try
            {
                if (id != updateMovieDto.Id)
                {
                    return BadRequest(BaseResponse<object>.ErrorResponse("ID in the URL does not match the ID in the request body."));
                }

                if (!await _movieRepository.MovieExistsAsync(id))
                {
                    return NotFound(BaseResponse<object>.ErrorResponse("Movie not found."));
                }

                var movie = new Movie
                {
                    Id = updateMovieDto.Id,
                    Title = updateMovieDto.Title,
                    Description = updateMovieDto.Description,
                    ReleaseYear = updateMovieDto.ReleaseYear,
                    Director = updateMovieDto.Director,
                    DurationInMinutes = updateMovieDto.DurationInMinutes,
                    Genre = updateMovieDto.Genre,
                    Rating = updateMovieDto.Rating,
                    UpdatedAt = DateTime.UtcNow
                };

                var updatedMovie = await _movieRepository.UpdateMovieAsync(movie);
                
                if (updatedMovie == null)
                {
                    return StatusCode(500, BaseResponse<object>.ErrorResponse("An error occurred while updating the movie."));
                }

                return NoContent();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, $"Concurrency error while updating movie with id {id}");
                return StatusCode(500, BaseResponse<object>.ErrorResponse("A concurrency error occurred while updating the movie. Please try again."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating movie with id {id}");
                return StatusCode(500, BaseResponse<object>.ErrorResponse($"An error occurred while updating the movie with id {id}."));
            }
        }

        /// <summary>
        /// Deletes a specific movie from the database.
        /// </summary>
        /// <param name="id">The unique identifier of the movie to delete.</param>
        /// <returns>No content if the deletion was successful.</returns>
        /// <response code="204">If the movie was deleted successfully.</response>
        /// <response code="404">If the movie with the specified ID is not found.</response>
        /// <response code="500">If there was an error deleting the movie.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            try
            {
                var result = await _movieRepository.DeleteMovieAsync(id);
                
                if (!result)
                {
                    return NotFound(BaseResponse<object>.ErrorResponse("Movie not found."));
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting movie with id {id}");
                return StatusCode(500, BaseResponse<object>.ErrorResponse($"An error occurred while deleting the movie with id {id}."));
            }
        }
    }
}
