using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ELOR.Razzle.Data
{
    // Used only by "dotnet ef" tools to build migrations
    public sealed class RazzleDbContextFactory : IDesignTimeDbContextFactory<RazzleDbContext>
    {
        public RazzleDbContext CreateDbContext(string[] args) =>
            new(new DbContextOptionsBuilder<RazzleDbContext>()
                .UseSqlite("Data Source=design.db")
                .Options);
    }
}
