using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitTrack.API.Models
{
    public class WorkoutProgram
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationWeeks { get; set; }

        // Properti navigasi untuk relasi One-to-Many
        public List<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}