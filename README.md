# Bíblia em Conexões (nome provisório)

Site de estudo bíblico com infográficos interativos: linhas do tempo, mapas, genealogias,
referências cruzadas, curiosidades e achados arqueológicos com fonte, em dois níveis
(resumo e aprofundado). Primeiro livro: **Gênesis**.

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `api/` | API ASP.NET Core (.NET 10) e testes xUnit |
| `web/` | Front-end Angular 22, responsivo e instalável (PWA) |
| `data/livros/{livro}/` | Dados curados: `eventos.json`, `pessoas.json`, `lugares.json` |
| `data/traducoes/` | Textos bíblicos plugáveis (veja `data/traducoes/LEIA-ME.md`) |

## Rodando localmente

Pré-requisitos: .NET SDK 10 e Node 22+.

```bash
# API em http://localhost:5163
cd api
dotnet run --project BibliaSagrada.Api --launch-profile http

# Site em http://localhost:4200 (o /api é redirecionado para a API)
cd web
npm install
npm start
```

Testes: `dotnet test` em `api/` e `npx ng test --watch=false` em `web/`.

## Princípios do conteúdo

- Toda afirmação aponta para um texto bíblico ou uma fonte (escavação, publicação).
- Datas aparecem com a cronologia que as sustenta; quando não há consenso, o site diz isso.
- Lugares indicam o grau de certeza da identificação (segura, provável, debatida, região).
- Texto de traduções protegidas (NAA, ARA, ACF) só entra com licença por escrito.
