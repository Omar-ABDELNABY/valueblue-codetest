using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movies.Domain.Ports;
using MoviesApi.Auth;
using MoviesApi.Models;

namespace MoviesApi.Controllers;

[Route("/admin/search-request-log")]
[Authorize(AuthenticationSchemes = ApiKeyAuthenticationOptions.DefaultScheme, Roles = Roles.Admin)]
public class SearchRequestLogController(IMovieSearchRequestsLogPort movieSearchRequestsLogPort) : ControllerBase
{
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await movieSearchRequestsLogPort.GetAllAsync(cancellationToken);
        return Ok(result.Select(MovieSearchRequestLogItemDto.FromDomainModel));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await movieSearchRequestsLogPort.GetByIdAsync(id, cancellationToken);
        return Ok(MovieSearchRequestLogItemDto.FromDomainModel(result));
    }

    [HttpGet("get-by-date-period")]
    public async Task<IActionResult> GetByDatePeriodAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken)
    {
        var result = await movieSearchRequestsLogPort.SearchByDatePeriodAsync(from, to, cancellationToken);
        return Ok(result.Select(MovieSearchRequestLogItemDto.FromDomainModel));
    }

    [HttpGet("usage-per-day")]
    public async Task<IActionResult> GetUsagePerDayAsync(CancellationToken cancellationToken)
    {
        var result = await movieSearchRequestsLogPort.GetMovieSearchDailyUsageAsync(cancellationToken);
        return Ok(result.Select(MovieSearchDailyUsageDto.FromDomainModel));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await movieSearchRequestsLogPort.DeleteAsync(id, cancellationToken);
        return Ok();
    }
}
