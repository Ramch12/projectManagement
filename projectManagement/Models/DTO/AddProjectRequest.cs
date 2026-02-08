using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProjectManagement.Models.Domain;

namespace ProjectManagement.Models.DTO
{
    public class AddProjectRequest
    {
        public Guid Id { set; get; }

        public required string Name { set; get; }

        //ForeignKey
        public  required Guid DepartmentId { set; get; }

        // Navigation
        public Department Department { get; set; }
    }
}
