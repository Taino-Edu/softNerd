# Santuário Nerd — sistema da loja de card games

Sistema de gestão da **Santuário Nerd** (Pokémon, One Piece, Riftbound, Magic e outros), em José Bonifácio–SP:
venda no balcão, comandas por QR Code na mesa, loja e pré-venda no site com Pix, crediário, financeiro,
campeonatos com torneio suíço ao vivo (telão + celular), Liga Mensal e app Android da Liga.

**Produção:** [santuarionerd.com.br](https://santuarionerd.com.br). O antigo `santuarionerd.tech` redireciona (301) para cá.

## O que o sistema faz

| Frente | Principais funções |
|---|---|
| **Balcão (PDV)** | Pix, dinheiro com troco, cartão, crediário, pontos e cashback; pagamento dividido; desconto em % ou R$; leitor de código de barras; conferência impressa (80 mm/58 mm/A4, sem valor fiscal) |
| **Mesas** | QR Code abre a comanda no celular do cliente; painel ao vivo (SignalR); fechar, cancelar e estornar |
| **Site** | vitrine com busca, variações (tamanho/cor), sacola, pré-venda com fila de espera, Pix do Banco Inter com baixa automática |
| **Financeiro** | crediário (várias contas, pagamento parcial, link de pagamento por Pix, avisos de vencimento), contas a receber, painel e relatórios em PDF, relatórios calculados no banco |
| **Comunidade** | campeonatos com inscrição e Pix, Liguinha (suíço) com telão e celular, Liga Mensal, decks, Pokémon preferido |
| **Gestão** | perfis de operador por tela, Vigia do sistema (alertas), chaves de funcionalidade, mensageria, auditoria, assistente de IA |
| **LGPD e acessibilidade** | consentimento de cookies, pedido do titular, anonimização; VLibras, tema claro/escuro |

## Tecnologia

| Parte | Stack |
|---|---|
| API | ASP.NET Core **.NET 10**, EF Core 10, PostgreSQL 16 (+ MongoDB 7, em retirada), SignalR, JWT em cookie HttpOnly |
| Front | **Next.js 15.5**, React 19, TypeScript 5.9, Tailwind 3.4 |
| App | **Flutter** (Android), Riverpod, Dio |
| Infra | Docker Compose numa VPS, **Nginx 1.30.6**, Cloudflare, GitHub Actions (CI, CodeQL, deploy sem queda) |
| Testes | xUnit (762 testes), CI com Postgres real e carga, Playwright |

Dependências e versões completas: `CardGameStore/CardGameStore.csproj`, `frontend/package.json`, `mobile/pubspec.yaml`.

## Estrutura

```
CardGameStore/   API (.NET 10)
frontend/        site e painel (Next.js)
mobile/          app Android da Liga (Flutter)
tests/           testes de unidade, .http e SQL
deploy/          compose de produção, nginx, deploy sem queda, backup, firewall
scripts/         mapa do código, smoke, testes de carga
docs/            documentação
```

## Documentação

Comece por **[docs/README.md](docs/README.md)**. Os principais:

- [Mapa do sistema](docs/mapa/README.md): onde fica cada coisa e o que muda junto (leia antes de alterar)
- [Documentação técnica](docs/DOCUMENTACAO-TECNICA.md): stack, como rodar, variáveis, deploy, testes
- [Elicitação de requisitos](docs/requisitos/ELICITACAO.md)
- [Diagramas](docs/arquitetura/DIAGRAMAS.md) (contexto, rede, fluxos, estados, MER) e [mapa de endpoints e de contato](docs/arquitetura/MAPA-ENDPOINTS-E-TOQUE.md)
- [Análise de segurança](docs/seguranca/ANALISE-SEGURANCA.md)
- [Backlog](docs/planejamento/BACKLOG.md) e [CHANGELOG](frontend/public/CHANGELOG.md) (também em Admin → Sobre)

## Rodar localmente

```bash
docker compose -f docker-compose.dev.yml up -d                     # Postgres :5434 e Mongo :27017 (opcional)
dotnet run --project CardGameStore --urls http://localhost:5000    # API
cd frontend && npm ci && npm run dev                               # site em http://localhost:3000
```

Detalhes (SQLite sem Docker, credenciais de dev, app Flutter): [documentação técnica, seção 3](docs/DOCUMENTACAO-TECNICA.md#3-como-rodar-desenvolvimento).

## Produção

Fluxo: branch → PR → CI verde → merge no `main` → deploy automático (backup dos bancos, troca sem queda,
smoke). Sem push direto no `main`. Deploy à mão na VPS:

```bash
cd /opt/santuarionerd && git pull origin main && bash deploy/update.sh
```

Variáveis: [`deploy/.env.example`](deploy/.env.example) e [documentação técnica, seção 7](docs/DOCUMENTACAO-TECNICA.md#7-variáveis-de-produção).

## Licença

Software proprietário. Ver [LICENSE](LICENSE).
