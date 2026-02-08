namespace ProjectManagement.Mappings
{
    using AutoMapper;
    using ProjectManagement.Models.Domain;
    using ProjectManagement.Models.DTO;


    public class ProjectProfile : Profile
    {
     
        public ProjectProfile()
        {

            CreateMap<Project, AddProjectRequest>().ReverseMap();

            CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.DepartmentName,
                       opt => opt.MapFrom(src => src.Department.Name));
        }
    }
}
