using System.Reflection;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Client;

public class BakeryDbContextFactory : IDesignTimeDbContextFactory<BakeryDbContext>
{
    public BakeryDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
        .AddUserSecrets(Assembly.GetExecutingAssembly())
        .Build();

        var options = new DbContextOptionsBuilder<BakeryDbContext>()
        .UseNpgsql(config.GetConnectionString("pgsql"))
        .Options;

        return new BakeryDbContext(options);
    }
}