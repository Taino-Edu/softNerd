# Diagramas — Santuário Nerd

> Conferido contra o código do `main` em **01/12/2026** (v1.105.0). Os diagramas estão em Mermaid: o GitHub
> e o VS Code (com a extensão de Markdown) os mostram como desenho. Para levar ao trabalho escrito,
> abra em <https://mermaid.live> e exporte em PNG/SVG.

| # | Diagrama | Responde |
|---|---|---|
| 1 | [Contexto](#1-contexto) | Quem usa o sistema e com quem ele conversa |
| 2 | [Implantação e rede](#2-implantação-e-rede) | Onde cada parte roda, portas e caminho de um pedido |
| 3 | [Camadas da API](#3-camadas-da-api) | Como o código do back-end está organizado |
| 4 | [Pedido do site → Pix → venda](#4-pedido-do-site--pix--venda) | O fluxo de dinheiro mais importante |
| 5 | [Comanda pela mesa (QR Code) ou pela conta](#5-comanda-pela-mesa-qr-code-ou-pela-conta) | Login rápido e tempo real |
| 6 | [Login e renovação de sessão](#6-login-e-renovação-de-sessão) | Cookies HttpOnly e refresh token |
| 7 | [Primeiro acesso pelo CPF](#7-primeiro-acesso-pelo-cpf) | Ativação de conta de quem comprou no balcão |
| 8 | [Rodada da Liguinha](#8-rodada-da-liguinha) | Torneio suíço com telão e celulares |
| 9 | [Estados](#9-estados) | Ciclo de vida de comanda, campeonato e pré-venda |
| 10 | [Entrega contínua](#10-entrega-contínua) | Do PR à produção |
| 11 | [Modelo de dados (MER)](#11-modelo-de-dados-mer) | Entidades principais e relacionamentos |

---

## 1. Contexto

```mermaid
flowchart LR
    cliente(["Cliente / jogador<br/>site, celular, app Android"])
    dono(["Dono da loja<br/>painel /admin"])
    operador(["Operador<br/>painel /admin, perfil limitado"])

    subgraph sistema["Santuário Nerd"]
        web["Site e painel<br/>Next.js 15"]
        api["API REST + SignalR<br/>ASP.NET Core / .NET 10"]
        app["App da Liga<br/>Flutter"]
    end

    inter[["Banco Inter<br/>Pix, OAuth2 + mTLS"]]
    resend[["Resend<br/>e-mail transacional"]]
    gemini[["Google Gemini<br/>assistente do painel"]]
    tcg[["APIs de cartas e preços<br/>Pokémon TCG, Scryfall, tcgcsv..."]]
    cotacao[["Cotação do dólar<br/>Banco Central (PTAX), AwesomeAPI"]]
    google[["Google<br/>Entrar com Google"]]
    push[["Serviços de push<br/>dos navegadores"]]
    drive[["Google Drive<br/>backup criptografado"]]

    cliente --> web
    cliente --> app
    dono --> web
    operador --> web
    web --> api
    app --> api
    api --> inter
    api --> resend
    api --> gemini
    api --> tcg
    api --> cotacao
    api --> google
    api --> push
    api -. "backup.sh (VPS)" .-> drive
```

---

## 2. Implantação e rede

Só o Nginx publica portas (80/443), e o firewall (`deploy/firewall-cloudflare.sh`, chain `DOCKER-USER`)
só deixa a Cloudflare chegar nelas. Postgres e Mongo não têm porta publicada: só os containers da rede
`cardgame_network` falam com eles. Acesso administrativo ao banco é por túnel SSH (porta 22, só chave).

```mermaid
flowchart TB
    user(["Navegador / app"]) -- "HTTPS 443" --> cf["Cloudflare<br/>DNS, TLS, proxy"]
    cf -- "80 / 443<br/>(só IPs da Cloudflare)" --> nginx

    subgraph vps["VPS Hostinger — Ubuntu"]
        ssh["sshd :22<br/>só chave"]
        subgraph rede["rede Docker cardgame_network (bridge)"]
            nginx["nginx 1.30.6<br/>:80 :443 publicadas"]
            fe["frontend<br/>Next.js :3000"]
            api["api<br/>.NET :5000"]
            pg[("postgres 16<br/>:5432 interna")]
            mg[("mongo 7<br/>:27017 interna")]
        end
        up[/"volume api_uploads"/]
        pgd[/"volume postgres_data"/]
        mgd[/"volume mongo_data"/]
    end

    nginx -- "/" --> fe
    nginx -- "/api/  /hubs/  /health  /uploads/" --> api
    nginx -. "/_next/image → 404" .-> nginx
    api --> pg
    api --> mg
    api --- up
    nginx -. "lê /uploads" .- up
    pg --- pgd
    mg --- mgd
    dev(["Admin (pgAdmin / psql)"]) -- "túnel SSH" --> ssh
    ssh -.-> pg
```

| Serviço | Porta | Publicada? | Quem acessa |
|---|---|---|---|
| nginx | 80, 443 | sim | Cloudflare (firewall) |
| frontend | 3000 | não | nginx |
| api | 5000 | não | nginx |
| postgres | 5432 | não | api; admin por túnel SSH |
| mongo | 27017 | não | api |
| sshd | 22 | sim (sistema) | chave SSH; chave do deploy presa ao porteiro `santuario-ci` |

Em **desenvolvimento** (`docker-compose.dev.yml`) os bancos ficam em `localhost:5434` (Postgres) e
`localhost:27017` (Mongo 4.4); API e front rodam direto com `dotnet run` / `npm run dev`.

---

## 3. Camadas da API

```mermaid
flowchart TB
    req(["Requisição HTTP / SignalR"]) --> mw

    subgraph mw["Pipeline (Program.cs)"]
        direction LR
        fwd["ForwardedHeaders"] --> log["PedidosNoLog"] --> hdr["Cabeçalhos de segurança"] --> fotos["FotosLeves"] --> cors["CORS"] --> to["Timeout 30 s"] --> authn["Autenticação JWT<br/>(cookie)"] --> rl["Limite de requisições"] --> authz["Autorização<br/>AdminOnly / OwnerOnly / CustomerOrAdmin"] --> op["Permissão do operador<br/>por rota"]
    end

    mw --> ctrl["Controllers<br/>só HTTP: lê quem pede, chama o serviço, responde"]
    mw --> hubs["Hubs SignalR<br/>/hubs/comanda, /hubs/torneio"]
    ctrl --> svc["Services (interfaces + implementações)<br/>regras de negócio, RegraException com status"]
    hubs --> svc
    svc --> data["Data — AppDbContext (EF Core)<br/>+ SQL de inicialização idempotente"]
    svc --> mongo["MongoDB — vendas do balcão e cache de cartas"]
    svc --> ext["Clientes externos<br/>Inter, Resend, Gemini, APIs TCG, Web Push"]
    robos["Robôs (BackgroundService)<br/>Pix 5 min, Vigia 10 min, avisos de crediário, sync Inter"] --> svc
    data --> pg[("PostgreSQL")]
```

---

## 4. Pedido do site → Pix → venda

```mermaid
sequenceDiagram
    autonumber
    actor C as Cliente
    participant W as Site (Next.js)
    participant A as API
    participant DB as PostgreSQL
    participant I as Banco Inter
    participant R as Robô de Pix (5 min)

    C->>W: Põe produtos na sacola e finaliza
    W->>A: POST /api/reservations/cart (o carrinho num pedido só)
    A->>DB: Cria product_reservations (preço congelado, mesmo reservation_group_id)
    C->>W: Pagar com Pix
    W->>A: POST /api/reservations/group/{id}/pix
    A->>I: Cria cobrança (OAuth2 + mTLS)
    I-->>A: txid + copia-e-cola
    A->>DB: pix_cobrancas (ATIVA)
    A-->>W: QR Code / copia-e-cola
    C->>I: Paga no app do banco
    opt cliente toca em "Já paguei"
        W->>A: POST /api/reservations/group/{id}/pix/verificar
    end
    loop a cada 5 minutos
        R->>I: Consulta cobranças abertas
        I-->>R: CONCLUIDA
    end
    R->>DB: Baixa a cobrança (PixReconciliationService)
    R->>A: PedidoVendaService: vira venda
    A->>DB: Baixa estoque, grava venda_avulsa_id na reserva
    A-->>C: Notificação (sininho / push) e comprovante por e-mail
```

Cancelar pedido não pago derruba o Pix antes (`PedidoCobrancaService.DerrubarAntesDeCancelarAsync`);
Pix que cai em pedido cancelado reativa o pedido se houver estoque ou avisa os admins.

---

## 5. Comanda pela mesa (QR Code) ou pela conta

```mermaid
sequenceDiagram
    autonumber
    actor C as Cliente na mesa
    participant W as /mesa/[mesa]
    participant A as API
    participant H as ComandaHub
    actor O as Operador (painel)

    C->>W: Escaneia o QR Code da mesa
    W->>A: POST /api/auth/quick-login (nome, CPF, WhatsApp, mesa)
    alt cadastro não existe
        A->>A: Cria cliente sem senha
    else cadastro existe
        A->>A: Confere WhatsApp/CPF (5 erros travam a conta)<br/>conta com senha, Google ou da equipe → recusa
    end
    A->>A: Abre comanda da mesa
    A-->>W: Cookies HttpOnly + comandaId
    A--)H: Comanda nova
    H--)O: Aparece no painel sem recarregar
    C->>W: Adiciona itens
    W->>A: POST /api/comanda/{id}/items (preço vem do banco)
    A->>A: Baixa o estoque do item (do tamanho/cor, se tiver)
    A--)H: Atualização
    O->>A: Fecha comanda (forma de pagamento)
    A->>A: Crediário/pontos se for o caso, comprovante por e-mail
    A--)H: Fechada
```

Cancelar a comanda ou tirar um item devolve o estoque ao mesmo tamanho/cor (v1.96.1).

**Pela conta (v1.101.0, chave `comanda-pela-conta`):** o cliente já logado toca em "Abrir comanda" em
`/cliente` → `POST /api/comanda/abrir-pela-conta`. A comanda abre sem mesa. Com a trava "Só abre na loja"
ligada, o celular manda a posição e a API só abre dentro do raio (a posição não é gravada). Daí em diante é
igual ao fluxo acima.

---

## 6. Login e renovação de sessão

```mermaid
sequenceDiagram
    autonumber
    participant N as Navegador
    participant A as API
    participant DB as user_sessions

    N->>A: POST /api/auth/login ou client-login (e-mail, senha)
    A->>A: BCrypt + bloqueio por conta (ProtecaoLogin)
    A->>DB: Grava sessão (hash SHA-256 do refresh token)
    A-->>N: Set-Cookie accessToken (60 min) e refreshToken (30 dias)<br/>HttpOnly, Secure, SameSite=Lax
    Note over N,A: Toda chamada leva o cookie (withCredentials)
    N->>A: POST /api/auth/refresh (cookie refreshToken)
    A->>DB: Confere hash, gira o token (janela de 120 s pra abas paralelas)
    A-->>N: Cookies novos
    N->>A: POST /api/auth/logout
    A->>DB: Revoga a sessão
```

---

## 7. Primeiro acesso pelo CPF

Para quem já comprou ou jogou na loja e quer entrar no site (tela `/primeiro-acesso`). Desde a
**v1.104.1** segue a mesma regra do QR Code da mesa.

```mermaid
sequenceDiagram
    autonumber
    actor C as Cliente
    participant W as /primeiro-acesso
    participant A as API

    C->>W: CPF + WhatsApp do cadastro
    W->>A: POST /api/auth/cpf-lookup
    A->>A: Acha pelo CPF e confere o WhatsApp<br/>(erro conta como senha errada)
    alt não bate ou não existe
        A-->>W: 404 — mesma mensagem nos dois casos
    else bate
        A-->>W: primeiro nome + se já tem senha
    end
    alt conta sem senha
        C->>W: E-mail + senha nova
        W->>A: POST /api/auth/setup-account (CPF, WhatsApp, e-mail, senha)
        A->>A: Confere de novo — só cliente sem senha nem Google
        A-->>W: Cookies de sessão
    else já tem senha
        W->>A: POST /api/auth/client-login
    end
```

---

## 8. Rodada da Liguinha

```mermaid
sequenceDiagram
    autonumber
    actor Org as Organizador
    participant A as API (TorneioService)
    participant H as TorneioHub
    participant T as Telão /liga/torneio/[id]
    actor J as Jogadores /liga/jogar

    Org->>A: Gera rodada (motor suíço Suico.cs)
    A->>A: torneio_rodadas + torneio_partidas, reinicia o timer
    A--)H: Rodada nova
    H--)T: Mesas e relógio
    H--)J: "Sua mesa: 3, contra Fulano"
    J->>A: Lança resultado
    A->>A: Concorrência: um resultado por partida
    A--)H: Partida resolvida
    H--)T: Tabela atualiza
    Org->>A: Encerra torneio
    A->>A: Classificação vira Placement → soma na Liga Mensal
```

Tempo real por SignalR (não por consulta repetida): a loja inteira sai pelo mesmo IP e o limite de
requisições é por IP para quem não está logado.

---

## 9. Estados

### Comanda

```mermaid
stateDiagram-v2
    [*] --> Aberta: QR Code / painel
    Aberta --> EmAndamento: primeiro item
    EmAndamento --> Fechada: cobrada
    Aberta --> Cancelada: sem cobrança
    EmAndamento --> Cancelada: devolve estoque
    Fechada --> Estornada: admin desfaz (estoque volta, sai do faturamento)
    Fechada --> [*]
    Cancelada --> [*]
    Estornada --> [*]
```

### Campeonato

```mermaid
stateDiagram-v2
    [*] --> Planejado
    Planejado --> Inscricoes
    Inscricoes --> EmAndamento
    EmAndamento --> Finalizado: colocações → Liga Mensal
    Planejado --> Cancelado
    Inscricoes --> Cancelado
    Finalizado --> [*]
    Cancelado --> [*]
```

### Pré-venda / pedido (product_reservations.status)

```mermaid
stateDiagram-v2
    [*] --> waiting: sem estoque (fila)
    [*] --> active: com estoque
    waiting --> active: chegou estoque
    active --> fulfilled: pago / homologado
    active --> cancelled
    waiting --> cancelled
    fulfilled --> cancelled: estorno da venda
    fulfilled --> [*]
    cancelled --> [*]
```

---

## 10. Entrega contínua

```mermaid
flowchart LR
    pr["PR para o main"] --> ci
    subgraph ci["CI (.github/workflows/ci.yml)"]
        t1["Testes do back<br/>(xUnit)"]
        t2["TypeScript + build do front"]
        t3["API num Postgres real (2×)<br/>smoke + carga 16 jogadores"]
        t4["Imagens Docker de produção"]
        t5["Dependências sem vulnerabilidade alta"]
        t6["Mapa do código atualizado"]
    end
    pr --> cq["CodeQL (C# e TS)"]
    ci -- "verde" --> merge["Merge no main<br/>(branch protegido)"]
    merge --> ci2["CI do main"] --> dep
    subgraph dep["Deploy (.github/workflows/deploy.yml)"]
        d1["Porteiro santuario-ci na VPS"] --> d2["backup.sh<br/>(sem backup, sem deploy)"] --> d3["git pull + build<br/>com o site no ar"] --> d4["rollout.sh<br/>troca sem queda (azul-verde)"] --> d5["/health + smoke"]
    end
    d5 --> prod(["Produção"])
    smoke["Robô de smoke<br/>a cada 30 min"] -.-> prod
    vigia["Vigia do sistema<br/>a cada 10 min"] -.-> prod
```

O ambiente `producao` do GitHub hoje **não tem revisor obrigatório**: merge no `main` com CI verde
vira deploy sozinho. Para voltar a exigir aprovação, basta adicionar um revisor no ambiente.

---

## 11. Modelo de dados (MER)

Entidades centrais do PostgreSQL (38 tabelas no total; lista completa em [mapa/BACKEND.md](../mapa/BACKEND.md)).
A venda do balcão mora no MongoDB (`VendaAvulsa`) e é referenciada por texto (`venda_avulsa_id`).

```mermaid
erDiagram
    users ||--o{ comandas : "abre"
    users ||--o{ crediarios : "deve"
    users ||--o{ product_reservations : "pede"
    users ||--o{ championship_participants : "joga"
    users ||--o{ decks : "monta"
    users ||--o{ user_sessions : "tem"
    users ||--o{ notifications : "recebe"
    users }o--o| perfis : "operador usa"

    comandas ||--o{ comanda_items : "contém"
    products ||--o{ comanda_items : "vendido em"
    product_variants |o--o{ comanda_items : "variação"
    products ||--o{ product_variants : "tem"
    products ||--o{ product_reservations : "reservado em"

    crediarios ||--o{ crediario_lancamentos : "compras"
    crediarios ||--o{ pagamentos_crediario : "pagamentos"
    comandas |o--o{ crediario_lancamentos : "origem"

    championships ||--o{ championship_participants : "inscritos"
    championships ||--o{ torneio_rodadas : "rodadas"
    torneio_rodadas ||--o{ torneio_partidas : "partidas"
    championship_participants ||--o{ torneio_partidas : "joga"
    championships |o--o{ timers : "relógio"

    pix_cobrancas }o--o| comandas : "cobra"
    pix_cobrancas }o--o| crediarios : "cobra"
    pix_cobrancas }o--o| championship_participants : "inscrição"

    users {
        uuid id PK
        string name
        string cpf UK
        string whatsapp
        string email UK
        string password_hash
        string role "Admin | Operator | Customer"
        uuid perfil_id FK
    }
    products {
        uuid id PK
        string name
        int price_in_cents
        int stock_quantity
        int minimum_stock
    }
    comandas {
        uuid id PK
        uuid user_id FK
        string status "Aberta..Estornada"
        int total_in_cents
    }
    comanda_items {
        uuid id PK
        uuid comanda_id FK
        uuid product_id FK
        uuid variant_id FK
        int quantity
        int unit_price_in_cents
    }
    crediarios {
        uuid id PK
        uuid user_id FK
        string status
    }
    product_reservations {
        uuid id PK
        uuid user_id FK
        uuid product_id FK
        uuid reservation_group_id
        string status
        int unit_price_in_cents
        string venda_avulsa_id
    }
    pix_cobrancas {
        uuid id PK
        string txid UK
        string status
        uuid comanda_id FK
        uuid crediario_id FK
        uuid reservation_group_id
    }
    championships {
        uuid id PK
        string name
        string status
        int max_participants
    }
    championship_participants {
        uuid id PK
        uuid championship_id FK
        uuid user_id FK
        int placement
    }
```

O banco também tem **triggers** (`updated_at` automático em 12 tabelas, auditoria de estoque em
`estoque_movimentos`), **funções** (`fn_estoque_baixo`, `fn_fechamento_comandas`, `fn_saldo_crediario`) e a
as **procedures** `pr_manutencao_banco` e `pr_conferir_integridade`, além de 11 restrições **CHECK** (v1.105.0) — todas no
fim de `CardGameStore/Data/Inicializacao/postgres.sql`. Modelos conceitual, lógico e físico completos, gerados do
banco, em [../pim/banco/](../pim/banco/mer.md).
