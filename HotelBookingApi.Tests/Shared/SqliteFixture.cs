using BusinessLogic.Database;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Tests.Shared
{
    public class SqliteFixture : IDisposable
    {
        private readonly SqliteConnection _connection;

        public HotelContext Context { get; }

        public SqliteFixture()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<HotelContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new HotelContext(options);
            Context.Database.EnsureCreated();
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
