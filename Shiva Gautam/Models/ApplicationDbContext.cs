using Microsoft.EntityFrameworkCore;

namespace Shiva_Gautam.Models
    
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
       public DbSet<UserLogin> UserLogins { get; set; }
    }
}
