


namespace projectManagement.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using ProjectManagement.Models.DTO;


    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        [HttpGet]
        //[Route("{id}")]
        public IActionResult GetAllTask()
        {

            return Ok(new List<Task> {
                   new Task 
                   {   Id = Guid.Parse("ceb5e5f7-e5b1-490f-9868-3d33fcb4bf44"), 
                       Title = "My Task1", IsCompleted = true, 
                       EmployeeId = Guid.Parse("e626c47c-1d25-4745-bea5-cf95e4e7b23a"), 
                       ProjectId = Guid.Parse("eebf7e57-7644-4c72-bead-c1680e13a8bf")
                   },
                   new Task
                   {   Id = Guid.Parse("ceb5e5f7-e5b1-490f-9868-3d33fcb4bf44"),
                       Title = "My Task2", IsCompleted = true,
                       EmployeeId = Guid.Parse("e626c47c-1d25-4745-bea5-cf95e4e7b23a"),
                       ProjectId = Guid.Parse("eebf7e57-7644-4c72-bead-c1680e13a8bf")
                   },
                   new Task
                   {   Id = Guid.Parse("ceb5e5f7-e5b1-490f-9868-3d33fcb4bf44"),
                       Title = "My Task3", IsCompleted = true,
                       EmployeeId = Guid.Parse("e626c47c-1d25-4745-bea5-cf95e4e7b23a"),
                       ProjectId = Guid.Parse("eebf7e57-7644-4c72-bead-c1680e13a8bf")
                   }
            });



        }
    }
}
