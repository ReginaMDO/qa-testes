using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace MinhasFinancas.IntegrationTests;

public class PessoaDeleteIntegrationTests
{
    private const int FinalidadeDespesa = 0;
    private const int TipoDespesa = 0;

    [Fact]
    public async Task Delete_pessoa_remove_transacoes_em_cascade()
    {
        using var app = IntegrationApp.Create();
        var client = app.Client;

        var pessoaBody = new
        {
            nome = "Cascade integração",
            dataNascimento = DateTime.UtcNow.Date.AddYears(-30),
        };
        var pessoaResp = await client.PostAsJsonAsync(ApiRoutes.Pessoas, pessoaBody);
        pessoaResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var pessoa = await pessoaResp.Content.ReadFromJsonAsync<PessoaResponseDto>(IntegrationJson.Options);
        var pessoaId = pessoa!.Id;

        var catBody = new { descricao = "Despesa cat", finalidade = FinalidadeDespesa };
        var catResp = await client.PostAsJsonAsync(ApiRoutes.Categorias, catBody);
        catResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var cat = await catResp.Content.ReadFromJsonAsync<CategoriaResponseDto>(IntegrationJson.Options);

        var txBody = new
        {
            descricao = "Gasto antes do delete",
            valor = 10m,
            tipo = TipoDespesa,
            categoriaId = cat!.Id,
            pessoaId,
            data = DateTime.UtcNow.Date,
        };
        var txResp = await client.PostAsJsonAsync(ApiRoutes.Transacoes, txBody);
        txResp.StatusCode.Should().Be(HttpStatusCode.Created);

        (await TransacoesDaPessoaCountAsync(client, pessoaId)).Should().Be(1);

        var delete = await client.DeleteAsync($"{ApiRoutes.Pessoas}/{pessoaId}");
        delete.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await TransacoesDaPessoaCountAsync(client, pessoaId)).Should().Be(0);
    }

    private static async Task<int> TransacoesDaPessoaCountAsync(HttpClient client, Guid pessoaId)
    {
        var response = await client.GetAsync($"{ApiRoutes.Transacoes}?page=1&pageSize=500");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadAsStringAsync();
        var page = JsonSerializer.Deserialize<PagedResultDto<TransacaoResponseDto>>(json, IntegrationJson.Options);
        return page!.Items.Count(t => t.PessoaId == pessoaId);
    }
}
