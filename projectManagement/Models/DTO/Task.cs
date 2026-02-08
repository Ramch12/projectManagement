namespace ProjectManagement.Models.DTO
{
    public class Task
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public bool IsCompleted { get; set; }

        // Foreign Key

        public Guid ProjectId { set; get; }
        public Guid EmployeeId { set; get; }

        // Navigation Properties


    }
}
