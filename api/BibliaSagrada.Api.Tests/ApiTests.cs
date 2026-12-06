using System.Net;
using System.Net.Http.Json;
using BibliaSagrada.Api.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BibliaSagrada.Api.Tests;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Genesis_traz_eventos_em_ordem()
    {
        var book = await _client.GetFromJsonAsync<BookStudy>("/api/livros/genesis");

        Assert.NotNull(book);
        Assert.Equal("GEN", book.Book);
        Assert.NotEmpty(book.Events);
        Assert.Equal(book.Events.OrderBy(e => e.Order).Select(e => e.Id), book.Events.Select(e => e.Id));
    }

    [Fact]
    public async Task Livro_inexistente_retorna_404()
    {
        var response = await _client.GetAsync("/api/livros/inexistente");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Traducoes_informam_licenca()
    {
        var translations = await _client.GetFromJsonAsync<List<Translation>>("/api/traducoes");

        Assert.NotNull(translations);
        Assert.Contains(translations, t => t.Id == "naa" && t.License.Contains("Sociedade Bíblica do Brasil"));
    }

    [Theory]
    [InlineData("/api/traducoes/naa/GEN/0")]
    [InlineData("/api/traducoes/..%2F..%2Fsecret/GEN/1")]
    public async Task Capitulo_invalido_retorna_404(string url)
    {
        var response = await _client.GetAsync(url);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
