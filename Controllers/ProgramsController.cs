using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitTrack.API.Data;
using FitTrack.API.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace FitTrack.API.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProgramsController : ControllerBase
    {
        private readonly FitTrackDbContext _context;

        public ProgramsController(FitTrackDbContext context)
        {
            _context = context;
        }

        // GET: api/Programs
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Menggunakan .Select() untuk menentukan kolom yang dikirim ke Flutter
            // Ini mencegah Circular Reference dan memastikan nama key JSON konsisten
            var programs = await _context.Programs
                .Include(p => p.Exercises)
                .OrderByDescending(p => p.Id)
                .Select(p => new 
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.DurationWeeks, // Pastikan kolom ini sudah ada di model dan database
                    Exercises = p.Exercises.Select(e => new 
                    {
                        e.Id,
                        e.Name,
                        e.Sets,
                        e.Reps
                    })
                })
                .ToListAsync();

            return Ok(programs);
        }

        // POST: api/Programs
        [HttpPost]
        public async Task<ActionResult<WorkoutProgram>> Create([FromBody] WorkoutProgram model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Programs.Add(model);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = model.Id }, model);
        }

        // PUT: api/Programs/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkoutProgram model)
        {
            if (id != model.Id) return BadRequest("ID tidak cocok.");

            var program = await _context.Programs.FindAsync(id);
            if (program == null) return NotFound("Program tidak ditemukan.");

            program.Name = model.Name;
            program.Description = model.Description;
            program.DurationWeeks = model.DurationWeeks;

            await _context.SaveChangesAsync();
            return Ok(program);
        }

        // DELETE: api/Programs/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var program = await _context.Programs.FindAsync(id);
            if (program == null) return NotFound("Program tidak ditemukan.");

            _context.Programs.Remove(program);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Program berhasil dihapus." });
        }
    }
}