using System;

namespace FitTrack.API.Models
{
    // CATATAN PATCH: dipindah dari Data/FitTrackDbContext.cs ke folder Models supaya gak ada
    // class "siluman" lagi yang nyelip di file DbContext. CoachId diubah dari Guid -> int
    // karena User.Id (yang menjadi acuan CoachId) tipenya int, bukan Guid.
    public class FitnessPlan
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CoachId { get; set; }
        public int TargetCalories { get; set; }
        public int DurationDays { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
