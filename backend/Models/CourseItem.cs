using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wHomie.Models
{
    public class CourseItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [Column(TypeName = "date")]
        public DateOnly CreationDate { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = null!;

        public ICollection<TaskItem> Tasks { get; set; } = [];
    }
}
