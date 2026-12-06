using BibliaSagrada.Api.Services;

namespace BibliaSagrada.Api.Tests;

public sealed class JsonFolderBibleTextProviderTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Le_capitulo_e_marca_traducao_com_texto()
    {
        var dir = Path.Combine(_root, "traducoes");
        Directory.CreateDirectory(Path.Combine(dir, "teste"));
        File.WriteAllText(Path.Combine(dir, "traducoes.json"),
            """[{ "id": "teste", "name": "Teste", "abbreviation": "TST", "license": "livre", "attribution": "x", "url": null }]""");
        File.WriteAllText(Path.Combine(dir, "teste", "GEN.json"),
            """{ "book": "GEN", "chapters": [["a", "b"], ["c"]] }""");

        var provider = new JsonFolderBibleTextProvider(_root);

        Assert.True(Assert.Single(provider.GetTranslations()).HasText);
        var chapter = provider.GetChapter("teste", "gen", 2);
        Assert.NotNull(chapter);
        Assert.Equal("c", Assert.Single(chapter.Verses).Text);
        Assert.Null(provider.GetChapter("teste", "GEN", 3));
    }

    [Fact]
    public void Traducao_sem_arquivos_fica_sem_texto()
    {
        var dir = Path.Combine(_root, "traducoes");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "traducoes.json"),
            """[{ "id": "naa", "name": "NAA", "abbreviation": "NAA", "license": "SBB", "attribution": "x", "url": null }]""");

        var provider = new JsonFolderBibleTextProvider(_root);

        Assert.False(Assert.Single(provider.GetTranslations()).HasText);
        Assert.Null(provider.GetChapter("naa", "GEN", 1));
    }
}
