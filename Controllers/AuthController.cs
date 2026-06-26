using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FitTrack.API.Data;
using FitTrack.API.Models;
using FitTrack.API.DTOs;

namespace FitTrack.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FitTrackDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(FitTrackDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // =========================================================================
        // 1. ENDPOINT REGISTER
        // =========================================================================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            // Validasi apakah email sudah terdaftar
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { error = "Email sudah digunakan oleh akun lain." });
            }

            // Hashing password menggunakan BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = passwordHash,
                Role = request.Role,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registrasi berhasil! Silakan login." });
        }

        // =========================================================================
        // 2. ENDPOINT LOGIN (Menghasilkan JWT Token)
        // =========================================================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            // Cari user berdasarkan email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
            {
                return BadRequest(new { error = "Email atau password salah." });
            }

            // Verifikasi password cocok atau tidak
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return BadRequest(new { error = "Email atau password salah." });
            }

            // Jika benar, buatkan JWT Token untuk akses aplikasi
            string token = CreateToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                FullName = user.FullName,
                Role = user.Role
            };

            return Ok(response);
        }

        // =========================================================================
        // FUNGSI UTILITAS: Membuat JWT Token
        // =========================================================================
        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            // PATCH: section di appsettings.json namanya "Jwt" (Key/Issuer/Audience), bukan
            // "JwtSettings" (Secret/Issuer/Audience) seperti sebelumnya. Sebelum dibenerin,
            // baris ini selalu gagal nemu config-nya dan diam-diam jatuh ke fallback hardcoded
            // -- gak bikin error, tapi appsettings.json jadi gak ada efeknya sama sekali.
            var jwtSettings = _configuration.GetSection("Jwt");
            var secretKey = jwtSettings["Key"] ?? "KunciRahasiaFitTrackSuperSecure12345!!!";
            var issuer = jwtSettings["Issuer"] ?? "FitTrackAPI";
            var audience = jwtSettings["Audience"] ?? "FitTrackWeb";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7), // Token aktif selama 7 hari
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}