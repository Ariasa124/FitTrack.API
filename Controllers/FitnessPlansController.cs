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
    [Authorize] // Mengamankan seluruh endpoint di controller ini dengan JWT
    public class FitnessPlansController : ControllerBase
    {
        private readonly FitTrackDbContext _efContext; // Untuk WRITE (EF Core)
        private readonly DapperContext _dapperContext; // Untuk READ (Dapper)

        public FitnessPlansController(FitTrackDbContext efContext, DapperContext dapperContext)
        {
            _efContext = efContext;
            _dapperContext = dapperContext;
        }

        // ==========================================
        // 1. READ OPERATIONS (Menggunakan DAPPER + Raw SQL)
        // ==========================================

        // Ambil semua program latihan
        [HttpGet]
        public async Task<IActionResult> GetAllPlans()
        {
            using var connection = _dapperContext.CreateConnection();
            
            // Menggunakan Raw SQL Query murni sesuai kriteria
            string query = @"SELECT ""Id"", ""CoachId"", ""Title"", ""Description"", 
                                    ""TargetCalories"", ""DurationDays"", ""CreatedAt"" 
                             FROM ""FitnessPlans"" 
                             ORDER BY ""CreatedAt"" DESC";

            var plans = await connection.QueryAsync<FitnessPlanResponseDto>(query);
            return Ok(plans);
        }

        // Ambil satu program latihan berdasarkan ID
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlanById(Guid id)
        {
            using var connection = _dapperContext.CreateConnection();
            
            string query = @"SELECT ""Id"", ""CoachId"", ""Title"", ""Description"", 
                                    ""TargetCalories"", ""DurationDays"", ""CreatedAt"" 
                             FROM ""FitnessPlans"" 
                             WHERE ""Id"" = @Id";

            var plan = await connection.QueryFirstOrDefaultAsync<FitnessPlanResponseDto>(query, new { Id = id });
            
            if (plan == null)
                return NotFound(new { error = "Program latihan tidak ditemukan." });

            return Ok(plan);
        }


        // ==========================================
        // 2. WRITE OPERATIONS (Menggunakan ENTITY FRAMEWORK CORE)
        // ==========================================

        // Membuat program latihan baru
        [HttpPost]
        public async Task<IActionResult> CreatePlan([FromBody] CreateFitnessPlanDto request)
        {
            // Ambil UserId otomatis dari JWT Token yang dikirim frontend
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

            // PATCH: dulu di sini Guid.Parse(userIdClaim) -- tapi userIdClaim isinya angka
            // biasa (mis. "1") karena User.Id tipenya int, bukan Guid. Guid.Parse("1") pasti
            // throw FormatException -> 500 setiap kali bikin Fitness Plan.
            int coachId = int.Parse(userIdClaim);

            var newPlan = new FitnessPlan
            {
                CoachId = coachId,
                Title = request.Title,
                Description = request.Description,
                TargetCalories = request.TargetCalories,
                DurationDays = request.DurationDays
            };

            // Simpan ke database via EF Core
            _efContext.FitnessPlans.Add(newPlan);
            await _efContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlanById), new { id = newPlan.Id }, newPlan);
        }

        // Mengubah program latihan (Update)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] CreateFitnessPlanDto request)
        {
            var plan = await _efContext.FitnessPlans.FindAsync(id);
            if (plan == null) return NotFound(new { error = "Program latihan tidak ditemukan." });

            // Cek apakah yang mengedit adalah Coach pemilik program tersebut
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (plan.CoachId.ToString() != userIdClaim) 
                return Forbid(); // Melarang jika bukan pembuatnya

            plan.Title = request.Title;
            plan.Description = request.Description;
            plan.TargetCalories = request.TargetCalories;
            plan.DurationDays = request.DurationDays;

            await _efContext.SaveChangesAsync();
            return Ok(new { message = "Program latihan berhasil diperbarui." });
        }

        // Menghapus program latihan (Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlan(Guid id)
        {
            var plan = await _efContext.FitnessPlans.FindAsync(id);
            if (plan == null) return NotFound(new { error = "Program latihan tidak ditemukan." });

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (plan.CoachId.ToString() != userIdClaim) return Forbid();

            _efContext.FitnessPlans.Remove(plan);
            await _efContext.SaveChangesAsync();

            return Ok(new { message = "Program latihan berhasil dihapus." });
        }
    }
}
