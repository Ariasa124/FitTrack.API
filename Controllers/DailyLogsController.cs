using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Dapper;
using FitTrack.API.Data;
using FitTrack.API.Models;
using FitTrack.API.DTOs;

namespace FitTrack.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Hanya untuk user yang sudah login
    public class DailyLogsController : ControllerBase
    {
        private readonly FitTrackDbContext _efContext;
        private readonly DapperContext _dapperContext;

        public DailyLogsController(FitTrackDbContext efContext, DapperContext dapperContext)
        {
            _efContext = efContext;
            _dapperContext = dapperContext;
        }

        // ==========================================
        // 1. WRITE OPERATIONS (Menggunakan EF CORE)
        // ==========================================

        // Mencatat log kebugaran baru hari ini
        [HttpPost]
        public async Task<IActionResult> CreateLog([FromBody] CreateDailyLogDto request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            // PATCH: dulu Guid.Parse(userIdClaim) -> selalu FormatException karena
            // User.Id (dan klaim NameIdentifier) tipenya int, bukan Guid.
            int clientId = int.Parse(userIdClaim);

            // PATCH: dulu cek ke _efContext.FitnessPlans pakai request.PlanId (Guid).
            // FitnessPlans itu data terpisah yang gak pernah ditampilkan/dipilih di web
            // maupun mobile, jadi mobile selalu kirim Guid kosong -> selalu NotFound di sini.
            // Sekarang cek ke Programs (WorkoutProgram), entity yang memang ditampilkan &
            // dipilih user di kedua app.
            var program = await _efContext.Programs.FindAsync(request.WorkoutProgramId);
            if (program == null) return NotFound(new { error = "Program latihan tidak ditemukan." });

            // Cek apakah hari ini user sudah mengisi log untuk program ini (mencegah duplikasi data harian)
            DateTime today = DateTime.UtcNow.Date;
            bool alreadyLogged = await _efContext.DailyLogs
                .AnyAsync(l => l.WorkoutProgramId == request.WorkoutProgramId && l.ClientId == clientId && l.LogDate == today);

            if (alreadyLogged)
                return BadRequest(new { error = "Anda sudah mengisi catatan progres untuk hari ini." });

            // PATCH: WorkoutProgram gak punya field TargetCalories (itu cuma ada di FitnessPlan
            // yang udah gak dipakai lagi di sini), jadi gak bisa dibandingkan ke kalori target.
            // Aksi ini sendiri ("Selesai Latihan Hari Ini") sudah merepresentasikan progres
            // selesai, makanya langsung ditandai selesai.
            var newLog = new DailyLog
            {
                WorkoutProgramId = request.WorkoutProgramId,
                ClientId = clientId,
                LogDate = today,
                CaloriesBurned = request.CaloriesBurned,
                WaterIntakeMl = request.WaterIntakeMl,
                Notes = request.Notes ?? string.Empty,
                IsCompleted = true
            };

            _efContext.DailyLogs.Add(newLog);
            await _efContext.SaveChangesAsync();

            return Ok(new { message = "Catatan harian berhasil disimpan!", logId = newLog.Id });
        }

        // ==========================================
        // 2. READ OPERATIONS (DAPPER + Raw SQL Aggregation)
        // ==========================================

        // Mengambil semua riwayat log milik user yang sedang login
        [HttpGet("my-logs")]
        public async Task<IActionResult> GetMyLogs()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            int clientId = int.Parse(userIdClaim);

            using var connection = _dapperContext.CreateConnection();
            
            string query = @"SELECT ""Id"", ""WorkoutProgramId"", ""ClientId"", ""LogDate"", 
                                    ""CaloriesBurned"", ""WaterIntakeMl"", ""Notes"", ""IsCompleted"" 
                             FROM ""DailyLogs"" 
                             WHERE ""ClientId"" = @ClientId 
                             ORDER BY ""LogDate"" DESC";

            var logs = await connection.QueryAsync<DailyLogResponseDto>(query, new { ClientId = clientId });
            return Ok(logs);
        }

        // FITUR INISIATIF PLUS: Ringkasan Analitik menggunakan SQL Aggregation (SUM, AVG)
        [HttpGet("analytics")]
        public async Task<IActionResult> GetUserAnalytics()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            int clientId = int.Parse(userIdClaim);

            using var connection = _dapperContext.CreateConnection();

            // Kueri Raw SQL kompleks untuk menghitung total akumulasi data
            string query = @"
                SELECT 
                    COUNT(""Id"") AS TotalDaysLogged,
                    COALESCE(SUM(""CaloriesBurned""), 0) AS TotalCaloriesBurned,
                    COALESCE(AVG(""WaterIntakeMl""), 0) AS AvgWaterIntakeMl
                FROM ""DailyLogs""
                WHERE ""ClientId"" = @ClientId";

            var summary = await connection.QueryFirstOrDefaultAsync<UserProgressSummaryDto>(query, new { ClientId = clientId });
            return Ok(summary);
        }
    }
}