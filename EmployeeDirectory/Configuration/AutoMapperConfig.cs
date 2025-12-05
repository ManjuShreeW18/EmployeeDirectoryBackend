using AutoMapper;
using EmployeeDirectory.Models;

namespace EmployeeDirectory.Configuration
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            // Map between Employee and EmployeeDTO
            CreateMap<Employee, EmployeeDTO>().ReverseMap();

            // Map Employee to Employee (used for updates)
            CreateMap<Employee, Employee>();
        }
    }
}
