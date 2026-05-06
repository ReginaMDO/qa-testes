using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MinhasFinancas.Infrastructure.Data;

namespace MinhasFinancas.IntegrationTests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram>
    where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<MinhasFinancasDbContext>>();
            services.RemoveAll<MinhasFinancasDbContext>();

            var dbPath = Path.Combine(Path.GetTempPath(), $"minhasfinancas_int_{Guid.NewGuid():N}.db");
            services.AddDbContext<MinhasFinancasDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));
        });
    }
}
