using BibliaSagrada.Api.Services;

namespace BibliaSagrada.Api.Tests;

/// <summary>Confere a consistência dos dados curados: todo id citado precisa existir.</summary>
public class DadosGenesisTests
{
    private static readonly string DataRoot = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "data"));

    private readonly Domain.BookStudy _book =
        new StudyRepository(DataRoot).GetBook("genesis") ?? throw new InvalidOperationException("genesis não encontrado");

    [Fact]
    public void Ids_sao_unicos()
    {
        Assert.Equal(_book.Events.Count, _book.Events.Select(e => e.Id).Distinct().Count());
        Assert.Equal(_book.People.Count, _book.People.Select(p => p.Id).Distinct().Count());
        Assert.Equal(_book.Places.Count, _book.Places.Select(p => p.Id).Distinct().Count());
    }

    [Fact]
    public void Eventos_citam_pessoas_e_lugares_existentes()
    {
        var people = _book.People.Select(p => p.Id).ToHashSet();
        var places = _book.Places.Select(p => p.Id).ToHashSet();

        foreach (var e in _book.Events)
        {
            Assert.All(e.People, id => Assert.Contains(id, people));
            Assert.All(e.Places, id => Assert.Contains(id, places));
            Assert.NotEmpty(e.Dating);
        }
    }

    [Fact]
    public void Parentescos_apontam_para_pessoas_existentes()
    {
        var people = _book.People.Select(p => p.Id).ToHashSet();
        foreach (var p in _book.People)
        {
            if (p.Father is not null) Assert.Contains(p.Father, people);
            if (p.Mother is not null) Assert.Contains(p.Mother, people);
            Assert.All(p.Spouses, id => Assert.Contains(id, people));
        }
    }
}
