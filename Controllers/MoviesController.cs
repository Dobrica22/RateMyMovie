using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCollectionAPI.Data;
using MovieCollectionAPI.DTOs;
using MovieCollectionAPI.Interfaces;
using MovieCollectionAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieCollectionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _movieRepository;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(IMovieRepository movieRepository, ILogger<MoviesController> logger)
        {
            _movieRepository = movieRepository;
            _logger = logger;
        }

        // GET: api/Movies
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

        // GET: api/Movies/5
        [HttpGet("{id}")]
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

        // POST: api/Movies
        [HttpPost]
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

        // PUT: api/Movies/5
        [HttpPut("{id}")]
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

        // DELETE: api/Movies/5
        [HttpDelete("{id}")]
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
