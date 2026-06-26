using System.Data;
using Npgsql;

namespace FitTrack.API.Data
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string tidak ditemukan.");

            // KUNCI PENTING UNTUK POSTGRESQL:
            // Memastikan .NET dapat memetakan objek DateTime C# ke tipe Timestamp PostgreSQL secara otomatis tanpa error zona waktu.
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        // Mengembalikan IDbConnection yang siap pakai untuk Raw SQL Dapper
        public IDbConnection CreateConnection()
        {
            var connection = new NpgsqlConnection(_connectionString);
            return connection;
        }
    }
}