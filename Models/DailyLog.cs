using System;

namespace FitTrack.API.Models
{
    // CATATAN PATCH:
    // 1. Dipindah dari Data/FitTrackDbContext.cs ke folder Models.
    // 2. ClientId diubah dari Guid -> int, samain sama User.Id.
    // 3. "PlanId" (Guid, nunjuk ke FitnessPlans) DIGANTI jadi "WorkoutProgramId" (int,
    //    nunjuk ke Programs/WorkoutProgram). Alasannya: baik web maupun mobile app
    //    nampilin & memilih data dari /api/Programs (WorkoutProgram), BUKAN dari
    //    /api/FitnessPlans. Sebelumnya DailyLog nunjuk ke FitnessPlans yang gak pernah
    //    dipakai/ditampilkan di UI manapun, jadi field PlanId di mobile selalu dikirim
    //    Guid kosong (00000000-...) dan endpoint selalu balas 404. Sekarang DailyLog
    //    nunjuk ke program yang user benar-benar lihat & pilih di app.
    public class DailyLog
    {
        public Guid Id { get; set; }
        public int WorkoutProgramId { get; set; }
        public int ClientId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime LogDate { get; set; } = DateTime.UtcNow;
        public int CaloriesBurned { get; set; }
        public int WaterIntakeMl { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
