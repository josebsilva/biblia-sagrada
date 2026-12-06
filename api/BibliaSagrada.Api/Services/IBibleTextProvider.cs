using BibliaSagrada.Api.Domain;

namespace BibliaSagrada.Api.Services;

/// <summary>
/// Fonte do texto bíblico. O site não depende de uma tradução específica:
/// trocar a NAA, a ACF ou a Bíblia Livre é só trocar os arquivos ou a implementação.
/// </summary>
public interface IBibleTextProvider
{
    IReadOnlyList<Translation> GetTranslations();

    Chapter? GetChapter(string translationId, string book, int chapter);
}
