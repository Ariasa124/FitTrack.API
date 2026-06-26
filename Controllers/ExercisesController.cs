using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitTrack.API.Data;
using FitTrack.API.Models;
using System.Threading.Tasks;

namespace FitTrack.API.Controllers
{
    [Authorize] // Proteksi Token JWT
    [ApiController]
    [Route("api/[controller]")]
    public class ExercisesController : ControllerBase
    {
        private readonly FitTrackDbContext _context;

        public ExercisesController(FitTrackDbContext context)
        {
            _context = context;
        }

        // POST: api/Exercises
        [HttpPost]
        public async Task<ActionResult<FitTrack.API.Models.Exercise>> PostExercise([FromBody] FitTrack.API.Models.Exercise exercise)
        {
            if (exercise == null) return BadRequest("Data gerakan tidak valid.");
            
            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();
            return Ok(exercise);
        }
    }
}