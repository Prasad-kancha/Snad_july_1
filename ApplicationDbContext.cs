using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.API.Models;

namespace PayrollManagementSystem.API.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
            
        }
        public DbSet<Employee> Employees { get; set; }

    }
}
