using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace EmployeeService.Services;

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

    public async Task SyncEmployeeAsync(Guid employeeId, string name, string role, CancellationToken cancellationToken)
    {
        try
        {
            var request = new
            {
                EmployeeId = employeeId,
                Name = name,
                Role = role
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_searchServiceUrl}/search/sync/employee", 
                request, 
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully synced employee to SearchService: EmployeeId={EmployeeId}", employeeId);
            }
            else
            {
                _logger.LogWarning("Failed to sync employee to SearchService: EmployeeId={EmployeeId}, StatusCode={StatusCode}", 
                    employeeId, response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing employee to SearchService: EmployeeId={EmployeeId}", employeeId);
            // Don't throw - we don't want to fail employee creation if search sync fails
        }
    }
}

