# Elicitação de requisitos — Santuário Nerd

> Levantamento consolidado em **11/11/2026** e atualizado em **01/12/2026** (v1.105.0) a partir do que foi pedido,
> observado e entregue desde a v1.0.0 (01/03/2026). São 189 versões no [CHANGELOG](../../frontend/public/CHANGELOG.md), cada uma uma
> rodada de validação com a loja. O status de cada requisito foi conferido no código do `main`.
> Pedidos que ainda não saíram do papel ficam no [BACKLOG](../planejamento/BACKLOG.md).

## 1. Contexto e objetivo

O **Santuário Nerd** é uma loja de card games (Pokémon, One Piece, Riftbound, Magic e outros) em José
Bonifácio–SP. Ela vende no balcão e pelo site, atende nas mesas e organiza campeonatos semanais. Antes do
sistema, estoque, caixa, fiado, pré-vendas e torneios eram controlados à mão e em aplicativos separados.

**Objetivo do sistema:** juntar num lugar só a venda (balcão, mesa e site), o dinheiro (Pix, crediário,
relatórios) e a comunidade (campeonatos, Liguinha e Liga Mensal). O dono acompanha a loja pelo painel, e o
cliente acompanha o que é dele pelo celular.

**Fora do escopo** (decidido e retirado): nota fiscal eletrônica (NFC-e), envio automático de WhatsApp,
importação OFX, Mercado Pago e multi-loja (SaaS). Ver [seção 9](#9-requisitos-descartados).

## 2. Partes interessadas

| Parte | Papel | Interesse principal | Como participa |
|---|---|---|---|
| **Dono da loja** (Maikon) | cliente do projeto, usuário principal | controlar estoque, caixa e torneios sem planilha; vender mais | pedidos, testes guiados, aceite de cada versão |
| **Operadores** | atendem no balcão e nas mesas | rapidez no PDV e nas comandas, sem errar troco ou forma de pagamento | uso diário; o dono repassa as dificuldades |
| **Clientes** | compram no balcão, na mesa e no site | comprar e pagar fácil, ver pontos e dívida | uso do site; relatos ao balcão |
| **Jogadores** | participam de campeonatos e da Liguinha | saber a mesa, o adversário e o ranking na hora | uso no dia de torneio (celular e telão) |
| **Desenvolvedor** (Taino) | analista e programador | manter o sistema seguro, testado e fácil de mudar | levantamento, implementação, operação |
| **Grupo do PIM IV** | trabalho acadêmico | documentar a solução conforme o manual da UNIP | leitura e escrita do trabalho |
| **Banco Inter** | integração | cobranças Pix com mTLS | API Banking |
| **ANPD / LGPD** | regulação | tratamento correto de dados pessoais | requisitos legais (seção 6.6) |

## 3. Técnicas de elicitação usadas

| Técnica | Como foi aplicada | Exemplo de requisito que saiu dela |
|---|---|---|
| **Entrevista / conversa com o dono** | pedidos registrados com data no BACKLOG e no CHANGELOG | desconto em reais além de porcentagem; pré-venda paga num Pix só |
| **Observação do trabalho real** | acompanhar o balcão e o dia de torneio | limite de requisições por usuário (a loja inteira sai pelo mesmo wi-fi); comanda que não perde o rascunho |
| **Teste guiado com o usuário** | sessão de teste com o dono em 22/10/2026, seguida das v1.66.2 a v1.69.0 | rodada "em jogo", avatar Pokémon, campeonato separado da Liguinha |
| **Análise de incidentes de produção** | logs, Vigia do sistema, relatos da loja | renovação de sessão (01/09); reconexão do tempo real (v1.84.1) |
| **Análise de documentos e legislação** | LGPD (Lei 13.709/2018), manual do PIM IV | pedido do titular com prazo de 15 dias; procedures e triggers no banco |
| **Benchmarking** | apps que os jogadores já usam (ex.: check-in da Bandai) | check-in por QR Code (pendente, esperando prints) |
| **Prototipação incremental** | cada versão vai pra produção e o dono valida usando; mudança grande entra atrás de chave que desliga sem deploy | "Home que vende", "Liga Mensal por jogador" |
| **Teste de carga simulando o uso** | `scripts/carga-liguinha.py` com 16 a 32 jogadores | limites de requisição e tempo real aguentam um torneio cheio |

## 4. Problemas levantados (situação anterior)

| # | Problema | Quem sentia | Requisitos que respondem |
|---|---|---|---|
| P1 | Estoque contado à mão; venda sem baixa | dono | RF08, RF09, RF15 |
| P2 | Fiado anotado em caderno; ninguém sabia quem devia quanto | dono | RF20, RF21 |
| P3 | Pré-venda de lançamentos em conversa de WhatsApp, sem controle de pagamento | dono, clientes | RF11, RF12, RF17 |
| P4 | Pix conferido olhando o extrato do banco | dono, operador | RF17 |
| P5 | Torneio em papel ou app externo; jogador perguntando a mesa | dono, jogadores | RF25–RF29 |
| P6 | Pedido da mesa anotado em papel, conta errada no fim | operador, clientes | RF04, RF16 |
| P7 | Sem visão do faturamento do dia/mês nem por forma de pagamento | dono | RF22, RF23 |
| P8 | Dados de clientes espalhados, sem consentimento registrado | dono (risco legal) | RF36 |

## 5. Requisitos funcionais

Prioridade (MoSCoW): **M** = obrigatório · **S** = importante · **C** = desejável.
Status: ✅ no ar · 🔸 parcial · ⏳ pendente.

### 5.1 Acesso e conta

| ID | Requisito | Prior. | Status | Onde está |
|---|---|---|---|---|
| RF01 | O cliente cria conta com nome, e-mail e senha (CPF e WhatsApp opcionais; e-mail ou WhatsApp repetido é recusado) | M | ✅ | `/cadastro` · `POST /api/auth/register` |
| RF02 | Cliente e equipe entram com e-mail e senha; 5 erros travam a conta por um tempo | M | ✅ | `/entrar`, `/login` · `ProtecaoLogin.cs` |
| RF03 | Entrar com a conta Google | C | 🔸 pronto, aguarda Client ID | `GoogleLoginButton` · `LoginGoogle.cs` |
| RF04 | Ao escanear o QR Code da mesa, o cliente abre a comanda com CPF e WhatsApp, sem senha | M | ✅ | `/mesa/[mesa]` · `POST /api/auth/quick-login` |
| RF05 | Quem já comprou no balcão ativa a conta no site com CPF e WhatsApp do cadastro | S | ✅ (reforçado na v1.104.1) | `/primeiro-acesso` |
| RF06 | Recuperar a senha por e-mail | M | ✅ | `/reset-password` |
| RF07 | O dono cria perfis de operador escolhendo quais telas cada perfil acessa | M | ✅ | `/admin/perfis` · `OperatorPermissionMiddleware` |

### 5.2 Loja e catálogo

| ID | Requisito | Prior. | Status | Onde está |
|---|---|---|---|---|
| RF08 | Catálogo público com busca (sem acento), categorias e produtos com variação (tamanho/cor) | M | ✅ | `/`, `/produtos` · `/api/product`, `/api/products` |
| RF09 | Estoque com alerta de mínimo e leitura de código de barras por câmera ou leitor USB | M | ✅ | `/admin/estoque` · `CameraScanner` |
| RF10 | Buscar cartas (imagem, preço de mercado) em APIs externas, com cache | S | ✅ | `/admin/cartas` · `/api/tcg` |
| RF11 | Sacola no site com pedido único; pré-venda sem estoque entra em fila de espera | M | ✅ | `/cliente/reserva/carrinho` · `/api/reservations` |
| RF12 | O dono homologa a entrega do pedido; cancelar pedido não pago derruba o Pix | M | ✅ | `/admin/reservas` |
| RF13 | Mercado de cartas: só o dono anuncia; a carta avulsa vira produto que o cliente reserva e paga como os outros (v1.91.0) | C | ✅ | `/cliente/mercado` · `/api/marketplace`, `/api/product/cartas` |
| RF13a | Preço de referência das cartas e dos lacrados em reais, pelo catálogo do TCGplayer (tcgcsv) e o dólar comercial do momento; ajuste diário do preço de venda pela regra do dono | S | ✅ (v1.92.0–v1.95.0) | `/admin/cartas`, `/admin/estoque` · `/api/product/catalogo-cartas/*`, `PrecoCartasBackgroundService` |
| RF14 | Anúncios na home e aparência do site (nome, textos, cores) editáveis pelo painel | S | ✅ | `/admin/anuncios`, `/admin/site` |

### 5.3 Venda e caixa

| ID | Requisito | Prior. | Status | Onde está |
|---|---|---|---|---|
| RF15 | PDV com Pix (QR na hora de cobrar, v1.103.0), dinheiro (com troco), crédito, débito, crediário, pontos e cashback; pagamento dividido; desconto em % ou R$ | M | ✅ | `/admin/venda-avulsa` (`PdvVenda`) · `PaymentMethod.Catalogo`, `/api/venda-avulsa/pix` |
| RF16 | Comandas de mesa ao vivo: adicionar, editar, fechar, cancelar e estornar | M | ✅ | `/admin/dashboard` · `ComandaHub` |
| RF16a | O cliente abre a comanda pela própria conta, sem o QR da mesa; trava opcional "Só abre na loja" por raio | S | ✅ (v1.101.0, chave `comanda-pela-conta`) | `/cliente` · `/api/comanda/abrir-pela-conta`, `/api/site-config/trava-local` |
| RF17 | Cobrança Pix pelo Banco Inter (comanda, crediário, inscrição, pedido) com confirmação automática | M | ✅ | `InterSyncService`, `PixReconciliationService` |
| RF18 | Imprimir a conferência dos itens (80 mm, 58 mm ou A4), sem valor fiscal | S | ✅ | `ConferenciaButton` |
| RF19 | Pontos e cashback do cliente usados como forma de pagamento | S | ✅ | comanda e PDV |
| RF20 | Venda em andamento não se perde ao fechar a janela (rascunho por 12 h) | S | ✅ | `lib/useRascunho.ts` |

### 5.4 Financeiro

| ID | Requisito | Prior. | Status | Onde está |
|---|---|---|---|---|
| RF21 | Crediário: várias contas por cliente, pagamento parcial, estorno, extrato em PDF | M | ✅ | `/admin/crediario` |
| RF22 | Link de pagamento do crediário por Pix, sem login | S | ✅ | `/pagar/[token]` |
| RF23 | Avisos de vencimento do crediário | S | ✅ | `CrediarioAvisoBackgroundService` |
| RF24 | Contas a receber | S | ✅ | `/admin/contas-receber` |
| RF25 | Painel financeiro e relatórios por período, forma de pagamento e subcategoria, com PDF | M | ✅ | `/admin/financeiro`, `/admin/relatorios` |
| RF26 | Relatórios calculados no banco: estoque baixo, fechamento do dia, saldo do crediário; conferência de integridade (v1.105.0) | S | ✅ | `/api/relatorios/banco/*` |
| RF27 | Assistente de IA no painel para perguntas sobre o negócio | C | ✅ | `AiChatWidget` · `/api/ai/chat` |

### 5.5 Campeonatos e comunidade

| ID | Requisito | Prior. | Status | Onde está |
|---|---|---|---|---|
| RF28 | Campeonatos com vagas, inscrição (Pix opcional), pré-inscrição, fila de espera e colocação final | M | ✅ | `/admin/campeonatos` · `/api/championship` |
| RF29 | Liguinha em formato suíço: código de entrada, check-in, deck, mesas, resultado pelo celular, telão e relógio | M | ✅ | `/liga/jogar`, `/liga/torneio/[id]` · `TorneioHub` |
| RF30 | Liga Mensal: ranking por mês (pontos por colocação, ver RN08), com etapas jogadas fora lançadas à mão | M | ✅ | `/liga` · `LigaMensalService` |
| RF31 | Decks do jogador | C | ✅ | `/cliente/decks` |
| RF32 | Aplicativo Android da Liga: login, meus torneios, minha mesa, ranking | M (PIM) | 🔸 falta tempo real e notificação | `mobile/` |
| RF33 | Check-in no torneio por QR Code | C | ⏳ esperando prints de referência | BACKLOG |

### 5.6 Área do cliente

| ID | Requisito | Prior. | Status | Onde está |
|---|---|---|---|---|
| RF34 | Ver compras, comandas, dívida, pontos e pedidos | M | ✅ | `/cliente`, `/cliente/perfil` |
| RF35 | Escolher um Pokémon preferido (avatar) e ter um perfil público | C | ✅ | `/perfil/[id]` |
| RF36 | Receber avisos no sininho e por push no celular, inclusive pedido pago e pedido cancelado pela loja (v1.97.0) | S | ✅ (web) | `NotificationBell`, `/api/push`, `AvisoAoCliente` |
| RF36a | Receber por e-mail o comprovante de compra e o de inscrição em campeonato, podendo desligar | S | ✅ (v1.98.0, v1.99.0) | `ComprovanteDeCompra`, `EmailDaInscricao` |

### 5.7 Administração e operação

| ID | Requisito | Prior. | Status | Onde está |
|---|---|---|---|---|
| RF37 | Vigia do sistema: alertas automáticos (Pix parado, comanda esquecida, robô parado, backup atrasado) e erros de tela dos clientes | S | ✅ | `/admin/alertas` |
| RF38 | Ligar e desligar mudanças grandes sem novo deploy (chaves de funcionalidade) | S | ✅ | `/admin/funcionalidades` |
| RF39 | Mensageria: separar clientes por segmento e preparar o texto para o WhatsApp do dono | C | ✅ | `/admin/mensageria` |
| RF40 | Registro de auditoria das ações sensíveis | M | ✅ | `audit_logs` |
| RF41 | LGPD: consentimento de cookies, pedido do titular com protocolo, anonimização pelo painel | M | ✅ | `/lgpd`, `/admin/lgpd` |
| RF41a | LGPD: o próprio cliente excluir a conta | S | 🔸 a API existe (`DELETE /api/user/me`, anonimiza), falta o botão na Minha Conta | BACKLOG item 6 |
| RF42 | QR Codes das mesas para imprimir; relógio de rodada; manual e histórico de versões no painel | S | ✅ | `/admin/qrcodes`, `/admin/timer`, `/admin/manual`, `/admin/sobre` |

## 6. Requisitos não funcionais

| ID | Categoria | Requisito | Medida / como se verifica |
|---|---|---|---|
| RNF01 | Segurança | Sessão em cookie HttpOnly, Secure e SameSite; token nunca no JavaScript | access 60 min, refresh 30 dias girado a cada uso (`Program.cs`, `AuthController`) |
| RNF02 | Segurança | Proteção contra força bruta sem travar a loja inteira | bloqueio por conta após 5 erros; limites por IP/usuário ([análise de segurança](../seguranca/ANALISE-SEGURANCA.md)) |
| RNF03 | Segurança | Banco e API não acessíveis direto da internet | só nginx publica portas; firewall só Cloudflare |
| RNF04 | Desempenho | Aguentar um torneio cheio no mesmo wi-fi | carga de 16 jogadores no CI e 32 no script, sem 429 |
| RNF05 | Desempenho | Requisição não fica presa | timeout de 30 s (60 s nas buscas longas) |
| RNF06 | Disponibilidade | Deploy sem derrubar o site | troca azul-verde (`rollout.sh`), medida com `vigia-deploy.py` |
| RNF07 | Disponibilidade | Saber quando cai | smoke a cada 30 min + Vigia a cada 10 min |
| RNF08 | Recuperação | Backup diário e antes de todo deploy | `backup.sh` (7 dias local) + Drive criptografado |
| RNF09 | Tempo real | Painel e telão atualizam sem recarregar e reconectam sozinhos | SignalR, reconexão automática |
| RNF10 | Usabilidade | Funcionar no celular (cliente, jogador e PDV) | telas responsivas; PWA instalável |
| RNF11 | Acessibilidade | Libras, tema claro/escuro com contraste, respeito a "reduzir movimento" | VLibras; bloco `html.light` do `globals.css` |
| RNF12 | Correção | Datas "do dia" sempre no fuso de Brasília | `Common/Brasilia.cs`, `lib/format.ts` |
| RNF13 | Manutenibilidade | Regra no serviço, controller só HTTP; mapa do código gerado | `docs/mapa/`; CI falha se o mapa estiver velho |
| RNF14 | Qualidade | Testes automáticos em todo PR | 762 testes de unidade + API num Postgres real + CodeQL |
| RNF15 | Reversibilidade | Mudança grande tem volta sem deploy | chave em `Configuration/Funcionalidades.cs` |
| RNF16 | Privacidade | Dados mínimos em telas públicas e em logs | telão só com nome/Pokémon; IP em hash; e-mail mascarado |
| RNF17 | Portabilidade | Rodar em contêiner; desenvolvimento sem Docker | Docker Compose em produção; SQLite no desenvolvimento |

## 7. Regras de negócio

| ID | Regra |
|---|---|
| RN01 | Faturamento = comandas **Fechadas** + vendas do balcão não estornadas. Estorno marca, não apaga |
| RN02 | Pagamento de crediário entra no **extrato (caixa)**, não na receita, senão a venda contaria duas vezes |
| RN03 | O preço do item vem sempre do banco; o valor mandado pela tela é ignorado |
| RN04 | Pedido do site congela o preço na reserva e vira venda **no pagamento** |
| RN05 | Somar compra no crediário não renova o prazo; vencimento escolhido vale até 23:59:59 de Brasília |
| RN06 | Pontos aplicados uma vez por comanda, antes de fechar |
| RN07 | QR Code da mesa e primeiro acesso nunca entram em conta com senha, Google ou da equipe |
| RN08 | Liga Mensal: desde novembro/2026, 1º = 11, 2º = 8, 3º = 6, 4º = 4, demais = 1 (o ponto de participação vale para todos); antes, 10/7/5/3/1. Empate: mais etapas jogadas, depois mais etapas vencidas. O mês é o de Brasília; uma linha por jogador |
| RN09 | Visita do cliente = dia (Brasília) com comanda fechada ou compra no PDV |
| RN10 | Fila de espera de pré-venda avisa todos de uma vez quando chega estoque |
| RN11 | Comanda: Aberta → Em andamento → Fechada, Cancelada ou Estornada (estornada ≠ cancelada) |

## 8. Restrições e premissas

- Uma VPS só (Hostinger), atrás da Cloudflare. A VPS fica nos EUA, o que deixa as telas mais lentas no Brasil (BACKLOG, item 0).
- Banco sem migrations: o SQL de inicialização roda em todo startup e precisa ser idempotente.
- Pix só pelo Banco Inter (conta PJ da loja).
- WhatsApp sem envio automático: o dono manda pelo próprio celular, com o texto pronto.
- Um desenvolvedor; validação feita pelo dono usando a versão em produção.
- Para o PIM IV: API em .NET, app móvel (Flutter), procedures e triggers no PostgreSQL.

## 9. Requisitos descartados

| Requisito | Quando saiu | Por quê |
|---|---|---|
| NFC-e (nota fiscal do consumidor) | v1.71.0, 26/10/2026 | fora do escopo atual; código guardado na tag `arquivo/nfce-v1.70.1` |
| Envio automático de WhatsApp | v1.73.0 | custo e risco de bloqueio; trocado por texto pronto (`wa.me`) |
| Importação OFX e Mercado Pago | v1.73.0 | sem uso real |
| Mercado de cartas entre clientes (C2C) | — | decisão do dono: só a loja anuncia |
| Multi-loja (SaaS) | v1.71.0 | pausado, fora do repositório |

## 10. Pendências de elicitação

Perguntas que dependem do dono (detalhe no [BACKLOG](../planejamento/BACKLOG.md), "Esperando alguém"):
prêmios e desempate da Liga; prazo de pagamento dos pedidos; prints do check-in de referência; qual
elemento recebe a "cor adicional" do site; confirmação do 1º pedido real pago no Pix; se a queda relatada
com comanda aberta no campeonato sumiu depois da v1.84.1.

## 11. Validação dos requisitos

| Como | O que cobre |
|---|---|
| Testes de unidade (762) | regras de negócio (RN01–RN11), login e permissões |
| CI com Postgres real, smoke e carga | RNF04, RNF06, SQL de inicialização |
| Robô de smoke e Vigia em produção | RNF07, RF37 |
| Uso do dono em produção a cada versão | aceite dos RF; quando algo não serve, volta como pedido novo no BACKLOG |
