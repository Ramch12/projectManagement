namespace ProjectManagement.Controllers
{

    using AutoMapper;
    using Microsoft.AspNetCore.Mvc;
    using ProjectManagement.Models.Domain;
    using ProjectManagement.Models.DTO;
    using ProjectManagement.Repositories;

    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;
        public ProjectController(IProjectRepository projectRepository, IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        // Create Project
        // POST : /api/project
        [HttpPost]
        public async Task<IActionResult> CreateProject(AddProjectRequest dto)
        {
            var projectDomain = _mapper.Map<Project>(dto);

            projectDomain = await _projectRepository.CreateAsync(projectDomain);

            var projectDTO = _mapper.Map<AddProjectRequest>(projectDomain);
                
            return Ok(new
            {
                status = true,
                message = "Project Successfully created",
                project = projectDTO
            });
        }

        // Get All Project
        // GET : /api/project?filterOn=filteName&filterQuery=Track
        [HttpGet]
        public async Task<IActionResult> GetAllProject([FromQuery] string? filterOn, [FromQuery] string? filterQuery, [FromQuery] int? limit, [FromQuery] int? page)
        {

           var projectDomainLists = await _projectRepository.GetAllAsync(filterOn,filterQuery, limit, page);

           var projectDtos = _mapper.Map<List<ProjectDto>>(projectDomainLists);

            return Ok(projectDtos);
        }
    }
}
