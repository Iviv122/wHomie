using Microsoft.EntityFrameworkCore;
using wHomie.Models;

namespace wHomie.Contexts
{
    public class CourseContext : DbContext
    {
        public CourseContext(DbContextOptions<CourseContext> options)
            : base(options)
        {
        }

        public DbSet<CourseItem> Movie { get; set; } = default!;
    }
}
