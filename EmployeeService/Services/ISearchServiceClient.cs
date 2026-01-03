namespace EmployeeService.Services;

public interface ISearchServiceClient
{
    Task SyncEmployeeAsync(Guid employeeId, string name, string role, CancellationToken cancellationToken);
}

