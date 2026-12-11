using Microsoft.EntityFrameworkCore;
using wHomie.Models;

namespace wHomie.Contexts
{
    public class ContentContext : DbContext
    {
        public ContentContext(DbContextOptions<ContentContext> options)
            : base(options)
        {
        }

        public DbSet<CourseItem> Movie { get; set; } = default!;

        public DbSet<TaskItem> Tasks { get; set; } = default!;
    }
}
