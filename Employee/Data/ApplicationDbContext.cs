using Employee.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Employee.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions options):base (options)
        {
            
        }
        public DbSet<EmployeeModel> Employees { get; set; }
    }
}
