using Microsoft.EntityFrameworkCore;
 
namespace React__backend.net.Models
{
    public class EmployeeContext : DbContext

    {
        public EmployeeContext(DbContextOptions<EmployeeContext> options): base(options)
        {


        }
           public DbSet<Employess> Employees { get; set; }   
            
        }


    }

