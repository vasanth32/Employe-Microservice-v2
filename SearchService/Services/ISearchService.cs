using SearchService.Models;

namespace SearchService.Services;

public interface ISearchService
{
    Task<List<SearchResult>> SearchAsync(string? skill, int? minRating, CancellationToken cancellationToken = default);
    Task<bool> SyncEmployeeAsync(Guid employeeId, string name, string role, CancellationToken cancellationToken = default);
    Task<bool> SyncEmployeeSkillAsync(Guid employeeId, string skillName, int rating, CancellationToken cancellationToken = default);
}

