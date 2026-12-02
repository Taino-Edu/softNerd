# softNerd — Documentação técnica

> Referência para quem vai rodar ou mexer no sistema. Conferida contra o código em **01/12/2026** (v1.105.0).
> O que mudou em cada versão fica no [CHANGELOG](../frontend/public/CHANGELOG.md). Listas que mudam toda
> semana (endpoints, telas, componentes, tabelas) **não** são copiadas aqui: são geradas do código em
> [mapa/](mapa/README.md) (`python scripts/gerar-mapa.py`).

## 1. Visão geral

Sistema de gestão da loja **Santuário Nerd** (card games, José Bonifácio–SP), em produção em
<https://santuarionerd.com.br>. Cobre três frentes:

1. **Venda** — PDV do balcão, comandas por QR Code na mesa e pedidos/pré-venda pelo site, com Pix do Banco Inter.
2. **Dinheiro** — crediário, contas a receber, painel financeiro e relatórios.
3. **Comunidade** — campeonatos, Liguinha (torneio suíço com telão e celular), Liga Mensal e o app Android da Liga.

Requisitos e regras de negócio: [requisitos/ELICITACAO.md](requisitos/ELICITACAO.md).

## 2. Arquitetura

| Camada | Tecnologia | Versão |
|---|---|---|
| API | ASP.NET Core (C#) | .NET 10 |
| ORM | Entity Framework Core + Npgsql | 10.0.x |
| Banco principal | PostgreSQL | 16 |
| Vendas do balcão e cache de cartas | MongoDB (driver C# 2.30) | 7 em produção, 4.4 no desenvolvimento |
| Tempo real | SignalR (`/hubs/comanda`, `/hubs/torneio`) | — |
| Front | Next.js (App Router) + React + TypeScript + Tailwind | 15.5 / 19.3 / 5.9 / 3.4 |
| App móvel | Flutter (Dart), Riverpod, Dio | Dart ≥ 3.13, Flutter ≥ 3.47 |
| Proxy | Nginx | 1.30.6 |
| Infra | Docker Compose numa VPS (Hostinger) atrás da Cloudflare | — |
| Testes | xUnit, Moq, FluentAssertions, coverlet; Playwright no front | — |

Diagramas (contexto, rede, camadas, fluxos, estados, MER): [arquitetura/DIAGRAMAS.md](arquitetura/DIAGRAMAS.md).
Endpoints por assunto e pontos de contato: [arquitetura/MAPA-ENDPOINTS-E-TOQUE.md](arquitetura/MAPA-ENDPOINTS-E-TOQUE.md).

### Organização do código

```
softNerd/
├── CardGameStore/                 # API (.NET 10)
│   ├── Controllers/               # só HTTP (36 controllers)
│   ├── Services/                  # regras: Interfaces/, Implementations/, Pedidos/, Campeonatos/,
│   │                              #         Crediarios/, Liga/, Vigia/
│   ├── Models/PostgreSQL|MongoDB  # entidades
│   ├── DTOs/  Common/  Validation/  Middleware/  Hubs/  HealthChecks/
│   ├── Configuration/             # ServicosDaLoja.cs (injeção), Funcionalidades.cs (chaves), Settings.cs
│   ├── Data/                      # AppDbContext, InicializacaoBanco.cs, Inicializacao/*.sql
│   └── Program.cs                 # autenticação, limites, CORS, pipeline
├── frontend/                      # Next.js 15 — app/ (63 telas), components/, lib/api/ (um arquivo por assunto)
├── mobile/                        # app Android da Liga (Flutter)
├── tests/
│   ├── unit/CardGameStore.Tests/  # 762 testes de unidade
│   ├── api/*.http                 # chamadas de exemplo (REST Client)
│   └── sql/                       # teste das procedures/triggers (roda no CI, Postgres real)
├── deploy/                        # compose de produção, nginx, update/rollout/backup, firewall
├── scripts/                       # gerar-mapa, smoke, carga da liguinha, vigia do deploy
└── docs/                          # esta pasta
```

Camadas da API e o que muda junto com o quê: [mapa/README.md](mapa/README.md).

## 3. Como rodar (desenvolvimento)

Pré-requisitos: .NET SDK 10, Node 24.22.1 (`frontend/.nvmrc`) e, se for usar Postgres, Docker.

```bash
# 1. Bancos (opcional — sem eles a API usa SQLite)
docker compose -f docker-compose.dev.yml up -d

# 2. API em http://localhost:5000 (Swagger em /swagger, só em desenvolvimento)
dotnet run --project CardGameStore --urls http://localhost:5000

# 3. Front em http://localhost:3000
cd frontend && npm ci && npm run dev
```

| Serviço | Endereço (dev) | Observação |
|---|---|---|
| Front | http://localhost:3000 | `NEXT_PUBLIC_API_URL` (padrão `http://localhost:5000`; ver `frontend/.env.local.example`) |
| API + Swagger | http://localhost:5000 | `appsettings.Development.json` |
| PostgreSQL | localhost:**5434** | usuário `cardgame_user`, senha `CardGame@2025`, banco `cardgamestore` (só dev) |
| MongoDB | localhost:27017 | sem senha (só dev) |

- Sem Postgres no ar, rode a API com `--ConnectionStrings:PostgreSQL=` (vazio) para usar **SQLite**.
- O primeiro boot cria o admin `admin@cardgamestore.com.br` com a senha de `ADMIN_SEED_PASSWORD`
  (ou a padrão de desenvolvimento, com aviso no log).
- App da Liga: `cd mobile && flutter run` (API em `localhost:5000` por padrão; outra com
  `--dart-define=API_URL=https://...`, ver `mobile/lib/config.dart`).

## 4. Banco de dados

- **Sem migrations.** `EnsureCreated` + `CardGameStore/Data/Inicializacao/postgres.sql` (e `sqlite.sql`), que
  rodam em **todo** startup e precisam ser idempotentes. Passo a passo em [mapa/README.md](mapa/README.md#banco-de-dados-tabela-ou-coluna-nova).
- 38 tabelas no PostgreSQL ([mapa/BACKEND.md](mapa/BACKEND.md)) + `estoque_movimentos` (criada pelo SQL).
- **Triggers:** `updated_at` em 12 tabelas; auditoria de estoque. **Funções:** `fn_estoque_baixo`,
  `fn_fechamento_comandas`, `fn_saldo_crediario`. **Procedures:** `pr_manutencao_banco` e `pr_conferir_integridade`
  (conta referências órfãs e linhas fora das regras, sem mexer em dado de negócio). **CHECK:** 11 restrições
  (`NOT VALID`: valem para gravações novas) para valores não negativos, quantidade e status. Expostas em
  `/api/relatorios/banco/*` (501 no SQLite). Reverter: `scripts/reverter-procedures-triggers.sql`.
- MongoDB guarda as vendas do balcão (`VendaAvulsa`) e o cache de cartas; a retirada do Mongo está planejada.

## 5. Autenticação e permissões

- JWT HS256 em **cookie HttpOnly** (`accessToken` 60 min, `refreshToken` 30 dias), `Secure` em produção,
  `SameSite=Lax`. O front usa `withCredentials`; o app guarda os cookies num pote persistente.
- Refresh token girado a cada uso, guardado como hash em `user_sessions`.
- Políticas: `AdminOnly` (dono + operador), `OwnerOnly` (só dono), `CustomerOrAdmin`. Operador é conferido
  rota a rota contra o perfil (`OperatorPermissionMiddleware`).
- Senha errada trava **a conta** (5 erros), não o IP. QR Code da mesa e primeiro acesso exigem o WhatsApp
  do cadastro e nunca abrem conta com senha, Google ou da equipe.
- Detalhes, riscos e pendências: [seguranca/ANALISE-SEGURANCA.md](seguranca/ANALISE-SEGURANCA.md).

## 6. Integrações

| Serviço | Para quê | Configuração |
|---|---|---|
| Banco Inter (API Banking) | cobranças Pix, OAuth2 + mTLS; robô confere a cada 5 min | certificado em `deploy/certs/inter/`; Client ID/Secret em `/admin/integracoes` (cifrados) |
| Resend (SMTP) | e-mails de senha, LGPD, avisos, comprovante de compra e de inscrição | `SMTP_*` |
| Google Gemini (`gemini-2.5-flash`) | assistente do painel | `GEMINI_API_KEY` |
| Pokémon TCG, Scryfall, Riftcodex, Scrydex, Riot | dados e preços de cartas | `POKEMON_API_KEY`, `RIOT_API_KEY` (opcionais) |
| tcgcsv.com (espelho do TCGplayer) | catálogo e preço de referência das cartas e lacrados; robô diário `PrecoCartasBackgroundService` | sem chave |
| Banco Central (PTAX) e AwesomeAPI | cotação do dólar para o preço de referência em reais | sem chave |
| Web Push (VAPID) | notificação no navegador | `VAPID_*` (gerar: `dotnet run --project CardGameStore -- gen-vapid`) |
| Google Identity | Entrar com Google | `GOOGLE_CLIENT_ID` (vazio = botão escondido) |

## 7. Variáveis de produção

Ficam em `/opt/santuarionerd/.env` na VPS (modelo: [`deploy/.env.example`](../deploy/.env.example)) e entram
no container pelo `deploy/docker-compose.prod.yml`. Só valem as que o compose repassa:

`POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`, `MONGO_USER`, `MONGO_PASSWORD`, `JWT_SECRET`,
`GOOGLE_CLIENT_ID`, `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_FROM_EMAIL`,
`SMTP_FROM_NAME`, `APP_URL`, `GEMINI_API_KEY`, `VAPID_PUBLIC_KEY`, `VAPID_PRIVATE_KEY`, `VAPID_SUBJECT`,
`POKEMON_API_KEY`, `RIOT_API_KEY`, `IP_HASH_SALT`, `ENCRYPTION_KEY`, `LOG_ASPNETCORE`.

- `JWT_SECRET` e `ENCRYPTION_KEY` **não se trocam** depois do primeiro deploy (desloga todo mundo / perde o
  que foi cifrado). O `JwtSettings__Issuer` também é fixo (`https://santuarionerd.tech`).
- Trocar uma chave na VPS: `bash deploy/configurar-chave.sh NOME_DA_CHAVE`.

## 8. Deploy e operação

- Fluxo: branch → PR → CI verde → merge no `main` → **deploy automático** (o ambiente `producao` está sem
  revisor desde 03/11/2026) → backup dos bancos → troca sem queda → `/health` + smoke.
- Detalhes da cadeia, troca azul-verde, logs e firewall: [mapa/README.md](mapa/README.md#antes-de-subir).
- Backup e restauração: [operacao/BACKUP.md](operacao/BACKUP.md).
- Acesso ao banco de produção: só por túnel SSH (Postgres não tem porta publicada), ou
  `docker exec -it santuarionerd_postgres psql -U cardgame_user -d cardgamestore`.

## 9. Testes

```bash
dotnet test tests/unit/CardGameStore.Tests        # 762 testes (SQLite em memória)
npx tsc --noEmit -p frontend                      # tipos do front
cd frontend && npx playwright test                # ponta a ponta (poucos cenários)
python scripts/carga-liguinha.py --jogadores 32   # carga da liguinha (só localhost)
```

O CI ainda sobe a API num Postgres real (duas vezes, prova que o SQL é idempotente), roda smoke e um
torneio de carga de 16 jogadores, testa as procedures/triggers e constrói as imagens de produção.
Mais detalhes em [`tests/README.md`](../tests/README.md).
