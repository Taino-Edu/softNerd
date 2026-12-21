# Mapa — Endpoints da API

> Gerado por `python scripts/gerar-mapa.py` — não edite à mão, rode o script de novo.

283 endpoints em 37 controllers. "Quem" = política de acesso (`AdminOnly` = admin/operador, `OwnerOnly` = só o dono, `logado` = qualquer usuário logado).

"Função no front" é a chamada em `frontend/lib/api/` (um arquivo por assunto); "Telas" são os arquivos que usam essa função (ou chamam a rota direto). Endpoint sem tela = só usado por robô, webhook, integração ou ninguém.

## Índice
- [AiChat](#aichat) (1)
- [Analytics](#analytics) (4)
- [Announcement](#announcement) (5)
- [Audit](#audit) (1)
- [Auth](#auth) (15)
- [CatalogoCartas](#catalogocartas) (11)
- [Category](#category) (4)
- [Championship](#championship) (22)
- [Comanda](#comanda) (22)
- [ContasReceber](#contasreceber) (11)
- [Crediarios](#crediarios) (14)
- [Deck](#deck) (6)
- [Funcionalidades](#funcionalidades) (3)
- [Lgpd](#lgpd) (8)
- [LigaMensal](#ligamensal) (8)
- [Marketplace](#marketplace) (7)
- [Mensageria](#mensageria) (3)
- [MinhasCompras](#minhascompras) (1)
- [Notifications](#notifications) (5)
- [PagamentoCrediario](#pagamentocrediario) (3)
- [Perfis](#perfis) (6)
- [PokemonFavorito](#pokemonfavorito) (1)
- [Product](#product) (12)
- [ProductVariant](#productvariant) (5)
- [PublicProfile](#publicprofile) (1)
- [Push](#push) (3)
- [Relatorios](#relatorios) (2)
- [RelatoriosBanco](#relatoriosbanco) (6)
- [Reservation](#reservation) (19)
- [SiteConfig](#siteconfig) (4)
- [Tcg](#tcg) (8)
- [Timer](#timer) (4)
- [Torneio](#torneio) (24)
- [Upload](#upload) (3)
- [User](#user) (17)
- [VendaAvulsa](#vendaavulsa) (9)
- [Vigia](#vigia) (5)

## AiChat

`CardGameStore/Controllers/AiChatController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/ai/chat` | AdminOnly | `Chat` (38) | `aiApi.chat` | `components/admin/AiChatWidget.tsx` |

## Analytics

`CardGameStore/Controllers/AnalyticsController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/analytics/clientes` | AdminOnly | `GetClienteInsights` (193) | `analyticsApi.clientes` | `app/admin/relatorios/page.tsx`<br>`app/admin/usuarios/page.tsx`<br>`components/admin/TopClientes.tsx` |
| GET | `/api/analytics/dashboard` | AdminOnly | `GetDashboard` (46) | — | — |
| GET | `/api/analytics/extrato` | AdminOnly | `Extrato` (793) | `analyticsApi.extrato` | `app/admin/financeiro/page.tsx` |
| GET | `/api/analytics/financeiro` | AdminOnly | `GetFinanceiro` (376) | `analyticsApi.financeiro` | `app/admin/dashboard/page.tsx`<br>`app/admin/financeiro/page.tsx`<br>`app/admin/relatorios/page.tsx` |

## Announcement

`CardGameStore/Controllers/AnnouncementController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/announcements` | público | `GetVisible` (31) | `announcementApi.visible` | `app/page.tsx` |
| POST | `/api/announcements` | AdminOnly | `Create` (46) | `announcementApi.create` | `app/admin/anuncios/page.tsx` |
| GET | `/api/announcements/all` | AdminOnly | `GetAll` (38) | `announcementApi.all` | `app/admin/anuncios/page.tsx` |
| DELETE | `/api/announcements/{id:guid}` | AdminOnly | `Delete` (78) | `announcementApi.delete` | `app/admin/anuncios/page.tsx` |
| PUT | `/api/announcements/{id:guid}` | AdminOnly | `Update` (60) | `announcementApi.update` | `app/admin/anuncios/page.tsx` |

## Audit

`CardGameStore/Controllers/AuditController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/audit` | AdminOnly | `List` (37) | — | `app/admin/lgpd/page.tsx` |

## Auth

`CardGameStore/Controllers/AuthController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/auth/client-login` | público | `ClientLogin` (331) | `authApi.clientLogin` | `app/entrar/page.tsx`<br>`app/primeiro-acesso/page.tsx`<br>`app/produtos/[id]/page.tsx` |
| POST | `/api/auth/completar-cadastro` | logado | `CompletarCadastroGoogle` (412) | `authApi.completarCadastroGoogle` | `components/CompleteProfileGuard.tsx` |
| POST | `/api/auth/complete-profile` | logado | `CompleteProfile` (432) | `authApi.completeProfile` | `components/CompleteProfileGuard.tsx` |
| POST | `/api/auth/cpf-lookup` | público | `CpfLookup` (299) | `authApi.cpfLookup` | `app/primeiro-acesso/page.tsx` |
| POST | `/api/auth/forgot-password` | público | `ForgotPassword` (463) | `authApi.forgotPassword` | `app/reset-password/page.tsx` |
| POST | `/api/auth/google` | público | `LoginGoogle` (392) | `authApi.google` | `components/GoogleLoginButton.tsx` |
| GET | `/api/auth/google/config` | público | `GoogleConfig` (387) | `authApi.googleConfig` | `components/GoogleLoginButton.tsx` |
| POST | `/api/auth/login` | público | `Login` (145) | `authApi.login` | `app/login/page.tsx` |
| POST | `/api/auth/logout` | logado | `Logout` (509) | `authApi.logout` | `app/cliente/perfil/page.tsx`<br>`app/mesa/[mesa]/page.tsx`<br>`components/admin/Sidebar.tsx` |
| POST | `/api/auth/quick-login` | público | `QuickLogin` (202) | `authApi.quickLogin` | `app/mesa/[mesa]/page.tsx` |
| POST | `/api/auth/refresh` | público | `Refresh` (262) | — | `lib/sessionKeepAlive.ts` |
| POST | `/api/auth/register` | público | `Register` (354) | `authApi.register` | `app/cadastro/page.tsx` |
| POST | `/api/auth/reset-password` | público | `ResetPassword` (483) | `authApi.resetPassword` | `app/reset-password/page.tsx` |
| POST | `/api/auth/setup-account` | público | `SetupAccount` (314) | `authApi.setupAccount` | `app/primeiro-acesso/page.tsx` |
| POST | `/api/auth/test-email` | AdminOnly | `TestEmail` (531) | — | — |

## CatalogoCartas

`CardGameStore/Controllers/CatalogoCartasController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/product/catalogo-cartas/atualizar` | papéis Admin,Operator | `Atualizar` (122) | `catalogoCartasApi.atualizar` | `components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx` |
| GET | `/api/product/catalogo-cartas/cartas` | papéis Admin,Operator | `Cartas` (51) | `catalogoCartasApi.cartas` | `components/admin/CatalogoCartaPicker.tsx` |
| GET | `/api/product/catalogo-cartas/colecoes` | papéis Admin,Operator | `Colecoes` (44) | `catalogoCartasApi.colecoes` | `components/admin/CatalogoCartaPicker.tsx` |
| GET | `/api/product/catalogo-cartas/cotacao` | papéis Admin,Operator | `Cotacao` (101) | `catalogoCartasApi.cotacao` | `lib/cotacaoCartas.ts` |
| PUT | `/api/product/catalogo-cartas/ligacao/{id:guid}` | papéis Admin,Operator | `Ligar` (68) | `catalogoCartasApi.ligar` | `components/admin/ReferenciaEstoque.tsx` |
| PUT | `/api/product/catalogo-cartas/preco/{id:guid}` | papéis Admin,Operator | `TrocarPreco` (80) | `catalogoCartasApi.trocarPreco` | `components/admin/ReferenciaEstoque.tsx` |
| GET | `/api/product/catalogo-cartas/referencia` | papéis Admin,Operator | `Referencia` (91) | `catalogoCartasApi.referencia` | `components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx`<br>`components/admin/ReferenciaEstoque.tsx` |
| GET | `/api/product/catalogo-cartas/regra` | papéis Admin,Operator | `Regra` (111) | `catalogoCartasApi.regra` | `components/admin/CartasDaLoja.tsx` |
| PUT | `/api/product/catalogo-cartas/regra` | AdminOnly | `SalvarRegra` (115) | `catalogoCartasApi.salvarRegra` | `components/admin/CartasDaLoja.tsx` |
| GET | `/api/product/catalogo-cartas/selados` | papéis Admin,Operator | `Selados` (59) | `catalogoCartasApi.selados` | `components/admin/CatalogoCartaPicker.tsx` |
| GET | `/api/product/catalogo-cartas/variacoes` | papéis Admin,Operator | `Variacoes` (108) | `catalogoCartasApi.variacoes` | `components/admin/CartasDaLoja.tsx`<br>`components/admin/ReferenciaEstoque.tsx` |

## Category

`CardGameStore/Controllers/CategoryController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/category` | público | `GetAll` (34) | `categoryApi.list` | `app/admin/categorias/page.tsx`<br>`app/admin/estoque/page.tsx`<br>`app/admin/relatorios/page.tsx`<br>`app/cliente/page.tsx`<br>`app/cliente/reserva/carrinho/page.tsx`<br>`app/page.tsx`<br>`app/produtos/[id]/page.tsx`<br>`app/produtos/page.tsx`<br>`components/admin/ComandaLancamento.tsx`<br>`components/admin/PdvVenda.tsx`<br>`components/loja/MercadoCartasLoja.tsx` |
| POST | `/api/category` | AdminOnly | `Create` (39) | `categoryApi.create` | `app/admin/categorias/page.tsx` |
| DELETE | `/api/category/{id:guid}` | AdminOnly | `Delete` (78) | `categoryApi.delete` | `app/admin/categorias/page.tsx` |
| PUT | `/api/category/{id:guid}` | AdminOnly | `Update` (59) | `categoryApi.update` | `app/admin/categorias/page.tsx` |

## Championship

`CardGameStore/Controllers/ChampionshipController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/championship` | público | `GetAll` (31) | `championshipApi.list` | `app/admin/dashboard/page.tsx`<br>`app/cliente/page.tsx`<br>`app/page.tsx` |
| POST | `/api/championship` | AdminOnly | `Create` (70) | `championshipApi.create` | `app/admin/campeonatos/page.tsx`<br>`components/liga/admin/CriarTorneio.tsx` |
| GET | `/api/championship/admin/all` | AdminOnly | `GetAllAdmin` (38) | `championshipApi.listAll` | `app/admin/campeonatos/page.tsx`<br>`app/admin/liga-mensal/page.tsx`<br>`app/admin/liguinha/[id]/page.tsx`<br>`app/admin/liguinha/page.tsx` |
| GET | `/api/championship/my-participations` | logado | `GetMyParticipations` (53) | `championshipApi.myParticipations` | `app/cliente/page.tsx`<br>`app/cliente/perfil/page.tsx` |
| POST | `/api/championship/participants/{participantId:guid}/cobrar` | OwnerOnly | `CobrarInscricao` (213) | `championshipApi.cobrarInscricao` | `app/admin/campeonatos/page.tsx` |
| PUT | `/api/championship/participants/{participantId:guid}/pagamento` | AdminOnly | `MarcarPagamentoInscricao` (219) | — | — |
| DELETE | `/api/championship/{id:guid}` | AdminOnly | `Delete` (103) | `championshipApi.delete` | `app/admin/campeonatos/page.tsx`<br>`app/campeonato/[id]/page.tsx` |
| GET | `/api/championship/{id:guid}` | público | `GetById` (46) | — | `app/campeonato/[id]/page.tsx` |
| PUT | `/api/championship/{id:guid}` | AdminOnly | `Update` (85) | `championshipApi.update` | `app/admin/campeonatos/page.tsx`<br>`app/admin/liguinha/[id]/page.tsx`<br>`app/campeonato/[id]/page.tsx` |
| POST | `/api/championship/{id:guid}/admin-register` | OwnerOnly | `AdminRegister` (228) | `championshipApi.adminRegister` | `app/admin/campeonatos/page.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| PUT | `/api/championship/{id:guid}/image` | AdminOnly | `SetImage` (157) | — | — |
| POST | `/api/championship/{id:guid}/my-inscription/pix` | logado | `GerarPixInscricao` (203) | — | `app/cliente/page.tsx` |
| POST | `/api/championship/{id:guid}/my-inscription/pix/verificar` | logado | `VerificarPixInscricao` (208) | `championshipApi.verificarPixInscricao` | `app/cliente/page.tsx`<br>`app/page.tsx` |
| GET | `/api/championship/{id:guid}/participants` | AdminOnly | `GetParticipants` (62) | `championshipApi.participants` | `app/admin/campeonatos/page.tsx`<br>`app/admin/liga-mensal/page.tsx`<br>`app/admin/liguinha/[id]/page.tsx` |
| DELETE | `/api/championship/{id:guid}/participants/{participantId:guid}` | AdminOnly | `RemoveParticipant` (236) | `championshipApi.removeParticipant` | `app/admin/campeonatos/page.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| PUT | `/api/championship/{id:guid}/participants/{participantId:guid}/placement` | AdminOnly | `SetPlacement` (144) | `championshipApi.setPlacement` | `app/admin/liga-mensal/page.tsx` |
| PATCH | `/api/championship/{id:guid}/podio` | AdminOnly | `SetPodio` (172) | `championshipApi.setPodio` | `app/admin/campeonatos/page.tsx` |
| GET | `/api/championship/{id:guid}/preinscricoes` | AdminOnly | `GetPreInscricoes` (275) | `championshipApi.getPreInscricoes` | `app/admin/campeonatos/page.tsx`<br>`app/campeonato/[id]/page.tsx` |
| POST | `/api/championship/{id:guid}/preinscricoes` | público | `AddPreInscricao` (257) | — | `app/campeonato/[id]/page.tsx` |
| DELETE | `/api/championship/{id:guid}/preinscricoes/{preInscricaoId:guid}` | AdminOnly | `DeletePreInscricao` (282) | `championshipApi.deletePreInscricao` | `app/admin/campeonatos/page.tsx` |
| POST | `/api/championship/{id:guid}/register` | logado | `Register` (193) | `championshipApi.selfRegister` | `app/page.tsx` |
| PUT | `/api/championship/{id:guid}/status` | AdminOnly | `UpdateStatus` (122) | `championshipApi.setStatus` | `app/admin/campeonatos/page.tsx`<br>`components/liga/admin/CriarTorneio.tsx` |

## Comanda

`CardGameStore/Controllers/ComandaController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/comanda/abrir-na-mesa` | papéis Customer | `AbrirNaMesa` (88) | `comandaApi.abrirNaMesa` | `app/mesa/[mesa]/page.tsx` |
| POST | `/api/comanda/abrir-pela-conta` | papéis Customer | `AbrirPelaConta` (117) | `comandaApi.abrirPelaConta` | `components/cliente/AbrirComandaPelaConta.tsx` |
| POST | `/api/comanda/admin-open` | AdminOnly | `AdminOpenComanda` (67) | `comandaApi.adminOpen` | `app/admin/dashboard/page.tsx` |
| GET | `/api/comanda/dashboard` | AdminOnly | `GetDashboard` (128) | `comandaApi.dashboard` | `app/admin/dashboard/page.tsx`<br>`app/admin/relatorios/page.tsx` |
| GET | `/api/comanda/history` | AdminOnly | `GetHistory` (138) | `comandaApi.history` | `app/admin/dashboard/page.tsx` |
| GET | `/api/comanda/my` | logado | `GetMyComanda` (176) | `comandaApi.myComanda` | `app/cliente/page.tsx`<br>`app/cliente/perfil/page.tsx`<br>`app/liga/jogar/page.tsx`<br>`app/mesa/[mesa]/page.tsx` |
| GET | `/api/comanda/my-history` | logado | `GetMyHistory` (163) | `comandaApi.myHistory` | `app/cliente/perfil/page.tsx` |
| GET | `/api/comanda/my/pix` | logado | `GetMinhaCobrancaPix` (456) | `comandaApi.meuPix` | `app/cliente/page.tsx` |
| POST | `/api/comanda/my/pix/verificar` | logado | `VerificarMinhaCobrancaPix` (469) | `comandaApi.verificarMeuPix` | `app/cliente/page.tsx` |
| GET | `/api/comanda/pela-conta` | papéis Customer | `PelaContaStatus` (107) | `comandaApi.pelaConta` | `components/cliente/AbrirComandaPelaConta.tsx` |
| GET | `/api/comanda/{id:guid}` | AdminOnly | `GetById` (149) | — | — |
| DELETE | `/api/comanda/{id:guid}/apply-points` | logado | `RemovePoints` (341) | `comandaApi.removePoints` | `app/admin/dashboard/page.tsx`<br>`app/cliente/page.tsx` |
| POST | `/api/comanda/{id:guid}/apply-points` | logado | `ApplyPoints` (319) | `comandaApi.applyPoints` | `app/cliente/page.tsx` |
| PUT | `/api/comanda/{id:guid}/cancel` | AdminOnly | `Cancel` (261) | `comandaApi.cancel` | `app/admin/dashboard/page.tsx` |
| PUT | `/api/comanda/{id:guid}/close` | AdminOnly | `Close` (236) | `comandaApi.close` | `app/admin/dashboard/page.tsx` |
| PUT | `/api/comanda/{id:guid}/editar` | AdminOnly | `EditarComanda` (303) | `comandaApi.editar` | `app/admin/dashboard/page.tsx` |
| POST | `/api/comanda/{id:guid}/estornar` | AdminOnly | `Estornar` (276) | `comandaApi.estornar` | `app/admin/dashboard/page.tsx` |
| POST | `/api/comanda/{id:guid}/items` | logado | `AddItem` (187) | `comandaApi.addItem` | `app/cliente/page.tsx`<br>`components/admin/ComandaLancamento.tsx` |
| DELETE | `/api/comanda/{id:guid}/items/{itemId:guid}` | AdminOnly | `RemoveItem` (206) | `comandaApi.removeItem` | `app/admin/dashboard/page.tsx` |
| PATCH | `/api/comanda/{id:guid}/items/{itemId:guid}` | AdminOnly | `UpdateItem` (218) | `comandaApi.updateItem` | `app/admin/dashboard/page.tsx` |
| POST | `/api/comanda/{id:guid}/pix` | AdminOnly | `GerarCobrancaPix` (362) | `comandaApi.gerarPix` | `app/admin/dashboard/page.tsx` |
| GET | `/api/comanda/{id:guid}/pix/{txid}/status` | AdminOnly | `ConsultarCobrancaPix` (445) | `comandaApi.statusPix` | `app/admin/dashboard/page.tsx` |

## ContasReceber

`CardGameStore/Controllers/ContasReceberController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/contas-receber` | AdminOnly | `List` (33) | — | `app/admin/contas-receber/page.tsx` |
| POST | `/api/contas-receber` | AdminOnly | `Create` (112) | — | `app/admin/contas-receber/page.tsx` |
| GET | `/api/contas-receber/integracoes` | AdminOnly | `GetIntegracoes` (175) | — | `app/admin/integracoes/page.tsx` |
| POST | `/api/contas-receber/integracoes/inter/certificado` | AdminOnly | `UploadCertificado` (297) | — | `app/admin/integracoes/page.tsx` |
| GET | `/api/contas-receber/integracoes/inter/status` | AdminOnly | `InterStatus` (279) | — | `app/admin/integracoes/page.tsx` |
| POST | `/api/contas-receber/integracoes/inter/sync` | AdminOnly | `InterSync` (246) | — | `app/admin/integracoes/page.tsx` |
| PUT | `/api/contas-receber/integracoes/{source}` | AdminOnly | `SaveIntegracao` (199) | — | `app/admin/integracoes/page.tsx` |
| POST | `/api/contas-receber/integracoes/{source}/token` | AdminOnly | `SaveToken` (229) | — | — |
| GET | `/api/contas-receber/summary` | AdminOnly | `Summary` (71) | — | `app/admin/contas-receber/page.tsx` |
| DELETE | `/api/contas-receber/{id:guid}` | AdminOnly | `Delete` (164) | — | `app/admin/contas-receber/page.tsx` |
| PUT | `/api/contas-receber/{id:guid}` | AdminOnly | `Update` (136) | — | `app/admin/contas-receber/page.tsx` |

## Crediarios

`CardGameStore/Controllers/CrediariosController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/crediarios` | AdminOnly | `GetAll` (50) | `crediarioApi.list` | `app/admin/crediario/page.tsx`<br>`app/admin/usuarios/page.tsx` |
| POST | `/api/crediarios` | AdminOnly | `CriarManual` (37) | `crediarioApi.criarManual` | `app/admin/crediario/page.tsx` |
| GET | `/api/crediarios/avisos/config` | AdminOnly | `GetAvisoConfig` (117) | `crediarioApi.avisoConfig` | `components/admin/CrediarioAvisos.tsx` |
| PUT | `/api/crediarios/avisos/config` | AdminOnly | `SalvarAvisoConfig` (122) | `crediarioApi.salvarAvisoConfig` | `components/admin/CrediarioAvisos.tsx` |
| GET | `/api/crediarios/historico` | logado | `GetMeuHistorico` (58) | `crediarioApi.meuHistorico` | `app/cliente/perfil/page.tsx` |
| GET | `/api/crediarios/por-cliente` | AdminOnly | `GetPorCliente` (45) | `crediarioApi.porCliente` | `app/admin/crediario/page.tsx` |
| GET | `/api/crediarios/usuario/{userId:guid}` | AdminOnly | `GetByUser` (54) | `crediarioApi.byUser` | `app/admin/dashboard/page.tsx`<br>`components/admin/PdvVenda.tsx` |
| DELETE | `/api/crediarios/{id:guid}` | AdminOnly | `Deletar` (81) | `crediarioApi.deletar` | `app/admin/crediario/page.tsx` |
| PATCH | `/api/crediarios/{id:guid}` | AdminOnly | `Editar` (66) | `crediarioApi.editar` | `app/admin/crediario/page.tsx` |
| POST | `/api/crediarios/{id:guid}/aviso` | AdminOnly | `AvisarAgora` (144) | `crediarioApi.avisarAgora` | `components/admin/CrediarioAvisos.tsx` |
| GET | `/api/crediarios/{id:guid}/aviso/previa` | AdminOnly | `PreviaAviso` (129) | `crediarioApi.previaAviso` | `components/admin/CrediarioAvisos.tsx` |
| POST | `/api/crediarios/{id:guid}/pagamento` | AdminOnly | `RegistrarPagamento` (71) | `crediarioApi.registrarPagamento` | `app/admin/crediario/page.tsx` |
| POST | `/api/crediarios/{id:guid}/pix` | AdminOnly | `GerarCobrancaPix` (92) | `crediarioApi.gerarPix` | `app/admin/crediario/page.tsx` |
| GET | `/api/crediarios/{id:guid}/pix/{txid}/status` | AdminOnly | `ConsultarCobrancaPix` (104) | `crediarioApi.statusPix` | `app/admin/crediario/page.tsx` |

## Deck

`CardGameStore/Controllers/DeckController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/deck` | logado | `GetMyDecks` (42) | `deckApi.list` | `app/cliente/decks/page.tsx`<br>`app/liga/jogar/page.tsx`<br>`app/page.tsx` |
| POST | `/api/deck` | logado | `Create` (93) | `deckApi.create` | `app/cliente/decks/[id]/page.tsx` |
| GET | `/api/deck/user/{userId:guid}` | AdminOnly | `GetByUser` (156) | `deckApi.getByUser` | `app/admin/campeonatos/page.tsx`<br>`app/admin/usuarios/page.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| DELETE | `/api/deck/{id:guid}` | logado | `Delete` (139) | `deckApi.delete` | `app/cliente/decks/page.tsx` |
| GET | `/api/deck/{id:guid}` | logado | `GetById` (75) | `deckApi.get` | `app/cliente/decks/[id]/page.tsx`<br>`components/admin/ConferenciaDecksModal.tsx`<br>`components/admin/DeckViewerModal.tsx` |
| PUT | `/api/deck/{id:guid}` | logado | `Update` (115) | `deckApi.update` | `app/cliente/decks/[id]/page.tsx` |

## Funcionalidades

`CardGameStore/Controllers/FuncionalidadesController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/funcionalidades` | público | `Estado` (40) | `funcionalidadesApi.estado` | `lib/useFuncionalidade.ts` |
| GET | `/api/funcionalidades/painel` | OwnerOnly | `Painel` (46) | `funcionalidadesApi.painel` | `app/admin/funcionalidades/page.tsx` |
| PUT | `/api/funcionalidades/{codigo}` | OwnerOnly | `Definir` (62) | `funcionalidadesApi.definir` | `app/admin/funcionalidades/page.tsx` |

## Lgpd

`CardGameStore/Controllers/LgpdController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/lgpd/consent` | público | `RecordConsent` (209) | `lgpdApi.recordConsent` | `components/CookieBanner.tsx` |
| POST | `/api/lgpd/request` | público | `CreateRequest` (68) | — | `app/lgpd/page.tsx` |
| GET | `/api/lgpd/request/{id}` | público | `GetRequest` (168) | — | `app/lgpd/page.tsx` |
| GET | `/api/lgpd/requests` | AdminOnly | `ListRequests` (253) | `lgpdAdminApi.listRequests` | `app/admin/dashboard/page.tsx`<br>`app/admin/lgpd/page.tsx` |
| GET | `/api/lgpd/requests/{id}/attachment` | AdminOnly | `DownloadAttachment` (413) | — | `app/admin/lgpd/page.tsx` |
| POST | `/api/lgpd/requests/{id}/attachment` | AdminOnly | `UploadAttachment` (368) | — | `app/admin/lgpd/page.tsx` |
| GET | `/api/lgpd/requests/{id}/relatorio` | AdminOnly | `GerarRelatorio` (450) | — | `app/admin/lgpd/documento/[id]/page.tsx` |
| PUT | `/api/lgpd/requests/{id}/respond` | AdminOnly | `RespondRequest` (299) | — | `app/admin/lgpd/page.tsx` |

## LigaMensal

`CardGameStore/Controllers/LigaMensalController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/liga-mensal` | público | `GetRanking` (63) | `ligaMensalApi.ranking` | `app/admin/liga-mensal/page.tsx`<br>`app/admin/liguinha/page.tsx`<br>`app/liga/page.tsx` |
| GET | `/api/liga-mensal/estatisticas` | público | `GetEstatisticas` (54) | `ligaMensalApi.estatisticas` | `app/admin/liguinha/liga/page.tsx`<br>`app/liga/page.tsx` |
| GET | `/api/liga-mensal/manual` | AdminOnly | `GetManualEntries` (76) | `ligaMensalApi.manualList` | `app/admin/liga-mensal/page.tsx` |
| POST | `/api/liga-mensal/manual` | AdminOnly | `CreateManualEntry` (84) | `ligaMensalApi.manualCreate` | `app/admin/liga-mensal/page.tsx` |
| DELETE | `/api/liga-mensal/manual/{id:guid}` | AdminOnly | `DeleteManualEntry` (101) | `ligaMensalApi.manualDelete` | `app/admin/liga-mensal/page.tsx` |
| PUT | `/api/liga-mensal/manual/{id:guid}` | AdminOnly | `UpdateManualEntry` (93) | `ligaMensalApi.manualUpdate` | `app/admin/liga-mensal/page.tsx` |
| GET | `/api/liga-mensal/meses` | público | `GetMesesDisponiveis` (70) | `ligaMensalApi.meses` | `app/admin/liga-mensal/page.tsx`<br>`app/liga/page.tsx`<br>`components/cliente/MinhaLiga.tsx` |
| GET | `/api/liga-mensal/minha` | logado | `GetMinha` (46) | `ligaMensalApi.minha` | `components/cliente/MinhaLiga.tsx` |

## Marketplace

`CardGameStore/Controllers/MarketplaceController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/marketplace` | público | `GetAll` (51) | `marketplaceApi.list` | `app/admin/marketplace/page.tsx`<br>`app/cliente/mercado/page.tsx` |
| POST | `/api/marketplace` | AdminOnly | `Create` (113) | `marketplaceApi.create` | `app/admin/marketplace/page.tsx` |
| GET | `/api/marketplace/mine` | logado | `GetMine` (93) | — | — |
| DELETE | `/api/marketplace/{id:guid}` | logado | `Delete` (176) | `marketplaceApi.remove` | `app/admin/marketplace/page.tsx` |
| PUT | `/api/marketplace/{id:guid}` | logado | `Update` (144) | `marketplaceApi.update` | `app/admin/marketplace/page.tsx` |
| POST | `/api/marketplace/{id:guid}/interest` | logado | `ToggleInterest` (195) | `marketplaceApi.toggleInterest` | `app/cliente/mercado/page.tsx` |
| GET | `/api/marketplace/{id:guid}/interests` | logado | `GetInterests` (245) | `marketplaceApi.interests` | `app/admin/marketplace/page.tsx` |

## Mensageria

`CardGameStore/Controllers/MensageriaController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/admin/mensageria/clients` | AdminOnly | `GetClients` (33) | `mensageriaApi.clients` | `app/admin/mensageria/page.tsx` |
| GET | `/api/admin/mensageria/segments` | AdminOnly | `GetSegments` (47) | `mensageriaApi.segments` | `app/admin/mensageria/page.tsx` |
| POST | `/api/admin/mensageria/send` | AdminOnly | `Send` (63) | `mensageriaApi.send` | `app/admin/mensageria/page.tsx` |

## MinhasCompras

`CardGameStore/Controllers/MinhasComprasController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/minhas-compras` | CustomerOrAdmin | `ListMinhasCompras` (35) | `minhasComprasApi.list` | `app/cliente/perfil/page.tsx` |

## Notifications

`CardGameStore/Controllers/NotificationsController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/notifications` | logado | `List` (36) | `notificationsApi.list` | `components/admin/AvisosDaLoja.tsx`<br>`components/cliente/NotificationBell.tsx` |
| PATCH | `/api/notifications/read-all` | logado | `MarkAllRead` (82) | `notificationsApi.markAllRead` | `components/admin/AvisosDaLoja.tsx`<br>`components/cliente/NotificationBell.tsx` |
| GET | `/api/notifications/unread-count` | logado | `UnreadCount` (56) | `notificationsApi.unreadCount` | `app/admin/dashboard/page.tsx`<br>`components/admin/AvisosDaLoja.tsx`<br>`components/admin/Sidebar.tsx`<br>`components/cliente/NotificationBell.tsx` |
| DELETE | `/api/notifications/{id:guid}` | logado | `Delete` (95) | `notificationsApi.remove` | `components/admin/AvisosDaLoja.tsx`<br>`components/cliente/NotificationBell.tsx` |
| PATCH | `/api/notifications/{id:guid}/read` | logado | `MarkRead` (68) | `notificationsApi.markRead` | `components/admin/AvisosDaLoja.tsx`<br>`components/cliente/NotificationBell.tsx` |

## PagamentoCrediario

`CardGameStore/Controllers/PagamentoCrediarioController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/pagar/crediario/{token}` | público | `Resumo` (42) | `pagarCrediarioApi.resumo` | `app/pagar/[token]/page.tsx` |
| POST | `/api/pagar/crediario/{token}/pix` | público | `GerarPix` (89) | `pagarCrediarioApi.gerarPix` | `app/pagar/[token]/page.tsx` |
| GET | `/api/pagar/crediario/{token}/pix/{txid}` | público | `StatusPix` (124) | `pagarCrediarioApi.statusPix` | `app/pagar/[token]/page.tsx` |

## Perfis

`CardGameStore/Controllers/PerfisController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/perfis` | papéis Admin | `GetAll` (74) | `perfisApi.list` | `app/admin/perfis/page.tsx`<br>`app/admin/usuarios/page.tsx` |
| POST | `/api/perfis` | papéis Admin | `Create` (102) | `perfisApi.create` | `app/admin/perfis/page.tsx` |
| GET | `/api/perfis/permissoes` | papéis Admin | `ListPermissoes` (42) | — | — |
| DELETE | `/api/perfis/{id:guid}` | papéis Admin | `Delete` (163) | `perfisApi.delete` | `app/admin/perfis/page.tsx` |
| GET | `/api/perfis/{id:guid}` | papéis Admin | `GetById` (90) | — | — |
| PUT | `/api/perfis/{id:guid}` | papéis Admin | `Update` (134) | `perfisApi.update` | `app/admin/perfis/page.tsx` |

## PokemonFavorito

`CardGameStore/Controllers/PokemonFavoritoController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| PUT | `/api/user/me/pokemon` | CustomerOrAdmin | `Definir` (26) | `userApi.definirPokemon` | `components/pokemon/EscolherPokemon.tsx` |

## Product

`CardGameStore/Controllers/ProductController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/product` | público | `GetAll` (47) | `productApi.list` | `app/cliente/reserva/carrinho/page.tsx`<br>`app/page.tsx`<br>`app/produtos/[id]/page.tsx`<br>`app/produtos/page.tsx`<br>`app/sitemap.ts` |
| POST | `/api/product` | AdminOnly | `Create` (143) | `productApi.create` | `app/admin/cartas/page.tsx`<br>`app/admin/estoque/page.tsx`<br>`app/sitemap.ts`<br>`components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx` |
| GET | `/api/product/admin` | papéis Admin,Operator | `GetAllAdmin` (69) | `productApi.listAdmin` | `app/admin/dashboard/page.tsx`<br>`app/admin/estoque/page.tsx`<br>`app/admin/relatorios/page.tsx`<br>`app/admin/reservas/page.tsx`<br>`app/admin/venda-avulsa/page.tsx`<br>`components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx`<br>`components/admin/ComandaLancamento.tsx` |
| GET | `/api/product/barcode/{code}` | logado | `GetByBarcode` (124) | `productApi.getByBarcode` | `app/admin/estoque/page.tsx`<br>`components/admin/ComandaLancamento.tsx` |
| GET | `/api/product/cartas` | público | `CartasAvulsas` (102) | `productApi.cartas` | `app/produtos/[id]/page.tsx`<br>`components/loja/MercadoCartasLoja.tsx` |
| GET | `/api/product/low-stock` | AdminOnly | `GetLowStock` (133) | — | — |
| GET | `/api/product/mais-vendidos` | público | `MaisVendidosDaLoja` (82) | `productApi.maisVendidos` | `app/page.tsx` |
| GET | `/api/product/store` | logado | `GetAllStore` (59) | `productApi.listStore` | `app/cliente/page.tsx` |
| DELETE | `/api/product/{id:guid}` | AdminOnly | `Deactivate` (171) | `productApi.deactivate` | `app/admin/estoque/page.tsx`<br>`app/produtos/[id]/layout.tsx`<br>`components/admin/CartasDaLoja.tsx` |
| GET | `/api/product/{id:guid}` | público | `GetById` (113) | `productApi.get` | `app/cliente/reserva/carrinho/page.tsx`<br>`app/produtos/[id]/layout.tsx`<br>`app/produtos/[id]/page.tsx`<br>`components/admin/PdvVenda.tsx` |
| PUT | `/api/product/{id:guid}` | AdminOnly | `Update` (160) | `productApi.update` | `app/admin/estoque/page.tsx`<br>`app/produtos/[id]/layout.tsx`<br>`components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx` |
| PATCH | `/api/product/{id:guid}/stock` | AdminOnly | `AdjustStock` (183) | `productApi.adjustStock` | `app/admin/estoque/page.tsx` |

## ProductVariant

`CardGameStore/Controllers/ProductVariantController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/products/{productId:guid}/variants` | AdminOnly | `GetAll` (20) | `variantApi.list` | `app/admin/estoque/page.tsx`<br>`app/admin/reservas/page.tsx`<br>`app/cliente/page.tsx`<br>`components/admin/VariantPicker.tsx` |
| POST | `/api/products/{productId:guid}/variants` | AdminOnly | `Create` (36) | — | — |
| POST | `/api/products/{productId:guid}/variants/bulk` | AdminOnly | `BulkCreate` (60) | `variantApi.bulk` | `app/admin/estoque/page.tsx` |
| DELETE | `/api/products/{productId:guid}/variants/{variantId:guid}` | AdminOnly | `Delete` (119) | `variantApi.remove` | `app/admin/estoque/page.tsx` |
| PUT | `/api/products/{productId:guid}/variants/{variantId:guid}` | AdminOnly | `Update` (99) | `variantApi.update` | `app/admin/estoque/page.tsx` |

## PublicProfile

`CardGameStore/Controllers/PublicProfileController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/profile/{userId:guid}` | público | `GetPublicProfile` (32) | `publicProfileApi.get` | `app/perfil/[id]/page.tsx` |

## Push

`CardGameStore/Controllers/PushController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| DELETE | `/api/push/subscribe` | logado | `Unsubscribe` (72) | `pushApi.unsubscribe` | `components/cliente/NotificationBell.tsx` |
| POST | `/api/push/subscribe` | logado | `Subscribe` (40) | `pushApi.subscribe` | `components/cliente/NotificationBell.tsx` |
| GET | `/api/push/vapid-public-key` | público | `GetPublicKey` (28) | `pushApi.publicKey` | `components/cliente/NotificationBell.tsx` |

## Relatorios

`CardGameStore/Controllers/RelatoriosController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/relatorios/crediario` | AdminOnly | `Crediario` (205) | `relatorioApi.crediario` | `app/admin/relatorios/page.tsx` |
| GET | `/api/relatorios/vendas` | AdminOnly | `Vendas` (44) | `relatorioApi.vendas` | `app/admin/relatorios/page.tsx` |

## RelatoriosBanco

`CardGameStore/Controllers/RelatoriosBancoController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/relatorios/banco/conferencia-integridade` | OwnerOnly | `ConferenciaIntegridade` (181) | — | — |
| GET | `/api/relatorios/banco/crediario-saldo` | AdminOnly | `CrediarioSaldo` (122) | — | — |
| GET | `/api/relatorios/banco/estoque-baixo` | AdminOnly | `EstoqueBaixo` (89) | — | — |
| GET | `/api/relatorios/banco/estoque-movimentos` | AdminOnly | `EstoqueMovimentos` (139) | — | — |
| GET | `/api/relatorios/banco/fechamento` | AdminOnly | `Fechamento` (103) | — | — |
| POST | `/api/relatorios/banco/manutencao` | OwnerOnly | `Manutencao` (162) | — | — |

## Reservation

`CardGameStore/Controllers/ReservationController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/products/waitlist/pre-venda/pendentes` | AdminOnly | `CountPreVendaPendentes` (32) | `reservationApi.filaPendentesCount` | `app/admin/dashboard/page.tsx` |
| GET | `/api/reservations` | AdminOnly | `GetAll` (78) | `reservationApi.list` | `app/admin/estoque/page.tsx`<br>`app/admin/reservas/page.tsx` |
| POST | `/api/reservations` | logado | `Create` (49) | `reservationApi.create` | `app/cliente/page.tsx` |
| GET | `/api/reservations/abertos/contagem` | AdminOnly | `ContarAbertos` (38) | `reservationApi.abertosCount` | `components/admin/Sidebar.tsx` |
| POST | `/api/reservations/admin-create` | AdminOnly | `AdminCreate` (67) | `reservationApi.adminCreate` | `app/admin/reservas/page.tsx` |
| POST | `/api/reservations/cart` | logado | `CreateCart` (55) | `reservationApi.createCart` | `app/cliente/reserva/carrinho/page.tsx` |
| POST | `/api/reservations/group/{groupId:guid}/homologar` | AdminOnly | `HomologarGrupo` (108) | `reservationApi.homologarGrupo` | `app/admin/reservas/page.tsx` |
| POST | `/api/reservations/group/{groupId:guid}/juntar` | AdminOnly | `JuntarPedidos` (120) | `reservationApi.juntar` | `app/admin/reservas/page.tsx` |
| POST | `/api/reservations/group/{groupId:guid}/pagamento` | AdminOnly | `RegistrarPagamentoGrupo` (114) | `reservationApi.registrarPagamento` | `app/admin/reservas/page.tsx` |
| DELETE | `/api/reservations/group/{groupId:guid}/pix` | AdminOnly | `CancelarPixReserva` (139) | `reservationApi.cancelarPix`<br>`reservationApi.gerarPix` | `app/admin/reservas/page.tsx`<br>`app/cliente/reserva/carrinho/page.tsx`<br>`components/PixReservaModal.tsx` |
| GET | `/api/reservations/group/{groupId:guid}/pix` | logado | `GetPixReserva` (148) | `reservationApi.gerarPix`<br>`reservationApi.getPix` | `app/admin/reservas/page.tsx`<br>`app/cliente/reserva/carrinho/page.tsx`<br>`components/PixReservaModal.tsx` |
| POST | `/api/reservations/group/{groupId:guid}/pix` | logado | `GerarPixReserva` (127) | `reservationApi.gerarPix` | `app/cliente/reserva/carrinho/page.tsx`<br>`components/PixReservaModal.tsx` |
| POST | `/api/reservations/group/{groupId:guid}/pix/verificar` | logado | `VerificarPixReserva` (134) | `reservationApi.verificarPix` | `app/cliente/reserva/carrinho/page.tsx`<br>`components/PixReservaModal.tsx` |
| GET | `/api/reservations/mine` | logado | `GetMine` (44) | `reservationApi.mine` | `app/cliente/page.tsx`<br>`app/cliente/perfil/page.tsx` |
| POST | `/api/reservations/mine/juntar` | logado | `JuntarMeus` (61) | `reservationApi.juntarMeus` | `app/cliente/perfil/page.tsx` |
| DELETE | `/api/reservations/{id:guid}` | logado | `Cancel` (73) | `reservationApi.cancel` | `app/admin/reservas/page.tsx`<br>`app/cliente/page.tsx`<br>`app/cliente/perfil/page.tsx` |
| POST | `/api/reservations/{id:guid}/homologar` | AdminOnly | `Homologar` (102) | — | — |
| PUT | `/api/reservations/{id:guid}/quantity` | AdminOnly | `UpdateQuantity` (96) | `reservationApi.updateQuantity` | `app/admin/reservas/page.tsx` |
| PUT | `/api/reservations/{id:guid}/status` | AdminOnly | `UpdateStatus` (90) | `reservationApi.updateStatus` | `app/admin/estoque/page.tsx`<br>`app/admin/reservas/page.tsx` |

## SiteConfig

`CardGameStore/Controllers/SiteConfigController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/site-config` | público | `Get` (28) | `siteConfigApi.get` | `app/admin/estoque/page.tsx`<br>`app/admin/site/page.tsx`<br>`app/cliente/reserva/carrinho/page.tsx`<br>`app/layout.tsx`<br>`app/liga/page.tsx`<br>`app/page.tsx`<br>`app/produtos/[id]/page.tsx`<br>`app/produtos/page.tsx`<br>`lib/useSiteConfig.ts` |
| PUT | `/api/site-config` | AdminOnly | `Save` (36) | `siteConfigApi.save` | `app/admin/site/page.tsx`<br>`app/layout.tsx` |
| GET | `/api/site-config/trava-local` | AdminOnly | `LerTravaLocal` (118) | `siteConfigApi.travaLocal` | `components/admin/TravaLocalComanda.tsx` |
| PUT | `/api/site-config/trava-local` | AdminOnly | `SalvarTravaLocal` (123) | `siteConfigApi.salvarTravaLocal` | `components/admin/TravaLocalComanda.tsx` |

## Tcg

`CardGameStore/Controllers/TcgController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/tcg/brl-rate` | público | `GetBrlRate` (129) | `tcgApi.brlRate` | `app/admin/cartas/page.tsx`<br>`app/cliente/decks/[id]/page.tsx` |
| GET | `/api/tcg/cards/{tcgCardId}` | logado | `GetCard` (120) | `tcgApi.getCard` | `app/admin/cartas/page.tsx` |
| DELETE | `/api/tcg/cards/{tcgCardId}/cache` | AdminOnly | `InvalidateCache` (166) | — | — |
| POST | `/api/tcg/cards/{tcgCardId}/refresh` | AdminOnly | `RefreshCache` (157) | — | — |
| POST | `/api/tcg/purge-cache` | AdminOnly | `PurgeCache` (175) | — | — |
| GET | `/api/tcg/search` | logado | `Search` (45) | `tcgApi.searchAdvanced`<br>`tcgApi.searchByCode` | `app/admin/cartas/page.tsx`<br>`app/cliente/decks/[id]/page.tsx` |
| GET | `/api/tcg/sets` | logado | `GetSets` (148) | `tcgApi.sets` | `app/admin/cartas/page.tsx`<br>`app/cliente/decks/[id]/page.tsx` |
| POST | `/api/tcg/sync` | AdminOnly | `SyncSet` (188) | — | — |

## Timer

`CardGameStore/Controllers/TimerController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/timers` | papéis Admin,Operator | `List` (24) | `timerApi.list` | `contexts/TimerContext.tsx` |
| POST | `/api/timers` | papéis Admin,Operator | `Create` (36) | `timerApi.create` | `contexts/TimerContext.tsx` |
| DELETE | `/api/timers/{id:guid}` | papéis Admin,Operator | `Delete` (150) | `timerApi.remove` | `contexts/TimerContext.tsx` |
| PUT | `/api/timers/{id:guid}` | papéis Admin,Operator | `Update` (86) | `timerApi.update` | `contexts/TimerContext.tsx` |

## Torneio

`CardGameStore/Controllers/TorneioController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/torneios/ativos` | logado | `Ativos` (154) | `torneioApi.ativos` | `app/liga/jogar/page.tsx` |
| POST | `/api/torneios/entrar` | logado | `Entrar` (137) | `torneioApi.entrar` | `app/liga/jogar/page.tsx` |
| POST | `/api/torneios/etapa-externa` | AdminOnly | `LancarEtapaExterna` (128) | `torneioApi.lancarEtapaExterna` | `components/liga/admin/LancarEtapa.tsx` |
| POST | `/api/torneios/etapa-externa/simular` | AdminOnly | `SimularEtapaExterna` (122) | `torneioApi.simularEtapaExterna` | `components/liga/admin/LancarEtapa.tsx` |
| GET | `/api/torneios/{id:guid}` | público | `Publico` (207) | `torneioApi.publico` | `app/liga/torneio/[id]/page.tsx` |
| POST | `/api/torneios/{id:guid}/check-in` | logado | `CheckInProprio` (146) | `torneioApi.checkInProprio` | `app/liga/jogar/page.tsx` |
| POST | `/api/torneios/{id:guid}/codigo` | AdminOnly | `NovoCodigo` (49) | `torneioApi.novoCodigo` | `components/liga/PainelTorneio.tsx` |
| POST | `/api/torneios/{id:guid}/desistir` | logado | `Desistir` (188) | `torneioApi.desistir` | `app/liga/jogar/page.tsx` |
| POST | `/api/torneios/{id:guid}/encerrar` | AdminOnly | `Encerrar` (115) | `torneioApi.encerrar` | `components/liga/PainelTorneio.tsx` |
| PUT | `/api/torneios/{id:guid}/meu-deck` | logado | `MeuDeck` (171) | `torneioApi.meuDeck` | `app/liga/jogar/page.tsx` |
| GET | `/api/torneios/{id:guid}/minha-mesa` | logado | `MinhaMesa` (158) | `torneioApi.minhaMesa` | `app/liga/jogar/page.tsx` |
| GET | `/api/torneios/{id:guid}/painel` | AdminOnly | `Painel` (36) | `torneioApi.painel` | `app/admin/liguinha/[id]/page.tsx`<br>`components/liga/PainelTorneio.tsx` |
| PUT | `/api/torneios/{id:guid}/participantes/{participantId:guid}/check-in` | AdminOnly | `CheckIn` (54) | `torneioApi.checkIn` | `components/liga/PainelTorneio.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| DELETE | `/api/torneios/{id:guid}/participantes/{participantId:guid}/desistencia` | AdminOnly | `DesfazerDesistencia` (106) | `torneioApi.desfazerDesistencia` | `components/liga/PainelTorneio.tsx` |
| POST | `/api/torneios/{id:guid}/participantes/{participantId:guid}/desistencia` | AdminOnly | `Desistencia` (97) | `torneioApi.desistencia` | `components/liga/PainelTorneio.tsx` |
| PUT | `/api/torneios/{id:guid}/partidas/{partidaId:guid}` | AdminOnly | `Resolver` (80) | `torneioApi.resolver` | `components/liga/PainelTorneio.tsx` |
| PUT | `/api/torneios/{id:guid}/partidas/{partidaId:guid}/pronto` | AdminOnly | `MesaPronta` (89) | `torneioApi.mesaPronta` | `components/liga/PainelTorneio.tsx` |
| POST | `/api/torneios/{id:guid}/partidas/{partidaId:guid}/resultado` | logado | `LancarResultado` (162) | `torneioApi.lancar` | `app/liga/jogar/page.tsx` |
| POST | `/api/torneios/{id:guid}/preparar` | AdminOnly | `Preparar` (41) | `torneioApi.preparar` | `components/liga/PainelTorneio.tsx`<br>`components/liga/admin/CriarTorneio.tsx` |
| POST | `/api/torneios/{id:guid}/pronto` | logado | `Pronto` (180) | `torneioApi.pronto` | `app/liga/jogar/page.tsx` |
| POST | `/api/torneios/{id:guid}/rodadas` | AdminOnly | `GerarRodada` (72) | `torneioApi.gerarRodada` | `components/liga/PainelTorneio.tsx` |
| POST | `/api/torneios/{id:guid}/rodadas/atual/comecar` | AdminOnly | `ComecarRodada` (63) | `torneioApi.comecarRodada` | `components/liga/PainelTorneio.tsx` |
| GET | `/api/torneios/{id:guid}/rodadas/{numero:int}` | público | `Rodada` (211) | `torneioApi.rodada` | `components/liga/admin/HistoricoRodadas.tsx` |
| POST | `/api/torneios/{id:guid}/voltar` | logado | `Voltar` (197) | `torneioApi.voltar` | `app/liga/jogar/page.tsx` |

## Upload

`CardGameStore/Controllers/UploadController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/upload/image` | AdminOnly | `UploadImage` (57) | `uploadApi.image` | `app/admin/campeonatos/page.tsx`<br>`app/admin/site/page.tsx`<br>`components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx`<br>`components/admin/ImageUpload.tsx` |
| POST | `/api/upload/marketplace-image` | logado | `UploadMarketplaceImage` (70) | `marketplaceApi.uploadImage` | `app/admin/marketplace/page.tsx` |
| POST | `/api/upload/profile-image` | logado | `UploadProfileImage` (80) | `authApi.uploadProfileImage` | `app/cliente/perfil/page.tsx` |

## User

`CardGameStore/Controllers/UserController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/user` | AdminOnly | `GetAll` (52) | `userApi.list` | `app/admin/campeonatos/page.tsx`<br>`app/admin/crediario/page.tsx`<br>`app/admin/dashboard/page.tsx`<br>`app/admin/reservas/page.tsx`<br>`app/admin/usuarios/page.tsx`<br>`components/admin/PdvVenda.tsx`<br>`components/liga/admin/EscolherCliente.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| POST | `/api/user` | AdminOnly | `AdminCreate` (63) | `userApi.adminCreate` | `app/admin/reservas/page.tsx`<br>`app/admin/usuarios/page.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| DELETE | `/api/user/me` | CustomerOrAdmin | `DeleteMe` (135) | `userApi.deleteMe` | — |
| GET | `/api/user/me` | logado | `GetMe` (90) | `userApi.me` | `app/cliente/decks/[id]/page.tsx`<br>`app/cliente/page.tsx`<br>`app/cliente/perfil/page.tsx`<br>`app/produtos/[id]/page.tsx`<br>`components/CompleteProfileGuard.tsx` |
| PUT | `/api/user/me` | CustomerOrAdmin | `UpdateMe` (105) | `userApi.updateMe` | `app/cliente/perfil/page.tsx` |
| GET | `/api/user/me/pontos` | logado | `MeusPontos` (172) | `userApi.extratoPontos` | `components/cliente/ExtratoPontos.tsx` |
| GET | `/api/user/me/preferences` | logado | `GetPreferences` (435) | `userApi.getPreferences` | `contexts/PreferencesContext.tsx` |
| PUT | `/api/user/me/preferences` | logado | `UpdatePreferences` (451) | `userApi.updatePreferences` | `contexts/PreferencesContext.tsx` |
| DELETE | `/api/user/{id:guid}` | AdminOnly | `DeleteUser` (519) | `userApi.adminDelete` | `app/admin/usuarios/page.tsx` |
| GET | `/api/user/{id:guid}` | AdminOnly | `GetById` (159) | `userApi.getById` | `components/admin/PdvVenda.tsx` |
| PUT | `/api/user/{id:guid}` | AdminOnly | `AdminUpdateUser` (235) | `userApi.adminUpdate` | `app/admin/usuarios/page.tsx` |
| POST | `/api/user/{id:guid}/balance` | AdminOnly | `AdjustBalance` (212) | `userApi.adjustBalance` | `app/admin/usuarios/page.tsx` |
| GET | `/api/user/{id:guid}/historico` | AdminOnly | `GetHistorico` (288) | `userApi.historico` | `app/admin/usuarios/page.tsx` |
| PUT | `/api/user/{id:guid}/perfil` | AdminOnly | `AtualizarPerfil` (472) | `userApi.adminUpdatePerfil` | `app/admin/usuarios/page.tsx` |
| POST | `/api/user/{id:guid}/points` | AdminOnly | `AddPoints` (186) | `userApi.addPoints` | `app/admin/usuarios/page.tsx` |
| GET | `/api/user/{id:guid}/pontos` | AdminOnly | `ExtratoPontos` (177) | `userApi.extratoPontos` | `components/cliente/ExtratoPontos.tsx` |
| PUT | `/api/user/{id:guid}/reset-password` | AdminOnly | `AdminResetPassword` (262) | `userApi.adminResetPassword` | `app/admin/usuarios/page.tsx` |

## VendaAvulsa

`CardGameStore/Controllers/VendaAvulsaController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| POST | `/api/venda-avulsa` | AdminOnly | `Register` (88) | `vendaAvulsaApi.register` | `components/admin/PdvVenda.tsx` |
| POST | `/api/venda-avulsa/backfill-costs` | AdminOnly | `BackfillCosts` (198) | `vendaAvulsaApi.backfillCosts` | `app/admin/financeiro/page.tsx` |
| GET | `/api/venda-avulsa/by-date` | AdminOnly | `GetByDate` (127) | `vendaAvulsaApi.byDate` | `app/admin/venda-avulsa/page.tsx` |
| POST | `/api/venda-avulsa/pix` | AdminOnly | `GerarPix` (47) | `vendaAvulsaApi.gerarPix` | `components/admin/PdvVenda.tsx` |
| POST | `/api/venda-avulsa/pix/{txid}/cancelar` | AdminOnly | `CancelarPix` (66) | `vendaAvulsaApi.cancelarPix` | `components/admin/PdvVenda.tsx` |
| GET | `/api/venda-avulsa/pix/{txid}/status` | AdminOnly | `StatusPix` (60) | `vendaAvulsaApi.statusPix` | `components/admin/PdvVenda.tsx` |
| GET | `/api/venda-avulsa/recent` | AdminOnly | `GetRecent` (115) | — | — |
| POST | `/api/venda-avulsa/{id}/estornar` | AdminOnly | `Estornar` (170) | `vendaAvulsaApi.estornar` | `app/admin/venda-avulsa/page.tsx` |
| PATCH | `/api/venda-avulsa/{id}/pagamento` | AdminOnly | `EditarPagamento` (149) | `vendaAvulsaApi.editarPagamento` | `app/admin/venda-avulsa/page.tsx` |

## Vigia

`CardGameStore/Controllers/VigiaController.cs`

| Método | Rota | Quem | Ação (linha) | Função no front | Telas |
|---|---|---|---|---|---|
| GET | `/api/admin/vigia/alertas` | AdminOnly | `Alertas` (22) | `vigiaApi.alertas` | `app/admin/alertas/page.tsx` |
| POST | `/api/admin/vigia/alertas/{id:guid}/resolver` | AdminOnly | `Resolver` (38) | `vigiaApi.resolver` | `app/admin/alertas/page.tsx` |
| GET | `/api/admin/vigia/resumo` | AdminOnly | `Resumo` (28) | `vigiaApi.resumo` | `app/admin/alertas/page.tsx` |
| POST | `/api/admin/vigia/rodar` | AdminOnly | `Rodar` (48) | `vigiaApi.rodar` | `app/admin/alertas/page.tsx` |
| POST | `/api/vigia/erro-tela` | público | `ErroTela` (60) | — | `lib/reportarErro.ts` |
