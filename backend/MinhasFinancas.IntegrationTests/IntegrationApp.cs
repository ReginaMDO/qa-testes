using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinhasFinancas.API.Controllers;
using MinhasFinancas.Infrastructure.Data;

namespace MinhasFinancas.IntegrationTests;

internal sealed class IntegrationApp : IDisposable
{
    private readonly CustomWebApplicationFactory<CategoriasController> _factory;

    private IntegrationApp(CustomWebApplicationFactory<CategoriasController> factory)
    {
        _factory = factory;
        Client = factory.CreateClient();
        EnsureSchema();
    }

    internal HttpClient Client { get; }

    private void EnsureSchema()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MinhasFinancasDbContext>();
        db.Database.EnsureCreated();
    }

    internal static IntegrationApp Create() => new(new CustomWebApplicationFactory<CategoriasController>());

    public void Dispose() => _factory.Dispose();
}