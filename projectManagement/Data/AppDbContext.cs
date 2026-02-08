namespace ProjectManagement.Data
{
    using Microsoft.EntityFrameworkCore;
    using ProjectManagement.Models.Domain;
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<ProjectTask> Tasks { set; get; }
        public DbSet<Project> Projects { set; get; }
        public DbSet<Employee> Employees { set; get; }
        public DbSet<Department> Departments { set; get; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>().HasData(
                new Department 
                {  
                    Id = Guid.Parse("01748627-c75a-45e6-9197-f00d80cac3d4"), 
                    Name = "Design" 
                },
                new Department
                {
                    Id = Guid.Parse("be58be25-9843-4a4f-bd1e-822c3d236c0c"),
                    Name = "Development"
                },
                new Department
                {
                     Id = Guid.Parse("6117cda1-c97a-4c80-aea5-8f466fb2e9f6"),
                     Name = "Testing"
                }
             );

            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = Guid.Parse("2a713d8f-5312-4d8c-af5a-50261d1f13d9"),
                    FullName = "Emp1",
                    Email = "emp1@gmail.com"
                },
                new Employee
                {
                    Id = Guid.Parse("3b81cb1c-dec8-4a22-a640-e9c810d5182e"),
                    FullName = "Emp2",
                    Email = "emp1@gmail.com"
                },
                new Employee
                {
                    Id = Guid.Parse("c09e55d1-41d7-41f8-9f8e-85d1d829a7ac"),
                    FullName = "Emp3",
                    Email = "emp1@gmail.com"
                }
             );
        }

    }
}
