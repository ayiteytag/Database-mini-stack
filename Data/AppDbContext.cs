using Database_mini_stack.Models;
using Microsoft.EntityFrameworkCore;

namespace Database_mini_stack.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<FormSubmission> FormSubmissions { get; set; }
    }
}
