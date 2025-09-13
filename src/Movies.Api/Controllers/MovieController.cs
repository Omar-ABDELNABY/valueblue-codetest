using Microsoft.AspNetCore.Mvc;
using MoviesApi.Services;

namespace MoviesApi.Controllers;

public class MovieController(IMovieSearchService movieSearchService) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> SearchByToken([FromQuery] string searchToken, CancellationToken cancellationToken)
    {
        var result = await movieSearchService.SearchByToken(searchToken, cancellationToken);
        return Ok(result);
    }
}
