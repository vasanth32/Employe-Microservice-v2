using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SkillService.Services;

public class SearchServiceClient : ISearchServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SearchServiceClient> _logger;
    private readonly string _searchServiceUrl;

    public SearchServiceClient(HttpClient httpClient, IConfiguration configuration, ILogger<SearchServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _searchServiceUrl = configuration["SearchService:BaseUrl"] ?? "http://localhost:5234";
    }

    public async Task SyncEmployeeSkillAsync(Guid employeeId, string skillName, int rating, CancellationToken cancellationToken)
    {
        try
        {
            var request = new
            {
                EmployeeId = employeeId,
                SkillName = skillName,
                Rating = rating
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_searchServiceUrl}/search/sync/skill", 
                request, 
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully synced skill to SearchService: EmployeeId={EmployeeId}, Skill={Skill}", 
                    employeeId, skillName);
            }
            else
            {
                _logger.LogWarning("Failed to sync skill to SearchService: EmployeeId={EmployeeId}, Skill={Skill}, StatusCode={StatusCode}", 
                    employeeId, skillName, response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing skill to SearchService: EmployeeId={EmployeeId}, Skill={Skill}", 
                employeeId, skillName);
            // Don't throw - we don't want to fail skill rating if search sync fails
        }
    }
}

