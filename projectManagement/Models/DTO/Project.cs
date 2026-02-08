using ProjectManagement.Models.Domain;

namespace ProjectManagement.Models.DTO
{
    public class ProjectDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;

        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
    }
}
