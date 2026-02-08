namespace ProjectManagement.Models.Domain
{
    public class Employee
    {
        public Guid Id { set; get; }

        public required string FullName { set; get; }
        public required string Email { set; get; }

        // Navigation
        public ICollection<ProjectTask> Tasks{ get; set; }
    }
}
