namespace FitTrack.API.DTOs
{
    public class CreateFitnessPlanDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TargetCalories { get; set; }
        public int DurationDays { get; set; }
    }

    public class FitnessPlanResponseDto
    {
        public Guid Id { get; set; }
        public int CoachId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TargetCalories { get; set; }
        public int DurationDays { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}