using Microsoft.EntityFrameworkCore;
using System;
using FitTrack.API.Models; // <-- Namespace model Anda yang benar

namespace FitTrack.API.Data
{
    public class FitTrackDbContext : DbContext
    {
        public FitTrackDbContext(DbContextOptions<FitTrackDbContext> options) : base(options)
        {
        }

        // Kita panggil Models. secara spesifik untuk menghindari tabrakan nama dengan controller siluman
        public DbSet<User> Users { get; set; }
        public DbSet<FitTrack.API.Models.WorkoutProgram> Programs { get; set; }
        public DbSet<FitTrack.API.Models.Exercise> Exercises { get; set; }
        public DbSet<FitnessPlan> FitnessPlans { get; set; }
        public DbSet<DailyLog> DailyLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<FitTrack.API.Models.WorkoutProgram>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<FitnessPlan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<DailyLog>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            // Konfigurasi relasi One-to-Many antara WorkoutProgram dan Exercise
            modelBuilder.Entity<FitTrack.API.Models.Exercise>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                
                entity.HasOne(e => e.WorkoutProgram)
                      .WithMany(p => p.Exercises)
                      .HasForeignKey(e => e.WorkoutProgramId)
                      .OnDelete(DeleteBehavior.Cascade); // Jika program dihapus, gerakan di dalamnya ikut terhapus
            });
        }
    }
    // CATATAN PATCH: class User/FitnessPlan/DailyLog yang dulu "nyelip" di sini sudah
    // dipindah & dirapikan ke folder Models/ (lihat Models/User.cs, Models/FitnessPlan.cs,
    // Models/DailyLog.cs). Ini yang sebelumnya bikin DbSet<User> Users ke-bind ke class
    // User yang salah (Id Guid vs Id int) karena ada dua "User" sekaligus.
}