using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace MinhasFinancas.IntegrationTests;

public class PessoaIntegrationTests
{
    [Fact]
    public async Task Post_pessoa_retorna_Created_com_corpo_valido()
    {
        using var app = IntegrationApp.Create();
        var client = app.Client;

        var body = new
        {
            nome = "Fulano Integração",
            dataNascimento = DateTime.UtcNow.Date.AddYears(-25),
        };

        var response = await client.PostAsJsonAsync(ApiRoutes.Pessoas, body);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<PessoaResponseDto>(IntegrationJson.Options);
        dto.Should().NotBeNull();
        dto!.Id.Should().NotBeEmpty();
        dto.Nome.Should().Be("Fulano Integração");
    }
}
