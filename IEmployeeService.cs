using PayrollManagementSystem.API.DTOs;

namespace PayrollManagementSystem.API.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto employeeDto);
        Task<List<EmployeeResponseDto>> GetAllEmployeesAsync();
    }
}
