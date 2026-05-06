using System.Text.Json;

namespace MinhasFinancas.IntegrationTests;

internal static class IntegrationJson
{
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
    };
}

internal sealed class PagedResultDto<T>
{
    public List<T> Items { get; set; } = [];
}

internal sealed class PessoaResponseDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = "";
}

internal sealed class CategoriaResponseDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = "";
}

internal sealed class TransacaoResponseDto
{
    public Guid Id { get; set; }
    public Guid PessoaId { get; set; }
}

internal sealed class TotalPorPessoaDto
{
    public Guid PessoaId { get; set; }
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }
}
