using BibliaSagrada.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Pasta de dados (JSON). Padrão: ../../data a partir do projeto, ou "DataRoot" no appsettings.
var dataRoot = builder.Configuration["DataRoot"] is { Length: > 0 } configured
    ? Path.GetFullPath(configured, builder.Environment.ContentRootPath)
    : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "data"));

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IBibleTextProvider>(new JsonFolderBibleTextProvider(dataRoot));
builder.Services.AddSingleton(new StudyRepository(dataRoot));
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"])
    .AllowAnyHeader()
    .WithMethods("GET")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

var api = app.MapGroup("/api");

api.MapGet("/traducoes", (IBibleTextProvider text) => text.GetTranslations());

api.MapGet("/traducoes/{traducao}/{livro}/{capitulo:int}", (string traducao, string livro, int capitulo, IBibleTextProvider text) =>
    text.GetChapter(traducao, livro, capitulo) is { } chapter ? Results.Ok(chapter) : Results.NotFound());

api.MapGet("/livros", (StudyRepository repo) => repo.GetBooks());

api.MapGet("/livros/{livro}", (string livro, StudyRepository repo) =>
    repo.GetBook(livro) is { } book ? Results.Ok(book) : Results.NotFound());

api.MapGet("/livros/{livro}/eventos/{id}", (string livro, string id, StudyRepository repo) =>
    repo.GetBook(livro)?.Events.FirstOrDefault(e => e.Id == id) is { } ev ? Results.Ok(ev) : Results.NotFound());

app.Run();

public partial class Program;
