using System.Collections.Concurrent;
using System.Text.Json;
using BibliaSagrada.Api.Domain;

namespace BibliaSagrada.Api.Services;

/// <summary>
/// Lê traduções de <c>{DataRoot}/traducoes</c>:
/// <list type="bullet">
/// <item><c>traducoes.json</c>: lista de traduções e licenças.</item>
/// <item><c>{id}/{LIVRO}.json</c>: <c>{ "book": "GEN", "chapters": [["v1", "v2"], ...] }</c>.</item>
/// </list>
/// Uma tradução sem arquivos aparece com <c>HasText = false</c>; o site mostra só as referências.
/// </summary>
public sealed class JsonFolderBibleTextProvider : IBibleTextProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly string _root;
    private readonly ConcurrentDictionary<string, BookFile?> _books = new();
    private readonly Lazy<IReadOnlyList<Translation>> _translations;

    public JsonFolderBibleTextProvider(string dataRoot)
    {
        _root = Path.Combine(dataRoot, "traducoes");
        _translations = new Lazy<IReadOnlyList<Translation>>(LoadTranslations);
    }

    public IReadOnlyList<Translation> GetTranslations() => _translations.Value;

    public Chapter? GetChapter(string translationId, string book, int chapter)
    {
        if (!IsSafeSegment(translationId) || !IsSafeSegment(book) || chapter < 1)
        {
            return null;
        }

        var key = $"{translationId.ToLowerInvariant()}/{book.ToUpperInvariant()}";
        var file = _books.GetOrAdd(key, _ => LoadBook(translationId.ToLowerInvariant(), book.ToUpperInvariant()));
        if (file is null || chapter > file.Chapters.Count)
        {
            return null;
        }

        var verses = file.Chapters[chapter - 1]
            .Select((text, i) => new Verse(i + 1, text))
            .ToList();
        return new Chapter(translationId.ToLowerInvariant(), book.ToUpperInvariant(), chapter, verses);
    }

    private IReadOnlyList<Translation> LoadTranslations()
    {
        var path = Path.Combine(_root, "traducoes.json");
        if (!File.Exists(path))
        {
            return [];
        }

        var entries = JsonSerializer.Deserialize<List<TranslationEntry>>(File.ReadAllText(path), JsonOptions) ?? [];
        return entries
            .Select(e => new Translation(
                e.Id, e.Name, e.Abbreviation, e.License, e.Attribution, e.Url,
                HasText: Directory.Exists(Path.Combine(_root, e.Id))
                         && Directory.EnumerateFiles(Path.Combine(_root, e.Id), "*.json").Any()))
            .ToList();
    }

    private BookFile? LoadBook(string translationId, string book)
    {
        var path = Path.Combine(_root, translationId, $"{book}.json");
        return File.Exists(path)
            ? JsonSerializer.Deserialize<BookFile>(File.ReadAllText(path), JsonOptions)
            : null;
    }

    private static bool IsSafeSegment(string value) =>
        value.Length is > 0 and <= 16 && value.All(char.IsAsciiLetterOrDigit);

    private sealed record TranslationEntry(
        string Id, string Name, string Abbreviation, string License, string Attribution, string? Url);

    private sealed record BookFile(string Book, List<List<string>> Chapters);
}
