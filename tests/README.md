# 🧪 softNerd — Pasta de Testes

Esta pasta tem os testes de unidade (rodam em todo PR), o teste SQL das procedures/triggers (roda no CI
num Postgres real) e chamadas de exemplo da API para o REST Client. Conferido em 11/11/2026: **627 testes de
unidade** (624 passam, 3 ignorados).

---

## 📁 Estrutura

```
tests/
├── sql/
│   └── procedures-triggers.sql   # triggers, funções e procedure do postgres.sql (CI, dentro de um ROLLBACK)
├── api/                          # Chamadas de exemplo via REST Client (VS Code) — cobrem só os módulos antigos
│   ├── http-client.env.json      # Variáveis (versionado só com valores de exemplo)
│   ├── 01-auth.http              # Login, quick-login, refresh, logout (HttpOnly cookies)
│   ├── 02-products.http          # CRUD de produtos + ajuste de estoque
│   ├── 03-comanda.http           # Comanda: abrir, adicionar, remover, pontos, fechar
│   ├── 04-championship.http      # Campeonatos: criar, registrar, alterar status
│   ├── 05-users-points.http      # Usuários: listar, perfil, adicionar pontos
│   ├── 06-venda-avulsa.http      # Venda avulsa no balcão
│   ├── 07-lgpd.http              # LGPD: exercício de direitos, protocolo, resposta admin
│   ├── 08-audit.http             # Audit Log: listagem paginada e filtrada (admin)
│   └── 09-upload.http            # Upload de imagem (admin only, JPEG/PNG/WebP, máx. 5MB)
│
└── unit/
    └── CardGameStore.Tests/
        ├── Services/      # 28 arquivos — regras de negócio (auth, comanda, PDV, crediário, Pix, liguinha, Liga Mensal, Vigia…)
        ├── Controllers/   # 6 — respostas HTTP e permissões
        ├── Middleware/    # 3 — permissão do operador, fotos leves, log de pedidos
        ├── Deploy/        # 6 — regras do deploy (robô espera 1 min, docker rm guarda log, versão do nginx…)
        ├── Models/  DTOs/  Data/  Hubs/
        └── CardGameStore.Tests.csproj
```

Os testes de unidade usam **SQLite em memória** (e EF InMemory em alguns casos); o Mongo é simulado.

---

## ▶️ Como rodar os testes de API (REST Client)

### Pré-requisitos
- VS Code com extensão **REST Client** (Humao Feng)
- Backend rodando (`make up` ou `docker compose up -d`)

### Passo a passo

1. Abra qualquer arquivo `.http` no VS Code
2. No canto superior direito, selecione o ambiente **dev**
3. Execute os requests **em ordem** — cada um popula variáveis usadas pelos próximos
4. Após o login (#1 em 01-auth.http), copie o `accessToken` e cole em `adminToken` no `http-client.env.json`
5. Após o quick-login (#4), copie `accessToken` → `clientToken` e `comandaId` → `comandaId`
6. Após submeter uma solicitação LGPD (#1 em 07-lgpd.http), copie o `protocol` → `lgpdProtocol`

### Cookies HttpOnly — autenticação JWT

O backend emite os tokens como cookies **HttpOnly** (invisíveis ao JavaScript):

| Situação | Como testar |
|---|---|
| Browser (produção) | Cookies enviados automaticamente com `withCredentials: true` |
| REST Client (VS Code) | Copie o valor do `Set-Cookie` da resposta e cole em `Cookie:` nos próximos requests |
| Swagger UI | Use a aba *Authorize* para inserir o token manualmente |

### Fluxo completo recomendado

```
01-auth.http      → #1 (admin login)   → copiar adminToken
01-auth.http      → #4 (quick-login)   → copiar clientToken + comandaId
02-products.http  → #4 (criar produto) → copiar productId
05-users-points.http → #1 (listar)     → copiar userId
03-comanda.http   → #4, #8, #10        → fluxo completo de comanda
04-championship.http → #2              → copiar championshipId
06-venda-avulsa.http → #1, #2          → venda no balcão
07-lgpd.http      → #1 (solicitação)   → copiar lgpdProtocol
08-audit.http     → #1 (listar logs)
09-upload.http    → #1 (upload imagem)
```

---

## 🔬 Como rodar os testes unitários (xUnit)

### Pré-requisitos
- .NET 10 SDK instalado (`dotnet --list-sdks` mostra uma 10.0.x) — ou rode dentro do container `mcr.microsoft.com/dotnet/sdk:10.0`

### Comandos

```bash
# Na raiz do projeto
cd tests/unit/CardGameStore.Tests

# Restaurar pacotes
dotnet restore

# Executar todos os testes
dotnet test

# Executar com output detalhado
dotnet test --logger "console;verbosity=detailed"

# Executar apenas testes de LGPD
dotnet test --filter "FullyQualifiedName~LgpdServiceTests"

# Executar apenas testes de Audit
dotnet test --filter "FullyQualifiedName~AuditServiceTests"

# Executar apenas testes de comanda
dotnet test --filter "FullyQualifiedName~ComandaServiceTests"
```

### Cobertura de código (coverlet)

```bash
cd tests/unit/CardGameStore.Tests

# Gerar relatório de cobertura em XML (Cobertura format)
dotnet test --collect:"XPlat Code Coverage" \
  --results-directory ./TestResults

# Gerar relatório HTML com ReportGenerator (instale uma vez)
dotnet tool install -g dotnet-reportgenerator-globaltool

reportgenerator \
  -reports:"./TestResults/**/coverage.cobertura.xml" \
  -targetdir:"./TestResults/coverage-report" \
  -reporttypes:Html

# Abra TestResults/coverage-report/index.html no browser
```

---

## ✅ Cobertura dos testes

| Componente         | REST Client | xUnit |
|--------------------|:-----------:|:-----:|
| Autenticação       | ✅ 01-auth  | ✅    |
| Produtos/Estoque   | ✅ 02       | ✅    |
| Comanda            | ✅ 03       | ✅    |
| Campeonatos        | ✅ 04       | ✅    |
| Usuários/Pontos    | ✅ 05       | ✅    |
| Venda Avulsa       | ✅ 06       | ✅    |
| LGPD — Direitos    | ✅ 07       | ✅    |
| Audit Log          | ✅ 08       | ✅    |
| Upload de Imagem   | ✅ 09       | —     |
| Anúncios           | —           | ✅    |

---

## ⚠️ Atenção

- O `http-client.env.json` **é versionado** (só com valores de exemplo, e o repositório é público). Não grave
  senha nem token real nele: use um `http-client.private.env.json` local, que o REST Client também lê
- Os testes unitários usam **SQLite em memória** (sem necessidade de Docker)
- Os testes de API precisam do backend rodando na porta `5000`
- O upload de imagem (09-upload.http) requer um arquivo local — edite `@imagePath` no arquivo
