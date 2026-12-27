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

        public RazzleDbContext Open(string file, byte[] dek)
        {
            var options = new DbContextOptionsBuilder<RazzleDbContext>()
                .UseSqlite(Create(file, dek))
                .Options;

            return new RazzleDbContext(options);
        }
    }
}
