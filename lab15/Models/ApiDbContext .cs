using Microsoft.EntityFrameworkCore;

namespace lab15.Models
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options)
        : base(options)
        {
        }

        public DbSet<StudentModel> StudentModel { get; set; }
    }

}
