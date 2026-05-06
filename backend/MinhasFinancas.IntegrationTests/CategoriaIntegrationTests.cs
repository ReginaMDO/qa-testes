using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace MinhasFinancas.IntegrationTests;

public class CategoriaIntegrationTests
{
    [Fact]
    public async Task Post_categoria_retorna_Created_e_GetById_retorna_dados()
    {
        using var app = IntegrationApp.Create();
        var client = app.Client;

        var create = new
        {
            descricao = "Alimentação integração",
            finalidade = 0,
        };

        var post = await client.PostAsJsonAsync(ApiRoutes.Categorias, create);
        post.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await post.Content.ReadFromJsonAsync<CategoriaResponseDto>(IntegrationJson.Options);
        created!.Id.Should().NotBeEmpty();

        var get = await client.GetAsync($"{ApiRoutes.Categorias}/{created.Id}");
        get.StatusCode.Should().Be(HttpStatusCode.OK);
        var roundTrip = await get.Content.ReadFromJsonAsync<CategoriaResponseDto>(IntegrationJson.Options);
        roundTrip!.Descricao.Should().Be("Alimentação integração");
    }
}
