using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BadgeSystem.API.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        // Usa una connection string dummy per design-time
        // Questo permette di creare migrations senza connettersi al database
        optionsBuilder.UseMySql(
            "Server=localhost;Database=BadgeSystemDB;User=root;Password=dummy;",
            new MySqlServerVersion(new Version(8, 0, 21))
        );

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
