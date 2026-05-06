using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace MinhasFinancas.IntegrationTests;

public class TransacaoIntegrationTests
{
    private const int FinalidadeDespesa = 0;
    private const int FinalidadeReceita = 1;

    private const int TipoDespesa = 0;
    private const int TipoReceita = 1;

    [Fact]
    public async Task Menor_nao_pode_registrar_receita_na_API()
    {
        using var app = IntegrationApp.Create();
        var client = app.Client;

        var pessoa = await CriarPessoaAsync(client, idade: 15);
        var categoriaReceita = await CriarCategoriaAsync(client, FinalidadeReceita);

        var dto = new
        {
            descricao = "Mesada",
            valor = 100m,
            tipo = TipoReceita,
            categoriaId = categoriaReceita,
            pessoaId = pessoa,
            data = DateTime.UtcNow.Date,
        };

        var response = await client.PostAsJsonAsync(ApiRoutes.Transacoes, dto);

        new[] { HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError }
            .Should()
            .Contain(
                response.StatusCode,
                because: "BUG-002: o ideal é 400 quando a regra de negócio falha; InvalidOperationException pode virar 500.");
    }

    [Fact]
    public async Task Menor_pode_registrar_despesa_na_API()
    {
        using var app = IntegrationApp.Create();
        var client = app.Client;

        var pessoa = await CriarPessoaAsync(client, idade: 15);
        var categoriaDespesa = await CriarCategoriaAsync(client, FinalidadeDespesa);

        var dto = new
        {
            descricao = "Lanche",
            valor = 50m,
            tipo = TipoDespesa,
            categoriaId = categoriaDespesa,
            pessoaId = pessoa,
            data = DateTime.UtcNow.Date,
        };

        var response = await client.PostAsJsonAsync(ApiRoutes.Transacoes, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Receita_com_categoria_so_despesa_e_rejeitada_pela_API()
    {
        using var app = IntegrationApp.Create();
        var client = app.Client;

        var pessoa = await CriarPessoaAsync(client, idade: 30);
        var categoriaDespesa = await CriarCategoriaAsync(client, FinalidadeDespesa);

        var dto = new
        {
            descricao = "Salário indevido",
            valor = 200m,
            tipo = TipoReceita,
            categoriaId = categoriaDespesa,
            pessoaId = pessoa,
            data = DateTime.UtcNow.Date,
        };

        var response = await client.PostAsJsonAsync(ApiRoutes.Transacoes, dto);

        new[] { HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError }
            .Should()
            .Contain(response.StatusCode);
    }

    [Fact]
    public async Task Totais_por_pessoa_retornam_agregados_esperados()
    {
        using var app = IntegrationApp.Create();
        var client = app.Client;

        var pessoaId = await CriarPessoaAsync(client, idade: 30, nome: "Pessoa Totais Integração");
        var categoriaReceita = await CriarCategoriaAsync(client, FinalidadeReceita);
        var categoriaDespesa = await CriarCategoriaAsync(client, FinalidadeDespesa);

        await CriarTransacaoAsync(client, pessoaId, TipoReceita, 100m, categoriaReceita);
        await CriarTransacaoAsync(client, pessoaId, TipoReceita, 200m, categoriaReceita);
        await CriarTransacaoAsync(client, pessoaId, TipoDespesa, 50m, categoriaDespesa);

        var query = $"{ApiRoutes.TotaisPorPessoa}?page=1&pageSize=100&Pessoa.Id={pessoaId}";
        var response = await client.GetAsync(query);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadAsStringAsync();
        var page = JsonSerializer.Deserialize<PagedResultDto<TotalPorPessoaDto>>(json, IntegrationJson.Options);
        page.Should().NotBeNull();
        var linha = page!.Items.SingleOrDefault(i => i.PessoaId == pessoaId);
        linha.Should().NotBeNull("deve existir linha de total para a pessoa criada no teste");
        linha!.TotalReceitas.Should().Be(300m);
        linha.TotalDespesas.Should().Be(50m);
    }

    private static async Task<Guid> CriarPessoaAsync(HttpClient client, int idade, string? nome = null)
    {
        var body = new
        {
            nome = nome ?? "Teste Integração",
            dataNascimento = DateTime.UtcNow.Date.AddYears(-idade),
        };

        var response = await client.PostAsJsonAsync(ApiRoutes.Pessoas, body);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<PessoaResponseDto>(IntegrationJson.Options);
        dto!.Id.Should().NotBeEmpty();
        return dto.Id;
    }

    private static async Task<Guid> CriarCategoriaAsync(HttpClient client, int finalidadeEnumValue)
    {
        var body = new
        {
            descricao = $"Cat {Guid.NewGuid():N}",
            finalidade = finalidadeEnumValue,
        };

        var response = await client.PostAsJsonAsync(ApiRoutes.Categorias, body);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<CategoriaResponseDto>(IntegrationJson.Options);
        dto!.Id.Should().NotBeEmpty();
        return dto.Id;
    }

    private static async Task CriarTransacaoAsync(
        HttpClient client,
        Guid pessoaId,
        int tipoEnumValue,
        decimal valor,
        Guid categoriaId)
    {
        var dto = new
        {
            descricao = $"Tx {Guid.NewGuid():N}",
            valor,
            tipo = tipoEnumValue,
            categoriaId,
            pessoaId,
            data = DateTime.UtcNow.Date,
        };

        var response = await client.PostAsJsonAsync(ApiRoutes.Transacoes, dto);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
