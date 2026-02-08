namespace ProjectManagement.Repositories
{
    using Microsoft.AspNetCore.Http.HttpResults;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.ChangeTracking;
    using ProjectManagement.Data;
    using ProjectManagement.Models.Domain;
    using System.ComponentModel;

    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;
        public ProjectRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Project> CreateAsync(Project project)
        {
            project.Id = Guid.NewGuid();
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<List<Project>> GetAllAsync(string? filterOn, string? filterQuery, int? limit, int? page)
        {
            var projects = _context.Projects
                  .Include(p => p.Department)
                  //.Include(p => p.Tasks)
                  .AsQueryable();

            if (string.IsNullOrWhiteSpace(filterOn) ==false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if(filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    projects = projects.Where(pr => pr.Name.Contains(filterQuery));
                }
            }

            if (limit.HasValue && page.HasValue)
            {
                var skip = (page.Value - 1) * limit.Value;
                projects = projects.Skip(skip).Take(limit.Value);
            }

            return await projects.ToListAsync();
        }
    }
}
