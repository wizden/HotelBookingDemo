using BusinessLogic.Database;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Tests.Shared
{
    public class SqliteFixture : IDisposable
    {
        private readonly SqliteConnection _connection;

        public DbContextOptions<HotelContext> Options { get; }

        public SqliteFixture()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            Options = new DbContextOptionsBuilder<HotelContext>()
                .UseSqlite(_connection)
                .Options;

            using var context = new HotelContext(Options);
            context.Database.Migrate();
        }

        public HotelContext CreateContext()
            => new HotelContext(Options);

        public void Dispose()
        {
            _connection.Dispose();
        }
    }
}
