namespace PayrollManagementSystem.API.DTOs
{
    public class EmployeeResponseDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; }=string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; }= string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public DateOnly HireDate { get; set; }
        public decimal Salary { get; set; }
        public string Gender { get; set; } = string.Empty;
    }
    
}
