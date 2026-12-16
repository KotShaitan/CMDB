using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class CmdbContextFactory : IDesignTimeDbContextFactory<CmdbContext>
{
    public CmdbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");
        }

        var options = new DbContextOptionsBuilder<CmdbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new CmdbContext(options);
    }
}
