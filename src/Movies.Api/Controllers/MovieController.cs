using Microsoft.AspNetCore.Mvc;
using Movies.Application.Services;

namespace MoviesApi.Controllers;

public class MovieController(IMovieSearchService movieSearchService) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> SearchByToken([FromQuery] string searchToken, CancellationToken cancellationToken)
    {
        var result = await movieSearchService.SearchByTokenAsync(searchToken, cancellationToken);
        return Ok(result);
    }
}
