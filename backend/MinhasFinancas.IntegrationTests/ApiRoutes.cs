namespace MinhasFinancas.IntegrationTests;

/// <summary>
/// Rotas versionadas da API (controllers usam api/v{version}/[controller]).
/// </summary>
internal static class ApiRoutes
{
    private const string V1 = "/api/v1.0";

    internal static string Pessoas => $"{V1}/Pessoas";
    internal static string Categorias => $"{V1}/Categorias";
    internal static string Transacoes => $"{V1}/Transacoes";
    internal static string TotaisPorPessoa => $"{V1}/Totais/pessoas";
}
