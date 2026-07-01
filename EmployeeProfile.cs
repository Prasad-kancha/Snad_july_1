using AutoMapper;
using PayrollManagementSystem.API.DTOs;
using PayrollManagementSystem.API.Models;

namespace PayrollManagementSystem.API.Mappings
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<CreateEmployeeDto,Employee>();
            CreateMap<Employee, EmployeeResponseDto>();
            CreateMap<UpdateEmployeeDto, Employee>();
            CreateMap<Employee, UpdateEmployeeDto>();
        }

    }
}
