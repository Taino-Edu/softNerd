# Análise de segurança — Santuário Nerd

> Feita em **11/11/2026** sobre o código do `main` (v1.86.0) e **revista em 01/12/2026** (v1.104.1: rotas novas,
> comanda pela conta, alertas do GitHub). Base: a configuração de produção do repositório (`deploy/`), os alertas
> abertos do GitHub (CodeQL e Dependabot) e uma revisão manual das rotas públicas.
> Não inclui teste de invasão na produção. O repositório é **público**: falha ainda aberta e explorável
> não se descreve aqui em detalhe antes de corrigida.

## Resumo

| Severidade | Corrigidos nesta análise | Abertos |
|---|---|---|
| Crítica | 1 (S-01) | 0 |
| Alta | 0 | 1, mitigado (S-03) |
| Média | 1 (S-02) | 2 (S-04, S-05) |
| Baixa | 0 | 10 |
| Informativa | 0 | 5 |

A base é boa. Sessão em cookie HttpOnly, senha com BCrypt e bloqueio por conta, perfis com permissão
por rota, limite de requisições por IP/usuário, origem escondida atrás da Cloudflare com firewall, bancos
sem porta publicada, backup criptografado e CI com CodeQL. O problema grave encontrado foi um
**caminho de login secundário** (primeiro acesso pelo CPF) que não tinha recebido a proteção que o QR Code
da mesa já tinha. Ele foi corrigido na v1.104.1. Os demais itens abertos são de baixo risco ou já têm mitigação.

---

## 1. Escopo e método

| Item | Como foi verificado |
|---|---|
| Superfície exposta | `deploy/docker-compose.prod.yml`, `deploy/nginx/*.conf`, `deploy/firewall-cloudflare.sh` |
| Autenticação e sessão | `Program.cs` (JWT, cookies, políticas), `AuthController`, `AuthService`, `ProtecaoLogin` |
| Autorização | políticas `AdminOnly`/`OwnerOnly`/`CustomerOrAdmin`, `OperatorPermissionMiddleware`, checagem de dono nas rotas com ID (marketplace, comanda, reservas) |
| Rotas públicas | as 38 rotas sem login (lista em [../arquitetura/MAPA-ENDPOINTS-E-TOQUE.md](../arquitetura/MAPA-ENDPOINTS-E-TOQUE.md#14-superfície-pública-as-38-rotas-sem-login)) |
| Dependências e código | alertas abertos do Dependabot e do CodeQL, conferidos de novo em 01/12/2026 |
| Dados pessoais | o que é guardado, o que vai para terceiros, o que aparece em log |

Severidade = impacto × facilidade de explorar no cenário real da loja.

---

## 2. Superfície de ataque

```mermaid
flowchart LR
    net(["Internet"]) --> cf["Cloudflare<br/>TLS, proxy"]
    cf --> ng["nginx :80/:443<br/>(firewall: só Cloudflare)"]
    ng --> fe["Next.js — 63 telas"]
    ng --> api["API — 38 rotas públicas<br/>+ 242 com login<br/>+ 2 hubs + /health"]
    net --> ssh["SSH :22<br/>só chave"]
    api --> ext["Saída: Inter (mTLS), Resend,<br/>Gemini, APIs de cartas e tcgcsv,<br/>cotação (Banco Central, AwesomeAPI), Web Push"]
```

| Porta / caminho | Exposto a | Proteção |
|---|---|---|
| 80/443 (nginx) | só faixas da Cloudflare | `DOCKER-USER` (`firewall-cloudflare.sh`, reaplicado por cron no boot e toda segunda) |
| 22 (SSH) | internet | só chave desde 26/10; chave do deploy presa ao porteiro `santuario-ci` (`ping`/`status`/`deploy`) |
| 5432 / 27017 | só a rede Docker | sem porta publicada; administração por túnel SSH |
| `/_next/image` | — | fechado (404 no nginx + `images.unoptimized`) |
| Swagger | — | só em desenvolvimento |

---

## 3. Controles que já existem

| Área | Controle | Onde |
|---|---|---|
| Sessão | JWT HS256 em cookie **HttpOnly**, `Secure` em produção, `SameSite=Lax`; access 60 min, refresh 30 dias | `AuthController.SetAuthCookies`, `docker-compose.prod.yml` |
| Sessão | Refresh token aleatório (256 bits) guardado só como **hash SHA-256**, girado a cada uso, revogável, máx. de sessões por usuário | `AuthService`, tabela `user_sessions` |
| Senha | BCrypt; **bloqueio por conta** após 5 erros (não trava o wi-fi da loja), cookie de "dispositivo conhecido" | `ProtecaoLogin.cs` |
| Login sem senha | QR Code da mesa e primeiro acesso: só conta de cliente sem senha/Google, WhatsApp (e CPF) do cadastro, erro conta como senha errada | `AuthService.ConferirContaDaMesaAsync`, `ConferirWhatsAppDoCadastroAsync` |
| Autorização | Perfis `Admin`/`Operator`/`Customer`; operador conferido **por rota** contra o perfil; teste falha se rota de admin nova não tiver permissão | `OperatorPermissionMiddleware`, `Permissao.RotasPrefixo` |
| Abuso | Limite global 300/min por **usuário** (por IP se anônimo); `login` 100, `auth` 30, `sessao` 120, `api` 200, `erro-tela` 30 por IP; código de torneio 10/min por usuário | `Program.cs` seção 6 |
| Entrada | Validação de CPF (módulo 11), DTOs com `[Required]`/`[MaxLength]`, preço sempre do banco (cliente não manda preço) | `Validation/`, `DTOs/`, `ComandaService` |
| Upload | Tamanho (5 MB), MIME + extensão + **assinatura do arquivo (magic bytes)**, nome trocado por UUID | `UploadController` |
| SQL | EF Core parametrizado; SQL de inicialização idempotente | `Data/` |
| Cabeçalhos (API) | `nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, `Permissions-Policy`, CSP `default-src 'none'` | `Program.cs` seção 16 |
| CORS | Lista fechada de origens, com credenciais | `CorsSettings__AllowedOrigins` |
| Segredos | Fora do repositório (`.env` na VPS); credenciais do Inter cifradas com **AES-256-GCM** no banco; certificado mTLS em volume | `Encryption__Key`, `integration_configs` |
| Pix | Confirmação consultando o banco (sem webhook aberto); mTLS com o Inter | `PixReconciliationService`, `InterSyncService` |
| LGPD | Consentimento de cookies, pedido do titular com protocolo, anonimização, IP só como hash com sal, auditoria sem rota de apagar, e-mail mascarado nos logs | `LgpdController`, `AuditService`, `UserController` |
| Operação | Backup diário criptografado (rclone crypt) no Drive; backup antes de todo deploy; logs guardados 30 dias | `deploy/backup*.sh`, `rollout.sh` |
| Cadeia | Branch protegido, CI obrigatório, CodeQL semanal, Dependabot, varredura de segredos com bloqueio de push | `.github/` |
| Monitoramento | Robô de smoke a cada 30 min; Vigia do sistema a cada 10 min; erro de tela vira alerta | `smoke.yml`, `Services/Vigia/` |

---

## 4. Achados

### Corrigidos

#### S-01 · Crítica · Tomada de conta pelo primeiro acesso — **corrigido na v1.104.1** ([#165](https://github.com/Taino-Edu/softNerd/pull/165))
- **O que era:** `POST /api/auth/setup-account` (público) achava a conta só pelo CPF e gravava e-mail e
  senha novos, sem ver se a conta já tinha senha nem de quem era, e já devolvia a sessão. Bastava saber o CPF
  de alguém para entrar na conta dele. Se a equipe tivesse CPF no cadastro, isso valia para conta de operador ou admin também.
- **Correção:** mesma regra do QR Code da mesa. Exige o WhatsApp do cadastro, conta o erro como senha errada
  (5 erros travam a conta) e só ativa conta de cliente sem senha nem Google. A conta já ativada recebe 409.
  São 7 testes novos em `AuthServiceTests`.
- **Lição:** todo caminho que entra **sem senha** passa pela mesma conferência. Login novo desse tipo deve
  reaproveitar `ConferirWhatsAppDoCadastroAsync`, sem regra própria.

#### S-02 · Média · Busca por CPF revelava o nome do dono — **corrigido na v1.104.1**
- `POST /api/auth/cpf-lookup` devolvia o nome completo de quem tinha o CPF e dizia se a conta tinha senha.
  Agora exige o WhatsApp do cadastro, devolve só o primeiro nome e dá **a mesma resposta** para CPF
  inexistente e dado que não bate.

### Abertos

#### S-03 · Alta (mitigada) · Next.js 15.5.27 com alertas críticos/altos
- Dependabot #111 (GHSA-2464-fhr4-w9xw, **crítica**): execução remota no otimizador de imagens com SVG.
  Dependabot #110 (GHSA-p3m5-59mp-jv5r, alta): negação de serviço em Server Actions. Abertos desde 23/10.
  Em 01/12 havia também três médios, corrigidos na 15.5.29 (resposta trocada entre clientes, SVG no
  otimizador e cookie HttpOnly em rota Edge); os três dependem do otimizador ou de rota Edge, que o site não usa.
- **Por que está mitigado:** `/_next/image` responde 404 no nginx e o otimizador está desligado
  (`images.unoptimized`). O front não usa Server Actions (não há `'use server'`).
- **Ação:** subir para `next@15.5.29` (fecha os cinco) e rever o `overrides.next.postcss`. As camadas extras continuam.

#### S-04 · Média · `follow-redirects` 1.16.1 (via axios)
- Dependabot #113 (GHSA-mrwp-f3q8-3g9p; o GitHub classifica como alta): cabeçalhos sensíveis podem seguir
  redirecionamento. Só afeta chamadas feitas pelo Node (renderização no servidor e scripts), não o navegador.
- **Ação:** `npm update follow-redirects` (corrigido na 1.16.2).

#### S-05 · Média · Assistente IA manda dados pessoais ao Google Gemini
- `GeminiChatService` monta o contexto com vendas, estoque e **nome, valor e vencimento de clientes
  com crediário**. Isso vai para o Google (transferência internacional, LGPD art. 33). A página `/privacidade`
  não cita o Gemini.
- **Ação:** trocar o nome por iniciais ou código no contexto (o assistente não precisa do nome para
  responder "quanto está em aberto") **e** citar o uso na política de privacidade.

#### S-06 · Baixa · `/health` público devolve a mensagem de erro do banco
- `DbHealthCheck` usa `ex.Message` como descrição, e `/health` mostra as descrições sem login. Numa
  queda do Postgres, a mensagem do driver pode trazer host ou usuário da conexão.
- **Ação:** mensagem genérica na resposta pública e o detalhe só no log.

#### S-07 · Baixa · Token aceito na URL dos hubs
- `OnMessageReceived` aceita `?access_token=` em `/hubs/*`. Nenhum cliente usa (site e app mandam o cookie).
  Token em URL pode ir parar em log de proxy.
- **Ação:** remover o ramo da query string.

#### S-08 · Baixa · Pré-inscrição pública de campeonato sem limite próprio
- `POST /api/championship/{id}/preinscricoes` é anônima e só tem o limite global (300/min por IP). Dá para
  encher a lista de pré-inscrições de um campeonato aberto.
- **Ação:** aplicar a política `auth` (30/min) ou exigir login.

#### S-09 · Baixa · Cookies de interface sem `Secure`
- CodeQL `js/clear-text-cookie` (#3, #4): `userRole`, `userName`, `userId` e `userPermissions` são gravados
  pelo front sem `secure`. Não dão acesso, porque a API só confia no JWT HttpOnly, mas `userName` é dado pessoal.
- **Ação:** `{ secure: true, sameSite: 'lax' }` em `lib/auth.ts`.

#### S-10 · Baixa · Limite por IP confia no cabeçalho `CF-Connecting-IP`
- O limitador lê o cabeçalho direto. Isso é seguro **enquanto** o firewall só deixa a Cloudflare chegar no
  nginx. As regras do `DOCKER-USER` somem quando o Docker reinicia, e o cron é quem as recoloca. Se alguém
  chegar direto na origem nesse intervalo, consegue escolher o próprio "IP".
- **Ação:** no nginx, sobrescrever o cabeçalho com o IP já validado pelo `real_ip`
  (`proxy_set_header CF-Connecting-IP $remote_addr;`). Assim a API nunca recebe o valor digitado pelo cliente.

#### S-11 · Baixa · Senha padrão do admin semente
- Sem `ADMIN_SEED_PASSWORD`, o primeiro boot cria `admin@cardgamestore.com.br` com uma senha fixa
  conhecida (só um aviso no log). E a variável **nem chega ao container**: ela não está no `environment` do
  serviço `api` em `deploy/docker-compose.prod.yml`, então pôr no `.env` não adianta. Produção já passou
  do primeiro boot, mas uma reinstalação do zero criaria o admin com a senha padrão.
- **Ação:** passar `ADMIN_SEED_PASSWORD` no compose e, em `Production`, recusar subir sem ela. Conferir
  que o admin semente de produção não usa mais a senha padrão.

#### S-12 · Baixa · Front sem CSP nem HSTS próprios
- A API manda CSP, mas as páginas do Next não têm CSP nem `Strict-Transport-Security` no repositório (pode
  estar ligado na Cloudflare; **conferir no painel**). Hoje a defesa contra XSS é o escape do React mais os
  cookies HttpOnly.
- **Ação:** HSTS na Cloudflare ou no nginx; CSP no Next, começando em `Content-Security-Policy-Report-Only`.

#### S-13 · Baixa · Bancos de desenvolvimento abertos na rede local
- `docker-compose.dev.yml` publica o Postgres (`trust`, sem senha de verdade) e o Mongo (sem autenticação) em
  **todas as interfaces**. Em rede compartilhada (escola, wi-fi da loja), outra máquina da rede acessa.
- **Ação:** publicar só no loopback (`"127.0.0.1:5434:5432"`, `"127.0.0.1:27017:27017"`).

#### S-14 · Baixa · Alertas do CodeQL em aberto
- 51 × `cs/log-forging` e 4 × `cs/exposure-of-sensitive-information` (contagem de 01/12) (logs com dado vindo do usuário ou e-mail).
- 3 × `js/xss-through-dom` (`SpriteDeck`, `ImageUpload`, prévia da mensageria): `src` de `<img>` com URL
  vinda de serviço externo ou digitada pelo admin. O navegador não executa `javascript:` em `img src`, então é
  provável falso positivo. Mesmo assim, aceitar só `https:`/`blob:` fecha o alerta.
- 1 × `js/file-system-race` em `frontend/scripts/patch-next.js` (só roda no build).
- **Ação:** triagem: corrigir ou fechar com justificativa no GitHub.

#### S-19 · Baixa · Comanda pela conta abre de qualquer lugar enquanto a trava estiver desligada
- Desde a v1.101.0 (chave `comanda-pela-conta`, ligada) o cliente abre a comanda pela própria conta, sem o QR
  da mesa. Cada item lançado já baixa o estoque, então quem tem conta pode segurar estoque de casa. A trava
  "Só abre na loja" (raio de 50 a 5000 m, em Configurações) existe, mas começa **desligada**, e a posição vem
  do celular: dá para falsificar. A posição não é gravada nem vai para o log.
- **Mitigação atual:** a comanda aparece no Painel Geral com o nome do cliente e a loja pode cancelar
  (o estoque volta).
- **Ação:** ligar a trava com o lugar da loja marcado. Se houver abuso, limitar quantos itens uma comanda aberta
  pela conta pode lançar antes de a loja confirmar.

#### S-20 · Informativa · `GET /api/site-config` devolve a configuração inteira
- A rota é pública e devolve a entidade `SiteConfig` toda, incluindo a configuração da trava de local
  (ligada ou não, coordenadas da loja e raio). O endereço da loja já é público, então o vazamento é pequeno,
  mas conta para quem quer saber se a trava está desligada.
- **Ação:** devolver um DTO público só com textos, cores e ícones; a trava já tem rota própria do painel
  (`/api/site-config/trava-local`).

#### S-15 · Informativa · Bloqueio por conta pode ser usado para travar um cliente
- Quem sabe o CPF de alguém pode errar o WhatsApp 5 vezes e travar o QR Code e o primeiro acesso dessa
  pessoa por alguns minutos. É uma troca aceita: sem o bloqueio, daria para adivinhar o WhatsApp, e o
  login com senha ou Google continua funcionando.

#### S-16 · Informativa · `X-XSS-Protection` é obsoleto
- Navegadores atuais ignoram. Pode sair quando entrar a CSP do front.

#### S-17 · Informativa · Versões que vão envelhecer
- MongoDB 4.4 no desenvolvimento (fora de suporte; preso por falta de AVX na máquina) e driver
  `MongoDB.Driver` 2.x. Como o Mongo está em retirada, a ação natural é terminar a retirada.

#### S-18 · Informativa · Deploy sem aprovação
- O ambiente `producao` do GitHub está sem revisor: merge com CI verde vai direto à produção. É uma
  decisão de 03/11 e agiliza correções como a S-01. Fica registrado porque a documentação antiga dizia o contrário.

---

## 5. Ameaças por categoria (STRIDE)

| Categoria | Exemplo no sistema | Controles | Achados |
|---|---|---|---|
| **S**poofing (fingir ser outro) | entrar na conta de alguém | senha + bloqueio, conferência de WhatsApp/CPF, Google | S-01 ✅, S-15 |
| **T**ampering (alterar dados) | mudar preço, estoque, resultado de partida | preço do banco, permissão por rota, um resultado por partida, trigger de auditoria de estoque | S-19 |
| **R**epudiation (negar o que fez) | operador nega estorno | `audit_logs` sem rota de apagar, `EstornadaPorAdminId`, `AbertoPorAdminId` | — |
| **I**nformation disclosure (vazar) | CPF, WhatsApp, dívidas | telas públicas só com nome/Pokémon, IP em hash, e-mail mascarado no log | S-02 ✅, S-05, S-06, S-09, S-20 |
| **D**enial of service (derrubar) | rajada de pedidos, torneio lotado | limites por IP/usuário, timeout de 30 s, Cloudflare, troca sem queda | S-03 (mitigado), S-08 |
| **E**levation of privilege (subir de nível) | operador virar dono | `OwnerOnly`, mapa de permissões testado, QR Code nunca abre conta da equipe | S-01 ✅ |

---

## 6. LGPD — onde os dados pessoais passam

| Dado | Onde fica | Quem vê | Sai do sistema? |
|---|---|---|---|
| Nome, CPF, WhatsApp, e-mail | `users` | dono/operador; o próprio titular | E-mail para o Resend (envio, inclusive comprovante de compra e de inscrição, que o titular pode desligar) |
| Posição do celular | não fica: só mede a distância até a loja na hora de abrir a comanda pela conta | — | não |
| Dívida do crediário | `crediarios`, `crediario_lancamentos` | dono; o titular | **Gemini** (nome + valor) — S-05 |
| Pagamento Pix | `pix_cobrancas` | dono | Banco Inter |
| IP | só hash com sal (`audit_logs`, `cookie_consents`) | — | não |
| Torneios | nome e Pokémon | público (telão, ranking) | não |
| Backups | dump dos bancos | dono | Google Drive, **criptografado** |

Direitos do titular: `/lgpd` (pedido com protocolo, prazo de 15 dias) e anonimização pelo painel.
A exclusão pelo próprio titular já existe na API (`DELETE /api/user/me`, anonimiza), mas ainda não tem
botão na Minha Conta (BACKLOG item 6).

---

## 7. Plano de ação

| Prioridade | Item | Esforço |
|---|---|---|
| 1 | Correção S-01/S-02 ([#165](https://github.com/Taino-Edu/softNerd/pull/165)) | **feito**: no `main` desde 01/12 (v1.104.1) |
| 2 | S-03 + S-04: atualizar `next` (15.5.29) e `follow-redirects` (1.16.2) | pequeno |
| 3 | S-05: tirar nomes do contexto do Gemini e citar na política de privacidade | pequeno |
| 4 | S-06, S-07, S-08, S-09, S-11, S-20: ajustes pontuais no back/front | pequeno, um PR |
| 4b | S-19: ligar a trava de local da comanda pela conta | configuração, sem código |
| 5 | S-10 e S-12: cabeçalhos no nginx/Cloudflare | pequeno, conferir na produção |
| 6 | S-13: bancos de dev só no loopback | trivial |
| 7 | S-14: triagem dos alertas do CodeQL | médio |

Revisar este documento a cada mudança em login, permissão, rota pública ou infraestrutura.
