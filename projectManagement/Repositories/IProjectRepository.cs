namespace ProjectManagement.Repositories
{
    using Microsoft.AspNetCore.Mvc;
    using ProjectManagement.Models.Domain;
    public interface IProjectRepository
    {
        public Task<Project> CreateAsync(Project dto);
        public Task<List<Project>> GetAllAsync(string? filterOn,string? filterQuery,int? limit,int? page);
    }
}
