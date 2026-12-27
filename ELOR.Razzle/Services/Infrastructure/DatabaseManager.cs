using ELOR.Razzle.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ELOR.Razzle.Services.Infrastructure
{
    public sealed class DatabaseManager(string dataDir)
    {
        public SqliteConnection Create(string file, byte[] dek, SqliteOpenMode mode = SqliteOpenMode.ReadWrite) =>
        new(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(dataDir, file),
            Password = Convert.ToBase64String(dek),
            ForeignKeys = true,
            Mode = mode
        }.ToString());

        // EF gets a connection string, so it owns the connection and disposes it
        public RazzleDbContext Open(string file, byte[] dek, SqliteOpenMode mode = SqliteOpenMode.ReadWrite)
        {
            using var connection = Create(file, dek, mode);
            var options = new DbContextOptionsBuilder<RazzleDbContext>()
                .UseSqlite(connection.ConnectionString)
                .Options;

            return new RazzleDbContext(options);
        }

        // Creates the schema or applies pending migrations
        public async Task InitializeAsync(string file, byte[] dek, SqliteOpenMode mode = SqliteOpenMode.ReadWrite)
        {
            Directory.CreateDirectory(dataDir);
            await using var db = Open(file, dek, mode);
            await db.Database.MigrateAsync();
        }

        public void Delete(string file, byte[] dek)
        {
            using (var connection = Create(file, dek, SqliteOpenMode.ReadWriteCreate))
                SqliteConnection.ClearPool(connection);
            File.Delete(Path.Combine(dataDir, file));
        }
    }
}