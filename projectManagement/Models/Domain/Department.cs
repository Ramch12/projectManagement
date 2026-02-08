namespace ProjectManagement.Models.Domain
{
    public class Department
    {
        public Guid Id { set; get; }
        public required string Name { set; get; }

        //Navigation
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }


}


