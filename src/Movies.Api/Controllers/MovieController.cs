using Microsoft.AspNetCore.Mvc;
using Movies.Application.Services;
using MoviesApi.Models;

namespace MoviesApi.Controllers;

[Route("/movies")]
public class MovieController(IMovieSearchService movieSearchService) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> SearchByTokenAsync([FromQuery] string searchToken, CancellationToken cancellationToken)
    {
        var result = await movieSearchService.SearchByTokenAsync(searchToken, cancellationToken);
        return Ok(MovieSearchResponseDto.FromDomainModel(result));
    }
}
