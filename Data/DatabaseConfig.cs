using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace LinqModule.Data;

public static class DatabaseConfig
{
    public static string Password { get; set; } = "";

    private static string GetConnectionString(string database)
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = "localhost",
            Port = 5432,
            Database = database,
            Username = "postgres",
            Password = Password
        };

        return builder.ConnectionString;
    }

    public static LibraryContext GetLibraryContext()
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseNpgsql(GetConnectionString("library"))
            .Options;

        return new LibraryContext(options);
    }

    public static OnlineShopContext GetOnlineShopContext()
    {
        var options = new DbContextOptionsBuilder<OnlineShopContext>()
            .UseNpgsql(GetConnectionString("online_shop"))
            .Options;

        return new OnlineShopContext(options);
    }

    public static UniversityContext GetUniversityContext()
    {
        var options = new DbContextOptionsBuilder<UniversityContext>()
            .UseNpgsql(GetConnectionString("university"))
            .Options;

        return new UniversityContext(options);
    }

    public static ClinicContext GetClinicContext()
    {
        var options = new DbContextOptionsBuilder<ClinicContext>()
            .UseNpgsql(GetConnectionString("clinic"))
            .Options;

        return new ClinicContext(options);
    }
}