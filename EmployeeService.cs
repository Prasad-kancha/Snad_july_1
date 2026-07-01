using PayrollManagementSystem.API.Data;
using PayrollManagementSystem.API.DTOs;
using PayrollManagementSystem.API.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace PayrollManagementSystem.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeService(ApplicationDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<Employee>(employeeDto);
            employee.EmployeeCode = Guid.NewGuid().ToString().Substring(0, 8);

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            return _mapper.Map<EmployeeResponseDto>(employee);
        }

        public async Task<List<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
          var employees= await _context.Employees.ToListAsync();
            return _mapper.Map<List<EmployeeResponseDto>>(employees);
            //throw new NotImplementedException();
        }
    }
}
