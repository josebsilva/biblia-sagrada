# Textos bíblicos

Cada tradução fica numa pasta com o seu `id` (o mesmo de `traducoes.json`), com um arquivo por livro:

```
traducoes/
  traducoes.json
  blivre/GEN.json
  naa/GEN.json      <- só depois de licenciada pela SBB
```

Formato de `GEN.json`:

```json
{ "book": "GEN", "chapters": [["No princípio ...", "..."], ["..."]] }
```

`chapters[0][0]` é Gênesis 1:1. Sem a pasta, a tradução aparece no site como "sem texto" e só as referências são mostradas.

**Direitos autorais:** não adicione aqui texto de tradução protegida (NAA, ARA, ACF, NVI...) sem licença por escrito.
A SBB permite sem autorização até 500 versículos, no máximo 50% de um livro e 25% da publicação.
