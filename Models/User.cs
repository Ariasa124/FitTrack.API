namespace FitTrack.API.Models
{
    // CATATAN PATCH: Ini satu-satunya class User di seluruh project sekarang.
    // Sebelumnya ada class "User" KEDUA yang didefinisikan ulang di Data/FitTrackDbContext.cs
    // (dengan Id bertipe Guid). Itu bikin DbSet<User> Users diam-diam mengikat ke class yang
    // SALAH, karena di C# class yang didefinisikan langsung di namespace lokal menang
    // dibanding class dari `using`. Tabel "Users" yang sudah dibuat migration awal pakai
    // Id INTEGER (bukan uuid), makanya model di sini disamakan ke int.
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Client";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}