# Mapa de endpoints e de pontos de contato

> Conferido contra o código do `main` em **01/12/2026** (v1.105.0). A lista completa, rota por rota, com quem pode
> chamar, a função do front e as telas que usam, é gerada do código em [../mapa/ENDPOINTS.md](../mapa/ENDPOINTS.md)
> (`python scripts/gerar-mapa.py`). Este documento é a **visão por cima**: superfície da API agrupada por
> assunto e por nível de acesso, e os pontos onde cada pessoa encosta no sistema.

## Parte 1 — Mapa de endpoints

### 1.1 Números

| | Quantidade |
|---|---|
| Endpoints REST | **281** em 37 controllers |
| Hubs de tempo real (SignalR) | 2 — `/hubs/comanda`, `/hubs/torneio` |
| Saúde | `/health` (público, sem limite de requisições) |
| Endpoints sem tela no front | 24 (robôs, integrações, app Android ou só pela API) |

### 1.2 Por nível de acesso

| Quem pode chamar | Rotas | O que significa |
|---|---|---|
| **público** | 38 | Sem login. Vitrine, cadastro/login, LGPD, link de pagamento, telão e erro de tela |
| **logado** | 60 | Qualquer usuário com sessão (cliente, operador ou dono) |
| **CustomerOrAdmin** + papel **Customer** | 7 | Área do cliente (compras, Pokémon preferido, abrir comanda na mesa ou pela própria conta) |
| **AdminOnly** | 149 | Dono **e** operador; o operador ainda passa pelo mapa de permissões por rota (`OperatorPermissionMiddleware`) |
| papéis **Admin, Operator** | 15 | Relógio de rodada, catálogo e preço de referência das cartas (`/api/product/catalogo-cartas/*`) e a lista de produtos do painel |
| **OwnerOnly** + papel **Admin** | 12 | Só o dono: perfis de operador, chaves de funcionalidade, manutenção do banco, cobrança em campeonato |

### 1.3 Por assunto

```mermaid
mindmap
  root((API 257))
    Acesso e conta 48
      Auth 15
      User 15
      LGPD 8
      Notificações 5
      Push 3
      Perfil público 1
      Pokémon preferido 1
    Loja e catálogo 41
      Produtos 10
      Variações 5
      Categorias 4
      Cartas TCG 8
      Mercado de cartas 7
      Anúncios 5
      Configuração do site 2
    Venda e caixa 45
      Comanda 20
      Pedidos e pré-venda 18
      Venda no balcão 6
      Minhas compras 1
    Financeiro 40
      Crediário 14
      Pagar crediário por link 3
      Contas a receber 11
      Análises 4
      Relatórios 2
      Relatórios do banco 5
      Assistente IA 1
    Torneios 62
      Campeonato 22
      Liguinha 22
      Liga Mensal 8
      Decks 6
      Relógio 4
    Administração 21
      Perfis 6
      Vigia 5
      Funcionalidades 3
      Mensageria 3
      Upload 3
      Auditoria 1
```

| Assunto | Prefixos | Público | Cliente logado | Painel (dono/operador) |
|---|---|---|---|---|
| Acesso e conta | `/api/auth`, `/api/user`, `/api/lgpd`, `/api/notifications`, `/api/push`, `/api/profile` | login, cadastro, primeiro acesso, senha esquecida, Google, pedido LGPD, consentimento | perfil, preferências, excluir conta, sininho, push | clientes, pontos, anonimização, pedidos LGPD |
| Loja e catálogo | `/api/product`, `/api/products`, `/api/category`, `/api/tcg`, `/api/marketplace`, `/api/announcements`, `/api/site-config` | vitrine, mais vendidos, cartas avulsas à venda, categorias, anúncios, cotação do dólar, mercado de cartas | busca de cartas, interesse em anúncio | estoque, variações, categorias, catálogo e preço de referência das cartas, aparência do site, trava de local da comanda |
| Venda e caixa | `/api/comanda`, `/api/reservations`, `/api/venda-avulsa`, `/api/minhas-compras` | — | comanda da mesa ou pela conta, Pix da comanda, sacola, pedidos, Pix do pedido | PDV (com Pix na hora), comandas ao vivo, fechar/estornar, homologar pedido |
| Financeiro | `/api/crediarios`, `/api/pagar/crediario`, `/api/contas-receber`, `/api/analytics`, `/api/relatorios`, `/api/ai` | **link de pagamento** do crediário (token) | histórico do crediário | crediário, avisos, contas a receber, painel, relatórios, assistente |
| Torneios | `/api/championship`, `/api/torneios`, `/api/liga-mensal`, `/api/deck`, `/api/timers` | lista de campeonatos, pré-inscrição, telão, ranking | entrar com código, check-in, minha mesa, lançar resultado, decks | criar, inscrever, rodadas, encerrar, etapa externa, relógio |
| Administração | `/api/perfis`, `/api/funcionalidades`, `/api/admin/vigia`, `/api/admin/mensageria`, `/api/upload`, `/api/audit` | chaves ligadas (leitura), erro de tela | foto de perfil, foto de anúncio | perfis, chaves, alertas, mensagens, auditoria |

### 1.4 Superfície pública (as 38 rotas sem login)

| Grupo | Rotas | Proteção além do login |
|---|---|---|
| Entrar e cadastrar | `POST /api/auth/login`, `client-login`, `google` | limite `login` (100/min por IP) + bloqueio **por conta** após 5 senhas erradas |
| | `POST /api/auth/quick-login`, `cpf-lookup`, `setup-account`, `register`, `forgot-password`, `reset-password` | limite `auth` (30/min por IP); QR Code e primeiro acesso conferem WhatsApp/CPF do cadastro e contam erro como senha errada |
| | `POST /api/auth/refresh` | limite `sessao` (120/min por IP); token aleatório de 256 bits guardado como hash |
| | `GET /api/auth/google/config` | só o Client ID público |
| Vitrine | `GET /api/product`, `/api/product/{id}`, `/api/product/cartas`, `/api/product/mais-vendidos`, `/api/category`, `/api/announcements`, `/api/site-config`, `/api/marketplace`, `/api/tcg/brl-rate`, `/api/funcionalidades` | leitura; limite global (300/min por IP) |
| Torneios | `GET /api/championship`, `/api/championship/{id}`, `/api/torneios/{id}`, `/api/torneios/{id}/rodadas/{n}`, `/api/liga-mensal` (+ `meses`, `estatisticas`), `/api/profile/{userId}` | só nome e Pokémon; nunca WhatsApp, CPF ou e-mail |
| | `POST /api/championship/{id}/preinscricoes` | só em campeonato aberto; limite global |
| LGPD | `POST /api/lgpd/request`, `GET /api/lgpd/request/{id}`, `POST /api/lgpd/consent` | limite `api` (200/min); consulta do protocolo exige o e-mail; IP gravado só como hash com sal |
| Pagamento | `GET /api/pagar/crediario/{token}`, `POST …/pix`, `GET …/pix/{txid}` | token aleatório de 128 bits no link; limite `api` |
| Push | `GET /api/push/vapid-public-key` | chave pública |
| Vigia | `POST /api/vigia/erro-tela` | limite `erro-tela` (30/min); sininho no máx. 1×/hora; teto de 200 abertos |

### 1.5 Tempo real

| Hub | Quem conecta | Para quê |
|---|---|---|
| `/hubs/comanda` | qualquer logado; métodos de painel só `Admin`/`Operator` | comanda nova, item, Pix pago, fechamento — painel e celular do cliente |
| `/hubs/torneio` | telão (sem login) e jogadores | rodada nova, mesa, resultado, relógio |

---

## Parte 2 — Mapa de pontos de contato

Ponto de contato = **cada lugar onde uma pessoa encosta no sistema** (tela, mensagem, papel impresso,
QR Code). Serve para enxergar a jornada inteira, achar onde a experiência quebra e saber qual parte do
código cuida de cada momento.

### 2.1 Quem são as pessoas

| Persona | Quem é | Por onde entra |
|---|---|---|
| **Visitante** | ainda não comprou nem jogou | site (`/`, `/produtos`, `/liga`) |
| **Cliente da loja** | comprou no balcão ou consumiu na mesa | QR Code da mesa, `/primeiro-acesso`, link de pagamento |
| **Cliente do site** | tem conta com e-mail e senha (ou Google) | `/entrar`, `/cliente` |
| **Jogador** | joga campeonatos e a Liguinha | `/liga/jogar`, app Android da Liga, telão |
| **Operador** | atende no balcão e nas mesas | painel `/admin`, só nas telas que o perfil dele libera |
| **Dono** | administra a loja (Maikon) | painel `/admin` completo, alertas, chaves |

### 2.2 Jornada do cliente

```mermaid
journey
    title Jornada do cliente — da vitrine ao torneio
    section Descobrir
      Abre a home e busca um produto: 4: Visitante
      Vê campeonatos e ranking da Liga: 4: Visitante
    section Entrar
      Cria conta ou entra com Google: 3: Visitante
      Ativa a conta pelo CPF e WhatsApp: 3: Cliente da loja
      Abre comanda pelo QR da mesa: 4: Cliente da loja
      Abre comanda pela própria conta: 4: Cliente da loja
    section Comprar
      Põe na sacola e fecha o pedido: 4: Cliente do site
      Paga com Pix (QR ou copia-e-cola): 4: Cliente do site
      Pede itens na comanda da mesa: 4: Cliente da loja
    section Depois da compra
      Recebe aviso no sininho / push: 4: Cliente do site
      Recebe o comprovante por e-mail: 4: Cliente
      Retira na loja (pedido homologado): 5: Cliente do site
      Paga crediário pelo link: 3: Cliente da loja
    section Jogar
      Entra no torneio com o código: 4: Jogador
      Vê a mesa e o adversário no celular: 5: Jogador
      Lança resultado e acompanha o telão: 5: Jogador
      Sobe no ranking da Liga Mensal: 5: Jogador
```

### 2.3 Pontos de contato, um por um

| # | Etapa | Ponto de contato | Canal | Persona | Tela / componente | Endpoints principais | Observação / risco |
|---|---|---|---|---|---|---|---|
| T01 | Descobrir | Home e vitrine | site | Visitante | `/`, `/produtos`, `/produtos/[id]` | `GET /api/product`, `/api/category`, `/api/announcements`, `/api/site-config` | Lentidão sentida no painel e no site: a VPS fica nos EUA (BACKLOG item 0) |
| T02 | Descobrir | Campeonatos e ranking | site | Visitante | `/liga`, `/campeonato/[id]` | `GET /api/championship`, `/api/liga-mensal` | — |
| T03 | Descobrir | Mercado de cartas (vitrine do dono) | site | Visitante, Cliente | `/cliente/mercado` | `GET /api/marketplace`, `POST …/interest` | Só o dono anuncia; cliente marca interesse |
| T04 | Entrar | Cadastro | site | Visitante | `/cadastro` | `POST /api/auth/register` | CPF e WhatsApp opcionais; e-mail ou WhatsApp repetido é recusado |
| T05 | Entrar | Login / Google | site, app | Cliente | `/entrar`, `GoogleLoginButton` | `POST /api/auth/client-login`, `/api/auth/google` | Google só aparece com Client ID configurado (ainda pendente) |
| T06 | Entrar | Primeiro acesso | site | Cliente da loja | `/primeiro-acesso` | `POST /api/auth/cpf-lookup`, `setup-account` | CPF **e** WhatsApp do cadastro (v1.104.1) |
| T07 | Entrar | Senha esquecida | e-mail | Cliente | `/reset-password` | `POST /api/auth/forgot-password`, `reset-password` | E-mail via Resend; conta sem e-mail não recebe |
| T08 | Entrar | QR Code da mesa | papel na mesa → celular | Cliente da loja | QR impresso (`/admin/qrcodes`) → `/mesa/[mesa]` | `POST /api/auth/quick-login`, `/api/comanda/abrir-na-mesa` | Conta com senha/Google entra pelo login normal |
| T08b | Entrar | Comanda pela própria conta | celular | Cliente da loja | `/cliente` (`AbrirComandaPelaConta`) | `GET /api/comanda/pela-conta`, `POST /api/comanda/abrir-pela-conta` | Sem QR (v1.101.0, chave `comanda-pela-conta`, ligada). Trava "Só abre na loja" é opcional e começa desligada; a posição do celular não é gravada (ver S-19) |
| T09 | Comprar | Comanda da mesa | celular | Cliente da loja | `/mesa/[mesa]` | `GET /api/comanda/my`, `POST …/items`, `…/apply-points`, `GET /api/comanda/my/pix` | Tempo real pelo `ComandaHub`; reconexão sozinha |
| T10 | Comprar | Sacola e pedido | site | Cliente do site | `/cliente/reserva/carrinho` | `POST /api/reservations/cart`, `GET /api/reservations/mine` | Pré-venda sem estoque entra na fila (`waiting`) |
| T11 | Pagar | Pix do pedido | site → app do banco | Cliente do site | `PixReservaModal` | `POST /api/reservations/group/{id}/pix`, `…/pix/verificar` | Confirmação pelo robô em até 5 min ou pelo "Já paguei" |
| T12 | Pagar | Link de pagamento do crediário | WhatsApp (manual) → site | Cliente da loja | `/pagar/[token]` | `GET /api/pagar/crediario/{token}`, `POST …/pix` | Link mandado pelo celular do dono (`wa.me`); sem login |
| T13 | Depois | Sininho e push | site, celular | Cliente | `NotificationBell`, service worker | `/api/notifications/*`, `/api/push/subscribe` | Avisa pedido pago e pedido cancelado pela loja (v1.97.0). Push é do navegador; o app Android ainda não tem notificação |
| T14 | Depois | Minha conta | site | Cliente | `/cliente`, `/cliente/perfil` | `GET /api/user/me`, `/api/minhas-compras`, `/api/crediarios/historico`, `PUT /api/user/me/pokemon` | Pontos, compras, dívida, Pokémon preferido |
| T15 | Depois | E-mails transacionais | e-mail | Cliente | — | (saída) `IEmailService` | Senha, LGPD, comprovante de compra (v1.99.0) e de inscrição em campeonato (v1.98.0); o cliente desliga os comprovantes nas Configurações. Remetente ainda `@santuarionerd.tech` (domínio novo não verificado no Resend) |
| T16 | Depois | Pedido LGPD | site | Qualquer pessoa | `/lgpd` | `POST /api/lgpd/request`, `GET …/{id}` | Prazo de 15 dias; resposta por e-mail |
| T17 | Jogar | Entrar no torneio | celular, app | Jogador | `/liga/jogar`, app (`telas/liga.dart`) | `POST /api/torneios/entrar`, `…/check-in`, `PUT …/meu-deck` | Código com limite de 10 tentativas/min por usuário |
| T18 | Jogar | Minha mesa e resultado | celular, app | Jogador | `/liga/jogar`, app (`telas/mesa.dart`) | `GET /api/torneios/{id}/minha-mesa`, `POST …/partidas/{p}/resultado` | `TorneioHub` no site; o app ainda consulta (SignalR do app pendente) |
| T19 | Jogar | Telão da loja | TV | Jogadores, público | `/liga/torneio/[id]` | `GET /api/torneios/{id}`, `/rodadas/{n}` + `TorneioHub` | Sem login; só nome e Pokémon |
| T20 | Jogar | Ranking da Liga | site, app | Jogador | `/liga`, app (`telas/inicio.dart`) | `GET /api/liga-mensal`, `/minha` | Pontos por colocação: 11/8/6/4/1 desde nov/2026 (chave `liga-ponto-participacao`), antes 10/7/5/3/1 |
| T21 | Balcão | PDV (venda no balcão) | painel | Operador, Dono | `/admin/venda-avulsa` (`PdvVenda`) | `POST /api/venda-avulsa`, `POST /api/venda-avulsa/pix`, `GET /api/product` | QR do Pix na hora de cobrar (v1.103.0); conferência impressa (80 mm/58 mm/A4) sem valor fiscal |
| T22 | Balcão | Comandas ao vivo | painel | Operador, Dono | `/admin/dashboard` | `GET /api/comanda/dashboard`, `PUT …/close`, `POST …/pix` | Relato antigo de "sistema cai com comanda aberta" (BACKLOG, esperando o Maikon) |
| T23 | Balcão | Homologar / entregar pedido | painel | Operador, Dono | `/admin/reservas` | `POST /api/reservations/group/{id}/homologar` | Só vende o que ainda não virou venda |
| T24 | Gestão | Crediário e avisos | painel | Dono | `/admin/crediario` | `/api/crediarios/*` | Avisos de vencimento por robô; WhatsApp é manual |
| T25 | Gestão | Financeiro e relatórios | painel | Dono | `/admin/financeiro`, `/admin/relatorios` | `/api/analytics/*`, `/api/relatorios/*`, `/api/relatorios/banco/*` | Pagamento de crediário é caixa, não receita nova |
| T26 | Gestão | Organizar torneio | painel | Dono, Operador | `/admin/liguinha/*`, `/admin/campeonatos` | `/api/torneios/*` (organizador), `/api/championship/*` | — |
| T27 | Gestão | Alertas do Vigia | painel | Dono | `/admin/alertas` | `/api/admin/vigia/*` | Erro de tela do cliente também vira alerta |
| T28 | Gestão | Chaves de funcionalidade | painel | Dono | `/admin/funcionalidades` | `/api/funcionalidades` | Desliga uma mudança grande sem deploy |
| T29 | Gestão | Assistente IA | painel | Dono | `AiChatWidget` | `POST /api/ai/chat` | Manda dados do negócio ao Google Gemini (ver análise de segurança) |
| T30 | Gestão | Mensageria | painel → WhatsApp | Dono | `/admin/mensageria` | `/api/admin/mensageria/*` | Monta a mensagem; envio é pelo celular do dono |

### 2.4 Onde a experiência mais quebra hoje

| Momento | O que acontece | Onde está o plano |
|---|---|---|
| Qualquer tela (T01, T21, T22) | Cada chamada do Brasil leva 150–700 ms porque a VPS fica em Boston | BACKLOG, item 0 — mover para São Paulo |
| Comanda durante campeonato (T22) | Relato de queda; causa provável corrigida na v1.84.1, aguardando confirmação | BACKLOG, "esperando alguém" |
| App da Liga (T17–T20) | Ainda sem tempo real e sem notificação | BACKLOG, "em andamento" |
| E-mail (T07, T15) | Sai pelo domínio antigo; quem não tem e-mail não recupera senha | `deploy/docker-compose.prod.yml` (`SMTP_FROM_EMAIL`) |
| Login com Google (T05) | Botão escondido até configurar o Client ID | BACKLOG, "esperando alguém" |
