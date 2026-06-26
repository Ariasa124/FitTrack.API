using Microsoft.EntityFrameworkCore;
using FitTrack.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. PENGATURAN CORS (Disatukan agar tidak duplikat & bentrok)
// =========================================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllFrontends", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173", // React App / Admin
                "http://localhost:5174", // Port alternatif React
                "http://localhost:3000"  // Port alternatif React lainnya
              )
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// =========================================================================
// 2. DAFTARKAN LAYANAN DATABASE
// =========================================================================
builder.Services.AddDbContext<FitTrackDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<DapperContext>();

// =========================================================================
// 3. DAFTARKAN AUTENTIKASI JWT BEARER
// =========================================================================
// PATCH: section di appsettings.json itu "Jwt" (key: Key/Issuer/Audience), bukan
// "JwtSettings" (key: Secret/...) seperti sebelumnya. Karena gak match, secret yang
// dikonfigurasi di appsettings.json gak pernah kepake (selalu fallback ke hardcoded).
// Sekarang disamakan dengan section yang dipakai AuthController.cs.
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Key"] ?? "KunciRahasiaFitTrackSuperSecure12345!!!";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "FitTrackAPI",
        ValidAudience = jwtSettings["Audience"] ?? "FitTrackWeb",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// =========================================================================
// 4. DAFTARKAN CONTROLLER & OPENAPI
// =========================================================================
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// =========================================================================
// 5. KONFIGURASI MIDDLEWARE PIPELINE (Urutan sangat krusial!)
// =========================================================================

// Kebijakan CORS HARUS dipanggil paling pertama sebelum routing dan autentikasi
app.UseCors("AllowAllFrontends");

app.UseMiddleware<FitTrack.API.Middlewares.ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); 
    app.MapScalarApiReference(); 
}

// Catatan: Jika menguji di lokal via emulator/localhost HTTP, sebaiknya redirection ini dilewati dulu 
// atau pastikan profil runningnya pas agar tidak memaksa redirect ke port HTTPS yang salah.
app.UseHttpsRedirection();

// Prosedur wajib keamanan .NET: Autentikasi dulu baru Otorisasi
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();