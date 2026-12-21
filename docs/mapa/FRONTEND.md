# Mapa — Frontend

> Gerado por `python scripts/gerar-mapa.py` — não edite à mão, rode o script de novo.

## Páginas (URL → arquivo)

| URL | Arquivo | Componentes usados |
|---|---|---|
| `/admin/alertas` | `app/admin/alertas/page.tsx` | `ui/Badge`, `ui/PageHeader` |
| `/admin/anuncios` | `app/admin/anuncios/page.tsx` | `admin/ImageUpload`, `ui/PageHeader` |
| `/admin/campeonatos/[id]/torneio` | `app/admin/campeonatos/[id]/torneio/page.tsx` | `liga/PainelTorneio` |
| `/admin/campeonatos` | `app/admin/campeonatos/page.tsx` | `admin/ConferenciaDecksModal`, `admin/DeckViewerModal`, `liga/admin/EscolherModalidade`, `ui/Badge` |
| `/admin/cartas` | `app/admin/cartas/page.tsx` | — |
| `/admin/categorias` | `app/admin/categorias/page.tsx` | `ui/Badge`, `ui/Table` |
| `/admin/changelog` | `app/admin/changelog/page.tsx` | `ui/PageHeader` |
| `/admin/clientes/analises` | `app/admin/clientes/analises/page.tsx` | `admin/TopClientes` |
| `/admin/configuracoes` | `app/admin/configuracoes/page.tsx` | `admin/TravaLocalComanda`, `ui/PageHeader`, `ui/Switch` |
| `/admin/contas-receber` | `app/admin/contas-receber/page.tsx` | `ui/Badge`, `ui/PageHeader` |
| `/admin/crediario` | `app/admin/crediario/page.tsx` | `admin/CobrancaPixModal`, `admin/CrediarioAvisos`, `ui/Badge`, `ui/PageHeader` |
| `/admin/dashboard` | `app/admin/dashboard/page.tsx` | `PagamentoIcone`, `admin/CobrancaPixModal`, `admin/ComandaFechamento`, `admin/ComandaLancamento`, `admin/ConferenciaButton`, `admin/EscolherContaCrediarioModal`, `admin/PercentPicker`, `admin/TopClientes` |
| `/admin/estoque` | `app/admin/estoque/page.tsx` | `CameraScanner`, `admin/ImageUpload`, `admin/ReferenciaEstoque`, `ui/Badge`, `ui/Switch`, `ui/Table` |
| `/admin/financeiro` | `app/admin/financeiro/page.tsx` | — |
| `/admin/funcionalidades` | `app/admin/funcionalidades/page.tsx` | `ui/Badge`, `ui/PageHeader`, `ui/Switch` |
| `/admin/integracoes` | `app/admin/integracoes/page.tsx` | `ui/Badge`, `ui/PageHeader` |
| `/admin/lgpd/documento/[id]` | `app/admin/lgpd/documento/[id]/page.tsx` | — |
| `/admin/lgpd` | `app/admin/lgpd/page.tsx` | `ui/Badge`, `ui/PageHeader`, `ui/Table` |
| `/admin/liga-mensal` | `app/admin/liga-mensal/page.tsx` | `liga/admin/nomes`, `ui/PageHeader` |
| `/admin/liguinha/[id]` | `app/admin/liguinha/[id]/page.tsx` | `liga/PainelTorneio`, `liga/SpriteDeck`, `liga/TabelaTorneio`, `liga/admin/EscolherEntrada`, `liga/admin/HistoricoRodadas`, `liga/admin/Janela`, `liga/admin/JogadoresTorneio`, `liga/admin/nomes`, `ui/Badge` |
| `/admin/liguinha/liga` | `app/admin/liguinha/liga/page.tsx` | `liga/SpriteDeck`, `liga/admin/nomes`, `ui/PageHeader` |
| `/admin/liguinha` | `app/admin/liguinha/page.tsx` | `liga/admin/CriarTorneio`, `liga/admin/EscolherEntrada`, `liga/admin/LancarEtapa`, `liga/admin/nomes`, `ui/Badge`, `ui/PageHeader` |
| `/admin/manual` | `app/admin/manual/page.tsx` | — |
| `/admin/marketplace/cadastro` | `app/admin/marketplace/cadastro/page.tsx` | `admin/CadastroCarta` |
| `/admin/marketplace/nova` | `app/admin/marketplace/nova/page.tsx` | `admin/CadastroCarta` |
| `/admin/marketplace` | `app/admin/marketplace/page.tsx` | `admin/CartasDaLoja`, `ui/PageHeader`, `ui/Table` |
| `/admin/mensageria` | `app/admin/mensageria/page.tsx` | `ui/PageHeader` |
| `/admin/perfis` | `app/admin/perfis/page.tsx` | `ui/PageHeader` |
| `/admin/qrcodes` | `app/admin/qrcodes/page.tsx` | — |
| `/admin/relatorios` | `app/admin/relatorios/page.tsx` | `ui/PageHeader` |
| `/admin/reservas` | `app/admin/reservas/page.tsx` | `PixReservaModal`, `admin/PercentPicker`, `ui/PageHeader` |
| `/admin/site` | `app/admin/site/page.tsx` | `ui/PageHeader` |
| `/admin/sobre` | `app/admin/sobre/page.tsx` | `ui/PageHeader` |
| `/admin/timer` | `app/admin/timer/page.tsx` | `ui/Switch` |
| `/admin/usuarios` | `app/admin/usuarios/page.tsx` | `admin/DeckViewerModal`, `cliente/ExtratoPontos`, `ui/Badge` |
| `/admin/venda-avulsa` | `app/admin/venda-avulsa/page.tsx` | `PagamentoIcone`, `admin/PdvVenda`, `ui/PageHeader` |
| `/cadastro` | `app/cadastro/page.tsx` | `auth/Moldura` |
| `/campeonato/[id]` | `app/campeonato/[id]/page.tsx` | — |
| `/campeonato/jogar` | `app/campeonato/jogar/page.tsx` | — |
| `/campeonato/torneio/[id]` | `app/campeonato/torneio/[id]/page.tsx` | — |
| `/cliente/configuracoes` | `app/cliente/configuracoes/page.tsx` | `cliente/CabecalhoCliente` |
| `/cliente/decks/[id]` | `app/cliente/decks/[id]/page.tsx` | — |
| `/cliente/decks` | `app/cliente/decks/page.tsx` | `cliente/CabecalhoCliente` |
| `/cliente/mercado` | `app/cliente/mercado/page.tsx` | `cliente/CabecalhoCliente`, `loja/MercadoCartasLoja` |
| `/cliente` | `app/cliente/page.tsx` | `cliente/AbrirComandaPelaConta`, `cliente/AvatarCliente`, `cliente/NotificationBell` |
| `/cliente/perfil` | `app/cliente/perfil/page.tsx` | `PixReservaModal`, `cliente/AbrirComandaPelaConta`, `cliente/ContaCrediarioCliente`, `cliente/ExtratoPontos`, `cliente/MinhaLiga`, `pokemon/EscolherPokemon`, `pokemon/ParceiroDaConta` |
| `/cliente/reserva/carrinho` | `app/cliente/reserva/carrinho/page.tsx` | `loja/MenuLoja` |
| `/entrar` | `app/entrar/page.tsx` | `GoogleLoginButton`, `auth/Moldura` |
| `/lgpd` | `app/lgpd/page.tsx` | `ThemeToggle` |
| `/liga/jogar` | `app/liga/jogar/page.tsx` | `liga/AnimacaoResultado`, `liga/AvatarJogador`, `liga/Relogio`, `liga/SpriteDeck`, `liga/TabelaTorneio` |
| `/liga` | `app/liga/page.tsx` | `liga/AvatarJogador`, `liga/SpriteDeck`, `liga/admin/nomes` |
| `/liga/torneio/[id]` | `app/liga/torneio/[id]/page.tsx` | `liga/TelaoNovo` |
| `/login` | `app/login/page.tsx` | `auth/Moldura` |
| `/mesa/[mesa]` | `app/mesa/[mesa]/page.tsx` | `GoogleLoginButton` |
| `/pagar/[token]` | `app/pagar/[token]/page.tsx` | — |
| `/` | `app/page.tsx` | `loja/AvisoSacola`, `loja/CartaoProduto`, `loja/MenuLoja` |
| `/perfil/[id]` | `app/perfil/[id]/page.tsx` | `pokemon/ParceiroDaConta` |
| `/primeiro-acesso` | `app/primeiro-acesso/page.tsx` | `auth/Moldura` |
| `/privacidade` | `app/privacidade/page.tsx` | `LegalActions`, `ThemeToggle` |
| `/produtos/[id]` | `app/produtos/[id]/page.tsx` | `cliente/AvatarCliente`, `loja/CartaoProduto`, `loja/MenuLoja` |
| `/produtos` | `app/produtos/page.tsx` | `loja/AvisoSacola`, `loja/CartaoProduto`, `loja/MenuLoja` |
| `/reset-password` | `app/reset-password/page.tsx` | `auth/Moldura` |
| `/termos` | `app/termos/page.tsx` | `LegalActions`, `ThemeToggle` |

## Componentes (onde cada um é usado)

Mudou um componente? Confira as telas da última coluna.

| Componente | Exporta | Usado em |
|---|---|---|
| `AvisoAlarme` | `AvisoAlarme` | `app/admin/layout.tsx` |
| `CameraScanner` | `CameraScanner` | `app/admin/estoque/page.tsx`<br>`components/admin/ComandaLancamento.tsx`<br>`components/admin/PdvProdutos.tsx` |
| `ClientProviders` | `ClientProviders` | `app/layout.tsx` |
| `CompleteProfileGuard` | `CompleteProfileGuard` | `app/cliente/layout.tsx` |
| `CookieBanner` | `CookieBanner` | `app/layout.tsx` |
| `CookieSettingsButton` | `CookieSettingsButton` | `components/Footer.tsx` |
| `Footer` | `Footer` | `app/layout.tsx` |
| `GoogleLoginButton` | `GoogleLoginButton` | `app/entrar/page.tsx`<br>`app/mesa/[mesa]/page.tsx` |
| `LegalActions` | `LegalActions` | `app/privacidade/page.tsx`<br>`app/termos/page.tsx` |
| `PWAInstallButton` | `PWAInstallButton` | `app/layout.tsx` |
| `PagamentoIcone` | `PagamentoIcone` | `app/admin/dashboard/page.tsx`<br>`app/admin/venda-avulsa/page.tsx`<br>`components/admin/ComandaFechamento.tsx`<br>`components/admin/PdvVenda.tsx` |
| `PixReservaModal` | `PixReservaModal` | `app/admin/reservas/page.tsx`<br>`app/cliente/perfil/page.tsx` |
| `RelatorDeErros` | `RelatorDeErros` | `components/ClientProviders.tsx` |
| `ThemeToggle` | `ThemeToggle` | `app/lgpd/page.tsx`<br>`app/privacidade/page.tsx`<br>`app/termos/page.tsx`<br>`components/admin/Sidebar.tsx` |
| `TimerWidget` | `TimerWidget` | `app/admin/layout.tsx` |
| `VLibrasController` | `abrirVLibras`, `VLibrasController` | `app/layout.tsx`<br>`components/loja/MenuLoja.tsx` |
| `admin/AiChatWidget` | `AiChatWidget` | `app/admin/layout.tsx` |
| `admin/AvisosDaLoja` | `tipoDoAviso`, `AvisosDaLoja` | `components/admin/Sidebar.tsx` |
| `admin/CadastroCarta` | `enderecoCadastro`, `EscolherCartaTela`, `CadastroCartaTela` | `app/admin/marketplace/cadastro/page.tsx`<br>`app/admin/marketplace/nova/page.tsx` |
| `admin/CartasDaLoja` | `CartasDaLoja` | `app/admin/marketplace/page.tsx` |
| `admin/CatalogoCartaPicker` | `CatalogoCartaPicker` | `components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx`<br>`components/admin/ReferenciaEstoque.tsx` |
| `admin/CobrancaPixModal` | `CobrancaPixModal` | `app/admin/crediario/page.tsx`<br>`app/admin/dashboard/page.tsx`<br>`components/admin/PdvVenda.tsx` |
| `admin/ComandaFechamento` | `ComandaFechamento` | `app/admin/dashboard/page.tsx` |
| `admin/ComandaLancamento` | `ComandaLancamento` | `app/admin/dashboard/page.tsx` |
| `admin/ComandaResumo` | `ComandaResumo` | **nenhum lugar** |
| `admin/ConferenciaButton` | `ConferenciaButton` | `app/admin/dashboard/page.tsx`<br>`components/admin/PdvVenda.tsx` |
| `admin/ConferenciaDecksModal` | `ConferenciaDecksModal` | `app/admin/campeonatos/page.tsx` |
| `admin/CrediarioAvisos` | `AvisosAutomaticosButton`, `AvisarModal`, `UltimoAviso` | `app/admin/crediario/page.tsx` |
| `admin/DeckViewerModal` | `DeckViewerModal` | `app/admin/campeonatos/page.tsx`<br>`app/admin/usuarios/page.tsx` |
| `admin/EscolherContaCrediarioModal` | `EscolherContaCrediarioModal` | `app/admin/dashboard/page.tsx`<br>`components/admin/PdvVenda.tsx` |
| `admin/ImageUpload` | `ImageUpload` | `app/admin/anuncios/page.tsx`<br>`app/admin/estoque/page.tsx` |
| `admin/KeyboardShortcutsOverlay` | `KeyboardShortcutsOverlay` | `app/admin/layout.tsx`<br>`components/admin/Sidebar.tsx` |
| `admin/PdvProdutos` | `precoProdutoPdv`, `CabecalhoPdv`, `categoriasDoCatalogo`, `FotoProdutoPdv`, `AbasPdv`, `CatalogoPdv`, `PdvProdutos` | `components/admin/CadastroCarta.tsx` |
| `admin/PdvVenda` | `PdvVenda` | `app/admin/venda-avulsa/page.tsx` |
| `admin/PercentPicker` | `PercentPicker` | `app/admin/dashboard/page.tsx`<br>`app/admin/reservas/page.tsx`<br>`components/PixReservaModal.tsx`<br>`components/admin/ComandaFechamento.tsx`<br>`components/admin/PdvVenda.tsx` |
| `admin/ReferenciaEstoque` | `ReferenciaEstoque` | `app/admin/estoque/page.tsx` |
| `admin/Sidebar` | `Sidebar` | `app/admin/layout.tsx` |
| `admin/TopClientes` | `toDateInput`, `getRangeClientes`, `useTopClientes`, `TopClientesFilterBar`, `TopClientesList` | `app/admin/clientes/analises/page.tsx`<br>`app/admin/dashboard/page.tsx` |
| `admin/TravaLocalComanda` | `TravaLocalComanda` | `app/admin/configuracoes/page.tsx` |
| `admin/VariantPicker` | `VariantPicker` | `components/admin/PdvVenda.tsx` |
| `auth/Moldura` | `useMarca`, `MolduraEntrada`, `TituloEntrada`, `AbasEntrada`, `CampoEntrada`, `BotaoEntrada`, `LinhaEntrada`, `LinkEntrada` | `app/cadastro/page.tsx`<br>`app/entrar/page.tsx`<br>`app/login/page.tsx`<br>`app/primeiro-acesso/page.tsx`<br>`app/reset-password/page.tsx` |
| `cliente/AbrirComandaPelaConta` | `useComandaPelaConta`, `BotaoAbrirComanda` | `app/cliente/page.tsx`<br>`app/cliente/perfil/page.tsx` |
| `cliente/AvatarCliente` | `AvatarCliente` | `app/cliente/page.tsx`<br>`app/produtos/[id]/page.tsx` |
| `cliente/CabecalhoCliente` | `CabecalhoCliente` | `app/cliente/configuracoes/page.tsx`<br>`app/cliente/decks/page.tsx`<br>`app/cliente/mercado/page.tsx`<br>`components/loja/MercadoCartasLoja.tsx` |
| `cliente/ContaCrediarioCliente` | `ContaCrediarioCliente` | `app/cliente/perfil/page.tsx` |
| `cliente/ExtratoPontos` | `ExtratoPontos` | `app/admin/usuarios/page.tsx`<br>`app/cliente/perfil/page.tsx` |
| `cliente/MinhaLiga` | `MinhaLiga` | `app/cliente/perfil/page.tsx` |
| `cliente/NotificationBell` | `NotificationBell` | `app/cliente/page.tsx` |
| `liga/AnimacaoResultado` | `AnimacaoResultado` | `app/liga/jogar/page.tsx` |
| `liga/AvatarJogador` | `AvatarJogador` | `app/liga/jogar/page.tsx`<br>`app/liga/page.tsx`<br>`components/liga/AnimacaoResultado.tsx`<br>`components/liga/TelaoNovo.tsx`<br>`components/liga/admin/HistoricoRodadas.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| `liga/PainelTorneio` | `PainelTorneio` | `app/admin/campeonatos/[id]/torneio/page.tsx`<br>`app/admin/liguinha/[id]/page.tsx` |
| `liga/Relogio` | `Relogio` | `app/liga/jogar/page.tsx`<br>`components/liga/PainelTorneio.tsx` |
| `liga/SpriteDeck` | `SpriteDeck` | `app/admin/liguinha/[id]/page.tsx`<br>`app/admin/liguinha/liga/page.tsx`<br>`app/liga/jogar/page.tsx`<br>`app/liga/page.tsx`<br>`components/cliente/MinhaLiga.tsx`<br>`components/liga/AvatarJogador.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx` |
| `liga/TabelaTorneio` | `TabelaTorneio` | `app/admin/liguinha/[id]/page.tsx`<br>`app/liga/jogar/page.tsx`<br>`components/liga/PainelTorneio.tsx` |
| `liga/TelaoNovo` | `TelaoNovo` | `app/liga/torneio/[id]/page.tsx` |
| `liga/admin/CriarTorneio` | `CriarTorneio` | `app/admin/liguinha/page.tsx` |
| `liga/admin/EscolherCliente` | `finalWhats`, `EscolherCliente` | **nenhum lugar** |
| `liga/admin/EscolherEntrada` | `EscolherEntrada`, `precosRecentes` | `app/admin/liguinha/[id]/page.tsx`<br>`app/admin/liguinha/page.tsx` |
| `liga/admin/EscolherModalidade` | `EscolherModalidade` | `app/admin/campeonatos/page.tsx` |
| `liga/admin/HistoricoRodadas` | `HistoricoRodadas` | `app/admin/liguinha/[id]/page.tsx` |
| `liga/admin/Janela` | `Janela` | `app/admin/liguinha/[id]/page.tsx` |
| `liga/admin/JogadoresTorneio` | `JogadoresTorneio` | `app/admin/liguinha/[id]/page.tsx` |
| `liga/admin/LancarEtapa` | `LancarEtapa` | `app/admin/liguinha/page.tsx` |
| `loja/AvisoSacola` | `usePorNaSacola`, `AvisoSacola` | `app/page.tsx`<br>`app/produtos/page.tsx`<br>`components/loja/MercadoCartasLoja.tsx` |
| `loja/BandeiraIdioma` | `BandeiraIdioma` | `components/loja/MercadoCartasLoja.tsx` |
| `loja/CartaoProduto` | `rotuloCategoria`, `ehNovidade`, `CartaoProduto` | `app/page.tsx`<br>`app/produtos/[id]/page.tsx`<br>`app/produtos/page.tsx` |
| `loja/MenuLoja` | `alturaFaixa`, `azulDoMenu`, `MenuLoja` | `app/cliente/reserva/carrinho/page.tsx`<br>`app/page.tsx`<br>`app/produtos/[id]/page.tsx`<br>`app/produtos/page.tsx` |
| `loja/MercadoCartasLoja` | `MercadoCartasLoja` | `app/cliente/mercado/page.tsx` |
| `pokemon/EscolherPokemon` | `EscolherPokemon` | `app/cliente/perfil/page.tsx` |
| `pokemon/ParceiroDaConta` | `ParceiroDaConta` | `app/cliente/perfil/page.tsx`<br>`app/perfil/[id]/page.tsx` |
| `pokemon/PokemonParceiro` | `PokemonParceiro` | `components/liga/AvatarJogador.tsx` |
| `ui/Badge` | `Badge` | `app/admin/alertas/page.tsx`<br>`app/admin/campeonatos/page.tsx`<br>`app/admin/categorias/page.tsx`<br>`app/admin/contas-receber/page.tsx`<br>`app/admin/crediario/page.tsx`<br>`app/admin/estoque/page.tsx`<br>`app/admin/funcionalidades/page.tsx`<br>`app/admin/integracoes/page.tsx`<br>`app/admin/lgpd/page.tsx`<br>`app/admin/liguinha/[id]/page.tsx`<br>`app/admin/liguinha/page.tsx`<br>`app/admin/usuarios/page.tsx` |
| `ui/PageHeader` | `PageHeader` | `app/admin/alertas/page.tsx`<br>`app/admin/anuncios/page.tsx`<br>`app/admin/changelog/page.tsx`<br>`app/admin/configuracoes/page.tsx`<br>`app/admin/contas-receber/page.tsx`<br>`app/admin/crediario/page.tsx`<br>`app/admin/funcionalidades/page.tsx`<br>`app/admin/integracoes/page.tsx`<br>`app/admin/lgpd/page.tsx`<br>`app/admin/liga-mensal/page.tsx`<br>`app/admin/liguinha/liga/page.tsx`<br>`app/admin/liguinha/page.tsx`<br>`app/admin/marketplace/page.tsx`<br>`app/admin/mensageria/page.tsx`<br>`app/admin/perfis/page.tsx`<br>`app/admin/relatorios/page.tsx`<br>`app/admin/reservas/page.tsx`<br>`app/admin/site/page.tsx`<br>`app/admin/sobre/page.tsx`<br>`app/admin/venda-avulsa/page.tsx`<br>`components/admin/CartasDaLoja.tsx` |
| `ui/Switch` | `Switch` | `app/admin/configuracoes/page.tsx`<br>`app/admin/estoque/page.tsx`<br>`app/admin/funcionalidades/page.tsx`<br>`app/admin/timer/page.tsx`<br>`components/admin/CadastroCarta.tsx`<br>`components/admin/CartasDaLoja.tsx`<br>`components/admin/ComandaFechamento.tsx`<br>`components/admin/CrediarioAvisos.tsx`<br>`components/admin/PdvVenda.tsx`<br>`components/admin/ReferenciaEstoque.tsx`<br>`components/admin/TravaLocalComanda.tsx`<br>`components/liga/PainelTorneio.tsx`<br>`components/liga/admin/JogadoresTorneio.tsx`<br>`components/pokemon/EscolherPokemon.tsx` |
| `ui/Table` | `Table` | `app/admin/categorias/page.tsx`<br>`app/admin/estoque/page.tsx`<br>`app/admin/lgpd/page.tsx`<br>`app/admin/marketplace/page.tsx`<br>`components/admin/CartasDaLoja.tsx` |

## Bibliotecas (`frontend/lib`)

| Arquivo | Exporta |
|---|---|
| `lib/api/auth.ts` | `authApi` |
| `lib/api/campeonatos.ts` | `championshipApi`, `timerApi`, `ligaMensalApi` |
| `lib/api/cartas.ts` | `tcgApi`, `deckApi`, `marketplaceApi` |
| `lib/api/client.ts` | `api` |
| `lib/api/comandas.ts` | `PAYMENT_METHODS`, `PAYMENT_NEEDS_USER`, `SECOND_PAYMENT_METHODS`, `comandaApi`, `COMANDA_PAYMENT_METHODS` |
| `lib/api/comunicacao.ts` | `aiApi`, `notificationsApi`, `mensageriaApi`, `pushApi` |
| `lib/api/crediario.ts` | `FORMAS_PAGAMENTO_CREDIARIO`, `crediarioApi`, `pagarCrediarioApi` |
| `lib/api/funcionalidades.ts` | `funcionalidadesApi` |
| `lib/api/index.ts` | — |
| `lib/api/lgpd.ts` | `lgpdApi`, `lgpdAdminApi` |
| `lib/api/liga.ts` | `mesasDeSetup`, `torneioApi`, `rodadaComecou`, `segundosRestantes` |
| `lib/api/produtos.ts` | `categoryApi`, `productApi`, `catalogoCartasApi`, `variantApi`, `uploadApi` |
| `lib/api/relatorios.ts` | `analyticsApi`, `relatorioApi` |
| `lib/api/reservas.ts` | `reservationApi` |
| `lib/api/site.ts` | `ANNOUNCEMENT_TYPES`, `announcementApi`, `siteConfigApi` |
| `lib/api/usuarios.ts` | `DEFAULT_DASHBOARD_PANELS`, `DEFAULT_PREFERENCES`, `perfisApi`, `userApi`, `publicProfileApi` |
| `lib/api/vendas.ts` | `vendaAvulsaApi`, `minhasComprasApi` |
| `lib/api/vigia.ts` | `vigiaApi` |
| `lib/auth.ts` | `saveAuth`, `clearAuth`, `getRole`, `getUserName`, `getUserId`, `isAdmin`, `isOperator`, `isLoggedIn`, `getPermissions`, `hasPermission` |
| `lib/caminhosTorneio.ts` | `rotasDoEvento`, `modalidadeDoEndereco` |
| `lib/cartasAvulsas.ts` | `JOGOS_DE_CARTA`, `CONDICOES_DE_CARTA`, `IDIOMAS_DE_CARTA`, `RARIDADES_DE_CARTA`, `raridadesDoJogo`, `pesoDaRaridade`, `compararNumero`, `CATEGORIA_CARTA_AVULSA`, `resumoCarta`, `linkDaLiga` |
| `lib/colors.ts` | `mixHex`, `isDark`, `getContrastText` |
| `lib/cookieConsent.ts` | `CONSENT_KEY`, `CONSENT_VERSION`, `CONSENT_EVENT`, `OPEN_SETTINGS_EVENT`, `OPTIONAL_STORAGE_KEYS`, `createConsent`, `parseConsent`, `readConsent`, `saveConsent`, `allowsPreferences`, `setOptionalItem` |
| `lib/cotacaoCartas.ts` | `useCotacaoCartas`, `emCentavos`, `usd`, `rotuloCotacao` |
| `lib/crediario.ts` | `agruparItens`, `totalUnidades` |
| `lib/deckRules.ts` | `MAX_CARDS`, `MAX_COPIES`, `copyLimit`, `analisarDeck`, `resumoDaAnalise` |
| `lib/fontePixel.ts` | `pixel` |
| `lib/format.ts` | `brl`, `brlDeCentavos`, `numeroBR`, `hojeBrasil`, `dataISOBrasil`, `somarDias`, `diaBR`, `dataBR`, `dataHoraBR` |
| `lib/fotoLeve.ts` | `fotoLeve` |
| `lib/hooks.ts` | `useThrottle` |
| `lib/notificacoes.ts` | `incrementBadge`, `clearBadge`, `tocarSom`, `pedirPermissaoNotificacao`, `notificarBrowser` |
| `lib/pagamentos.ts` | `FORMAS_PAGAMENTO`, `infoPagamento`, `rotuloPagamento`, `rotuloCurtoPagamento`, `precisaCliente`, `opcoesPagamento` |
| `lib/pokemonPreferido.ts` | `spriteParado`, `spritesAnimados`, `carregarPokedex`, `buscarPokemon`, `QUERIDINHOS`, `sortear`, `nomeDoId`, `numeroDex` |
| `lib/prazo.ts` | `fmtRestante` |
| `lib/precoVitrine.ts` | `resolvePixPercent`, `calcPrecoVitrine` |
| `lib/printComprovanteCompra.ts` | `codigoDaCompra`, `comprovanteCompraHTML`, `printComprovanteCompra` |
| `lib/printComprovanteInscricao.ts` | `codigoDaInscricao`, `comprovanteHTML`, `printComprovanteInscricao` |
| `lib/printConferencia.ts` | `CONFERENCIA_FORMATOS`, `printConferencia` |
| `lib/printDeck.ts` | `printDecks` |
| `lib/relatorio-admin.ts` | `gerarRelatorioClientes`, `gerarRelatorioPDV`, `gerarRelatorioComandas`, `gerarRelatorioCrediario` |
| `lib/relatorio-estoque.ts` | `gerarRelatorioOperacional`, `gerarRelatorioGerencial` |
| `lib/relatorio.ts` | `gerarRelatorioPDF` |
| `lib/relogioServidor.ts` | `acertarComIdaEVolta`, `acertarPeloServidor`, `agoraNoServidor` |
| `lib/reportarErro.ts` | `reportarErro` |
| `lib/rodapeFixo.ts` | `useMarcarRodapeFixo`, `useTemRodapeFixo` |
| `lib/rotulos.ts` | `rotuloStatusComanda`, `rotuloMesa`, `soDigitosTelefone`, `telefoneBR` |
| `lib/servidor.ts` | `SITE`, `daApi`, `fotoAbsoluta`, `resumo`, `reais` |
| `lib/sessionKeepAlive.ts` | `renovarSessao`, `iniciarKeepAlive` |
| `lib/signalr.ts` | `ouvirEstadoHub`, `getComandaHub`, `garanteHub`, `recarregarSeDesconectado`, `startHub`, `stopHub` |
| `lib/sounds.ts` | `playGoalSound`, `playErrorSound`, `playSuccessSound` |
| `lib/spritesDeck.ts` | `candidatosDoPokemon`, `idDoPokemon`, `spritesDoDeck` |
| `lib/sumula-crediario.ts` | `gerarSumulaCrediario` |
| `lib/useDispensarModal.ts` | `haModalAberto`, `useDispensarModal` |
| `lib/useFuncionalidade.ts` | `useFuncionalidade` |
| `lib/useMontado.ts` | `useMontado` |
| `lib/useRascunho.ts` | `limparRascunhos`, `useRascunho`, `useGravarRascunho`, `lerRascunho` |
| `lib/useSiteConfig.ts` | `useSiteConfig` |
| `lib/useTorneioAoVivo.ts` | `useTorneioAoVivo` |
| `lib/voarParaSacola.ts` | `EVENTO_SACOLA`, `voarParaSacola` |
