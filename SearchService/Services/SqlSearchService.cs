using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SearchService.Data;
using SearchService.Models;
using SearchService.Repositories;

namespace SearchService.Services;

public class SqlSearchService : ISearchService
{
    private readonly SearchDbContext _dbContext;
    private readonly IEmployeeSummaryRepository _employeeSummaryRepository;
    private readonly IEmployeeSummarySkillRepository _employeeSummarySkillRepository;
    private readonly ILogger<SqlSearchService> _logger;

    public SqlSearchService(
        SearchDbContext dbContext,
        IEmployeeSummaryRepository employeeSummaryRepository,
        IEmployeeSummarySkillRepository employeeSummarySkillRepository,
        ILogger<SqlSearchService> logger)
    {
        _dbContext = dbContext;
        _employeeSummaryRepository = employeeSummaryRepository;
        _employeeSummarySkillRepository = employeeSummarySkillRepository;
        _logger = logger;
    }

    public async Task<List<SearchResult>> SearchAsync(string? skill, int? minRating, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("SQL search request: skill={Skill}, minRating={MinRating}", skill, minRating);

            var query = _dbContext.EmployeeSummaries
                .Include(e => e.Skills)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(skill))
            {
                query = query.Where(e => e.Skills.Any(s => s.SkillName == skill));
            }

            if (minRating.HasValue)
            {
                query = query.Where(e => e.Skills.Any(s => s.Rating >= minRating.Value));
            }

            var employees = await query.ToListAsync(cancellationToken);

            var results = new List<SearchResult>();
            foreach (var employee in employees)
            {
                foreach (var employeeSkill in employee.Skills)
                {
                    // Apply filters again for precision (in case of multiple skills per employee)
                    if (!string.IsNullOrWhiteSpace(skill) && employeeSkill.SkillName != skill)
                        continue;

                    if (minRating.HasValue && employeeSkill.Rating < minRating.Value)
                        continue;

                    results.Add(new SearchResult
                    {
                        EmployeeId = employee.EmployeeId,
                        Name = employee.Name,
                        Role = employee.Role,
                        SkillName = employeeSkill.SkillName,
                        Rating = employeeSkill.Rating
                    });
                }
            }

            _logger.LogInformation("SQL search returned {Count} results", results.Count);
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing SQL search");
            return new List<SearchResult>();
        }
    }

    public async Task<bool> SyncEmployeeAsync(Guid employeeId, string name, string role, CancellationToken cancellationToken = default)
    {
        try
        {
            var existing = await _employeeSummaryRepository.GetByEmployeeIdAsync(employeeId, cancellationToken);
            
            if (existing != null)
            {
                // Update existing employee summary
                existing.Name = name;
                existing.Role = role;
                await _employeeSummaryRepository.UpdateAsync(existing, cancellationToken);
            }
            else
            {
                // Insert new employee summary
                var employeeSummary = new EmployeeSummary
                {
                    SummaryId = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    Name = name,
                    Role = role
                };
                await _employeeSummaryRepository.AddAsync(employeeSummary, cancellationToken);
            }

            await _employeeSummaryRepository.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Synced employee to search database: EmployeeId={EmployeeId}, Name={Name}", 
                employeeId, name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing employee to search database: EmployeeId={EmployeeId}", employeeId);
            return false;
        }
    }

    public async Task<bool> SyncEmployeeSkillAsync(Guid employeeId, string skillName, int rating, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get or create employee summary
            var employeeSummary = await _employeeSummaryRepository.GetByEmployeeIdAsync(employeeId, cancellationToken);
            
            if (employeeSummary == null)
            {
                _logger.LogWarning("Employee summary not found for EmployeeId={EmployeeId}. Cannot sync skill.", employeeId);
                return false;
            }

            // Get or create skill
            var existingSkill = await _employeeSummarySkillRepository.GetBySummaryIdAndSkillNameAsync(
                employeeSummary.SummaryId, skillName, cancellationToken);

            if (existingSkill != null)
            {
                // Update existing skill
                existingSkill.Rating = rating;
                await _employeeSummarySkillRepository.UpdateAsync(existingSkill, cancellationToken);
            }
            else
            {
                // Insert new skill
                var newSkill = new EmployeeSummarySkill
                {
                    SummarySkillId = Guid.NewGuid(),
                    SummaryId = employeeSummary.SummaryId,
                    SkillName = skillName,
                    Rating = rating
                };
                await _employeeSummarySkillRepository.AddAsync(newSkill, cancellationToken);
            }

            await _employeeSummarySkillRepository.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Synced employee skill to search database: EmployeeId={EmployeeId}, Skill={Skill}, Rating={Rating}", 
                employeeId, skillName, rating);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing employee skill to search database: EmployeeId={EmployeeId}, Skill={Skill}", 
                employeeId, skillName);
            return false;
        }
    }
}

