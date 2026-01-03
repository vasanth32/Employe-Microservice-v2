using Microsoft.AspNetCore.Mvc;
using SearchService.Models;
using SearchService.Services;

namespace SearchService.Controllers;

[ApiController]
[Route("search")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;
    private readonly ILogger<SearchController> _logger;

    public SearchController(ISearchService searchService, ILogger<SearchController> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<SearchResult>>> Search(
        [FromQuery] string? skill,
        [FromQuery] int? minRating,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("SQL search request: skill={Skill}, minRating={MinRating}", skill, minRating);

        var results = await _searchService.SearchAsync(skill, minRating, cancellationToken);

        _logger.LogInformation("SQL search returned {Count} results", results.Count);

        return Ok(results);
    }

    [HttpPost("sync/employee")]
    public async Task<ActionResult> SyncEmployee(
        [FromBody] SyncEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var success = await _searchService.SyncEmployeeAsync(
            request.EmployeeId, 
            request.Name, 
            request.Role, 
            cancellationToken);
        
        return success ? Ok() : StatusCode(500, "Failed to sync employee");
    }

    [HttpPost("sync/skill")]
    public async Task<ActionResult> SyncSkill(
        [FromBody] SyncSkillRequest request,
        CancellationToken cancellationToken)
    {
        var success = await _searchService.SyncEmployeeSkillAsync(
            request.EmployeeId, 
            request.SkillName, 
            request.Rating, 
            cancellationToken);
        
        return success ? Ok() : StatusCode(500, "Failed to sync skill");
    }
}

public class SyncEmployeeRequest
{
    public Guid EmployeeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class SyncSkillRequest
{
    public Guid EmployeeId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public int Rating { get; set; }
}

