namespace ProjectManagement.Models.Domain
{
    public class ProjectTask
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public bool IsCompleted { get; set; }

        // Foreign Key

        public Guid ProjectId { set; get; }
        public Guid EmployeeId { set; get; }

        // Navigation Properties
        public ICollection<Employee> Employees { set; get; } = new List<Employee>();
        public ICollection<Project> Projects { set; get; } = new List<Project>();
    }
}
