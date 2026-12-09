using Microsoft.EntityFrameworkCore;
using wHomie.Models;

namespace wHomie.Contexts
{
    public class TaskContext : DbContext
    {
        public TaskContext(DbContextOptions<TaskContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Movie { get; set; } = default!;
    }
}
