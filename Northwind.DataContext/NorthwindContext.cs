using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Northwind.DataContext;

public class NorthwindContext(DbContextOptions<NorthwindContext> options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;
            
        SqlConnectionStringBuilder builder = new()
        {
            DataSource = "tcp:127.0.0.1,1433",
            InitialCatalog = "Northwind",
            TrustServerCertificate = true,
            MultipleActiveResultSets = true,
            ConnectTimeout = 3,
            UserID = Environment.GetEnvironmentVariable("SQLUSER"),
            Password = Environment.GetEnvironmentVariable("SQLPASSWORD"),
        };

        optionsBuilder.UseSqlServer(builder.ConnectionString);

        optionsBuilder.LogTo(NorthwindContextLogger.WriteLine,
            [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
    }
}