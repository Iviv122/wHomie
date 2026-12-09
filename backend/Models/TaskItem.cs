using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wHomie.Models
{
    public class TaskItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [ForeignKey(nameof(CourseId))]
        public long CourseId { get; set; }

        [Required]
        [MaxLength(5000)]
        public string Description { get; set; } = null!;

        // Miliseconds (standart 1 second)
        public float TimeLimit { get; set; } = 1000;

        public string DirectoryPath { get; set; } = null!;
    }
}
