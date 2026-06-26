using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FitTrack.API.Models // <-- Pastikan ini sesuai dengan folder proyek Anda
{
    public class Exercise
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int Sets { get; set; }

        [Required]
        public int Reps { get; set; }

        [Required]
        public int WorkoutProgramId { get; set; }

        [JsonIgnore]
        [ForeignKey("WorkoutProgramId")]
        // Jika file WorkoutProgram.cs Anda berada di folder Models yang sama, ini akan otomatis aman sekarang
        public WorkoutProgram? WorkoutProgram { get; set; } 
    }
}