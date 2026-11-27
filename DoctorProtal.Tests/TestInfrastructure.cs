using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DoctorProtal.Tests
{
    internal sealed class StubCurrentUser : ICurrentUserService
    {
        public int? UserId { get; set; } = 1;
        public string? UserName => "tester";
        public bool IsAuthenticated => true;
        public bool IsInRole(string role) => true;
    }

    internal sealed class StubMediaUrlResolver : DoctorPortal.Application.Services.IMediaUrlResolver
    {
        public string? Resolve(string? storedValue, string defaultFolder) => storedValue;
    }

    internal sealed class TestDatabase : IDisposable
    {
        private readonly SqliteConnection _connection;

        public TestDatabase(ICurrentUserService? currentUser = null)
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<DoctorPortalDBContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new DoctorPortalDBContext(options, currentUser ?? new StubCurrentUser());
            Context.Database.EnsureCreated();
        }

        public DoctorPortalDBContext Context { get; }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
