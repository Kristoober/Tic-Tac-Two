using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace DAL;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = $"Data Source={FileHelper.BasePath}{FileHelper.DbExtention}";
        
        var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging()
            .Options;

        return new AppDbContext(contextOptions);
        /*var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        var connectionString = "Data Source=<%location%>app.db";
        connectionString = connectionString.Replace("<%location%>", FileHelper.BasePath);
        optionsBuilder.UseSqlite(connectionString);

        return new AppDbContext(optionsBuilder.Options);*/

    }
}