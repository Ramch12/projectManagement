namespace ProjectManagement.Models.Domain
{
    public class Project
    {
        public Guid Id { set; get; }

        public required string Name { set; get; }

        //ForeignKey
        public required Guid DepartmentId { set; get; }

        // Navigation
        public Department Department { get; set; } = null!;
        public ICollection<ProjectTask> Tasks { set; get; }

    }
}