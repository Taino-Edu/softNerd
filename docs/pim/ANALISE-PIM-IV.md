# PIM IV × softNerd (Santuário Nerd) — o que já atende e o que falta

> **DESATUALIZADA desde 09/11/2026.** Para escrever o trabalho, use [GUIA-ESCRITA-PIM-IV.md](GUIA-ESCRITA-PIM-IV.md).
> Aqui ficam só o histórico e as decisões técnicas de 23/10.

> Análise de 23/10/2026 contra o `manual-pim-iv.md` (extraído de `Manual_PIM_IV_ADS_v2.docx`, nesta pasta),
> revisada em 07/11/2026 e **de novo em 11/11/2026** (ver "O que mudou" logo abaixo; o resumo e as etapas
> 5, 6 e 7 já estão corrigidos).
> ✅ atende · 🔸 atende em parte · ❌ falta

## O que mudou desde 23/10 (conferido no `main`)

O sistema andou e **algumas coisas que esta análise citava deixaram de existir**. O trabalho escrito só pode
descrever o que está no código de hoje.

| Assunto | 23/10 | 07/11 | 11/11 |
|---|---|---|---|
| Plataforma da API | ASP.NET Core 8 | **.NET 10 LTS** (v1.70.0) | igual |
| Front | Next.js 15 | Next.js 15 (`15.5.x`) | igual (15.5.27) |
| Endpoints REST | 286 | 252 | **257** |
| **NFC-e / fiscal** | citado como diferencial | **removido** (v1.71.0). Não citar | igual |
| WhatsApp automático, OFX, Mercado Pago | existiam | **removidos** (v1.73.0). Não citar | igual |
| Tenant-ERP (SaaS multi-loja) | em andamento | **fora do repositório** | igual |
| Testes de unidade | "mais de 620" | 608 | **627** (624 passam, 3 ignorados) |
| Procedures / triggers no PostgreSQL | 0 | 0 | **feito** (v1.86.0): triggers, 3 funções, 1 procedure |
| App móvel | não havia | não havia | **app Android da Liga em Flutter** (`mobile/`) |
| Bancos | PostgreSQL + MongoDB | retirada do Mongo planejada | igual |
| Tempo real | SignalR | reconexão corrigida (v1.84.1) | igual |
| Documentação | — | — | **elicitação, diagramas (MER incluso), mapa de endpoints e de contato, análise de segurança** em `docs/` |

**Para o trabalho escrito:** o que sobrou de funcionalidade é pedido do site → Pix → venda → estoque → financeiro;
comanda por mesa (QR), crediário, pré-venda, Liga/Liguinha com telão, Vigia do sistema, LGPD e acessibilidade (VLibras).

## Resumo

| # | Etapa (disciplina) | Pontos | Situação |
|---|---|---|---|
| — | Formatação ABNT | 1,0 | ❌ o trabalho escrito ainda não existe |
| 1 | Caracterização da organização | 1,0 | 🔸 temos o material, falta escrever (e conferir se é a mesma empresa do PIM III) |
| 2 | Planejamento da solução (Empreendedorismo em TI) | 1,0 | 🔸 a solução existe e está em produção; falta o texto de negócio |
| 3 | Responsabilidade social e diversidade (Rel. étnico-raciais) | 0,5 | 🔸 acessibilidade forte; diversidade e combate à discriminação não estão explícitos |
| 4 | Solução Web (Desenvolvimento Web com .NET) | 2,0 | ✅ API ASP.NET Core + painel web completo |
| 5 | Solução Mobile (Desenvolvimento Mobile) | 2,0 | 🔸 **app Android da Liga em Flutter** (login, torneios, mesa, ranking); falta tempo real e notificação |
| 6 | Arquitetura de Software (Programação Aplicada em .NET) | — | ✅ camadas, OO e módulos (.NET 10); diagramas em `docs/arquitetura/DIAGRAMAS.md` |
| 7 | Banco de Dados (Programação de BD) | 1,0 | ✅/🔸 físico, procedures, funções e triggers prontos (v1.86.0); MER das entidades centrais em `DIAGRAMAS.md`; falta o script único |
| 8 | Nuvem e DevOps (Cloud Computing e DevOps) | 0,5 | ✅ containers, CI/CD, monitoramento — falta escrever o plano |
| 9 | Gerenciamento Ágil (Gerenc. de Projetos Ágil) | 1,0 | 🔸 backlog e entregas existem; faltam sprints e Kanban formais |

Maior buraco em pontos agora: o **trabalho escrito/ABNT** (1,0, e ele é a base de todas as outras notas). Mobile e Banco
deixaram de ser buraco: falta acabamento (tempo real no app, script único do banco).

## Etapa por etapa

### Etapa 1 — Caracterização da organização 🔸
- **Já temos:** Santuário Nerd, loja de TCG (Pokémon, One Piece, Riftbound…) em José Bonifácio-SP, do Maikon: venda no balcão e no site, pré-venda, comandas na mesa, campeonatos/liguinha semanais, crediário. *(NFC-e saiu do sistema em 26/10.)*
- **Falta:** o texto com segmento, produtos/serviços, estrutura organizacional, processos, problemas e oportunidades.
- **Atenção:** o tema é **continuação do PIM III** ("desenvolvimento das aplicações definidas no PIM III"). Precisa ser a **mesma organização** estudada no PIM III — confirmar.

### Etapa 2 — Planejamento da solução 🔸
- **Já temos:** problema real resolvido (controle de estoque/caixa/pré-venda/torneios que antes era manual), público (Maikon/equipe e clientes jogadores), diferenciais (liguinha com telão e celular, Pix integrado ao Inter, Vigia do sistema, Pokémon preferido). *(NFC-e não é mais diferencial: foi removida.)*
- **Falta:** escrever problema, objetivos, público-alvo, proposta de valor, benefícios e diferenciais no formato do manual.

### Etapa 3 — Responsabilidade social e diversidade 🔸
- **Já temos:**
  - **Acessibilidade**: VLibras (Libras) em todo o site, tema claro/escuro com contraste, "reduzir movimento" respeitado nas animações, textos com piso de 12 px na home.
  - **LGPD**: consentimento de cookies, direitos do titular, retificação e anonimização da conta.
  - **Cidadania/comunidade**: liguinha aberta, inscrição grátis, Pokémon preferido/perfil público.
- **Falta (explícito no manual):** **combate à discriminação** e **valorização da diversidade**. Ideias pro texto ou pequenas adições: código de conduta dos torneios (com denúncia), nome social no cadastro, linguagem inclusiva.
- **Pendente no backlog:** auditoria de acessibilidade.

### Etapa 4 — Solução Web (.NET) ✅
- **Arquitetura:** API **ASP.NET Core (.NET 10 LTS)** + front **Next.js 15**; PostgreSQL (+ MongoDB, em retirada); SignalR (tempo real).
- **APIs REST:** 257 endpoints (lista em `docs/mapa/ENDPOINTS.md`; visão por assunto em `docs/arquitetura/MAPA-ENDPOINTS-E-TOQUE.md`).
- **Autenticação:** JWT em cookie **HttpOnly** + refresh token, bloqueio por senha errada, login rápido por QR da mesa.
- **Segurança:** perfis e permissões de operador, rate limiting, CodeQL, auditoria, chaves de funcionalidade, firewall só Cloudflare.
- **Estrutura administrativa:** painel `/admin` (PDV, estoque, financeiro, crediário, liguinha, relatórios).
- **Integração entre módulos:** pedido do site → Pix → venda → estoque → financeiro; comanda → crediário/pontos; campeonato → Liga Mensal.
- **Observação:** a disciplina é "Desenvolvimento Web com .NET". A API é .NET, mas as telas são Next.js (React). Vale confirmar com o professor se isso conta ou se ele espera telas em .NET (Razor/Blazor/MVC).
- **Versão:** ✅ migrado pro .NET 10 LTS (v1.70.0), antes do fim do suporte do .NET 8 (10/11/2026).

### Etapa 5 — Solução Mobile 🔸 (vale 2,0)
- **Já temos:**
  - **App Android da Liga em Flutter** (`mobile/`, v1.0.0+1): login com a mesma API (cookies num `PersistCookieJar`,
    a sessão sobrevive ao fechar o app), meus torneios, entrar com código, minha mesa, ranking da Liga Mensal.
    Estado com Riverpod, HTTP com Dio. Identidade visual da loja (fonte Nunito, cores, logo, ícone adaptativo).
  - Site 100% responsivo e **PWA** (instala na tela inicial), com push no navegador.
- **Falta:** tempo real no app (SignalR do `TorneioHub`; há branch em andamento), notificação nativa (exigiria
  Firebase Cloud Messaging no back), iPhone e uma página de download do APK.

### Etapa 6 — Arquitetura de Software ✅
- **Já temos:**
  - **Camadas**: `Controllers` → `Services` (`Interfaces` + `Implementations`) → `Data` (EF Core) → `Models`/`DTOs`.
  - **OO**: injeção de dependência, interfaces, `Common`, `Validation`, `Middleware`.
  - **Módulos**: `Services/Liga`, `Services/Vigia`, `Services/Pedidos`, `Services/Crediarios`, `Services/Campeonatos`, Pix.
  - **Testes**: 627 casos de teste de unidade (624 passam, 3 ignorados) + CI com Postgres de verdade e carga.
- **Diagramas:** contexto, implantação/rede, camadas, sequência (Pix, mesa, login, liguinha), estados e CI/CD em
  `docs/arquitetura/DIAGRAMAS.md`. **Falta** só um diagrama de classes de um módulo (ex.: `Services/Liga`).

### Etapa 7 — Banco de Dados ✅/🔸
- **Já temos:**
  - **Modelo físico**: 37 tabelas (`CardGameStore/Data/Inicializacao/postgres.sql` + EF Core); lista em `docs/mapa/BACKEND.md`.
  - **MER** das entidades centrais (diagrama 11 de `docs/arquitetura/DIAGRAMAS.md`).
  - **Triggers** (v1.86.0): `updated_at` automático em 12 tabelas e auditoria de estoque em `estoque_movimentos`.
  - **Funções**: `fn_estoque_baixo`, `fn_fechamento_comandas`, `fn_saldo_crediario`; **procedure** `pr_manutencao_banco`.
    Em uso por `/api/relatorios/banco/*`, testadas no CI num Postgres real (`tests/sql/procedures-triggers.sql`).
  - **Índices**, chaves únicas e regras de concorrência (ex.: Pix, homologar).
- **Falta:** **script completo** num arquivo só (dá pra gerar com `pg_dump --schema-only`) e, se o professor pedir,
  o modelo lógico com todas as 37 tabelas.

### Etapa 8 — Nuvem e DevOps ✅ (só pede o plano)
- **Já temos:**
  - **Containers**: Docker para API, front, nginx, Postgres e Mongo (`deploy/docker-compose.prod.yml`).
  - **CI/CD**: GitHub Actions com testes, Postgres de verdade, carga, CodeQL e build das imagens. Deploy automático após o merge, backup antes e **troca sem queda** (diagramas 2 e 10 de `docs/arquitetura/DIAGRAMAS.md`).
  - **Monitoramento**: robô de smoke a cada 30 min, **Vigia do sistema** (alertas), logs guardados por 30 dias.
  - **Segurança**: Cloudflare na frente, firewall, chaves fora do código, atualizações de segurança (Node 24, nginx 1.30). Análise completa em `docs/seguranca/ANALISE-SEGURANCA.md`.
- **Falta:**
  - Escrever o plano: arquitetura em nuvem, serviços, escalabilidade.
  - **Atenção**: hoje é uma **VPS** (Hostinger) + Cloudflare. Pro texto, descrever como IaaS e propor a evolução (ex.: Postgres gerenciado, réplica da API atrás de balanceador) como plano de escalabilidade.

### Etapa 9 — Gerenciamento Ágil 🔸
- **Já temos:** **Product Backlog** vivo (`docs/planejamento/BACKLOG.md`), entregas por versão (CHANGELOG com datas), fluxo branch → PR → CI → deploy, "esperando alguém" / "na fila" / "feito".
- **Falta:** **Sprint Backlog**, **cronograma das sprints** e **quadro Kanban**. Dá pra montar retroativo a partir do CHANGELOG (ex.: sprints de 2 semanas) e um Kanban no GitHub Projects.

### Trabalho escrito (ABNT) ❌
- Obrigatórios: Capa, Resumo (150–500 palavras), Abstract, Sumário, Introdução, **Desenvolvimento (20 a 30 páginas)**, Conclusão, Referências ABNT.
- Formatação: A4, margens 3/2 cm, Arial ou Times 12, espaçamento 1,5, numeração a partir da Introdução.
- **Plágio:** o texto precisa ser autoral e com citação. A UNIP passa em software de similaridade.
- Grupo de até 6 integrantes, postagem pelo líder no sistema da UNIP no prazo.

## Decisões (23/10/2026)
- Organização do PIM III: **Santuário Nerd** ✅ (mesma empresa).
- Por enquanto o Taino faz sozinho (divide com o grupo depois).
- Mobile: **Flutter**.

### O sistema aguenta um app Flutter? Sim, com 3 cuidados
1. **Login**: a API guarda o token em **cookie HttpOnly** e não devolve o token no corpo (`SafeAuthResponse`). Num app nativo isso funciona com um "pote de cookies" (`dio` + `cookie_jar` persistente): o login grava os cookies e o app manda de volta em toda chamada; o `/api/auth/refresh` já aceita o cookie. Alternativa mais "de app": um login específico pro mobile que devolve o token pra mandar no cabeçalho `Authorization: Bearer` (a API já aceita Bearer quando não há cookie).
2. **Tempo real** (liguinha ao vivo): o hub SignalR `/hubs/torneio` tem cliente Flutter (`signalr_netcore`); manda o cookie no cabeçalho da conexão.
3. **Notificação no celular**: hoje é Web Push (navegador). App nativo precisa de **Firebase Cloud Messaging** — integração nova no backend (opcional pro PIM).

### Procedures e triggers no PostgreSQL: dá, com as regras da casa
- Entram no `postgres.sql` de inicialização **idempotentes**: `CREATE OR REPLACE FUNCTION/PROCEDURE` e `DROP TRIGGER IF EXISTS` + `CREATE TRIGGER`; subir a API local no Postgres antes de commitar.
- O SQLite de desenvolvimento e os testes de unidade **não têm procedure** (SQLite não suporta); por isso nenhuma regra de negócio crítica pode depender delas — trigger de auditoria/`updated_at` e funções de relatório. Teste delas no job do CI que usa **Postgres de verdade**.
- Com o EF Core no Postgres, trigger que muda a própria linha (ex.: `updated_at`) não atrapalha; o EF só não "vê" o valor novo até recarregar.

## Perguntas em aberto
1. O professor de "Web com .NET" aceita front em Next.js com API em .NET?
2. ~~Prazo de entrega~~ — **14/11/2026**.

## Material pronto para o trabalho escrito (11/11/2026)
| Seção do trabalho | De onde tirar |
|---|---|
| Caracterização, problemas, partes interessadas, requisitos | `docs/requisitos/ELICITACAO.md` |
| Arquitetura, diagramas, MER | `docs/arquitetura/DIAGRAMAS.md` |
| APIs e jornada do usuário | `docs/arquitetura/MAPA-ENDPOINTS-E-TOQUE.md` |
| Segurança e LGPD | `docs/seguranca/ANALISE-SEGURANCA.md` |
| Stack, versões, como rodar | `docs/DOCUMENTACAO-TECNICA.md` |
| Entregas por versão (base para sprints retroativas) | `frontend/public/CHANGELOG.md`, `docs/planejamento/BACKLOG.md` |

Lembrete do manual: o texto do trabalho precisa ser **autoral e com citação**. Esses documentos são fonte, não
texto para colar.
