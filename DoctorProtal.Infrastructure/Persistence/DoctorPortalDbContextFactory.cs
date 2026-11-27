using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DoctorPortal.Infrastructure.Persistence
{
    /// <summary>
    /// Used only by the EF Core CLI (migrations add / script). It never connects
    /// to a database for "migrations add", and it never reads the production
    /// connection string from appsettings.
    /// </summary>
    public class DoctorPortalDbContextFactory : IDesignTimeDbContextFactory<DoctorPortalDBContext>
    {
        public DoctorPortalDBContext CreateDbContext(string[] args)
        {
            var connectionString =
                Environment.GetEnvironmentVariable("ConnectionStrings__Production")
                ?? "Server=localhost;Database=DoctorPortalDB;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<DoctorPortalDBContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new DoctorPortalDBContext(options);
        }
    }
}
