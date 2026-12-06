namespace BibliaSagrada.Api.Domain;

/// <summary>Uma tradução da Bíblia e as condições de uso do seu texto.</summary>
public sealed record Translation(
    string Id,
    string Name,
    string Abbreviation,
    string License,
    string Attribution,
    string? Url,
    bool HasText);

public sealed record Verse(int Number, string Text);

public sealed record Chapter(string TranslationId, string Book, int Number, IReadOnlyList<Verse> Verses);

/// <summary>Uma data possível para um evento, segundo uma cronologia identificada.</summary>
public sealed record DatingOption(string Chronology, string Label, string Basis);

/// <summary>Uma fonte que sustenta uma afirmação (texto bíblico, escavação, publicação).</summary>
public sealed record Source(string Title, string? Detail, string? Url);

public sealed record Finding(string Title, string Summary, IReadOnlyList<Source> Sources);

public sealed record StudyEvent(
    string Id,
    int Order,
    string Period,
    string Title,
    string Reference,
    string Summary,
    string Detail,
    IReadOnlyList<DatingOption> Dating,
    IReadOnlyList<string> People,
    IReadOnlyList<string> Places,
    IReadOnlyList<string> CrossReferences,
    IReadOnlyList<string> Curiosities);

public sealed record Person(
    string Id,
    string Name,
    string? Meaning,
    string? Father,
    string? Mother,
    IReadOnlyList<string> Spouses,
    int? AgeAtDeath,
    IReadOnlyList<string> References,
    string Summary);

public sealed record Place(
    string Id,
    string Name,
    string? ModernName,
    double? Latitude,
    double? Longitude,
    string Certainty,
    IReadOnlyList<string> References,
    string Summary,
    IReadOnlyList<Finding> Findings);

public sealed record BookStudy(
    string Book,
    string Name,
    IReadOnlyList<StudyEvent> Events,
    IReadOnlyList<Person> People,
    IReadOnlyList<Place> Places);
