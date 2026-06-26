namespace FitTrack.API.DTOs
{
    public class CreateDailyLogDto
    {
        // PATCH: sebelumnya "PlanId" (Guid) nunjuk ke FitnessPlans yang gak pernah dipakai
        // di UI manapun (mobile selalu kirim Guid kosong -> selalu 404). Sekarang nunjuk ke
        // WorkoutProgram (yang memang ditampilkan & dipilih user di web & mobile).
        public int WorkoutProgramId { get; set; }
        public int CaloriesBurned { get; set; }
        public int WaterIntakeMl { get; set; }
        public string? Notes { get; set; }
    }

    public class DailyLogResponseDto
    {
        public Guid Id { get; set; }
        public int WorkoutProgramId { get; set; }
        public int ClientId { get; set; }
        public DateTime LogDate { get; set; }
        public int CaloriesBurned { get; set; }
        public int WaterIntakeMl { get; set; }
        public string? Notes { get; set; }
        public bool IsCompleted { get; set; }
    }

    // DTO khusus untuk menampung hasil Raw SQL Agregasi (Kreativitas/Nilai Plus)
    public class UserProgressSummaryDto
    {
        public int TotalDaysLogged { get; set; }
        public int TotalCaloriesBurned { get; set; }
        public double AvgWaterIntakeMl { get; set; }
    }
}