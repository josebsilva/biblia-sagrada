using System.Collections.Concurrent;
using System.Text.Json;
using BibliaSagrada.Api.Domain;

namespace BibliaSagrada.Api.Services;

/// <summary>
/// Dados de estudo curados (eventos, pessoas, lugares) em <c>{DataRoot}/livros/{livro}/</c>.
/// São textos próprios do projeto, sem restrição de direitos autorais de traduções.
/// </summary>
public sealed class StudyRepository(string dataRoot)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ConcurrentDictionary<string, BookStudy?> _cache = new();

    public IReadOnlyList<string> GetBooks()
    {
        var dir = Path.Combine(dataRoot, "livros");
        return Directory.Exists(dir)
            ? Directory.EnumerateDirectories(dir).Select(Path.GetFileName).OfType<string>().Order().ToList()
            : [];
    }

    public BookStudy? GetBook(string book)
    {
        if (book.Length is 0 or > 32 || !book.All(c => char.IsAsciiLetterLower(c) || c == '-'))
        {
            return null;
        }

        return _cache.GetOrAdd(book, Load);
    }

    private BookStudy? Load(string book)
    {
        var dir = Path.Combine(dataRoot, "livros", book);
        var meta = Read<BookMeta>(dir, "livro.json");
        if (meta is null)
        {
            return null;
        }

        var events = (Read<List<StudyEvent>>(dir, "eventos.json") ?? []).OrderBy(e => e.Order).ToList();
        var people = Read<List<Person>>(dir, "pessoas.json") ?? [];
        var places = Read<List<Place>>(dir, "lugares.json") ?? [];
        return new BookStudy(meta.Book, meta.Name, events, people, places);
    }

    private static T? Read<T>(string dir, string file)
    {
        var path = Path.Combine(dir, file);
        return File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions) : default;
    }

    private sealed record BookMeta(string Book, string Name);
}
