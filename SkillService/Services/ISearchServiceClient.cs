namespace SkillService.Services;

public interface ISearchServiceClient
{
    Task SyncEmployeeSkillAsync(Guid employeeId, string skillName, int rating, CancellationToken cancellationToken);
}

