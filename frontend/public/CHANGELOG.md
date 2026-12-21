# Changelog — Santuário Nerd

## [v1.107.0] — 2026-12-21

### Pontos de fidelidade
- Os pontos do mês inteiro valem até o fim do dia 5 do segundo mês seguinte, no horário de Brasília. Compras de dezembro, inclusive do dia 31, valem até 5 de fevereiro. O resgate usa primeiro o que vence antes.
- Ao entrar na conta, o cliente vê quanto vence primeiro e o desconto equivalente. Perfil → Pontos explica a regra e mostra o extrato. A equipe confere em Clientes → Histórico de pontos.
- Na virada, o saldo que ainda estava válido passa a valer pelo ciclo do mês da implantação: em dezembro, até 5 de fevereiro. Saldo já vencido continua vencido.
- Lembretes no sininho, push e e-mail três dias antes e no dia do vencimento (na véspera para prazos anteriores às 10h30 de Brasília). Uma mensagem por cliente por dia, apenas para pontos ainda disponíveis.
- Na venda do PDV dividida, a parte paga com pontos não rende mais pontos, e a divisão com cashback não acumula. É a mesma regra que a comanda já seguia.
- No histórico, um resgate ou devolução que pega pontos de vários vencimentos aparece numa linha só, com o nome de quem fez.
- O relatório da LGPD mostra o vencimento dos pontos no dia de Brasília.
- Chave `pontos-por-ganho`. Desligar suspende os avisos e volta a renovar todo o saldo válido no próximo crédito.

## [v1.106.1] — 2026-12-18

### Minha Liga: ver as temporadas anteriores
- Em "Minha Liga", na aba **Temporada**, o jogador escolhe o ano e vê posição, pontos, pódios, decks e etapas daquela temporada. Antes só aparecia o ano atual, e a temporada 2026 sumiria da tela dele em 1º de janeiro.
- Os botões de ano só aparecem quando há mais de uma temporada. Até o fim de 2026, a tela continua igual.

## [v1.106.0] — 2026-12-18

### Desconto no Pix da pré-venda, confronto direto na Liguinha e manual no site
Três pedidos do Maikon em 18/12.
- **Desconto no Pix da pré-venda:** em Pré-vendas, o botão **Pix** agora pergunta o desconto (5%, 10%, 15%, 20% ou outro) antes de gerar o QR, e mostra quanto o cliente vai pagar. Nada é automático: sem escolher, sai o preço cheio.
  - Se o pedido já tinha um Pix aberto com outro valor, ele é cancelado antes de sair o novo, para o cliente não ter dois códigos válidos.
  - Quando o Pix cai, a venda entra no Financeiro com o desconto. A mensagem do WhatsApp também mostra o desconto.
  - Só a loja dá desconto. O cliente que abre o pedido vê o Pix que a loja deixou aberto.
- **Liguinha, confronto direto:** dois jogadores empatados em pontos, % dos adversários e % dos adversários deles são separados pela partida entre os dois. Se não se enfrentaram, empataram, ou são três ou mais, o sistema sorteia, como na regra oficial do Pokémon. Antes valia a ordem de inscrição. As etapas já encerradas não mudam.
- **Manual da Liguinha no site:** em `/liga`, botões **Ler o manual** (abre no celular, sem baixar) e **Baixar em PDF**. A parte do desempate já traz o confronto direto e o sorteio.
- **Liga:** a tabela do painel mostra quantas vezes cada jogador ficou em 1º, 2º e 3º. Em "Minha Liga", o jogador vê os próprios pódios.

## [v1.105.7] — 2026-12-04

### Painel no tablet e no celular: nada sai da tela, Financeiro legível e amarelo que se lê
O Maikon começou a usar o painel num tablet em pé, e a tela ficava fora de escala. Com o menu aberto, os cartões saíam pela direita. Aproveitamos para passar todas as telas (painel e loja) em seis larguras, de 280px a 1280px, com um robô que acusa qualquer coisa passando da borda. Depois olhamos uma por uma.
- **Tablet em pé (até 1023px) usa o menu do celular:** barra em cima e gaveta que abre **por cima** do conteúdo. Antes o menu do computador ficava fixo, espremia a tela e, aberto, empurrava tudo. No computador e no tablet deitado, nada muda.
- **Nada passa da borda:** o conteúdo do painel não estica mais além da tela. Tabelas largas rolam dentro do próprio quadro. Vale para todas as telas do painel de uma vez.
- **Financeiro:**
  - Os cartões de resumo se ajustam à largura: 1 coluna no celular, 3 no tablet, 5 no computador. O valor diminui a fonte quando o cartão é estreito, em vez de quebrar.
  - As formas de pagamento quebram linha em vez de sumir pela direita.
  - "Corrigir custos" ganhou ícone próprio; era igual ao de atualizar.
  - O DRE não parte mais valores nem a data no meio.
- **Comandas (painel ao vivo):** no celular bem estreito, "Adicionar itens" vira só o "+", e o "Fechar" não fica mais espremido. O botão vermelho não sai mais do cartão.
- **Crediário no celular:** o valor fica numa linha e os botões (Registrar pagamento, Pix, Avisar, Editar) embaixo, em duas colunas. Antes o valor quebrava em "R$ / 109,50". O total dos cartões do topo não é mais cortado.
- **Estoque e Cartas avulsas no tablet:** o Estoque mostra os produtos em cartões, 2 por fileira, até 1023px; a tabela de 9 colunas ficava espremida. Nas Cartas avulsas, a coluna "Referência" vai para baixo do nome no tablet.
- **Configurações, QR Codes, Timers e Categorias:** controles e botões descem para a linha de baixo quando não cabem, em vez de espremer o texto.
- **Amarelo no tema claro:** os avisos amarelos ("Preço de custo não cadastrado", "Em andamento" e outros) quase sumiam no fundo claro. Agora ficam em âmbar escuro em todas as telas. No tema escuro nada muda.

## [v1.105.6] — 2026-12-02

### PDV e comanda: aviso fora do botão de voltar e fotos maiores dos produtos
Dois ajustes pedidos depois do uso no balcão em 02/12.
- **Aviso no meio, em cima:** o "Produto adicionado!" e os avisos do painel apareciam no canto de cima à direita, bem em cima do "Voltar às comandas" e do "Voltar ao PDV". O caixa tinha que esperar o aviso sumir para clicar. Agora aparecem no meio, em cima. Embaixo não dá, porque no celular os botões de "Ir para fechamento" e "Cobrar" ficam presos no pé da tela.
- **Fotos em pé:** na lista de produtos do PDV e da comanda, a foto tinha altura fixa e virava uma faixa larga e baixa no computador e no tablet, com a carta pequena no meio. Agora a foto é em pé, no formato da carta, e ocupa a largura do cartão.
- **Colunas mais estreitas** para compensar: no computador (1366×768) cabem 4 produtos por fileira, e no tablet em pé, 2.

## [v1.105.5] — 2026-12-01

### PDV: "Já pagou por outro Pix" volta a finalizar a venda sem QR
O Taino lembrou que às vezes o cliente não paga pelo QR: já fez o Pix na chave da loja ou por outro QR. Antes da v1.103.0, a venda no Pix era só confirmar. Com o QR, essa saída só aparecia quando o QR dava erro.
- **Na tela de pagamento**, com Pix escolhido, aparece o botão **"Já pagou por outro Pix · finalizar sem QR"** embaixo de "Cobrar no Pix". Ele registra a venda na hora, como era antes.
- **Com o QR já aberto**, o mesmo botão aparece embaixo do código. Ele cancela a cobrança no Inter antes de registrar, para o cliente não pagar duas vezes. Se o Pix do QR tinha acabado de cair, vale a venda dele e nada é registrado em dobro.
- Vale também para o pagamento dividido (só a parte do Pix) e para Pix com crediário.

## [v1.105.4] - 2026-12-01

### Segurança: headers de proteção nas páginas do site
O Taino olhou a resposta do site com `curl -I` e viu que as páginas diziam qual tecnologia rodava (`X-Powered-By: Next.js`) e não mandavam nenhum header de segurança. A API já mandava os dela, mas eles só valem para o que a API responde. As páginas vêm direto do front.
- **Não anuncia mais a tecnologia:** saiu o `X-Powered-By`.
- **Headers novos em todas as páginas:** o navegador não tenta adivinhar o tipo de arquivo (`nosniff`). O site só pode ser aberto dentro de uma moldura da própria loja (`X-Frame-Options`), contra golpe de clique por cima. Links para fora levam só o domínio, nunca o caminho da página (`Referrer-Policy`). Sempre HTTPS por 1 ano (`Strict-Transport-Security`).
- **Câmera e localização só para o próprio site** (`Permissions-Policy`): o leitor de código de barras do PDV e do estoque e a trava de local da comanda continuam funcionando. Microfone, pagamento pelo navegador e USB ficam desligados.
- **Ficou para depois:** a política de conteúdo (CSP) das páginas. Ela precisa ser testada antes em modo só-aviso, por causa do QR do Pix, das fontes e das fotos das cartas.
- Nada muda na tela.

## [v1.105.3] — 2026-12-01

### Relatório de clientes (PDF): o gasto soma todas as compras do cliente
O Maikon viu que o relatório de clientes não somava todas as compras: só o Paulo parecia certo, e os outros clientes mostravam a compra mais recente na data, mas não no gasto.
- **O que acontecia:** o PDF somava só **comandas**. Compra no balcão (PDV) com o cliente escolhido, pedido do site e pré-venda ficavam de fora do gasto, mas entravam na "última compra". Por isso a data aparecia certa e o valor não. Quem compra quase só em comanda, como o Paulo, já aparecia certo.
- **Agora** o gasto soma comanda, balcão, pedidos do site e pré-venda já pagos. O PDF mostra quanto veio de cada um (colunas e cartões **Comandas, Balcão, Site e Pré-venda**), e as quatro somam o Gasto Total.
- **Continua de fora:** estornos e venda de balcão feita sem escolher o cliente (não tem a quem somar).
- Em **Análises de Clientes** e no **Top Clientes** do painel, a caixa "Incluir vendas do caixa" passa a se chamar "Incluir balcão (PDV), site e pré-venda", que é o que ela sempre somou.

### Ficha do cliente e área do cliente
- **Ficha do cliente (Clientes → Ver Histórico):** embaixo do Total Gasto aparece quanto veio de Comandas, Balcão, Site e Pré-venda, igual ao relatório. A aba "Caixa (PDV)" virou **"Balcão e site"**, e cada compra mostra se foi no balcão, pelo site ou pré-venda.
- **Ficha do cliente:** a lista de comandas parava nas 50 primeiras sem avisar. Agora o número da aba é o total de comandas, e um botão "Carregar mais" traz as outras.
- **Área do cliente (Minha Conta):** o histórico mostrava só as **20 últimas comandas**, enquanto as compras de balcão e do site vinham todas. Quem vem muito à loja via as comandas antigas sumirem, e o "Gasto no Mês" podia ficar sem algumas. Agora vêm todas.

## [v1.105.2] — 2026-12-01

### Relatório financeiro (PDF): pedidos do site e pré-venda aparecem na origem da receita
O Taino percebeu no relatório de novembro que a tabela "Origem da Receita" não fechava com a Receita Total: só tinha Comandas e Venda Avulsa (R$ 63.226,31 de R$ 91.115,83).
- **A Receita Total já estava certa:** ela sempre somou os pedidos do site e a pré-venda. Só o PDF não mostrava essas duas linhas.
- **Origem da Receita** agora lista Comandas, Venda Avulsa (Balcão), Pedidos do Site e Pré-venda (Site), e as porcentagens somam 100%.
- **No detalhe por forma de pagamento**, venda do site e de pré-venda aparecem como "Site" e "Pré-venda", e não mais como "Balcão".

## [v1.105.0] — 2026-12-01

### Restrições CHECK e conferência de integridade no PostgreSQL (PIM IV, etapa 7)
- **Novo (banco):** 11 restrições CHECK para valores não negativos, quantidade de item e status de comanda, crediário, campeonato e rodada; valem para gravações novas e não relêem linhas antigas (`NOT VALID`)
- **Novo (banco):** procedure `pr_conferir_integridade` conta referências órfãs e linhas antigas fora das regras, sem alterar dados de negócio
- **Novo (API):** `POST /api/relatorios/banco/conferencia-integridade`, só do dono
- Volta: `scripts/reverter-procedures-triggers.sql`

## [v1.104.1] — 2026-12-01

### Segurança: ativar conta pelo CPF
- **Corrigido (segurança):** o primeiro acesso pelo site ("Comprou na loja? Ative sua conta") passa a pedir também o **WhatsApp do cadastro**, como o QR Code da mesa já fazia. Só o CPF não basta mais
- A ativação só vale pra conta de cliente que ainda não tem senha nem Google; conta já ativada continua entrando só com e-mail e senha
- Errar o WhatsApp conta como senha errada: depois de 5 tentativas a conta trava por um tempo
- A busca mostra só o primeiro nome e dá a mesma resposta pra CPF que não existe e dado que não bate

## [v1.104.0] - 2026-11-30

### Liga: ponto de participação para todos e desempate novo
Pedido do Maikon. O ponto de participação só ia para quem ficava fora do Top 4: quem fazia 1º, 2º, 3º ou 4º lugar não ganhava o ponto de ter jogado.
- **Ponto de participação para todos:** cada etapa jogada vale 1 ponto, somado à colocação. A tabela fica 1º = 11, 2º = 8, 3º = 6, 4º = 4 e os demais = 1.
- **Vale desde novembro de 2026:** o ranking é somado na hora a partir das colocações gravadas, então novembro já aparece corrigido. Os meses antes disso ficam como foram premiados.
- **Desempate (regra do Maikon, só com o que aconteceu no mês):** com pontos iguais, fica na frente quem **jogou mais etapas**. Se empatar também, quem **venceu mais etapas** (1º lugar na etapa inteira). Se empatar em tudo, os dois dividem a posição. Antes, depois das etapas jogadas o empate era decidido pela ordem alfabética do nome.
- **Novembro:** Samuel (1º, 3º, 3º e 4º) e Lucas Cabral (1º, 1º, 4º e uma etapa fora do Top 4) ficam com 27 pontos cada, os dois com 4 etapas. O Cabral venceu 2 etapas e o Samuel 1, então o Cabral fica em 1º e o Samuel em 2º.
- **No painel**, a prévia "+X pts na Liga" ao lançar colocações já usa a tabela nova. Se dois jogadores dividirem o topo, o cartão "Líder da Liga" mostra os dois.
- **Com volta:** chave "Liga: ponto de participação pra todos". Desligada, a pontuação antiga volta em todos os meses (o desempate continua o mesmo).

## [v1.103.0] - 2026-11-30

### PDV: QR Code do Pix na hora de cobrar
Pedido do Maikon: o PDV gerar o QR do Pix. Até aqui só a comanda gerava. No PDV, "Confirmar venda · Pix" registrava a venda direto, e o cliente pagava na chave da loja sem o sistema conferir.
- **Cobrar no Pix:** com Pix na forma de pagamento, o botão vira **Cobrar no Pix** e abre o QR Code do Inter, com o copia-e-cola embaixo.
- **Valor certo:** o QR cobra exatamente o que a venda vai gravar. Entram o preço de balcão, a promoção, o preço do tamanho/cor e o desconto. No pagamento dividido, o QR cobra só a parte do Pix, e o resto é recebido no balcão.
- **A venda só entra quando o Pix cai:** a tela confere sozinha a cada 5 segundos. Quando o Pix cai, a venda é registrada e aparece o recibo. Se a tela fechar antes, o robô do Pix registra a venda quando o pagamento chegar.
- **Fechou o QR sem receber:** a cobrança é cancelada no banco e a venda continua montada no PDV. Se o cliente pagou nesse meio-tempo, a venda entra normalmente.
- **Plano B:** se o Inter não responder, ou se o Pix cair e a venda não entrar (ex.: o estoque acabou nesse meio-tempo), aparece **Registrar a venda sem QR**, que é o jeito de antes. O Vigia avisa se algum Pix do PDV foi pago e a venda não entrou.
- **Com volta:** chave "PDV: QR Code do Pix na hora de cobrar". Desligada, o Pix volta a registrar a venda na hora, sem QR.

## [v1.102.0] - 2026-11-25

### Mercado de Cartas: cadastro da carta em telas próprias
A janela de "Nova carta" não cabia na tela: a lista de coleções, o cabeçalho e o formulário passavam da altura, e não dava para escolher a carta nem fechar a janela. Agora o cadastro segue o jeito das comandas do Painel Geral, em duas etapas.
- **1. Escolher a carta:** "Nova carta" abre uma tela própria. Escolha o jogo, procure a coleção (nome ou sigla) e toque na carta. A lista usa a altura da tela e, no computador, mostra mais cartas por linha. Não achou? **Cadastrar à mão** leva direto ao cadastro.
- **2. Cadastro:** a carta escolhida já vem com nome, coleção, número, raridade, foto e preço de referência. Falta conferir estado, idioma, quantidade e preço. Continuam iguais: "Ver na Liga", referência do TCGplayer com o dólar do dia, sugestão pela regra da loja, "Ajustar o preço sozinho", foto e "uma linha por carta, cópias iguais viram quantidade".
- **Editar** abre direto a tela do cadastro, com "Buscar no catálogo" dentro dela para ligar ou trocar a carta.
- **No celular**, os botões ficam presos no pé da tela, como na comanda.
- **Com volta:** chave "Mercado de Cartas: cadastro da carta em telas próprias". Desligada, Nova carta e Editar voltam a abrir a janela de antes.

## [v1.101.1] - 2026-11-25

### Comanda no topo da conta do cliente
Na v1.101.0 o botão "Abrir minha comanda" ficava no fim da tela inicial da conta, abaixo dos campeonatos. E quem entrava sem comanda aberta caía em "Minha Conta", que não tinha o botão: era preciso ir e voltar por outra tela para achar.
- **Entrar leva sempre ao início da conta.** Antes, sem comanda aberta, levava para "Minha Conta".
- **Comanda é o primeiro cartão do início.**
  - Sem comanda: aparece o botão **Abrir minha comanda**.
  - Com comanda: aparece o resumo (mesa, itens, total). Tocar nele leva direto à comanda e ao cardápio.
- **"Minha Conta" também tem o botão** quando não há comanda aberta. Depois de abrir, a tela vai direto para a comanda.

## [v1.101.0] - 2026-11-25

### Comanda: o cliente abre pela própria conta
Pedido do Maikon: abrir a comanda sem ler o QR Code da mesa.
- **Abrir minha comanda:** na conta do cliente, quando não há comanda aberta, aparece o botão. A comanda abre sem mesa. O cliente pede os itens como já faz, e ela aparece no Painel Geral com o nome dele. Se já tiver uma aberta, o botão só mostra ela.
- **Trava "Só abre na loja" (opcional, começa desligada):** em Configurações → Comanda pela conta, o dono marca onde a loja fica ("Usar minha localização", de dentro da loja) e escolhe o raio (100 m a 1 km). Ligada, o celular pede a localização e só abre dentro do raio. Como o GPS dentro de prédio erra, um pouco da imprecisão é perdoada. É um freio pra quem está em casa, não um cadeado: GPS falso passa.
- **Localização:** a posição só é usada pra medir a distância na hora. Não é gravada e não aparece no site público.
- **QR Code da mesa** continua igual.
- **Com volta:** chave "Comanda: cliente abre pela própria conta". Desligada, a comanda volta a abrir só pelo QR Code ou pelo painel.

## [v1.100.1] - 2026-11-24

### Erros de tela: menos alarme falso, e a página se recupera sozinha
Passeio pelos 15 erros de tela abertos em Alertas do sistema (10 a 23/11).
- **Página aberta antes de um deploy:** quem estava com o site aberto durante uma atualização podia ver "Algo deu errado" ao trocar de tela ("Loading chunk … failed", "… is not a function" em `/`, `/produtos` e `/admin/estoque`). Agora a página recarrega sozinha uma vez e já abre na versão nova. Se o erro voltar logo depois, aí sim vira alerta.
- **Tradutor do Chrome:** em celulares com o sistema em outra língua, o Chrome traduzia a página e o React se perdia ("insertBefore… not a child of this node" em `/cadastro` e `/produtos`). O site agora avisa o navegador que não é pra traduzir.
- **Fora da conta do site:** não viram mais alerta o script do navegador interno do Instagram/Facebook ("Java object is gone"), o tempo real cortado no meio da conexão, que religa sozinho ("Handshake was canceled", 20 dos alertas), o robô do Outlook que abre os links e envios que não vêm de navegador (curl). O filtro vale no site e no servidor, pra celulares com a página antiga em cache.

## [v1.100.0] - 2026-11-24

### Campeonato: a loja fica sabendo de inscrição nova
- **Inscrição nova:** quando um jogador se inscreve sozinho pelo site num campeonato grátis, os admins e os operadores com a permissão Campeonatos recebem no sininho e no celular "Inscrição nova: nome", com o campeonato, o número do jogador e quantas vagas já foram (ex.: "5 de 16 vagas").
- **Inscrição paga:** quando o Pix da inscrição cai, chega "Inscrição paga: nome" com o valor pago. Vale também pra cobrança feita pela loja.
- **Sem barulho:** vaga só segurada esperando o Pix não avisa (muitas vencem sem pagar), e inscrição que a própria loja faz no grátis também não. Clicar no aviso abre a lista de participantes do campeonato. Cada tipo pode ser ignorado no sininho.
- **Com volta:** chave "Campeonato: a loja é avisada de inscrição nova". Desligada, volta como era.

### Passeio de visual e celular
- **Campeonatos (painel):** a tela buscava a lista duas vezes ao abrir e, na segunda, trocava os cards pelo "carregando" (um card aberto fechava sozinho). Agora busca uma vez, e recarregar (busca, mudança de status) mantém os cards na tela.
- **Configurações (cliente):** no celular, os interruptores com descrição em duas linhas ("E-mails de campeonato", "E-mails de compra") ficavam espremidos, com a bolinha pra fora do trilho.
- **Conferido sem problema** em celular (375px) e notebook pequeno (1024px): as 30 telas do painel, a loja, a área do cliente (conta, compras, Mercado de Cartas, campeonatos, sacola, configurações) e as páginas de entrada e legais. Nenhuma tela rola pro lado.

## [v1.99.0] - 2026-11-24

### Comprovante de compra pro cliente
- **Por e-mail:** toda compra no nome de um cliente cadastrado manda o comprovante com os itens, o desconto, os pontos usados, o total, a forma de pagamento (as duas, se foi dividido) e um código da compra. Vale pra comanda fechada, venda no Frente de Caixa com cliente e pedido do site pago (Pix, pagamento registrado ou entregue no balcão). O e-mail sai em segundo plano: fechar a comanda e vender no caixa não ficam esperando.
- **Na conta:** em Minha conta → Compras, cada compra aberta ganha o botão "Comprovante", pronto pra imprimir ou salvar em PDF. Compra estornada não tem comprovante.
- **O cliente escolhe:** "E-mails de compra" em Configurações liga e desliga.
- **Com volta:** chave "Comprovante de compra pro cliente". Desligada, nenhum e-mail de compra sai e o botão some.

## [v1.98.0] - 2026-11-24

### Campeonato: comprovante de inscrição e cobrança por e-mail
- **Comprovante por e-mail:** quando a vaga fica garantida (Pix pago ou campeonato grátis), o jogador recebe o comprovante com campeonato, data, número do jogador, valor, forma e data do pagamento e um código da inscrição. Datas no horário de Brasília e com o nome da loja.
- **Botão "Comprovante"** em Meus Campeonatos: abre o comprovante pronto pra imprimir ou salvar em PDF, pra mostrar no dia.
- **Cobrança por e-mail:** quando a loja inscreve ou cobra o jogador, ele recebe um e-mail com o botão "Pagar inscrição", que abre a conta dele já com o Pix na tela, e o horário até quando a vaga fica guardada. Por segurança, o código Pix não vai no e-mail.
- **O jogador escolhe:** "E-mails de campeonato" em Configurações liga e desliga esses e-mails.
- **Com volta:** chave "Campeonato: comprovante de inscrição e cobrança por e-mail". Desligada, nenhum e-mail de inscrição sai e o botão some.

## [v1.97.0] - 2026-11-24

### O cliente fica sabendo do pedido
- **Pagamento confirmado:** quando o Pix do pedido (cartas do Mercado ou produtos) cai, o cliente recebe no sininho e no celular "Pagamento confirmado ✅ — é só retirar na loja", mesmo com a tela do Pix fechada.
- **Pagamento registrado pela loja:** quando a loja lança um pagamento feito por fora, o cliente também é avisado.
- **Pedido cancelado pela loja:** o cliente recebe "Pedido cancelado" com o que foi cancelado. Se já tinha pago, o aviso diz que a loja vai combinar a devolução do valor. Quem é tirado da fila de espera também fica sabendo. Quando é o próprio cliente que cancela, não chega aviso.
- **Com volta:** chave "Avisos do pedido pro cliente". Desligada, volta como era (o cliente só era avisado quando a loja registrava o pedido pra ele).

## [v1.96.1] - 2026-11-24

### Comanda: produto com tamanho/cor volta pro tamanho certo
- **Cancelar a comanda, tirar um item ou diminuir a quantidade** devolvia a peça ao total do produto, e não ao tamanho/cor escolhido: a "Camiseta P" ficava com estoque a menos e o produto com estoque a mais. Agora volta pro tamanho. Aumentar a quantidade também tira do tamanho.
- Produto sem tamanho/cor já voltava certo e continua igual. O estorno de comanda fechada já fazia certo.
- Só acontecia com item lançado pelo cliente na comanda da mesa, que é onde dá pra escolher o tamanho.

## [v1.96.0] - 2026-11-24

### Comandas do Painel Geral: adicionar itens e fechar em duas telas
- **Adicionar itens** abre o catálogo com fotos, estoque e busca por nome ou código de barras. A tela continua aberta após cada adição, com os itens e o total atualizados.
- **Fechar** abre uma tela com resumo, desconto e formas de pagamento. **Voltar aos itens** permite continuar a mesma comanda.
- A chave **Comandas: telas de itens e fechamento** permite voltar às janelas anteriores.

### Comanda e PDV com a mesma cara
- **Mesma tela:** as telas da comanda ganharam o painel com as etapas (1 Itens, 2 Fechamento) e a barra de ações embaixo, iguais à Nova venda do PDV.
- **Mesmo catálogo:** busca, câmera, categoria em lista (a subcategoria logo abaixo da categoria-pai) e os mesmos cards nas duas. O PDV ganhou a **câmera** pra ler código de barras.
- **Cards mais baixos:** a foto tem altura fixa (inteira, sem corte) e o preço fica ao lado do "Adicionar". No computador cabem duas fileiras de produtos em vez de uma.
- **Botão de pagar sempre à vista no celular:** o total e o botão de avançar ("Ir para pagamento", "Ir para fechamento", "Confirmar") ficam presos no pé da tela. A mão do Libras e o assistente sobem pra não cobrir.
- **Pix já marcado** no fechamento da comanda, com as formas na mesma ordem do PDV. **Dividir pagamento** virou um botão de liga/desliga nas duas.

### PDV: nova venda dentro do painel
- Catálogo com fotos maiores e inteiras, estoque, busca por código de barras e seletor de categorias. No computador, carrinho e catálogo aparecem lado a lado em telas largas.
- No celular, o caixa alterna entre produtos e carrinho, com o total junto do botão de pagamento. Na hora de pagar, o botão **Produtos** volta ao catálogo.
- A venda começa no catálogo e permite identificar o cliente antes de confirmar. O rascunho continua disponível ao voltar ao PDV.
- A chave **PDV: venda em tela responsiva** permite voltar à janela de venda anterior.

## [v1.95.1] — 2026-11-23

### Buscar no catálogo: fotos, coleções grandes e coleções sem carta
- **Foto que não carrega:** quando a foto do TCGplayer falha, o quadro mantém o tamanho da carta, tenta a foto menor e, se não vier, mostra um ícone — antes ele encolhia e desmontava a grade
- **Coleção grande:** a lista mostra 60 cartas por vez com "Mostrando 60 de 159" e o botão "Mostrar mais" (antes passava das 60 só buscando)
- **Coleção que ainda vai sair:** aparece com "sai 29/01/2027" na lista; aberta, explica que o catálogo ainda só tem os lacrados
- **Coleção sem carta avulsa** (deck pronto, kit de evento): explica em vez de só "Nenhuma carta"

## [v1.95.0] — 2026-11-23

### Preço de referência em reais, com o dólar de agora
- **Reais primeiro em todo lugar:** no "Buscar no catálogo" (cartas e lacrados), no cadastro da carta, na lista do Mercado de Cartas do painel e na gaveta do Estoque, o valor em reais vem em destaque e o dólar fica ao lado, menor
- **Dólar de agora, não o do último dia útil:** a conversão usa o dólar comercial (lido no máximo a cada 10 minutos) em vez da PTAX do Banco Central, que só muda em dia útil. Ex.: segunda de manhã a PTAX ainda era a de sexta (R$ 5,8889) e o mercado estava em R$ 5,975
- **Com a hora:** a tela diz qual dólar usou ("dólar R$ 5,975 · mercado às 09:30")
- **Convertido ao vivo:** o preço em dólar do catálogo é lido uma vez por dia (é quando o TCGplayer publica); a referência em reais acompanha o dólar ao longo do dia. O ajuste automático do preço de venda continua uma vez por dia (17h30), pra o preço não mudar com o cliente com a carta na sacola
- **Se o mercado não responder:** usa a PTAX oficial e avisa na tela; nunca um número inventado
- **Com volta:** chave "Preço de referência em reais com o dólar de agora". Desligada, volta a converter pela PTAX

## [v1.94.0] — 2026-11-23

### Preço de referência também nos produtos do Estoque (boosters, boxes, decks)
- **Ligar ao catálogo:** na gaveta "Detalhes do Produto" do Estoque, o bloco "Preço de referência" escolhe jogo → coleção → produto lacrado (Booster Box, Elite Trainer Box, Booster Bundle, deck, blister...) no mesmo catálogo das cartas avulsas (TCGplayer)
- **O que a gaveta mostra:** o preço de mercado lá fora em dólar × o dólar do dia = a referência em reais, a variação de 7 e 30 dias, quanto o seu preço está acima ou abaixo dela e a sugestão pela regra da loja, com o botão "Usar"
- **Atualiza todo dia:** o robô "Preço das cartas" lê esses produtos junto com as cartas. Só muda o preço de venda sozinho no produto marcado com "Ajustar o preço sozinho"
- **Seguro:** a ligação é salva à parte — editar o produto no Estoque (inclusive pela busca por código de barras) não apaga a ligação nem a referência
- **Com volta:** chave "Preço de referência também nos produtos do Estoque" em Mudanças com volta. Desligada, some o bloco da gaveta e o robô volta a ler só as cartas avulsas

## [v1.93.1] — 2026-11-23

### Painel: gaveta e janelas sem o fim cortado
- **Detalhes do Produto (Estoque):** a gaveta descia 16–24px e o fim dela ficava fora da tela — a "Fila de espera" aparecia cortada embaixo. Agora ela ocupa a tela certinho e o último quadro rola até acima dos botões flutuantes (assistente e VLibras), que cobriam o "0 pessoas"
- **Em todo o painel:** a mesma causa (a margem entre blocos da tela pegando também nas janelas por cima dela) foi corrigida de uma vez pra todas as gavetas, janelas e fundos escuros

## [v1.93.0] — 2026-11-23

### Home: torneios e pontos lá em cima
- **Próximos Torneios e Ganhe pontos sobem:** na página inicial, os torneios (com o calendário dos dias) e os pontos vêm logo depois da agenda "Campeonatos & eventos", antes das vitrines de produto. O cliente vê os dias e os pontos sem descer a página toda (no computador, os torneios saem de ~4.700px pra ~1.000px do topo)
- **Com volta:** chave "Home: torneios e pontos lá em cima" em Mudanças com volta. Desligada, volta a ordem anterior (produtos primeiro, torneios e pontos no fim)

## [v1.92.0] — 2026-11-19

### Preço de referência das cartas: catálogo de todos os jogos e preço de mercado todo dia
- **Buscar no catálogo:** no cadastro da carta (Mercado de Cartas → Nova carta), escolha jogo → coleção → carta e o sistema preenche nome, coleção, número, raridade e foto. Funciona pra Pokémon (inclusive japonesa), Magic, Yu-Gi-Oh!, One Piece, Riftbound, Dragon Ball e Digimon. A coleção acha pelo nome ou pela sigla impressa na carta (ex.: MEW = 151)
- **Referência e sugestão:** a carta escolhida mostra o preço de mercado lá fora (TCGplayer, em dólar) × a cotação do dia (Banco Central) e a sugestão de preço pela regra da loja, com o botão "Usar". Carta com mais de um acabamento (Normal, Holo, Reverse) escolhe qual vale
- **Atualiza sozinho todo dia:** depois das 17h30 o robô "Preço das cartas" lê o preço do dia de todas as cartas ligadas ao catálogo e guarda o histórico. A lista mostra a referência e a variação de 7 e 30 dias. O botão "Atualizar preços" faz isso na hora
- **Quem decide é a loja:** por padrão o sistema só sugere. Só a carta marcada com "Ajustar o preço sozinho" tem o preço de venda trocado todo dia pela regra (selo AUTO na lista)
- **Regra de preço:** porcentagem da referência (ex.: 90%), arredondamento pra cima (centavo, R$ 0,50, R$ 1, R$ 5) e preço mínimo
- **Limites ditos na tela:** o preço é dos EUA, em dólar, de carta em inglês e sem diferença por estado. O mercado brasileiro continua no "Ver na Liga" (a Liga não tem API). Dólar fora do ar: o robô não mexe em nada
- **Riftbound** entra na lista de jogos do Mercado
- **Com volta:** chave "Preço de referência das cartas" em Mudanças com volta. Desligada, some o catálogo e a referência, o robô para e nenhum preço muda sozinho

## [v1.91.0] — 2026-11-19

### Mercado de Cartas vende: a carta avulsa vira produto com reserva (pedido do Maikon)
- **Reserva da carta:** no Mercado de Cartas o cliente toca em "Adicionar", a carta vai pra sacola e ele reserva e paga no Pix (ou na retirada) como qualquer produto. O estoque baixa sozinho e a carta também sai no Frente de Caixa
- **Cadastro de carta no painel:** Marketplace → "Nova carta" com foto, nome, jogo, idioma, estado (NM/LP/MP/HP/DMG), quantidade, coleção, número, raridade e preço. A coleção sugere as que já existem (pro Mercado agrupar certo) e a raridade sugere as do jogo. Cópias iguais entram como quantidade; a lista mostra o que está à venda, as cópias e as esgotadas
- **Mercado no jeito do catálogo:** o desenho que o Maikon mandou (catálogo do Paulinho), no fundo branco do site — abas por jogo e por coleção com a contagem, cartas agrupadas por coleção, número · raridade · bandeira do idioma · estado em cada carta, a quantidade no canto da foto, filtros de raridade e idioma, ordem por numeração, preço, raridade ou chegada, galeria ou lista e "Ver na Liga" embaixo da carta. Sem o valor somado das cartas. O endereço guarda a aba (ex.: `/cliente/mercado#pokemon--escarlate-e-violeta-151`), dá pra mandar o link da coleção
- **"Ver na Liga":** ao lado do preço, abre a busca da carta na Liga do jogo (LigaPokemon, LigaMagic, LigaYugioh, LigaOnePiece...) numa aba nova, pra conferir o menor preço sem digitar o nome de novo
- **Página da carta:** caminho pelo Mercado, jogo, estado, coleção, número, raridade, idioma e quantas cópias tem; "Você também pode gostar" mostra outras cartas do mesmo jogo
- **Só no Mercado:** as cartas avulsas não aparecem em Produtos nem na home
- **Com volta:** chave "Mercado de Cartas vende" em Mudanças com volta. Desligada, o Mercado volta a ser vitrine com "Tenho interesse"

## [v1.90.3] — 2026-11-19

### Mercado de Cartas: mensagem própria quando não tem carta à venda
- **Mercado vazio:** em vez de "Nenhuma carta encontrada — tente outro nome ou jogo" (que parecia erro pra quem chegou pelo menu), aparece "Ainda não tem carta avulsa à venda" com o botão "Ver produtos da loja". A busca e o filtro de jogo somem enquanto não há o que filtrar
- **Busca sem resultado:** continua "Nenhuma carta encontrada", agora com o botão "Limpar busca"

## [v1.90.2] — 2026-11-19

### Liguinha no celular: comanda direto, atalho sem piscar e painel sem botão por cima
- **"Comanda" leva direto à comanda:** o atalho da tela do torneio abria a área do cliente lá no topo, e a comanda ficava embaixo dos pontos e dos campeonatos. Agora a tela já desce até ela
- **Atalho sem piscar:** enquanto confere se há comanda aberta, o atalho espera em vez de mostrar "Conta" e trocar pra "Comanda" na frente do jogador
- **Painel sem botão por cima:** no celular, o botão do assistente cobria a última linha das listas (ex.: "Voltar pro torneio" e remover jogador na Central da Liguinha). Toda tela do painel ganhou uma folga no fim pra rolar a lista acima dele

## [v1.90.1] — 2026-11-18

### Produtos: busca em cima, categorias inteiras embaixo (pedido do Maikon)
- **Busca ao lado do título:** no computador o "Buscar na loja…" sobe pra direita do "Todos os produtos"; no celular fica logo abaixo do título
- **Categorias numa linha só delas:** antes dividiam a linha com a busca e as últimas ficavam cortadas. No computador quebram em mais de uma linha, sem cortar nenhuma; no celular rolam de lado

## [v1.90.0] — 2026-11-17

### Home no modelo do Maikon: agenda, Mais vendidos e Novidades (chave nova, ligada)
- **Logo abaixo do topo:** os 3 cartões (Produtos pra jogar, Feito pra comunidade, Uma loja de quem joga) e a agenda **Campeonatos & eventos** (campeonato semanal, liga mensal e torneios especiais). A agenda aparece mesmo sem campeonato marcado, então some aquele bloco branco de "Nenhum evento agendado". Com campeonato marcado, o cartão do semanal mostra o próximo
- **Categorias só em Produtos:** na home elas apareciam repetidas
- **Mais vendidos:** os produtos que mais saíram no balcão e nas mesas nos últimos 3 meses (comanda estornada ou venda cancelada não contam). O site recebe só a ordem, nunca quantidade nem valor
- **Novidades e selo "Novo":** produto cadastrado nos últimos 30 dias ganha o selo verde "Novo" no cartão (na home e em Produtos) e entra em Novidades, os mais novos primeiro
- **Topo mais baixo:** a arte fica com 390px de altura (antes 448) e o título diminui um pouco
- **Cores do modelo:** fundo, textos, bordas, amarelo e os 3 azuis do topo seguem a paleta que o Maikon mandou
- Chave **home-vitrines** em Funcionalidades: desligada, a home volta a ser a da v1.87

## [v1.89.1] — 2026-11-17

### Telas que cabem no celular
- **Nada mais passa da borda no celular:** Busca de Cartas (a dica com os códigos), Anúncios (o botão de enviar banner), LGPD (os filtros de status), Termos e Privacidade (os botões do topo viram só ícone) e Financeiro (o filtro por origem rola de lado e a régua da meta não sai do cartão)
- **Classificação da liguinha no celular:** a tabela do painel do torneio usava letra de telão e cortava a coluna de pontos; agora diminui no celular e rola de lado se precisar. O nome do torneio ganhou linha própria (antes os botões espremiam em "Liguin…")
- **No tablet (menu lateral aberto):** Relatórios ("Gerar PDF"), Alertas (filtros) e Dashboard (busca das comandas) também passavam da borda
- **Botões flutuantes sem um em cima do outro:** o do assistente sobe um pouco e deixa o canto pra mão do Libras; o "+" do Frente de Caixa virou a pílula "Começar venda" no meio do rodapé, e não fica mais preso no fim da página
- **Aviso "Alarme sem som" no celular:** vira uma faixa vermelha logo abaixo da barra, e a tela desce pra dar lugar — antes flutuava em cima do logo, do sininho ou do título. No computador continua no alto, no meio
- **Aba do timer no celular:** parada, fica mais fina e um pouco transparente, pra não esconder a borda das listas

## [v1.89.0] — 2026-11-17

### Sininho com botão direito e pesquisa no menu
- **Botão direito num aviso do sininho** (ou o "⋯" no celular): **Ir até**, **Marcar como lida**, **Ignorar este tipo** e **Excluir**
- **Ignorar este tipo:** silencia avisos daquele tipo (ex.: todos de "Fila de espera") pra você. Eles continuam na lista, mas chegam já lidos, sem aviso no canto da tela e sem notificação do Windows/celular — vale pra todo aviso, inclusive o resumo do crediário. O aviso no canto também tem "Ignorar este tipo". Pra voltar a ser avisado, clique no tipo em "Ignorados", no fim da lista
- **Pesquisa no menu:** campo "Procurar no menu…" no topo (atalho **Ctrl+K** ou **/**). Enquanto você digita, aparecem só as telas que combinam, de todos os grupos, e entende apelidos ("fiado" acha Crediário, "pdv" acha Frente de Caixa, "pedido" acha Pré-vendas). Setas escolhem, Enter abre, Esc limpa. Com o menu recolhido, a lupa abre o menu já na pesquisa
- **Grupo da tela atual fecha também:** antes o grupo da tela aberta ficava preso aberto; agora fecha no título como os outros (fica um pontinho branco nele) e abre sozinho quando você entra numa tela de outro grupo

## [v1.88.0] — 2026-11-17

### Menu do painel mais prático e avisos de pedido pra equipe (duas chaves novas, ligadas)
- **Menu com rolagem própria:** no computador o menu lateral fica preso na altura da tela e rola sozinho, com uma barra fina — antes ele esticava a página e o Sair ficava lá embaixo
- **Grupos que abrem e fecham** (chave `menu-lateral-enxuto`): Catálogo, Clientes, Financeiro, Eventos e os outros abrem no título; fica aberto o "Dia a dia" e o grupo da tela atual, e o que você abrir fica lembrado no aparelho
- **Rodapé numa linha:** usuário, Ver Loja, tema e Sair cabem numa linha só, sobrando espaço pros itens
- **Sininho no painel** (chave `avisos-pra-equipe`): no topo do menu (e na barra do celular), com o número de avisos não lidos; ao clicar, a lista com "Marcar todos como lidos", e cada aviso leva à tela certa. A aba do navegador mostra "(2)" quando tem aviso novo
- **Aviso na tela quando chega pedido:** com o painel aberto, pré-venda nova, cliente na fila de espera e Pix pago pelo site aparecem no canto da tela com "Abrir"
- **Operador também recebe:** os avisos de pedido e Pix do site, que iam só pro admin, agora vão também pra quem tem Pré-vendas no perfil (e o de Pix de comanda, pra quem tem Comandas)
- **Novos avisos:** cliente que entra na fila de espera pelo site e Pix de pedido do site pago ("separe o pedido")
- **Pré-vendas com número no menu:** quantos pedidos ainda falta cobrar ou entregar (um por pedido, não por item)

## [v1.87.1] — 2026-11-17

### Liguinha e comanda juntas (pedido do Maikon)
- **Corrigido:** quem saía da tela do torneio pra ir à comanda tocava em "Desistir" (o botão tinha o ícone de sair e perguntava "Sair do torneio?") e ficava fora do torneio de vez — nem o código nem o "Estou aqui" deixavam voltar, e o organizador não tinha como desfazer
- **Atalho pra comanda no topo da tela do torneio** ("Comanda", ou "Conta" sem comanda aberta): ir lá e voltar pelo "Abrir o torneio" não tira ninguém do torneio
- **"Desistir" virou "Abandonar torneio"**, com outro ícone e um aviso de que pra ir à comanda não precisa abandonar
- **Voltar pro torneio:** quem saiu sem querer volta com um toque (ou entrando de novo pelo código / "Estou aqui") e joga a partir da próxima rodada; as partidas já jogadas ficam como estão. Vale até o organizador encerrar
- **Painel do organizador:** botão "Voltar pro torneio" em quem saiu

## [v1.87.0] — 2026-11-16

### Página inicial que vende (chave nova, ligada)
- **Topo no modelo do Maikon:** título bem grande e legível (72 px no computador) "Prepare seu próximo **grande jogo**!" no lugar do nome da loja (que segue no menu), o texto do que a loja tem e os botões **Explorar produtos** e **Ver campeonatos**; o mascote (a logo de Personalizar Site) à direita, aparecendo só depois que a configuração chega — sem piscar a nuvem antes (no celular ele sai, pra os produtos aparecerem logo)
- **Cabeçalho em 3 tons de azul:** faixa de aviso mais escura (em todas as páginas da loja), menu e topo no azul da marca com os anéis de fundo — num tom só eles "ficavam grudados"
- A busca fica em Produtos (o modelo do topo não tem busca)
- **Logo abaixo do topo:** atalhos das categorias e as vantagens da loja (parcelas no cartão, retirada na loja, pontos) — sem "% OFF no Pix", que desde a v1.86.1 o pedido do site não cobra
- **Produtos sobem:** a vitrine vem antes dos avisos e dos torneios; sem torneio marcado, a seção de torneios some (antes mostrava "Nenhum evento agendado")
- **"+ Sacola" no cartão de produto** (home e Produtos): põe na sacola sem abrir o produto, com aviso e atalho "Ver sacola". Produto com tamanho/cor continua abrindo a página dele
- **Catálogo maior no computador:** a home e Produtos passam a 3 colunas, com foto maior e letras maiores no cartão (nome, preço, parcelas); títulos, categorias e vantagens também crescem
- **Cartão novo, no modelo de catálogo do Maikon:** fundo da foto colorido pelo selo (promoção, pré-venda, destaque), selo amarelo, "CATEGORIA · SUBCATEGORIA", descrição curta, "X% OFF no Pix · R$" e o botão **Adicionar**; o cartão inteiro abre o produto. Avaliação em estrelas e favoritos do modelo ficam de fora (a loja não tem esses dados)
- **Produtos:** filtros em pílula à esquerda e "Buscar na loja…" à direita na mesma linha; uma grade só (antes um bloco por categoria, com linhas quase vazias)
- **Página do produto:** foto bem maior no computador e botão **Ampliar** (abre a foto original na tela toda; fecha no clique ou Esc) — pra ver os detalhes das figures
- **Animação ao pôr na sacola:** a foto do produto voa até a Sacola do menu, que dá um pulinho (no cartão e na página do produto). Quem pede menos movimento no sistema vê só o pulinho
- Busca de Produtos sem acento: "pokemon" acha "Pokémon"
- **Chave em Funcionalidades:** "Home que vende" (ligada). Desligar volta tudo como antes (nome da loja no topo, um azul só, torneios primeiro, 3 cartões curtos, 4 colunas, "Ver produto" no cartão)

## [v1.86.1] — 2026-11-13

### Desconto só quando o Maikon escolher
- **Mudou:** o Pix do pedido do site volta a cobrar o **preço cheio**. Um pedido de pré-venda saiu R$ 41,22 mais barato sem ninguém pedir: era o "% no Pix" da vitrine (3% em Pokémon, 5% em alguns produtos, 5% padrão da loja) entrando sozinho no QR. Desconto agora só o que o Maikon der na finalização ("Registrar pagamento", fechar comanda, caixa)
- A chave "Pix do pedido do site com o desconto da loja" passa a nascer **desligada**; o jeito de antes continua em `/admin/funcionalidades`
- **Corrigido:** na ficha do cliente (Usuários → Caixa e Comandas) a venda com desconto mostrava os itens com preço cheio e o total já descontado, sem dizer por quê — parecia soma errada. Agora aparecem "Soma dos itens" e a linha do desconto (na venda que veio do Pix do site: "Desconto do Pix")
- Dados: as categorias Pokémon e One Piece ficaram com 0% no Pix e os produtos delas sem % própria (feito direto no banco em 13/11)

## [v1.86.0] — 2026-11-07

### Procedures, funções e triggers no PostgreSQL (PIM IV, etapa 7)
- **Novo (banco):** o `updated_at` das 12 tabelas que o têm agora é carimbado por trigger, sem depender do código
- **Novo (banco):** trigger de auditoria do estoque — toda mudança em `stock_quantity` (produto ou variação) grava antes/depois/diferença em `estoque_movimentos`
- **Novo (banco):** funções `fn_estoque_baixo`, `fn_fechamento_comandas` (dia de Brasília, estornadas fora, pagamento dividido) e `fn_saldo_crediario`, e a procedure `pr_manutencao_banco` (limpa sessões mortas e movimentos antigos)
- **Novo (API):** `/api/relatorios/banco/*` expõe esses relatórios só para leitura; a manutenção (POST) é só do dono. No SQLite de desenvolvimento respondem 501
- Nenhuma regra de venda, estoque ou crediário muda: é tudo aditivo. Volta: `scripts/reverter-procedures-triggers.sql`
- CI: `tests/sql/procedures-triggers.sql` roda no Postgres real (dentro de um ROLLBACK)

## [v1.85.0] — 2026-11-07

### Fechar o modal de venda não perde mais nada
- **Novo:** o fechamento de comanda e a Nova Venda do caixa guardam o que já foi marcado (pagamento, desconto, divisão, carrinho, cliente). Dá pra fechar por **Esc**, **clique fora** ou X e voltar: tudo reaparece, até depois de recarregar a página. O clique fora não fechava justamente porque a tela perdia tudo; agora perde nada
- A comanda guarda o rascunho dela (um por comanda); a Nova Venda mostra "Venda em andamento recuperada" com o botão **Começar do zero**. O rascunho some quando a venda/comanda é confirmada ou cancelada e vence sozinho em 12 horas
- O carrinho recuperado guarda só produto e quantidade: preço e estoque vêm sempre da lista de agora, e produto sem estoque sai do carrinho
- Com modal dentro de modal, o Esc fecha só o de cima
- Os botões de confirmar mostram a forma de pagamento ("Confirmar venda · Pix", "Confirmar · Dinheiro"), pra um clique distraído não gravar a forma errada
- Fechar comanda usa os mesmos ícones do caixa (Pix, dinheiro, cartão, crediário, pontos, cashback); antes todos tinham o ícone de cartão
- "Gerar QR Pix" ganhou linha própria e deixou de quebrar o texto em três linhas
- **Corrigido:** a janela de escolher tamanho/cor (venda de camiseta e outros produtos com grade) era **transparente** — usava variáveis de cor que não existem no projeto, e o texto do assistente aparecia por trás. Agora tem fundo, e o Esc fecha só ela (o assistente de venda continua aberto)
- **Corrigido:** os atalhos de teclado do painel (D, P, E, U, C, F, R, A) trocavam de tela com um modal aberto e sem foco num campo — digitar o nome de um produto sem clicar na busca tirava o caixa da venda. Com modal aberto eles ficam quietos
- **Celular:** o botão de confirmar de "Fechar comanda" agora fica fixo no rodapé (antes ficava abaixo da dobra e era preciso rolar); na Nova Venda, produtos e carrinho se empilham (antes ficavam em duas colunas espremidas, com o nome do produto quebrando em três linhas)
- O aviso "Venda em andamento recuperada" usa a cor de alerta do tema (legível no claro e no escuro)
- **Corrigido (celular):** na área do cliente o botão flutuante de Libras cobria a seta que abre os itens da comanda e, aberta, o preço do item; agora sobe acima da barra e a lista reserva margem à direita
- **Corrigido:** o "Complete seu cadastro" e a criação de usuário pelo admin não diziam ao navegador que era conta nova, e ele preenchia e-mail e senha com o login salvo da equipe (no aparelho da loja, o cliente novo via as credenciais do admin; e o admin podia criar usuário com a própria senha sem perceber). Os campos agora têm `autoComplete` de conta nova
- O WhatsApp da tela da mesa ganhou a máscara `(17) 99999-0000` (usa o mesmo formatador do resto do site e trata número colado com +55)
- "Abrir comanda" do painel, que no celular é só um ícone, ganhou nome acessível

## [v1.84.1] — 2026-11-07

### Tempo real das comandas que parava de atualizar
- **Corrigido:** ao trocar de tela (Painel → Estoque → Painel, ou cliente → outra página e voltar) a conexão em tempo real era derrubada no meio da troca e a tela nova ficava ouvindo uma conexão morta. O selo continuava dizendo "Conectado" e comanda aberta, item adicionado, Pix e fechamento deixavam de aparecer até o F5. Agora as telas dividem a mesma conexão e ela só é parada 1,5 s depois que ninguém mais usa
- O selo "Conectado/Desconectado" do painel passou a mostrar o estado real da conexão e, ao reconectar, a tela busca tudo de novo (pode ter perdido aviso no meio)
- Rede de segurança: se o tempo real cair de vez, a área do cliente (comanda e Pix) e o estoque buscam os dados de novo a cada 30 s e tentam religar — só enquanto desconectados, sem polling à toa
- Os avisos de cada tela são removidos ao sair (antes acumulavam e podiam repetir som e aviso)
- **Corrigido:** operador (não só admin) agora entra no grupo do painel em tempo real e pode fechar comanda e lançar item pelo hub — a regra do hub bate com a da API (`AdminOnly` = Admin e Operator). Antes o operador só via comanda nova depois de um F5

## [v1.84.0] — 2026-11-06

### Site no Google e na prévia do WhatsApp/Instagram
- Cada produto agora sai com título (nome e preço), descrição e foto próprios no HTML: o link mandado no WhatsApp mostra foto, nome e preço (antes: "Sistema de gestão da loja de Card Games" em todas as páginas)
- Dados de produto no padrão do Google (preço, estoque, foto, retirada na loja) e da loja física em José Bonifácio
- `sitemap.xml` com todos os produtos da vitrine e `robots.txt` apontando pra ele (painel e área do cliente fora da pesquisa)
- Imagem de prévia da loja (marca no azul do topo) e descrição nova da principal e de Produtos
- Fotos da prévia em JPEG leve com fundo branco (`?w=960&f=jpg`), que o WhatsApp aceita

## [v1.83.2] — 2026-11-06

### Segurança — custo e margem dos produtos fechados
- **Corrigido:** a vitrine pública (lista e página de produto) mandava junto o **preço de custo**, a **margem** e o estoque mínimo de cada produto — 97 de 105 produtos com custo preenchido, visíveis pra qualquer pessoa que abrisse o endereço da API. Agora visitante e cliente recebem só o que a loja mostra (preço, foto, estoque, promoção, "últimas unidades"); admin e operador continuam vendo o custo no PDV e no estoque
- Achado na revisão de como o site aparece no Google

## [v1.83.1] — 2026-11-06

### Manutenção — pacotes do .NET 10 em dia
- Correções da Microsoft de novembro: EF Core, autenticação e SignalR 10.0.13 → **10.0.14**
- Google Auth 1.78.0, QRCoder 1.8.1, WebPush 1.0.13 e SharpCompress 0.50.8 (versões menores)
- Conferência do .NET 10 em produção (só leitura): bancos, leituras públicas, fotos redimensionadas, tempo real, sessão, relógio e Swagger fechado — 20 de 20 ok; nenhum pacote com falha de segurança conhecida

## [v1.83.0] — 2026-11-06

### Pix do pedido do site com o desconto que a loja anuncia (chave nova)
- **Corrigido:** a loja mostra "R$ 35,91 no Pix · 10% OFF" e a sacola "No Pix R$ 225,05", mas o Pix gerado pelo site cobrava o preço cheio. Agora o QR do pedido sai com o desconto do Pix, pela mesma regra da vitrine: o percentual do produto, senão o da categoria, senão o da categoria pai, senão o padrão da loja (centavo pra baixo, a favor do cliente)
- A venda registrada quando o Pix cai sai com esse desconto, e o Vigia do sistema não acusa o Pix como "valor diferente do pedido"
- A tela de reserva confirmada mostra o valor que o QR vai cobrar
- **Chave em Funcionalidades:** "Pix do pedido do site com o desconto da loja" (ligada). Desligar volta o Pix do pedido pro preço cheio; QR já gerado continua com o valor que tinha. O "Homologar" (admin confirmando à mão) não muda: o desconto ali continua sendo o que o admin digita

## [v1.82.5] — 2026-11-06

### Balcão — desconto em R$ não aparecia (relato do Maikon)
- **Corrigido:** no PDV, desconto dado em **R$** entrava na conta (o total já saía com ele), mas não aparecia no recibo impresso, no recibo da tela, no detalhe da venda nem no histórico — só desconto em % era mostrado, e parecia que o desconto não tinha funcionado. Agora mostra "Desconto −R$ 5,00" (ou "Desconto (10%)" quando é em %)
- Conferido na API: comanda, balcão em R$ e balcão em % aplicam o desconto certo; o QR Pix da comanda com desconto já tinha sido corrigido na v1.82.3
- **Comanda aberta mostrando "-1min":** o tempo desde a abertura era contado pelo relógio do computador da loja, que está atrasado em relação ao servidor. Agora conta pela hora do servidor (a mesma correção do alarme da liga) e nunca fica negativo

## [v1.82.4] — 2026-11-06

### Fluxo do cliente no celular — o que apareceu no teste de ponta a ponta
- **Comanda:** o status saía "EMANDAMENTO" (agora "Em andamento") e a mesa "Mesa Mesa 3" quando o atendente digitava "Mesa 3"
- **Depois da reserva, "Minhas reservas"** abre direto na aba Reservas (abria em Pontos)
- **Tela de reserva confirmada:** mostra quanto fica o Pix; se o Pix não puder ser gerado, o aviso fica no cartão do Pix (antes sumia em 3 segundos)
- **Minha Conta › Reservas:** título "Pedidos" (era "Pré-vendas" mesmo pra produto com estoque), o total do pedido e o preço de cada item; "Separado · pague no Pix ou na retirada" no lugar de "Aguardando pagamento"
- **Inscrição em campeonato:** a janela mostra data, hora, valor (ou "Grátis") e vagas livres; quem veio da área do cliente volta pra ela ao fechar (ficava na página pública). Em Meus Campeonatos, torneio sem taxa aparece como "Grátis" (era "R$ 0,00")
- **Próximos Torneios:** campeonato de dia que já passou e ficou com as inscrições abertas não aparece mais como próximo
- **Mascote de IA** saiu também do topo da área do cliente e do rodapé da página principal (já tinha saído dos menus)
- **Avatar da conta** mostra o Pokémon escolhido no cadastro (era só a inicial do nome); na página do produto o nome da loja não fica mais cortado ("Santuário …")
- **Menu da loja:** visitante vê "Entrar / Cadastrar"; logado vê "Minha Conta" e vai direto pra área dele
- **WhatsApp** formatado "(17) 99999-9999" no cadastro, na edição dos dados e na Minha Conta
- **Libras** nas telas de entrar e cadastrar fica no canto esquerdo (a mão cobria o "Mostrar" da senha)
- Cartão de produto: "10% OFF" não quebra mais no meio da linha

## [v1.82.3] — 2026-11-05

### Comanda — QR Pix com o desconto (relato do Maikon)
- **Corrigido:** ao fechar a comanda, dar desconto (ex.: 5%) e clicar em "Gerar QR Pix", o QR saía com o valor cheio. Agora o QR e o valor da cobrança já levam o desconto
- Quando o Pix cai e a comanda fecha sozinha, ela fecha com o mesmo desconto (antes iria fechar sem ele, bagunçando o relatório)
- Se a comanda mudar depois do QR (item a mais, pontos tirados), o Pix pago não fecha ela sozinho: a comanda fica aberta e o admin recebe um aviso no sininho com quanto falta, pra fechar registrando o Pix já recebido e o restante

## [v1.82.2] — 2026-11-04

### Segurança — teste de vazamento de dados
- Testado no ambiente local com dois clientes de teste (A e B), tentando com o B ver ou mexer no que é do A, sem login e em rotas de admin. Seguro: decks, pedidos e Pix, cancelamento de pedido, notificações, anúncios e interessados do Mercado, comanda, crediário, perfil público, consulta de pedido LGPD, rotas de admin (403) e rotas de cliente sem login (401)
- **Corrigido — lista de inscritos de campeonato:** qualquer cliente logado conseguia ver, de cada inscrito de qualquer campeonato, se pagou, quando, como e quanto (e se tinha cobrança em aberto). Agora só o admin e o operador com permissão de Campeonatos, que são os únicos que usam essa lista
- **Corrigido — e-mail nos logs:** login (certo, errado e com erro), cadastro pelo site, pedido de nova senha e falha de envio de e-mail gravavam o e-mail no log do servidor. Agora o log grava só o código da conta (e nada, quando a pessoa ainda não é conhecida); o e-mail completo fica só na auditoria do banco, que é onde o admin consulta. O cadastro também deixou de gravar o nome. Fecha os alertas do CodeQL de "dado privado no log" e "log forjado com texto de fora" nessas linhas

## [v1.82.1] — 2026-11-04

### Site da loja — o mesmo menu em todas as páginas (pedido do Taino)
- **Produtos, página do produto e Sacola** ganharam o menu da página principal: faixa de aviso, Torneios, Produtos, Mercado de Cartas, Liga Mensal, Pontos, Minha Conta, Sacola e o menu do celular. Antes cada uma tinha a sua barra, só com o nome — no celular, quem entrava em Produtos não chegava em Torneios, Liga ou Minha Conta
- **Libras no menu em todas elas:** a mão flutuante do VLibras saiu também dessas páginas; o "Libras" do menu abre o painel
- A Sacola ganhou o botão de modo escuro, como as outras; na página do produto, o "Compartilhar" foi pra linha do caminho (Início › Produtos › categoria) — na barra, cortava o nome da loja
- Por dentro: o menu virou um componente só (`components/loja/MenuLoja.tsx`), usado pelas quatro páginas

## [v1.82.0] — 2026-11-04

### Página principal — topo num azul só, sem o mascote de IA, Libras no menu (pedido do Taino)
- **Um azul só:** a faixa de cima, o menu e o fundo do topo agora usam o mesmo azul escuro do menu (antes eram três tons)
- **Sem o mascote de IA:** o topo mostra fixa a arte "Santuário Nerd" (a nuvem com o patinho, que já está na pasta de imagens do site). Antes a página abria com ela e trocava pro mascote quando a configuração chegava. O mascote também saiu da barra de menu da página principal, de Produtos, da página do produto e da Sacola — fica só o nome
- **Menu preso no topo de novo:** a barra tinha duas posições ao mesmo tempo e ocupava espaço na página, sobrando um vão azul entre o menu e o texto (64 px). Agora ela fica fixa no topo, some ao rolar pra baixo e volta ao rolar pra cima, como foi desenhada
- **Libras no menu, sem a mão flutuante:** na página principal o botão do VLibras saiu do canto e ficou no menu (ícone ao lado da lua no computador, botão "Libras" no menu do celular). Os botões "Libras" do menu não abriam nada — procuravam o botão antigo do plugin — e agora abrem o painel. O plugin carrega sempre na página principal, mesmo pra quem desligou a mão nas preferências
- Menu do celular: os botões de baixo em duas colunas ("Minha Conta" quebrava e "Eventos" desalinhava) e o botão do menu ganhou nome pra leitor de tela

## [v1.81.0] — 2026-11-03

### Alarme da rodada — nunca mais mudo sem ninguém saber
- **Aviso "Alarme sem som":** o navegador não deixa a página tocar som antes de alguém clicar ou teclar nela. Painel aberto ou recarregado (F5, queda de energia) e sem ninguém mexer, o alarme do fim da rodada saía mudo e nada avisava. Agora aparece um selo **vermelho** "Alarme sem som — clique aqui pra ativar" (com um pontinho piscando se tiver rodada correndo); o clique libera o som e toca um bipe de confirmação
- Com o som liberado e rodada correndo, o selo fica discreto: **"Alarme pronto · tela acordada"**. Sem rodada, some
- O selo é pequeno e **dá pra arrastar** pela alça (⠿) pra onde não atrapalhe; o lugar fica guardado no computador
- **Tela do PC acordada:** com rodada correndo, o painel pede pro navegador não deixar a tela apagar nem o PC dormir (dormindo, nada roda e o alarme não toca). O navegador só segura isso com a aba do painel na frente — o selo avisa "deixe esta aba na frente" quando não está, e "a tela pode apagar — ver energia do PC" se o navegador não permitir

## [v1.80.1] — 2026-11-03

### Timer da rodada — o fim é do servidor (relato do Maikon)
- "O alarme está com delay de 2 minutos no PC, aí ele começa a apitar e para o restante": quando a conta de uma tela zerava, ela avisava o servidor que o tempo tinha acabado, e o servidor encerrava a rodada pra todo mundo. Com o relógio do PC fora da hora, era ele quem decidia o fim. Agora o servidor só encerra quando, pela conta dele, faltam no máximo 3 segundos — aparelho fora da hora não mexe mais na rodada de ninguém (somado à v1.79.7, que já faz as telas contarem pela hora do servidor)
- **Alarme no segundo certo, com o painel atrás de outra aba:** o Chrome freia os relógios da aba em segundo plano (depois de 5 min escondida, uma conferida por minuto), e o alarme do fim podia tocar até 1 min atrasado com o painel minimizado. A contagem agora roda num *Web Worker*, que o navegador não freia, e confere a cada 0,25 s (antes 1 s)
- **Hora do servidor sem o atraso da rede:** cada resposta com o relógio mede a ida e volta e desconta a metade (a mesma conta que os relógios de computador usam pra se acertar). Se o relógio do aparelho pular no meio da rodada (o Windows acertando a hora), a correção vale na hora
- **"Liga 5 timers ao mesmo tempo… começa a apitar":** liguinha que ninguém encerrou ficava com o relógio em "acabou" pra sempre, e o widget do balcão tocava o alarme de cada uma ao abrir o painel. Agora o widget só mostra o relógio de campeonato de hoje (ou de ontem) ainda aberto, e o alarme só toca sozinho até 10 minutos depois do fim

## [v1.80.0] — 2026-11-03

### Por dentro — crediário em camadas
- O controller do crediário (710 linhas que falavam direto com o banco em 24 pontos) ficou só com o HTTP (164 linhas). As contas — abrir à mão, listar, editar, receber pagamento e excluir — foram pro `CrediarioContaService` (com interface, em `Services/Crediarios/`), e salvar a configuração dos lembretes foi pro `CrediarioAvisoService`, que já cuidava deles
- A correção da v1.79.2 (item adicionado na edição soma na conta) foi junto pro serviço, e agora tirar o item também zera o bloco "Itens adicionados na edição"
- 13 testes das contas (pagamento parcial e total, split que passa do saldo, forma que não quita dívida, conta quitada, edição com item novo e com item tirado, exclusão) — antes só havia o da edição
- Nada muda pra quem usa: mesmas rotas, permissões, respostas e mensagens

## [v1.79.7] — 2026-11-03

### Liguinha e Campeonato — relógio certo e volta pro torneio (pedidos do Maikon)
- **Relógio da rodada sem atraso:** cada celular contava o tempo com o próprio relógio. Aparelho com a hora alguns segundos (ou minutos) fora mostrava outro tempo que o telão e os outros jogadores. Agora o servidor manda a hora dele junto e todas as telas — celular do jogador, telão e o timer do balcão — contam pela mesma hora
- **Voltar pro torneio:** quem saía da tela do jogo (abrindo a comanda pelo QR da mesa, fechando o navegador) via o campeonato em "Meus Campeonatos", mas não tinha como voltar pra mesa. O cartão do campeonato (na conta e na aba Torneios do perfil) ganhou o botão **"Abrir o torneio"**, que leva direto pra mesa, resultado e relógio

## [v1.79.6] — 2026-11-03

### Liga Mensal — sem brinde no topo também (pedido do Maikon)
- Saiu a frase **"Top 4 do mês ganha brinde."** do topo de `/liga`. Fica "Pontuação dos campeonatos da semana." — junto com a etiqueta tirada na v1.79.5, a página não fala mais em brinde

## [v1.79.5] — 2026-10-30

### Liga Mensal — sem a etiqueta "Brinde" no ranking (pedido do Maikon)
- No ranking de `/liga`, os 4 primeiros tinham a etiqueta **"Brinde"** atrás do nome. Saiu: fica só o nome, a posição colorida e os pontos

## [v1.79.4] — 2026-10-29

### Pré-venda — o cliente vê um Pix por pedido, não por item (relato do Maikon, 29/10)
- Em **Minhas reservas**, cada item aparecia num cartão com o seu próprio botão de Pix — parecia um Pix pra cada item, mesmo com tudo no mesmo pedido. Agora é **um cartão por pedido**, com os itens dentro e um botão "Pagar no Pix" com o total
- Quem ainda tem **mais de um pedido sem pagar** (feitos em dias diferentes, ou antes do "um Pix só") ganha o botão **"Pagar tudo num Pix só"**: junta tudo no pedido mais recente e abre o QR com o total. Mesmas regras do "Juntar" do admin: o Pix antigo é cancelado no banco conferindo se não foi pago, e pedido que acabou de ser pago fica separado
- Na mesma chave "Pré-venda: itens novos entram no pedido sem pagar"; desligada, o botão some

## [v1.79.3] — 2026-10-29

### Pedidos — tela mais rápida (relato de lentidão)
- Ao abrir a tela de pedidos, o sistema conferia **no Inter, ao vivo, o Pix de cada pedido aberto** — inclusive os já vencidos, que no Inter seguem "ativos" pra sempre. Com vários pedidos, a tela ficava esperando o banco responder um por um
- Agora o Pix **vencido** mostra o status gravado (o banco do cliente já não aceita aquele QR, e o robô continua conferindo os das últimas 24 h a cada 5 minutos). O que ainda está no prazo é conferido no máximo uma vez a cada 30 segundos
- A conexão com o Inter passa a ser **reaproveitada**: antes cada consulta lia o certificado do disco e abria uma conexão segura nova (o aperto de mão com certificado é a parte mais lenta). Vale pra tudo que fala com o Inter: Pix de pedido, comanda, crediário e campeonato, saldo e extrato
- A lista de pedidos já traz o **status do Pix de cada pedido**. Antes a tela fazia uma chamada a mais para cada pedido aberto (eram 15+ chamadas ao abrir). Agora só o Pix ainda no prazo é conferido à parte

### Por que cada chamada demora (medido em 29/10)
- Dentro do servidor, a API responde em **4 a 19 ms** e o banco roda a lista de produtos em **6,6 ms**. O tempo que o painel sente é o caminho: o servidor fica em **Boston (EUA)** e cada chamada sai do Brasil, passa pela Cloudflare e volta, **150 a 700 ms** por chamada. Por isso juntar chamadas é o que mais acelera a tela
- Script `deploy/logs.sh`: a busca com `--dias` voltava sempre vazia (o Docker não aceita "3d"); agora conta em horas

## [v1.79.2] — 2026-10-29

### Pré-venda — um pedido só por cliente (relato do Maikon, caso da Priscila)
- Quando o **admin lança a pré-venda** em nome do cliente (pedido do WhatsApp), os itens agora **somam no pedido sem pagar** que ele já tinha, igual ao carrinho do site: um Pix com o total e um "Registrar pagamento" só. Antes, cada lançamento virava um pedido com o seu próprio Pix e o pagamento tinha que ser registrado um por um
- Se o pedido aberto já tinha Pix, ele é cancelado no banco (conferindo se não foi pago) — mande o Pix novo, com o total
- Pedidos que já estão separados: na raia "A pagar", a gaveta do cliente ganha o botão **"Juntar num pedido só"**. Pedido cujo Pix acabou de ser pago (ou com o banco fora do ar) fica separado, e a tela avisa
- Na mesma chave de antes ("Pré-venda: itens novos entram no pedido sem pagar"); desligada, volta cada lançamento a ser um pedido

### Pedidos — busca por cliente
- Campo **"Buscar por cliente..."** em cima do quadro de pedidos, igual ao do crediário (nome ou WhatsApp, sem ligar pra acento)

### Pedidos — aviso de pré-venda nova
- Quando o cliente faz uma pré-venda pelo site, os admins recebem o aviso na hora: **sininho, notificação no celular e e-mail** ("Pré-venda nova: nome — itens e valor"). Antes só se sabia quando o Pix caía, pelo e-mail do banco

### Crediário — item adicionado soma na conta
- Ao editar a conta e **adicionar um item**, o valor total já soma o item (e tirar um item desconta). O campo continua editável pra acertar na mão
- O bloco "Itens adicionados na edição" passa a valer o que tem dentro: antes ficava R$ 0, e a lista mostrava o item sem a conta somar (conta do Pietro: R$ 248,50 em vez de R$ 298,00)
- Conta **vencida** volta a poder ser editada: a tela mandava o vencimento junto mesmo sem mudar, e o sistema recusava com "A data de vencimento não pode ser no passado"

## [v1.79.1] — 2026-10-29

### Pix da pré-venda — "O QR Code não é válido" (relato do Maikon)
- O Pix da pré-venda vale **1 hora** no banco. Passado o prazo, o sistema continuava devolvendo o **mesmo QR vencido** (no Inter ele segue "ativo"), e o banco do cliente recusava: "O QR Code não é válido". Acontecia com quem pagava depois, por exemplo com o código mandado no WhatsApp e pago no dia seguinte
- Agora, ao abrir o pagamento ou pedir o Pix de novo, um código vencido (ou que vence em menos de 5 minutos) é trocado por um **novo, com o total do pedido**. O que ainda está no prazo continua sendo reaproveitado
- Antes de gerar o novo, o sistema **confere e cancela o antigo no banco**, para nunca ficarem dois códigos pagáveis no mesmo pedido. Se o antigo acabou de ser pago, o pedido aparece como pago e não sai outro Pix. Se o banco não responder, também não sai outro (tente de novo em instantes)
- Comanda, crediário e campeonato já faziam essa troca; só a pré-venda não fazia

### Alertas do sistema — Pix vencido sem pagamento
- O Vigia não acusou esse caso porque nenhuma tela deu erro: o site entregou o código, e a recusa aconteceu no app do banco do cliente
- Novo alerta (aviso): **"Pix vencido sem pagamento"** quando o Pix de um pedido aberto venceu e o pedido não tem outro código válido. Mostra o valor e a hora em que venceu. Some sozinho quando o cliente paga, o Pix é trocado ou o pedido é cancelado; depois de 3 dias, o pedido aparece como "pedido parado"

## [v1.79.0] — 2026-10-27

### Por dentro — campeonatos em camadas
- O controller de campeonatos (1.018 linhas, metade delas falando direto com o banco e com o Inter) ficou só com o HTTP: a inscrição e o Pix da entrada foram pro `CampeonatoInscricaoService` (com interface), e os DTOs e o preenchimento do cadastro pra `DTOs/CampeonatosDtos.cs`
- A recusa de regra virou uma base comum (`RegraException`) com a tradução pra HTTP num lugar só (`RespostaDeRegra`), usada por pedidos e campeonatos
- 9 testes novos da inscrição (gratuito, pago, Pix reaproveitado, Inter fora do ar, lotado, inscrições fechadas, balcão desativado) — antes não havia nenhum
- Nada muda pra quem usa: mesmas rotas, respostas e mensagens

## [v1.78.0] — 2026-10-27

### Por dentro — pedidos do site em camadas (Clean Architecture)
- O controller de pedidos (`ReservationController`, 1.568 linhas que falavam direto com o banco) virou só a porta HTTP: 159 linhas que leem quem está logado, chamam o serviço e devolvem a resposta
- As regras foram pra quatro serviços com interface em `Services/Pedidos/`: criação (site, carrinho e admin), andamento (cancelar, retirar, quantidade, homologar, pagamento por fora), cobrança Pix e consulta
- Recusa de regra virou exceção com status (`PedidoException`), no mesmo padrão da Liga e da Liguinha; quem pede (`Ator`) vai como parâmetro, sem `HttpContext` dentro do serviço
- Nada muda pra quem usa: mesmas rotas, mesmas respostas, mesmas mensagens. Os 38 testes de pedidos passam sem mudar o que verificam

## [v1.77.0] — 2026-10-27

### Limpeza — site, loja e área do cliente sem o "jeito antigo" guardado
- Dez mudanças do site que estavam atrás de chave viram o jeito único (nenhuma foi desligada em produção): **"Agora não" no cadastro completo**, **fotos leves**, **topo e login novos**, **detalhes da home do Maikon**, **vitrine nova**, **página do produto e rodapé no azul**, **sacola nova**, **área do cliente nova**, **Minha conta organizada** e **telas de entrada unificadas**
- Saem as telas antigas de login, cadastro, primeiro acesso e recuperar senha, a sacola antiga, o carrossel e o cartão de produto antigos da home e da loja
- Nada muda pra quem usa. Tudo guardado na tag `arquivo/chaves-antes-da-limpeza`
- Ficam por enquanto: `pokemon-preferido` e `home-visual-uniforme` (v1.65+, ainda em observação)

## [v1.76.0] — 2026-10-27

### Limpeza — Liga e Liguinha sem o "jeito antigo" guardado
- Nove mudanças da Liga/Liguinha que estavam atrás de chave viram o jeito único (nenhuma foi desligada em produção): **ranking por jogador**, **relógio separado dos pareamentos**, **página nova da Liga Mensal**, **telão novo**, **animação de vitória/derrota**, **Central da Liguinha**, **Liga × Campeonato**, **botão "Pronto" na mesa** e **entrada em uma tela só**
- Saem a página antiga da Liga, o telão antigo, o cálculo antigo do ranking (que juntava jogadores pelo nome) e a escolha de deck no formulário de entrada (o deck se escolhe na tela do torneio)
- Nada muda pra quem usa. Tudo guardado na tag `arquivo/chaves-antes-da-limpeza`
- Fica por enquanto: `campeonato-separado` (v1.68.0, ainda em observação)

## [v1.75.0] — 2026-10-27

### Limpeza — pedidos e painel sem o "jeito antigo" guardado
- Cinco mudanças que estavam atrás de chave desde setembro/outubro viram o jeito único (nenhuma foi desligada em produção): **acesso do operador pelo menu**, **menu lateral no azul**, **telas do painel no azul**, **Pix do pedido consistente** e **pedido vira venda no pagamento**
- Nada muda pra quem usa: o código que sai é o caminho de volta que nunca rodou. Tudo guardado na tag `arquivo/chaves-antes-da-limpeza`
- A tela "Mudanças com volta" continua, com as chaves que ainda estão em observação

## [v1.74.0] — 2026-10-26

### Relatórios — vendas por subcategoria (pedido do Maikon)
- Em **Relatórios → Vendas**, cada categoria-pai (ex.: Cartas) mostra o total do mês e, aberta, as subcategorias (Pokémon, One Piece, Riftbound…) com os produtos de cada uma. O total do pai é sempre a soma das filhas; o que foi vendido direto no pai aparece como "(sem subcategoria)"
- Subcategoria com o mesmo nome em duas famílias fica no próprio grupo, pra não somar no pai errado
- Correção: venda avulsa **estornada** não entra mais no relatório de vendas (o resto do financeiro já tirava)
- Chave `relatorio-por-subcategoria` em Funcionalidades: desligada, volta a lista de antes

## [v1.73.0] — 2026-10-26

### Limpeza — sai o WhatsApp automático e o que o financeiro não usava
- Sai o **WhatsApp automático**: a ponte Evolution API, o n8n, a resposta por IA, a tela WhatsApp (caixa de conversas e QR Code) e a janela flutuante. Em 60 dias ele não mandou nem recebeu nenhuma mensagem pelo sistema
- Os **lembretes do crediário** continuam por app/push e e-mail; o botão "Pelo meu WhatsApp" (abre o seu celular com o texto pronto) continua igual
- Saem **Importar OFX** e o card do **Mercado Pago** (nunca usados): Contas a pagar/receber segue com o Inter sincronizando sozinho e o lançamento manual
- No servidor, os containers da Evolution, do n8n e o Redis deixam de fazer parte do deploy. Nada é apagado do banco: as tabelas do WhatsApp continuam lá, sem uso. Tudo guardado na tag `arquivo/whatsapp-v1.72.0`
- Ficam: Mensageria (é ela que o "Avisar fila" usa), fila de espera, Assistente IA do painel e Cartas TCG

## [v1.72.0] — 2026-10-26

### Pedidos — pagamento por fora sem dar como retirado (pedido do Maikon)
- Botão novo **Registrar pagamento** no card do pedido: pra quem paga adiantado por fora (dinheiro, cartão, chave da loja). A venda entra no Financeiro na hora e o pedido vai pra **"Pago · aguardando retirada"**, igual a quem paga o Pix pelo site — não some mais da tela
- Quando o cliente buscar, **Entregar** só registra a retirada (não lança a venda de novo). **Pagou e retirou** (o Homologar de antes) continua pra quem paga e leva na hora
- Se o pedido tem um Pix aberto, o sistema avisa e oferece cancelar o Pix antes — sem isso o cliente poderia pagar duas vezes
- A coluna **Vendas** da tela de Pedidos passa a se chamar **Reservas**
- Chave `pagamento-sem-retirada` em Funcionalidades: desligada, volta só o Homologar de antes

## [v1.71.0] — 2026-10-26

### Nota fiscal (NFC-e) sai do sistema
- A loja não vai emitir nota pelo sistema: sai o módulo fiscal inteiro — tela **Fiscal**, certificado A1, emissão de NFC-e no fechamento da comanda e no PDV (o checkbox "Emitir cupom fiscal" e o botão "Emitir nota fiscal" do histórico), cupom, **Notas Fiscais** no perfil do cliente, notas de fornecedor (SEFAZ) em Contas a receber, NCM/CEST/natureza de operação no cadastro de produto, os robôs de reenvio/alerta/XML e o alerta de NFC-e do Vigia
- Sai também a integração **Tenant-ERP** (estava desligada): o card em Integrações, a consulta IBPT e a "Análise inteligente" do Financeiro, que dependia dela
- Nada foi apagado do banco: as tabelas e colunas fiscais continuam onde estavam, só não são mais usadas. O módulo inteiro está guardado na tag `arquivo/nfce-v1.70.1` do repositório
- A imagem da API fica mais enxuta: sem a biblioteca de nota (Zeus/DFe), sem o BouncyCastle e sem o modo legado do OpenSSL, que só servia pra abrir o certificado A1. O certificado do Inter (Pix) é outro formato e segue igual
- Estorno de comanda e de venda avulsa não depende mais de cancelar nota antes

## [v1.70.1] — 2026-10-26

### Segurança — fora a autoridade certificadora eMudhra (emSign)
- A eMudhra teve as chaves privadas vazadas em 21/10/2026: com elas dá pra emitir certificado falso em nome do Inter, da SEFAZ ou de qualquer site. As raízes **emSign** saem da lista de confiança da **imagem da API** (o mesmo foi feito no servidor em 26/10). O build da imagem falha se sobrar alguma
- Conferido: Inter e demais sites com certificado comum seguem conectando igual

## [v1.70.0] — 2026-10-23

### Segurança — API no .NET 10 (LTS até nov/2028)
- A API sai do **.NET 8**, que perde as correções de segurança em **10/11/2026**, e vai pro **.NET 10** (runtime 10.0.13). Entity Framework, Npgsql, JWT, SignalR e Swagger nas versões do .NET 10
- Duas bibliotecas que vinham junto com o driver do MongoDB tinham falhas conhecidas (`Snappier` 1.0.0 — alta; `SharpCompress` 0.30.1 — média): presas nas versões corrigidas (1.3.1 e 0.48.1)
- Leitura do certificado A1 (NFC-e/SEFAZ) no carregador novo do .NET, com o caminho de reserva de antes; testes novos com certificado moderno, no formato antigo dos A1 e com senha errada
- A imagem da API passa a ser Ubuntu 24.04 (padrão do .NET 10); o ajuste do OpenSSL pros A1 antigos continua

## [v1.69.0] — 2026-10-23

### Pré-venda — um Pix só pro que ainda não foi pago (pedido do Maikon)
- Quem já tem um pedido de pré-venda **sem pagar** e fecha o carrinho de novo tem os itens novos **somados nesse pedido**: um Pix só com o total, em vez de um Pix por carrinho
- Se o pedido antigo já tinha um Pix gerado, ele é cancelado no Inter antes — **conferindo se não acabou de ser pago**. Pago, ou Inter fora do ar, os itens novos viram um pedido separado (nunca cobra duas vezes)
- Só junta pedido na mesma forma de pagamento (Pix com Pix, retirada com retirada) e que ainda não virou venda; o carrinho avisa quando somou
- Chave `pedido-pix-junto` em Funcionalidades: desligada, cada carrinho é um pedido com o seu Pix, como antes

## [v1.68.0] — 2026-10-23

### Campeonato separado da Liga (pedido do Maikon)
- Evento de modalidade **Campeonato** não roda mais junto da liguinha: no celular do jogador fica em **/campeonato/jogar** e o telão em **/campeonato/torneio**, com o nome e os links do campeonato ("← Campeonato", "Sou jogador" do campeonato, endereço certo pro código)
- A **Liguinha** (celular e Central do admin) mostra só liguinhas; a Central avisa que campeonato se abre pela tela de Campeonatos
- Código de campeonato digitado na Liguinha leva pra tela do campeonato; link antigo (/liga/...) de um campeonato vai sozinho pro endereço novo
- A pontuação já era separada: campeonato não soma na Liga Mensal
- Chave `campeonato-separado` em Funcionalidades: desligada, volta tudo junto como antes

## [v1.67.0] — 2026-10-23

### Liguinha — a "fotinha" do jogador é o Pokémon preferido (pedido do Maikon)
- No telão, na tela do jogador ("Você × oponente" e a comemoração), na Central do organizador e no ranking da Liga, a foto de cada jogador passa a ser o **Pokémon preferido** que ele escolheu na conta (animado no pódio e na comemoração, brilhante se ele escolheu assim)
- O **nome do deck** continua embaixo do nome — deck com nome livre não vira figura, o Pokémon sempre vira
- Quem não escolheu Pokémon continua com a figura do deck, como antes; desligar a chave `pokemon-preferido` também volta tudo pro deck

## [v1.66.2] — 2026-10-23

### Liguinha — lançar o resultado depois que o tempo acaba (pedido do Maikon)
- Quando o tempo da rodada acabava e alguém apertava **"Parar alarme"**, o relógio era zerado e a tela do jogador voltava pro "monte o setup": **sumiam os botões Venci/Perdi** e o organizador precisava dar "Iniciar" de novo. Agora a rodada guarda quando começou — parar o alarme ou zerar o relógio não tira mais a rodada de jogo (tela do jogador, Central, telão e "Estou pronto")

## [v1.66.1] — 2026-10-22

### Página inicial
- O "Nerd" do título volta pro **azul padrão da loja** (Cor principal em Personalizar Site — o mesmo azul do "NERD" da logo); o resto da home segue num azul só

## [v1.66.0] — 2026-10-22

### Página inicial — um azul só e letras no mesmo tamanho (pedido do Maikon)
- **Um tom de azul**: a faixa de aviso, o menu e o rodapé (antes eram três tons diferentes) ficam no mesmo azul; títulos, textos e botões da home saem todos do azul da marca ("Cor do topo" em Personalizar Site), sem o azul-céu e o azul-petróleo misturados
- **Topo mais justo**: sem os círculos atrás do mascote e sem o espaço vazio em cima (o mascote ganhou altura máxima)
- **Letras**: o título do topo um degrau menor, a chamada "Partidas, amizades…" no tamanho dos outros títulos e nenhum texto da home abaixo de 12px
- Chave `home-visual-uniforme` em Funcionalidades: desligada, volta a home de antes

## [v1.65.1] — 2026-10-22

### Operação
- **Mudança no script de atualização vale no mesmo deploy.** O `update.sh` baixa a versão nova de si mesmo no meio do deploy, mas continuava rodando a antiga — por isso a troca do nginx (v1.64.3) só aconteceu numa segunda passada. Agora, se o script mudou, ele recomeça com o novo (uma vez só, sem repetir o backup). Na volta pra uma versão antiga (`update.sh <commit>`) continua como antes, pra não cair num script velho que desfaria a volta

## [v1.65.0] — 2026-10-22

### Conta do cliente — "Qual o seu Pokémon preferido?" (pedido do Maikon)
- Logo depois de criar a conta, a Minha Conta abre perguntando **qual o seu Pokémon preferido**. Dá pra pular e escolher depois em **Trocar Pokémon**
- Busca por nome ou número da Pokédex (1140 Pokémon: as 1025 espécies, Megas e formas regionais), grade com os queridinhos e botão **Me surpreenda**
- **Versão brilhante** (shiny) e prévia animada antes de escolher
- O escolhido fica **animado ao lado da foto** na Minha Conta e no perfil público; **tocar nele faz carinho** (ele pula e sobe um coração)
- Não é o deck do torneio: o deck continua sendo escolhido na tela do torneio
- Chave `pokemon-preferido` em Funcionalidades: desligada, some a escolha e o Pokémon do perfil, sem apagar o que o cliente já escolheu

## [v1.64.3] — 2026-10-22

### Segurança
- **nginx 1.27.5 → 1.30.6** (a porta de entrada do site). Em 14/10 saíram correções de falhas graves no nginx (estouro de memória em `map`/`alias`/`rewrite`, falha de TLS); a linha 1.27 não recebe mais correção. Versão presa no número exato
- O deploy agora **troca o nginx de verdade** quando a versão muda no compose: antes ele só recarregava a configuração e o programa velho continuava no ar. Baixa a imagem antes, valida a nossa config com a versão nova e só então troca — cerca de 1 segundo em que conexão nova é recusada (medido: 1 pedido em ~250). Nos deploys seguintes volta a ser só recarga, sem nenhuma pausa

## [v1.64.2] — 2026-10-22

### Segurança
- **Node.js 20 → 24.22.1 (LTS)** no site em produção e no CI. Em 21/10 o Node.js corrigiu 10 falhas, entre elas uma que permite rodar código no servidor pelo descompactador Brotli (CVE-2026-111497) e duas que deixam passar certificado TLS de outro site. O Node 20 saiu de suporte em 30/04/2026 e **não recebe essa correção**. A imagem fica presa na versão corrigida (`node:24.22.1-alpine`), não numa "24" qualquer
- `frontend/.nvmrc` (24.22.1) e `engines` no package.json: mínimo 22.23.4 / 24.22.1 (as versões já corrigidas)

## [v1.64.1] — 2026-10-21

### Vigia do sistema — os últimos gatilhos da fila
- **Crediário sem lembrete**: um dos dias de aviso configurados (ex.: 3 dias antes, no dia, 3 dias de atraso) passou há 1 a 7 dias e o lembrete não chegou ao cliente — o robô não mandou, ou tentou e nenhum canal entregou
- **Rodada da liguinha parada**: o tempo da rodada acabou há mais de 30 minutos e ainda tem mesa sem resultado
- **Backup atrasado** (crítico): o backup diário não registra execução há mais de 26 horas. O `deploy/backup.sh` agora deixa um registro no banco quando termina (a API não enxerga os arquivos da VPS); falhar nesse registro nunca derruba o backup. A cópia no Google Drive (`backup-drive.sh`) tem registro próprio, gravado só depois do upload — se um dia ela for ligada e parar, o alerta é separado

## [v1.64.0] — 2026-10-21

### Vigia do sistema — gatilhos novos (Alertas do sistema)
- **Comanda aberta há mais de 12 horas**: comanda esquecida não entra no faturamento até fechar
- **Pix de comanda pago e a comanda continua aberta** (crítico): o cliente pagou e ninguém fechou
- **NFC-e rejeitada** pela SEFAZ (com o motivo) ou **pendente/em contingência há mais de 2 horas**
- **Torneio sem encerrar** há mais de 12 horas: a colocação não grava e a Liga Mensal não soma até encerrar
- **Robô parado ou falhando** (crítico): Pix, NFC-e, Inter, crediário, SEFAZ, XML fiscal e certificado agora "batem o ponto" a cada volta; se um para de bater ou falha 3 vezes seguidas, vira alerta com o último erro

### Operação
- **Fontes dentro do projeto** (Nunito e a fonte de videogame da liguinha, pelos pacotes @fontsource): o build não baixa mais nada do Google. Esse download falhava de vez em quando e já tinha derrubado o build do CI três vezes e um deploy — o visual não muda

### Segurança
- Biblioteca `follow-redirects` (usada pelo axios) atualizada pra 1.16.1 — alerta alto publicado hoje (cabeçalhos de login vazando em redirecionamento)

## [v1.63.1] — 2026-10-21

### Operação — o log não some mais no deploy
- Antes de apagar o container antigo na troca sem queda, o log dele é guardado na VPS (`/var/log/santuarionerd`, compactado, só o root lê, 30 dias). Até agora cada deploy levava o log embora — quando algo dava errado, não havia o que ler
- Busca: `bash deploy/logs.sh "texto"` procura no que está no ar e em todos os guardados (`--dias 30`, `--servico frontend`, `--erros`)
- Se guardar o log falhar (disco, permissão), o deploy segue normalmente

## [v1.63.0] — 2026-10-21

### Novo — Vigia do sistema (Configuração → Alertas do sistema)
- **Gatilhos automáticos**: a cada 10 minutos o sistema procura o que ficou torto e registra: Pix pago de pedido cancelado (reembolso pendente), pedido pago sem venda no Financeiro, venda travada no registro, Pix com valor diferente do pedido, estoque negativo e pedido parado há mais de 3 dias
- **Tela de alertas** com busca por texto (cliente, produto, tela, Pix), filtro por tipo e gravidade, "Rodar agora" e "Resolver". O que some se resolve sozinho; o que você resolve não volta a aparecer
- Críticos e avisos novos vão pro **sininho** dos admins (uma vez por caso, não a cada conferência)
- **Erro de tela**: quando uma tela do site quebra, em vez da página branca aparece "Algo deu errado nesta tela — Tentar de novo", e o erro vira alerta com a tela, a mensagem e quantas vezes aconteceu. É o que vai mostrar onde o sistema "cai"
- Chave `vigia-sistema` em Funcionalidades

### Segurança
- Frente de caixa: campos internos da venda (não baixar estoque, marcar como pedido do site) não são mais aceitos de fora — só o próprio sistema preenche

### Processo
- `docs/planejamento/BACKLOG.md` voltou a ser o backlog vivo, atualizado a cada versão (em andamento, esperando alguém, na fila, feito)

## [v1.62.1] — 2026-10-21

### Corrigido — telão e pódio no celular (Maikon)
- **Pódio cortava no celular**: os 3 cartões não encolhiam e a página ficava mais larga que a tela (cortava ao mexer no zoom). Agora dividem a largura, o sprite fica num tamanho que cabe no cartão (deck com dois Pokémon não invade o vizinho) e os textos diminuem no celular
- Classificação e mesas do telão também não passam mais da tela em celular estreito (320px); o selo PRONTO fica ao lado do nome sem empurrar a linha, e o relógio diminui um pouco em telas bem pequenas
- Na TV e no computador nada muda

## [v1.62.0] — 2026-10-21

### Pedidos do site no padrão de e-commerce — a venda conta no pagamento
- **Pagou o Pix, é venda**: o pedido do site entra no Financeiro na hora do pagamento, no dia certo, como **Pix** e pelo valor que o cliente pagou. Antes só entrava quando alguém clicava em "Homologar" na retirada — pedido pago e não retirado ficava fora do relatório
- **Preço congelado no pedido**: o cliente paga o preço que viu na hora de pedir, mesmo se o produto mudar de preço antes do Pix ou da retirada
- **Na retirada é só "Entregar"**: pedido que já virou venda não pede forma de pagamento nem desconto (o valor já entrou). Pedido "pagar na retirada" continua no "Homologar", que é quando ele vira venda
- Pedido pago de antes desta versão (ainda sem venda): o "Homologar" já abre com **Pix** marcado, não mais "Dinheiro"
- **Cancelar pedido pago** que já virou venda estorna a venda no Financeiro, cancela o pedido inteiro e devolve o estoque uma vez só; o valor ao cliente se devolve pelo Inter
- "Retirado" sem venda é recusado (era um jeito de o faturamento sumir); se o registro da venda falhar no pagamento, os admins recebem aviso no sininho e o "Homologar" resolve
- Proteção contra venda em dobro quando o Pix e o "Homologar" acontecem no mesmo instante
- Chave `pedido-venda-no-pagamento` em Funcionalidades: desligada, volta a vender só no "Homologar" (sem nunca vender de novo o que já virou venda)

## [v1.61.1] — 2026-10-20

### Corrigido — entrada na liguinha pelo celular (teste do Maikon)
- **Quem já está num torneio vê só o torneio dele**, com "Abrir →". Antes aparecia também o formulário de código com o botão "Entrar no torneio" apagado (parecia quebrado) — o jeito era deslogar e entrar pelo código
- **Quem não está em nenhum vê só o código**; depois de entrar, vai direto pra tela do torneio. Outro torneio: botão "Entrar em outro torneio com código"
- **Deck (o Pokémon que aparece no telão e na Liga) na tela do torneio**: quem entrou pelo "Estou aqui" ou foi adicionado pelo organizador agora escolhe ali, com o sprite de prévia; dá pra trocar até a 1ª rodada sair (depois, só quem ainda está sem deck)
- "Liguinha" no topo da tela do jogador agora é um link (parecia botão e não fazia nada)
- Chave `liguinha-entrada-simples` em Funcionalidades: desligada, volta a tela de antes

## [v1.61.0] — 2026-10-20

### Novo — botão "Estou pronto" na liguinha (pedido do Maikon)
- Quando os pareamentos saem, cada jogador vê no celular **"Estou pronto"**: monta o setup, coloca o Pokémon básico em campo e confirma. Dá pra desfazer, e mostra se o oponente já confirmou
- **Na Central**: "X de Y mesas prontas" com barra, quem está pronto e quem está montando em cada mesa, e **"Marcar mesa pronta"** pra quem está sem celular
- **Todas as mesas prontas → a Central avisa** com som, mensagem e o quadro em verde: aí é só clicar em "Começar rodada" (quem solta a rodada continua sendo o organizador)
- **Telão**: selo "PRONTO" ao lado de quem confirmou e a contagem de mesas prontas
- Bye não precisa confirmar, e mesa que ainda espera lugar na loja não segura o aviso
- O lançamento do resultado continua igual (cada um marca Venci/Perdi no celular e fecha quando os dois batem)
- Chave `liguinha-pronto-na-mesa` em Funcionalidades: desligada, volta a ser só "Começar rodada"

## [v1.60.0] — 2026-10-20

### Novo — métricas na Liga pública e na conta do jogador
- **Página /liga**: no topo, quantas etapas, jogadores e a média por etapa no mês; em cada linha da classificação, os títulos e o V-E-D com % de vitória nas partidas
- **Campeões das etapas** do mês ao lado da classificação, com o deck que venceu
- **Decks do mês** agora com títulos e % de vitória de cada deck (se as métricas não carregarem, fica a lista de antes)
- **Minha conta → Campeonatos → "Minha Liga"**: posição no mês ou na temporada ("2º de 43"), pontos, etapas, títulos, V-E-D, o **% de vitória com cada deck** que o jogador usou e as etapas jogadas com colocação e pontos. Pontos lançados à mão pela loja aparecem numa linha própria

### Corrigido
- **Pokémon do deck**: Ogerpon com máscara ("Cornerstone Ogerpon", "Ogerpon Wellspring", "Hearthflame") agora mostra a forma certa da máscara
- **/liga no celular** não rola mais pro lado

## [v1.59.2] — 2026-10-20

### Corrigido — compra do site paga depois de cancelada
- **Cancelar um pedido não pago derruba o Pix dele no banco.** Antes o QR continuava valendo: o cliente pagava um pedido já cancelado, o dinheiro entrava, o produto tinha voltado pro estoque e nada virava venda. Antes de derrubar, o sistema confere se o Pix não acabou de ser pago (aí o pedido fica pago e não é cancelado). Se o banco não responder, o pedido não é cancelado e aparece o aviso pra tentar de novo
- **Pix que cai num pedido cancelado não passa mais despercebido**: se ainda tem estoque, o pedido volta como pago e aguardando retirada; se não tem, os admins recebem no sininho "reembolso pendente" com o valor e o cliente
- **Carrinho com um item cancelado** volta a gerar Pix dos outros itens (só dos ativos e ainda não pagos)
- Todo cancelamento de pedido fica registrado na auditoria (quem cancelou e se foi a loja)
- Chave `pedido-pix-consistente` em Funcionalidades: desligada, volta tudo como era

## [v1.59.1] — 2026-10-20

### Segurança
- **Chaves da API do Pokémon TCG e da Riot fora do código**: estavam escritas no `appsettings.json`, que vai pro repositório público. Agora ficam vazias no arquivo e vêm só do `.env` da VPS (`POKEMON_API_KEY` e o novo `RIOT_API_KEY`). Em produção nada muda — a chave do Pokémon já vinha do `.env` (vazia) e a da Riot não é usada pelo código
- **`deploy/configurar-chave.sh`**: grava a chave nova no `.env` da VPS sem ela aparecer na tela nem no histórico (`bash deploy/configurar-chave.sh POKEMON_API_KEY`, cola a chave, depois o `update.sh` de sempre)

## [v1.59.0] — 2026-10-19

### Novo — deck salvo do jogador na Central
- Ao adicionar um cliente na aba **Jogadores**, aparecem os **decks salvos em "Meus decks"** dele (os do jogo do torneio primeiro, depois os mais recentes), com o Pokémon do deck — o mesmo deck que ele escolheria entrando pelo código no celular
- Dá pra escolher "Outro deck" e digitar; quem não tem deck salvo continua só digitando
- O deck escolhido fica ligado à conta do jogador e vai pro telão, pras mesas, pra Liga e pras métricas por deck

## [v1.58.0] — 2026-10-19

### Novo — Liga e métricas (Central da Liguinha)
- **Tela "Liga e métricas"** (botão no topo da Central): escolhe **Semana**, **Mês** ou **Temporada** e anda pros períodos anteriores
- **Resumo do período**: etapas, jogadores diferentes, média por etapa, novatos (primeira etapa na Liga) e o líder
- **Ranking completo** com pontos, etapas jogadas, títulos, vezes no top 4, V-E-D e % de vitória nas partidas, com o Pokémon do deck principal de cada um — os mesmos pontos da Liga Mensal
- **Campeões de cada etapa** do período, com o deck que venceu
- **Decks**: mais usados, quantos jogadores, títulos, V-E-D e % de vitória de cada um
- **Copiar pro WhatsApp**: o top 10 e os campeões das etapas num texto pronto pra colar no grupo
- Etapa lançada de fora entra nos pontos, nos campeões e nos decks; V-E-D e % só das jogadas no sistema (a de fora tem só a colocação)

## [v1.57.0] — 2026-10-19

### Corrigido — telas quebradas
- **Menu do topo da loja numa linha só**: entre 1280 e 1440px "Mercado de Cartas", "Liga Mensal", "Minha Conta" e "Ver Eventos" quebravam em duas linhas e o menu ficava desproporcional. Agora nada quebra; o "Ver Eventos" (que repetia o link Torneios) só aparece em tela bem larga
- **Minha conta sem o "corte" do lado**: o cartão branco ficava mais estreito que a tela e sobrava uma faixa azul com um degrau na direita. Agora ocupa a largura toda
- **Abas da Minha conta todas à vista no celular**: em duas linhas de três (antes a última sumia pra direita)
- **Nome e título no topo da Minha conta** voltaram a ser brancos no tema claro (saíam escuros em cima do azul)

### Mudado — entrada com um fluxo só
- **Cadastro, primeiro acesso pelo CPF, recuperar senha e o login do painel** agora usam a mesma tela do "Entrar" (painel da marca + formulário). Antes cada uma tinha um visual e parecia que o site mudava no meio do caminho
- **Entrar | Criar conta** no topo das duas telas; o primeiro acesso mostra os passos (1 CPF → 2 Senha); "Mostrar senha" em todos os campos de senha; aviso na hora quando a confirmação não bate
- Os links entre elas ficaram coerentes (entrar ↔ criar conta ↔ ativar pelo CPF ↔ esqueci a senha), mantendo pra onde a pessoa ia depois

### Mudança com volta
- Chave **"Entrada: todas as telas no mesmo visual"** em `/admin/funcionalidades`. Desligada, cadastro, primeiro acesso, recuperar senha e login do painel voltam ao cartão de antes

## [v1.56.1] — 2026-10-19

### Corrigido — Central da Liguinha
- **Liguinha paga: só joga quem pagou.** Jogador adicionado pelo painel entrava como presente com a cobrança Pix ainda pendente e era pareado sem pagar. Agora quem está devendo a inscrição não entra no pareamento (vale também pro check-in pelo celular), e quem entra pelo painel numa liguinha paga não vem marcado presente. Quem tem vaga firme (inscrito quando era grátis) segue jogando, com ou sem check-in
- **Vendas do campeonato pelo valor de cada inscrição**: "Arrecadado" e "A receber" somavam todo mundo pelo preço atual; se a entrada mudava depois das primeiras inscrições, o total saía errado. Agora soma o valor da cobrança de cada um, e cobrança em aberto conta como "a receber" mesmo pra quem tinha vaga firme
- **Etapa de fora não pode ser de amanhã**: dava pra lançar a etapa de amanhã e adiantar os pontos da Liga

## [v1.56.0] — 2026-10-19

### Novo — Central da Liguinha (painel, estilo Challonge)
- **Item novo no menu: Eventos → Central da Liguinha.** Todos os torneios num lugar só, com busca ("Procure seus torneios") e filtros (em andamento, inscrições, encerrados, cancelados); quem está rodando aparece primeiro, com "Rodada 2 de 4"
- **Números do mês no topo**: torneios acontecendo agora, etapas no mês, líder da Liga e quantos jogadores pontuaram; **a Liga do mês ao lado**, com os 10 primeiros
- **Criar torneio em um passo**: nome, dia, hora, jogo, melhor de 1/3, minutos por rodada, lugares e inscrição — já abre o check-in e cai na lista de jogadores
- **Cada torneio em abas**: Painel (o de sempre), **Jogadores**, **Rodadas** (todas as mesas de cada rodada, com sprite do deck e quem venceu) e **Classificação**
- **Adicionar jogador como no Challonge**: buscar cliente, **só pelo nome** (quem não tem cadastro vira cliente de balcão, igual ao caixa — ativa a conta depois) ou **vários de uma vez** colando a lista; quem chega na hora já entra presente
- **Lançar etapa de fora**: pra etapa jogada no papel ou em outro app. Cola a classificação (um por linha, do 1º ao último), confere quem já é cliente e quem vai ser cadastrado (dá pra ligar a outro cliente), e lança: vira torneio encerrado com a colocação de cada um e **soma na Liga Mensal** (10/7/5/3/1). A mesma etapa não entra duas vezes

### Novo — Liguinha × Campeonato, duas modalidades
- Ao criar (na Central ou na tela de Campeonatos) escolhe a **modalidade**:
  - **Liguinha**: semanal, no suíço — a colocação **soma na Liga Mensal**, que define prêmios e métricas
  - **Campeonato**: evento avulso — por enquanto **só inscrição e venda** (vagas, taxa, inscritos, pagos, quanto entrou e quanto falta receber); **não soma na Liga**
- A Central filtra por **Tudo / Liga / Campeonatos** e mostra a modalidade de cada evento. "Lançar etapa de fora" é sempre da Liguinha
- Tudo que já existia continua **Liguinha** (nada muda pra trás)
- **Preço da entrada por evento**: em cada liguinha (mesmo com mais de uma na semana) e em cada campeonato o Maikon escolhe **Grátis** ou **Paga** e o valor — o de sempre ou um a mais numa edição especial. Atalhos com os últimos valores usados; o preço aparece na lista e dá pra mudar depois ("Entrada R$ …" no topo do evento; quem já se inscreveu fica como estava)

### Mudança com volta
- Chave **"Liga × Campeonato"**: desligada, a Liga Mensal volta a somar todo evento com colocação, como antes
- Chave **"Painel: Central da Liguinha"** em `/admin/funcionalidades`. Desligada, o item some do menu e ficam as telas de antes (Campeonatos, Liga Mensal, Timers)

## [v1.55.0] — 2026-10-19

### Novo — animação de vitória e derrota na liguinha
- **Na tela do jogador (/liga/jogar)**, quando o resultado da mesa é confirmado (pelo oponente ou pelo organizador) aparece uma animação em tela cheia com o Pokémon do deck de cada um:
  - **Vitória**: o seu Pokémon pula, o do oponente desmaia (cai de lado e fica cinza), chuva de confete e "+3 PTS"
  - **Derrota**: o seu desmaia e o do oponente comemora, com uma frase pra animar pra próxima
  - **Empate**: os dois balançam, "+1 PT"
- **Fim do torneio**: a sua colocação — coroa pro campeão, ouro/prata/bronze e confete pro pódio, e um "valeu por jogar" pra quem ficou de fora
- Toca **uma vez por partida** (recarregar a página não repete); dá pra rever pelo botão "Ver a animação de novo"
- **A mesa mostra você vs oponente com os sprites** dos dois decks
- Quem liga "reduzir movimento" no celular vê o resultado parado, sem pulos nem confete

### Mudança com volta
- Chave **"Liguinha: animação de vitória e derrota"** em `/admin/funcionalidades`. Desligada, a tela do jogador volta a mostrar só o texto do resultado

## [v1.54.0] — 2026-10-19

### Novo — telão da liguinha com os sprites
- **Telão no estilo da Liga Mensal, feito pra TV**: topo no azul da loja com o nome do torneio e a situação (check-in aberto / rodada X de Y / encerrado) em letra de videogame
- **Relógio gigante** com barra de tempo: fica amarelo nos últimos 5 minutos e pisca "TEMPO!" quando acaba
- **Mesas com o Pokémon do deck de cada jogador**, quem já venceu marcado, empate, bye ("vitória automática") e "aguarda mesa" quando a loja tem menos mesas que jogadores
- **Classificação com sprite e deck**, V-E-D, aproveitamento dos adversários (desempate) e pontos; os 3 primeiros com ouro, prata e bronze
- **Pódio com sprites grandes** quando o torneio encerra, com coroa no campeão
- Numa TV 1920×1080 a rodada inteira cabe sem rolar, mesmo com 16 jogadores (relógio e mesas à esquerda, classificação à direita; com muita gente as mesas vão pra 3 colunas e a classificação pra 2); no celular fica tudo empilhado

### Mudança com volta
- Chave **"Liguinha: telão novo com os sprites"** em `/admin/funcionalidades`. Desligada, volta o telão de antes

### Corrigido
- **Rodapé (Política de Privacidade, Termos de Uso, Seus Direitos, cookies, contato) quase invisível**: o texto era cinza-claro fraco no azul-marinho e, no tema claro, virava cinza-escuro — sumia. Agora é branco bem legível nos dois temas e, no celular, os links ficam em duas colunas fáceis de tocar em vez de uma linha quebrada com "|" soltos

## [v1.53.1] — 2026-10-19

### Ferramenta interna (não muda nada no site)
- **Ensaio geral do campeonato** (`scripts/ensaio-campeonato.py`): roda no computador de desenvolvimento um dia de liguinha inteiro e confere cada regra — inscrição pelo site, check-in com um toque e pelo código, quem falta, loja com menos mesas que jogadores, pareamentos sem ligar o relógio, bye, sem revanche, resultado divergente resolvido pela loja, desistência, classificação (3/1/0 e OWP), telão e os pontos 10/7/5/3/1 na Liga Mensal. Rodar antes de cada evento: `python scripts/ensaio-campeonato.py --limpar`

## [v1.53.0] — 2026-10-16

### Mudado — painel (segunda parte: as telas)
- **Todas as telas do painel no azul da loja**: botões principais ("Abrir Comanda", "Começar venda", "Novo Produto"...), abas ativas, destaques, ícones e bordas de foco usavam o azul-claro antigo. A troca vale pro painel inteiro de uma vez, sem mexer tela por tela
- **Sem roxo no painel**: as marcas de status que eram roxas — **fila de espera, pré-venda, cartão de crédito, variações (tamanho/cor)** — agora são **azul-céu**, uma cor de status bem diferente do azul dos botões. "Pontos" na Frente de Caixa ficou no azul da loja
- **Tema claro com leitura melhor**: os tons claros usados como texto escurecem no fundo branco, e botão de fundo azul forte sempre com texto branco (no tema claro o texto do botão principal saía quase preto)
- O site dos clientes não muda nada (as cores dele já foram trocadas nas versões anteriores)

### Mudança com volta
- Chave **"Painel: telas no azul da loja"** em `/admin/funcionalidades`. Desligada, o painel volta ao azul-claro e ao roxo de status de antes

## [v1.52.0] — 2026-10-15

### Mudado — conta do cliente padronizada
- **Um topo só em todas as telas da conta** (Meus Decks, Configurações, Mercado de Cartas): barra no azul da loja, botão de voltar redondo e título branco. O "voltar" sempre leva pra um lugar fixo — antes cada tela voltava pra um canto (página inicial, área do cliente ou Minha conta)
- **Minha conta mais clara**: abas com nomes de cliente em pílulas que rolam — **Pontos, Compras, Reservas, Campeonatos, Crediário e Notas** (antes: Histórico, Torneios, Pré-vendas e "Dívida", espremidas); os pontos aparecem uma vez só, com quanto valem em reais, e a aba Pontos explica **como ganhar e usar**; "voltar" leva pra área do cliente; **Meus decks, Configurações e Sair da conta** juntos em "Mais"
- **Mercado de Cartas no visual da loja** (antes usava o visual escuro do painel admin). Quem chega pelo menu da página inicial sem login volta pra página inicial
- **Azul da loja em toda a conta**: o azul-claro antigo das telas de cliente (topo da Minha conta, botões, interruptores, sino de notificações) virou o azul do topo

### Corrigido
- **Títulos "Meus Decks" e "Configurações" sumiam**: texto escuro em cima do topo escuro (o tema claro forçava a cor). Agora ficam brancos
- **Nome do deck sumia no editor de deck**, pelo mesmo motivo

### Mudança com volta
- Chave **"Cliente: Minha conta organizada"** em `/admin/funcionalidades`. Desligada, volta a grade de abas antiga e o saldo repetido

## [v1.51.0] — 2026-10-15

### Mudado — painel (primeira parte: o "esqueleto")
- **Menu lateral do painel no azul da loja**, nos temas claro e escuro: logo de Personalizar Site (a cabeça do mascote), "Santuário Nerd · Painel", item da tela atual em **destaque branco**, selo "LIVE" em amarelo e o rodapé do menu (usuário, Ver Loja, tema, Sair) no mesmo estilo. Recolhido (só ícones) e no celular (barra e gaveta) também
- **Assistente de IA sem roxo**: botão flutuante, cabeçalho e balões no azul da loja
- O conteúdo das telas não muda nesta etapa — vem por partes, começando pelas mais usadas

### Mudança com volta
- Chave **"Painel: menu lateral novo"** em `/admin/funcionalidades`. Desligada, volta o menu branco/preto de antes

## [v1.50.0] — 2026-10-15

### Mudado — Sacola, área do cliente e cores
- **Sacola no visual da loja**: barra com a marca e "Continuar comprando", passos **Sacola → Reserva confirmada → Retirada na loja**, itens com foto maior (clicável), preço de cada um, e o **"+" trava no estoque** ("Só 2 em estoque")
- **Resumo ao lado** (no celular, embaixo): total, **quanto sai no Pix** e a economia, botão **Confirmar reserva** no azul do topo e "nada é cobrado agora"
- Tela de **reserva confirmada** no mesmo estilo, com o Pix opcional, "Minhas reservas" e "Continuar comprando"
- **Área do cliente** (`/cliente`, onde todo cliente logado cai): barra no azul da loja com o logo de Personalizar Site, **cartão de pontos dizendo quanto valem** ("1.250 pts — valem R$ 12,50 de desconto na comanda") e **6 atalhos**: Loja, Sacola (com a quantidade), Liga, Mercado, Meus decks e Minha conta. Comanda, Pix e campeonatos continuam iguais
- **Sem roxo nas telas de cliente**: roxo não é cor da loja. Selos de pré-venda, botões da sacola, do produto, do pagamento (`/pagar`), do crediário, do "Complete seu cadastro", da janela do Pix e do "Instalar App", e o topo das páginas de privacidade, termos e LGPD agora usam o **azul da loja**. (O painel admin segue igual por enquanto — lá o roxo marca status de reserva e fila.)

- **Próximos campeonatos na área do cliente**: os abertos e planejados em que a pessoa ainda não está, com dia/hora (Brasília), valor e vagas, e o botão **Inscrever-se** (abre a mesma inscrição da página inicial)
- **Liga: sprites dos decks do formato atual** — "Mega Lucario ex", "Mega Absol ex", "Mega Charizard X", "Mewtwo ex da Equipe Rocket", "Ho-Oh de Ethan", "Snorlax stall", "Chien-Pao ex" agora mostram o Pokémon (antes caíam no ícone de cartas). Se um nome não existe, a tela tenta o próximo candidato antes do ícone

### Corrigido
- **Quem não estava logado e tocava na Sacola
- **Cliente logado não achava os campeonatos**: a página inicial manda o cliente pra área dele, e a lista só existia na página inicial. Agora está na área do cliente
- **"Criar conta grátis" na página do produto levava pra ativação por CPF** (que é de quem já comprou na loja). Agora vai pro cadastro e volta pro produto; a ativação por CPF continua logo abaixo
- **Depois de entrar pela página do produto, o item não ia pra Sacola** — tinha que tocar em "Comprar" de novo. Agora vai sozinho era jogado pra página inicial sem aviso.** Agora aparece "Entre pra ver sua sacola" e, depois de entrar (ou se cadastrar), a pessoa volta pra sacola
- **Nome "Santuário Nerd" sumia no topo da área do cliente**: texto escuro em cima do fundo escuro (o tema claro forçava a cor). Agora fica branco
- O cadastro só volta pra páginas do próprio site depois de criar a conta (igual ao "Entrar" desde a v1.42.1) — um link malicioso não leva mais pra fora

### Mudança com volta
- Chave **"Loja: sacola nova"** em `/admin/funcionalidades`. Desligada, volta o carrinho de antes
- Chave **"Cliente: área do cliente nova"**. Desligada, volta a barra azul-petróleo, o cartão de pontos simples e os 2 atalhos

## [v1.49.0] — 2026-10-15

### Mudado — página do produto e rodapé
- **Página do produto** no visual da loja: barra com a marca e a **Sacola** (carrinho de reserva), caminho **Início › Produtos › Categoria**, foto com fundo suave, **preço com mais contraste** (antes em azul-claro), **"Últimas N unidades!"** quando o estoque chega no mínimo do produto e o botão principal no azul do topo (pré-venda continua roxa)
- Abaixo do botão, as **garantias da loja**: separado na hora, Pix ou na retirada, retire na loja
- **"Você também pode gostar"**: até 4 produtos da mesma categoria no fim da página
- **Rodapé geral do site** (links de privacidade, termos e LGPD) segue o **azul do topo** em vez do roxo-escuro — na página inicial vira a faixa final do rodapé azul, sem repetir o copyright

### Mudança com volta
- Chave **"Loja: página do produto nova e rodapé no azul"** em `/admin/funcionalidades`. Desligada, volta a página do produto e o rodapé de antes

## [v1.48.0] — 2026-10-15

### Mudado — vitrine mais vendedora
- **Página inicial**: o carrossel de destaques (que quase não andava) virou uma **grade de 8 produtos** — destaques primeiro — com **atalhos das categorias** mais cheias (levam pra loja já filtrada) e o botão "Ver todos os N produtos"
- **Cartão de produto novo** na página inicial e em `/produtos`: foto grande, selo (Pré-venda, Promoção ou Destaque), categoria, preço grande, **parcelamento no cartão**, **preço no Pix**, aviso de **"Últimas N!"** quando o estoque está acabando e o botão "Ver produto"
- **`/produtos`**: barra com a marca (cabeça do mascote + nome), título **"Todos os produtos"** com a quantidade em estoque e filtros no azul do topo
- **Botão Sacola** na barra da página inicial e da loja, com a quantidade de itens do **carrinho de reserva** que já existia

### Mudança com volta
- Chave **"Loja: vitrine nova"** em `/admin/funcionalidades`. Desligada, volta o carrossel na página inicial e a loja de antes

## [v1.47.0] — 2026-10-14

### Novo (do modelo do Maikon — só acréscimos, nada do que já existia saiu)
- **Faixa fina acima do menu** com a frase "Jogue, evolua e divirta-se — encontre tudo para sua próxima partida!" (o trecho antes do travessão sai em amarelo). O texto fica em **Personalizar Site → Faixa acima do menu**; vazio, a faixa some
- **Três cartões curtos** abaixo do topo: Produtos para jogar, Feito para a comunidade e Uma loja de quem joga (levam pra produtos, campeonatos e liga)
- **Chamada "Partidas, amizades e muita diversão"** com o botão **Quero jogar** antes do rodapé
- Cartão do produto mostra o **parcelamento no cartão** ("3x de R$ 8,30 no cartão"), com a mesma regra da página do produto

### Mudado
- Topo com os **cantos de baixo arredondados** e seta no botão principal
- **Rodapé no azul do topo**, com os mesmos contatos e links

### Ficou de fora (não existe no sistema hoje)
- Sacola/carrinho, estrelas de avaliação e selo "Novo" do modelo

### Mudança com volta
- Chave **"Página inicial: detalhes do modelo do Maikon"** em `/admin/funcionalidades`. Desligada, a página inicial volta a ser a da v1.46.1

## [v1.46.1] — 2026-10-14

### Mudado (pedido do Maikon)
- **Barra do topo**: a cabeça do mascote e o nome **Santuário Nerd** agora abrem a barra, à esquerda (como nas lojas grandes); os links ficam no meio e "Minha Conta" / "Ver Eventos" na direita. O logo cadastrado em Personalizar Site é o que aparece ali — o certo é a **cabeça**; o mascote inteiro vai em **Imagem do topo**
- **Login dos clientes** com os textos definitivos: "Sua próxima rodada", "Jogue, evolua e divirta-se", "Campeonatos todas as semanas", "Área do jogador", "Ainda não tem uma conta? Cadastre-se" e "Seus dados estão protegidos". O logo aparece no quadradinho amarelo
- **Ícone do app e da aba do navegador**: a cabeça do mascote 3D no azul (antes, o mascote desenhado)

### Mudança com volta
- Tudo segue a chave **"Site: topo novo e login dos clientes novo"**. Desligada, volta a barra com a marca no meio e o login antigo

## [v1.46.0] — 2026-10-14

### Novo
- **Página da Liga Mensal nova** (`/liga`): faixa no azul da loja com o título em fonte pixel, **pódio do top 3** (ouro, prata e bronze) com o **sprite em pixel do deck** de cada um, classificação com o deck de todo mundo e o selo de **brinde** no top 4, e o quadro **Decks do mês** (quantos jogadores usaram cada deck). Os meses viram botões
- Sprite do deck sai do nome digitado: "Charizard ex / Pidgeot ex" mostra os dois, "Lost Box" mostra o Comfey; deck com nome livre mostra um ícone de cartas

### Mudado
- Os decks de cada jogador na liga vêm do **mais jogado pro menos** (antes, ordem alfabética) — o primeiro é o que aparece no pódio

### Mudança com volta
- Chave **"Liga Mensal: página nova"** em `/admin/funcionalidades`. Desligada, volta a lista simples

## [v1.45.0] — 2026-10-14

### Novo (pedido do Maikon)
- **Topo da página inicial no azul royal**, com a etiqueta **"O ponto de encontro da comunidade TCG"** acima do título e anéis de fundo, como no modelo aprovado. A barra do topo acompanha o tom. Banners cadastrados continuam passando por cima, como antes
- **Login dos clientes novo** (`/entrar`): painel azul com a ilustração e o formulário ao lado — abas Entrar / Criar conta, "Mostrar" senha e "Esqueceu a senha?" à mão. Sempre claro, mesmo com o site no modo escuro. No celular o painel vira o cabeçalho. O login do painel (`/login`) não muda
- **Personalizar Site** ganhou 3 campos: **Imagem do topo** (a ilustração grande do topo e do login — o mascote), **Cor do topo e do login** e **Etiqueta do topo** (vazia = não aparece). Tudo continua editável sem precisar de atualização

### Pendente
- A imagem do mascote com o cajado ainda não chegou: até lá fica a nuvem "Santuário Nerd". Quando chegar, é só enviar em Personalizar Site → Imagem do topo
- Textos do painel do login provisórios — a confirmar com o Maikon

### Mudança com volta
- Chave **"Site: topo novo e login dos clientes novo"** em `/admin/funcionalidades`. Desligada, volta o topo azul-petróleo e o login antigo

## [v1.44.2] — 2026-10-14

### Mudado (bastidores)
- **Log da API enxuto**: o servidor escrevia ~1.300 linhas por hora numa manhã calma — o próprio sistema narrando cada pedido em 6 linhas — e o erro de verdade se perdia no meio. Agora cada mensagem ocupa **uma linha, com a hora**, e pedido só aparece quando merece: erro do servidor, barrado pelo limite de acessos, lento (2 s ou mais) ou recusado (400, 403, 409, 401 do login). Num teste com 20 pedidos: de ~120 linhas pra **3**
- A Evolution (WhatsApp, desligada desde 13/10) parou de encher o log com a pilha inteira de "conexão recusada" a cada consulta: vira uma linha
- Falha de envio de WhatsApp grava só o final do telefone (…2890), não o número inteiro
- Pra investigar um problema e ver todo pedido de novo: `LOG_ASPNETCORE=Information` no `.env` da VPS e `bash rollout.sh api` (troca sem queda)

## [v1.44.1] — 2026-10-14

### Segurança
- **postcss-selector-parser 6.1.2 → 7.1.6** (usado só na montagem do visual do site, pelo Tailwind): fecha 2 alertas do Dependabot (1 médio, 1 baixo) de travamento ao ler seletores CSS malformados. Conferido gerando o CSS do site antes e depois: saiu **idêntico, byte a byte**

## [v1.44.0] — 2026-10-13

### Mais rápido
- **Fotos leves**: as fotos de produto, banner, campeonato e anúncio vão pro site no tamanho em que aparecem na tela e em WebP. A página inicial baixava quase **4 MB** — 3,6 MB só de foto, PNGs de até 1,6 MB mostrados com 190 px — e agora fica abaixo de 1 MB. Exemplo real: a foto do booster Caos Ascendente caiu de **1,6 MB pra 78 KB**, sem diferença visível
- Vale pras fotos que já estão no site: nada muda no cadastro dos produtos nem no jeito de enviar foto
- Fotos dos cards abaixo da tela só carregam quando a pessoa rola até elas; o primeiro banner carrega antes de tudo

### Mudança com volta
- Chave **"Site: fotos leves"** em `/admin/funcionalidades`. Desligada, o site volta a mandar a foto original — na hora pra foto nova; quem já tinha visto a miniatura volta pra original em até 1 dia (ou na hora, limpando o cache da Cloudflare)

## [v1.43.0] — 2026-10-13

### Liguinha (pedidos do Maikon)
- **Soltar pareamentos sem ligar o relógio**: "Soltar pareamentos" só distribui as mesas; o relógio corre quando o organizador clica em **Começar rodada** — dá tempo de montar o setup. Com volta em "Mudanças com volta"
- **Lugares da loja** (padrão 24) na configuração do torneio: quem passar disso aparece como **aguardando mesa** e joga quando uma liberar — ninguém fica de fora da inscrição
- **Status do resultado** na tela do organizador: aguardando resultado → aguardando confirmação de Fulano → **Aprovado** / divergente
- **Check-in com um toque**: quem já está inscrito toca em **Estou aqui**, sem digitar código (o código continua valendo)

## [v1.42.1] — 2026-10-13

### Corrigido
- **Cliente preso no "Complete seu cadastro"**: quem abria a comanda pela mesa e digitava um e-mail que já tinha conta ficava travado no aviso, sem conseguir ver a comanda. Agora o aviso explica que o e-mail já tem conta e tem o botão **"Agora não"**: a pessoa segue usando a comanda e o aviso volta só na próxima visita. Conta que já tem e-mail chega com ele preenchido — falta só a senha
- **Loop ao abrir a comanda pela mesa**: quem já estava logado via o botão "Abrir comanda pela sua conta" e, embaixo, o formulário de nome/CPF/WhatsApp de novo. Preenchendo o formulário, caía em "conta protegida → entrar → volta pra mesa → formulário" sem fim. Agora, logado, a mesa mostra só o botão (com o nome de quem está logado) e um "Não é você? Sair". E quem entra pela conta protegida volta pra mesa com a comanda **já aberta**, sem mais um toque
- O "Entrar" só volta pra páginas do próprio site depois do login (um link malicioso não consegue mais mandar a pessoa pra outro site)
- **QR Code da mesa criava conta repetida**: cadastro antigo salvo com o 55 do país no WhatsApp ("+55 17 9…") não era reconhecido pela mesa, que abria uma conta nova, sem e-mail — era daí que vinha o pedido de cadastro pra quem já tinha cadastro. Agora a mesa acha a conta com ou sem o 55

### Mudança com volta
- O "Agora não" fica atrás da chave **"Cliente: Complete seu cadastro com Agora não"** em `/admin/funcionalidades`. Desligada, o aviso volta a ser obrigatório

## [v1.42.0] — 2026-10-13

### Segurança
- **Site atualizado pro Next.js 15 e React 19**: a base do site saiu da versão 14, que não recebe mais correções, e zera os alertas de segurança que restavam no Next (travamentos, desvio de requisições e cache). As bibliotecas de produção do site ficam **sem nenhum alerta conhecido**
- O otimizador de imagens segue desligado de propósito: nada no site precisa dele, e fechado é uma porta a menos

### Mudado
- Nada muda pra quem usa: as telas foram conferidas uma a uma depois da atualização

## [v1.41.4] — 2026-10-13

### Segurança
- **Gerador de PDF atualizado (jsPDF 2 → 4)**: fecha 2 falhas críticas e 8 altas. Súmula e extrato do crediário e os relatórios financeiro, de clientes, PDV, comandas, crediário e estoque saem iguais — conferido gerando cada um nas duas versões e comparando página por página

## [v1.41.3] — 2026-10-09

### Segurança
- **Falha crítica do Next.js fechada**: o otimizador de imagens do Next 14 permitia, em certas condições, que alguém de fora executasse comandos no servidor. Ele foi desligado e a rota bloqueada — as imagens das cartas passam a vir direto dos sites das cartas, sem diferença pra quem usa. A correção definitiva vem com a atualização pro Next 15
- **Next.js 14.2.5 → 14.2.35** (a última da versão 14): corrige falhas de travamento e de cache
- Bibliotecas do site atualizadas dentro da mesma versão (axios, postcss, nanoid, ws, form-data, js-cookie e outras), fechando 30+ alertas de segurança

### Mudado
- Mudança de configuração do servidor web (nginx) não pausa mais os pedidos: é aplicada com o site rodando, sem reiniciar. Configuração com erro é recusada e a anterior continua no ar

## [v1.41.2] — 2026-10-09

### Mudado
- **Backup antes de toda atualização**: antes de mexer em qualquer coisa, a atualização copia os bancos (clientes, comandas, pré-vendas, vendas do site, crediário). Se a cópia falhar, a atualização nem começa. Além do backup diário que já existia
- **Atualizar ficou mais simples**: quando uma mudança é aprovada no GitHub, a atualização se prepara sozinha e espera um "Aprovar" — dá pra aprovar pelo celular, na hora mais tranquila da loja. Cada atualização mede, pedido a pedido, se o site ficou fora do ar em algum momento

## [v1.41.1] — 2026-10-09

### Mudado
- **Atualização sem tirar o site do ar**: até agora, cada atualização deixava o site e o painel fora por uns 15 segundos — quem fechasse uma comanda ou finalizasse uma venda nesse instante via erro. Agora a versão nova sobe ao lado da que está no ar, só recebe clientes depois de responder que está pronta, e a antiga termina o que estava fazendo antes de sair. Se a nova não subir, a antiga continua no ar e nada muda. Dá pra atualizar com a loja aberta
- O telão e os celulares da liguinha só piscam a conexão e voltam sozinhos

### Corrigido
- **"Voltar pra versão anterior" não voltava**: a instrução de emergência do deploy trocava a versão, mas o script de atualização puxava a última de novo e desfazia a volta sem avisar. Agora é um comando só: `bash deploy/update.sh <versão>`
- Ao desligar, a API tinha só 10 segundos pra terminar o que estava fazendo (o padrão do Docker) e podia cortar uma venda no meio; agora tem 35

## [v1.41.0] — 2026-10-09

### Novo
- **Mudanças com volta** (Configuração → Mudanças com volta, só o dono): toda mudança grande do sistema passa a entrar com um botão de liga/desliga. Se algo novo der problema na loja, é só desligar e o sistema volta ao jeito antigo na hora, sem esperar atualização. Cada chave explica o que muda ligada e desligada, mostra quem mexeu e quando, e avisa quando chega a hora de revisar. Toda mudança fica na auditoria

### Corrigido
- **Cliente com "0 visitas" que comprou na semana**: o histórico do cliente contava só comanda fechada — quem compra no caixa (PDV) aparecia com 0 visitas, sem primeira nem última visita, mesmo com milhares de reais gastos. Agora visita é cada dia em que o cliente fechou comanda ou comprou no balcão (duas compras no mesmo dia são uma visita)
- **"Clientes ativos" do painel** também ignorava as compras no caixa: quem só compra no PDV contava como inativo. Agora conta os dois
- **Operador barrado em telas do próprio menu**: Liga Mensal, painel da liguinha, Pré-vendas, Mercado de Cartas, Mensageria, Contas a Pagar/Receber e o envio de imagens apareciam no menu do operador com a permissão certa, mas davam "Sem permissão". Páginas públicas (como a Liga Mensal do site) também davam erro pro operador logado. Agora seguem as permissões do perfil dele. Entra com volta: **"Operador: acesso às telas do próprio menu"**
- **Liga Mensal juntava jogadores com o mesmo nome**: dois "João Silva" viravam uma linha só e um deles perdia os pontos. Agora cada jogador tem a sua linha; um lançamento manual entra no jogador de mesmo nome só quando há um só (com homônimos, fica numa linha à parte em vez de chutar). Campeonato cancelado deixa de somar pontos. Entra com volta: **"Liga Mensal: ranking por jogador"**
- **Liga Mensal com ano inválido** (ex.: digitado errado no endereço) dava erro no servidor; agora responde com a mensagem do problema

### Mudado
- Liga Mensal reorganizada: a regra saiu da porta de entrada da API pra um serviço próprio, com 26 testes novos (pontuação, mês de Brasília na virada das 21h, desempate, homônimos, lançamentos manuais e o caminho antigo). Um teste novo confere que o torneio da liguinha, ao encerrar, soma certo na Liga Mensal
- Teste novo que falha se uma rota de admin for criada sem dizer qual permissão do operador abre ela
- O robô que vigia o site a cada 30 min passa a conferir também a página de um campeonato e as chaves de funcionalidade

## [v1.40.0] — 2026-10-09

### Novo
- **Liguinha: torneio suíço dentro do site** (fase 1). Substitui o app de fora que a loja usava:
  - **Organizador** (Campeonatos → Torneio): escolhe melhor de 1 ou 3 e o tempo de rodada, abre o check-in e recebe um código de 5 letras (ex.: C4YN2). Gera cada rodada com um clique — quem tem a mesma pontuação joga entre si, sem repetir adversário, e o bye vai pro último colocado. Vê o que cada jogador lançou, resolve divergências, registra desistência e encerra
  - **Jogador** (santuarionerd.com/liga/jogar, feito pro celular): digita o código, escolhe o deck (dos "Meus decks" ou digitando), vê a mesa, o oponente e o relógio da rodada, e lança "Venci / Empatei / Perdi". Se os dois lançarem igual a partida fecha sozinha; se divergirem, vai pro organizador
  - **Telão** (/liga/torneio/…): relógio grande, mesas e classificação ao vivo, sem login — dá pra deixar numa TV da loja
  - Tudo atualiza na hora em todas as telas, sem precisar recarregar
  - Classificação no padrão do Play! Pokémon: 3 pontos a vitória, 1 o empate, desempate pela % de vitórias dos adversários (OWP)
  - Ao encerrar, a colocação de cada um e o pódio são gravados e **a Liga Mensal soma sozinha** (10/7/5/3/1, como sempre)
- **Timer de campeonato**: ao criar um timer, a opção "É de campeonato?" liga ele ao campeonato do dia. No torneio, ele reinicia sozinho a cada rodada. Se o organizador não criar, o torneio cria um
- **Entrar com Google** (pronto, ainda desligado): botão "Fazer login com o Google" na tela de entrar e "Continuar com o Google" na mesa do QR Code (que já abre a comanda). Não precisa de senha nem de lembrar senha. Primeira vez cria a conta com o e-mail confirmado pelo Google; quem já tem cadastro com o mesmo e-mail é ligado a ele, sem duplicar. Depois de entrar, o site pede só o WhatsApp (e o CPF, se quiser). Só para clientes — a equipe continua com e-mail e senha. Ao ligar o Google a um cadastro que já existia, a senha antiga é apagada e as sessões abertas caem: como o cadastro pelo site não confirma o e-mail, alguém poderia ter criado conta com o e-mail de outra pessoa — assim fica só quem provou ser dona do e-mail. Liga quando o Client ID do Google for configurado no servidor
- **Bloqueio de conta por senha errada**: na 5ª senha errada seguida a conta trava por 1 minuto; se continuar, 5 min, 15 min e 1 hora. Acertar ou redefinir a senha destrava. O bloqueio é **por conta**, não por rede — no wi-fi da loja, um cliente errando a senha não trava ninguém mais. E o aparelho onde a pessoa já entrou antes nunca fica travado: quem tenta adivinhar a senha do Maikon não consegue bloquear o PDV dele. Trocar a senha desliga essa confiança em todos os aparelhos

### Corrigido
- **Falha de segurança no QR Code da mesa**: o login pelo QR Code achava a conta só pelo CPF, sem senha e sem conferir o WhatsApp — quem soubesse o CPF de um cliente entrava na conta dele (até de operador ou admin, se tivesse CPF) e ainda trocava o nome e o WhatsApp do cadastro. Agora:
  - conta com senha (e toda conta da equipe) não entra pelo QR Code: a tela pede e-mail e senha e, depois de entrar, volta pra mesa com o botão "Abrir comanda na mesa"
  - conta sem senha só entra se o WhatsApp for o do cadastro — e, se o cadastro tem CPF, o CPF também
  - o QR Code nunca mais muda nome nem WhatsApp de quem já tem cadastro
  - dados que não batem contam como senha errada: na 5ª a conta trava
- **Login e renovação de sessão limitados pro site inteiro**: o limite contra força bruta valia como um balde só — 5 logins, cadastros ou renovações de sessão por minuto somando TODOS os clientes. Num teste com 24 jogadores entrando juntos, 16 eram barrados; e a renovação automática de sessão disputava esse mesmo balde. Agora o limite é por IP (30/min pra login e cadastro) e a renovação de sessão tem o seu próprio (120/min)
- **Loja inteira dividindo o mesmo limite de uso**: o limite geral (300 requisições/min) contava por IP, e no wi-fi da loja o PDV, as comandas e os celulares dos clientes dividiam o mesmo IP. Agora cada usuário logado tem o seu; por IP só quem não está logado. Testado com 48 jogadores num torneio de 6 rodadas, todos no mesmo IP, sem nenhum bloqueio
- **Mensagem pra "quem está em lista de espera" não chegava a ninguém**: quando a lista de espera virou a fila de pré-venda, os nomes foram pra fila nova, mas a mensageria continuou lendo a lista antiga (vazia). Agora ela lê a fila de pré-venda (só de produtos em pré-venda ativos)
- **Erro no carregamento das telas do admin** (só aparecia no console): o menu lateral lia o perfil antes da hora e o React refazia a tela inteira. Corrigido junto com o aviso do tema claro
- **Valores com ponto em mensagens do servidor**: o servidor de produção roda sem idioma configurado e escrevia dinheiro no formato americano — o cliente recebia "R$ 30.00" no WhatsApp e no e-mail do crediário, e o mesmo valia pra mensagens de erro na tela (crediário, cashback, desconto, Pix), e-mail de inscrição em campeonato e respostas do assistente. Agora todo texto pra pessoas sai "R$ 1.234,56". O Pix e a nota fiscal continuam com ponto, como os sistemas deles exigem. Achado pelo CI novo, que roda os testes no Linux

### Removido
- Código sem uso: a lista de espera antiga (8 rotas — o contador de fila de pré-venda do painel continua no mesmo endereço), a consulta antiga de crediário do cliente (`/api/crediarios/meu`), 26 chamadas do site que nenhuma tela usava e 14 migrations do banco (18 arquivos) que nunca rodavam (o banco é preparado pelos arquivos de SQL de inicialização)

## [v1.39.5] — 2026-10-07

### Mudado
- **Inicialização do banco organizada**: o arquivo de partida do servidor tinha 1.475 linhas, quase 900 delas de SQL que prepara o banco a cada início. O SQL foi pra arquivos próprios (`postgres.sql` e `sqlite.sql`) e o registro dos serviços pra outro arquivo — o de partida ficou com 426 linhas. Sem mudança visível
- **Fim de uma armadilha antiga**: um `{` ou `}` nesse SQL (até num comentário) impedia o servidor de subir. Agora o SQL roda direto no banco e as chaves não quebram mais nada
- Teste novo: a preparação do banco roda duas vezes seguidas sem erro e cria o admin uma vez só

## [v1.39.4] — 2026-10-07

### Mudado
- **Chamadas à API organizadas por assunto**: o arquivo com todas as chamadas do front ao servidor tinha 1.826 linhas. Agora é uma pasta com um arquivo por assunto (crediário, comandas, vendas, fiscal, relatórios etc.). Nenhuma tela muda — só fica mais fácil achar e mexer

## [v1.39.3] — 2026-10-07

### Mudado
- **Fuso de Brasília num lugar só no servidor**: a regra de "que dia é hoje em Brasília" estava copiada em 11 arquivos (relatórios, financeiro, comanda, PDV, fiscal, liga mensal, crediário, e-mail). Agora é uma só. Sem mudança visível — evita que uma cópia fique diferente das outras. A emissão de NFC-e passou a usar a mesma regra, que também funciona se o servidor rodar em Windows

## [v1.39.2] — 2026-10-07

### Corrigido
- **Valores com ponto no lugar da vírgula**: algumas telas mostravam "R$ 12.50" — valor de inscrição de campeonato (admin e página pública), total das notas fiscais, crédito/débito de saldo do cliente, documento da LGPD e conversão de preço das cartas

### Mudado
- **Dinheiro com separador de milhar em todo o sistema**: valores a partir de mil aparecem como "R$ 1.234,56" (antes "R$ 1234,56"), igual aos PDFs. Toda formatação de dinheiro e de "hoje" passa por um lugar só — eram 17 cópias da mesma função e cerca de 100 formatações escritas à mão

## [v1.39.1] — 2026-10-07

### Mudado
- **Site mais leve**: o ícone do site (o mascote) era uma imagem de 428 KB baixada em todas as páginas, mostrada com no máximo 56 pixels. Agora há versões no tamanho certo — o favicon tem 2 KB e a imagem das telas, 9 KB. O logo da página inicial era um SVG de 139 KB com uma imagem embutida; virou WebP de 39 KB. Na primeira visita são cerca de 500 KB a menos, o que pesa no celular com internet fraca
- **Ícone do app no celular**: o app instalado usava como ícone o logo retangular (1600×900) declarado como quadrado, o que podia sair distorcido. Agora usa o mascote em 192 e 512 pixels, com uma versão própria pra Android (com margem, que não é cortada) e outra pro iPhone (o iPhone não aceitava o ícone em SVG que estava configurado)
- **Ícone das notificações push**: era a imagem de 1600×900; agora é o mascote em 192 pixels

### Removido
- Imagens sem uso: `maikon-avatar.png`, `logo-sidebar.svg`, `icon-maskable.svg` e as versões pesadas do logo

## [v1.39.0] — 2026-10-07

### Corrigido
- **Venda de reserva gravada com forma de pagamento inválida**: na homologação de pré-venda, escolher Débito ou Crédito gravava os textos "Débito"/"Crédito" em vez dos códigos que o resto do sistema reconhece. Essas vendas ficavam fora da contagem de cartão do painel e apareciam como forma desconhecida nos relatórios por forma de pagamento. Havia 24 vendas assim (R$ 9.153,40) — são corrigidas sozinhas no deploy. A validação agora fica no registro da venda, então nenhum caminho consegue gravar forma inválida de novo

### Mudado
- **Formas de pagamento num catálogo único**: a lista de formas (e as regras de cada uma — precisa de cliente, gera pontos, quita crediário) estava copiada em vários lugares do sistema. Agora vem de um catálogo só, no servidor e no painel, com um teste que impede os dois de divergirem. Os nomes ficaram padronizados: "Crediário (30 dias)" virou "Crediário" (o prazo é escolhido na hora), "Pontos de Fidelidade" virou "Pontos" e "Cashback (Saldo)" virou "Cashback"

## [v1.38.2] — 2026-10-06

### Corrigido
- **Botões de liga/desliga quebrados pelo sistema**: cada tela tinha o seu feito à mão. No Fiscal a bolinha escapava do trilho quando ligada; em Configurações e no formulário de produto do Estoque, desligado no tema claro o trilho ficava quase branco, igual à bolinha, e parecia que o botão tinha sumido. Agora todos (Configurações, Estoque, Fiscal e avisos do Crediário) usam o mesmo componente, com medidas fixas e cinza visível nos dois temas, e são lidos corretamente pelo leitor de tela

## [v1.38.1] — 2026-10-06

### Corrigido
- **Histórico de vendas do PDV depois das 21h**: o "hoje" do histórico era calculado no horário de Londres — das 21h à meia-noite virava o dia seguinte. O rótulo "hoje" sumia, o botão "Hoje" levava pra um dia sem vendas e o calendário deixava escolher amanhã. Agora segue o calendário de Brasília

## [v1.38.0] — 2026-10-06

### Adicionado
- **Pagar uma parte pelo link**: na página de pagamento do crediário o cliente escolhe "Pagar outro valor" e digita quanto quer pagar agora (mínimo R$ 1,00, até o que falta na conta). A baixa é automática e a conta continua aberta com o restante
- **Pagar todas as contas num Pix só**: quem tem mais de uma conta aberta vê a opção "Pagar todas as contas" com o total. Um Pix só, e a baixa distribui o valor quitando primeiro a conta que vence antes. No perfil, o botão "Pagar tudo com Pix" aparece embaixo do total devido

## [v1.37.0] — 2026-10-06

### Adicionado
- **O cliente confere a própria dívida no perfil**: na aba Dívida, cada conta mostra quanto falta pagar, o total e quanto já foi pago, o vencimento, e "O que você levou" com tudo somado ("3× Coca Cola Lata"). Em "Ver histórico" aparece cada compra e cada pagamento, do mais recente pro mais antigo, com data e hora, de onde veio (comanda, compra no balcão), os produtos de cada compra, compras canceladas riscadas e ajustes de valor feitos pela loja
- **Extrato em PDF pro cliente**: botão "Extrato PDF" em cada conta baixa o mesmo documento da súmula da loja, sem as observações internas e sem a lista de lembretes
- **Contas já quitadas** ficam guardadas no perfil ("Ver contas já quitadas"), com o histórico e o extrato de cada uma

## [v1.36.1] — 2026-10-06

### Corrigido
- **Linha da compra ficava preta ao passar o mouse** no tema claro, escondendo o texto (a cor de destaque usada não tinha versão clara)
- **Botões de liga/desliga dos avisos escapavam do trilho** — a bolinha saía pra fora quando ligado
- **Dias de aviso marcados pareciam desligados** no tema claro (azul quase transparente). Agora o dia marcado tem fundo sólido
- **Texto do "Avisos automáticos" dizia "Desligado…" mesmo ligado** — agora acompanha o botão
- Avisos em amarelo e o aviso de "pago a mais" com contraste nos dois temas

## [v1.36.0] — 2026-10-06

### Mudado
- **Crediário com os itens somados**: a conta mostra um resumo com tudo junto — "23× Coca Cola Lata — R$ 115,00" em vez de 23 linhas de "1× Coca Cola Lata". Vale pras contas novas e pras antigas (que vinham como uma lista corrida enorme em "Compras anteriores"). O mesmo produto com preço diferente fica em linhas separadas. O detalhe de cada compra continua em "Ver por compra", e o perfil do cliente também passou a mostrar os itens somados

### Adicionado
- **Súmula do crediário em PDF**: botão "Súmula (PDF)" em cada conta gera o documento completo — dados da conta, totais (total, pago, saldo, situação), resumo dos itens somados, extrato com data e hora de cada compra, estorno e pagamento (de onde veio cada compra — comanda, venda no balcão, lançamento manual — e a forma de cada pagamento) com o saldo correndo, os itens de cada compra, os lembretes de vencimento enviados e espaço pra assinatura do cliente e da loja. Substitui o antigo "Imprimir", que só listava os itens

## [v1.35.1] — 2026-10-06

### Corrigido
- **Vencimento da conta nova vinha com um dia a mais à noite**: na janela "Conta de Crediário" (fechamento de comanda e PDV), a data sugerida de 30 dias e o limite mínimo do calendário eram calculados no horário de Londres — das 21h à meia-noite já pulavam pro dia seguinte. Agora seguem o calendário de Brasília
- **Rótulo da conta nova**: dizia "prazo 30 dias" mesmo depois de escolher outra data. Agora mostra a data escolhida ("Nova conta — vence 20/11/2026")

## [v1.35.0] — 2026-10-06

### Adicionado
- **Link pro cliente pagar o crediário por Pix**: cada conta tem um link próprio que abre no celular, sem login — mostra o saldo, o vencimento e as datas das compras, gera o Pix na hora e confirma sozinho quando o pagamento cai (dá baixa automática na conta). O link mostra só o primeiro nome do cliente e valores, nada de telefone, e-mail ou CPF, e não dá pra adivinhar
- **O aviso de vencimento leva o link**: com o Pix do Inter configurado, a mensagem de lembrete (WhatsApp, e-mail) vem com "Pague por Pix na hora, por este link". Cliente com várias contas recebe o link de cada uma
- **"Pagar com Pix" no perfil do cliente**: cada conta na aba Dívida tem o botão, que abre a mesma página de pagamento
- **Copiar link de pagamento** no botão "Avisar" do admin, pra mandar por onde quiser

### Mudado
- **Cobrança Pix reaproveitada**: abrir o link de novo, clicar duas vezes ou o admin usar "Cobrar via Pix" devolve a cobrança que ainda está valendo pro mesmo saldo, em vez de abrir outra no banco a cada clique

## [v1.34.0] — 2026-10-02

### Adicionado
- **Aviso automático de vencimento do crediário**: o sistema lembra o cliente sozinho nos dias escolhidos — por padrão 3 dias antes, no dia do vencimento e com 3, 7, 15 e 30 dias de atraso. A mensagem sai pelo sininho e push do app, por e-mail e, se ligado, pelo WhatsApp da loja. Cliente com mais de uma conta recebe uma mensagem só, com cada conta e o total em aberto. Cada aviso sai uma vez por vencimento (se o prazo for prorrogado, recomeça pela data nova), só a partir do horário escolhido e nunca depois das 20h, e quem já foi avisado à mão no dia não recebe outro
- **Configuração dos avisos**: botão "Avisos" no topo da tela do crediário — liga e desliga, escolhe os dias, o horário e os canais, e permite um recado no fim da mensagem (ex.: a chave Pix da loja). O WhatsApp vem desligado: mensagem automática pelo número da loja é escolha do dono. A tela mostra se o WhatsApp está conectado
- **Resumo do dia pro admin**: uma notificação por dia com quantas contas vencem hoje, quantas estão atrasadas e quanto somam, e pra quantos clientes saiu lembrete
- **Botão "Avisar" em cada conta**: mostra a mensagem antes de mandar e envia na hora pelos canais ligados. Sem o WhatsApp da loja conectado, "Pelo meu WhatsApp" abre a conversa no celular com o texto pronto, e dá pra copiar o texto
- **Último aviso no card**: cada conta mostra quando foi avisada e por onde ("Avisado 02/10, 12:00 · App, E-mail"), com o motivo quando algum canal falhou
- **Link do aviso abre direto na dívida**: a notificação leva o cliente pra aba Dívida do perfil

### Corrigido
- **E-mail de crediário aberto**: dizia que novas comandas ficariam bloqueadas enquanto houvesse dívida (não é verdade há tempos) e mostrava o vencimento no fuso do servidor. Agora aponta pra aba Dívida do perfil e mostra a data certa
- **Manual do crediário**: atualizado — falava em "um crediário por vez", em "Marcar como Pago" e em prazo renovado a cada pagamento, nada disso vale mais

## [v1.33.1] — 2026-10-01

### Corrigido
- **Cliente via só uma das dívidas**: quem tem mais de uma conta de crediário aberta (cada uma com seu prazo) via no perfil só a primeira. Agora a aba Dívida mostra o total devido e cada conta separada, com saldo, vencimento, aviso de vencida e o que foi comprado em cada dia
- **Conta vencida um dia antes**: o vencimento escolhido como data era gravado à meia-noite UTC — 21h da véspera no horário de Brasília — e a conta aparecia vencida na noite anterior. Agora vale até o fim do dia escolhido. As contas abertas que já existiam são corrigidas sozinhas no deploy
- **Contas vencidas fora do "valor em aberto"**: no filtro "Todos" da tela do crediário, as contas vencidas não entravam na contagem de abertas nem no saldo restante
- **Dois pagamentos ao mesmo tempo**: caixa e conferência automática do Pix lançando na mesma conta ao mesmo tempo podiam apagar um pagamento do outro. Agora a soma é feita direto no banco e, se a conta mudou no meio, o segundo lançamento é recusado com aviso pra recarregar
- **Quitar dívida com pontos ou cashback**: a tela não oferecia, mas o sistema aceitava Pontos, Cashback e até "Crediário" como forma de pagar a conta, sem descontar nada do cliente. Agora só Dinheiro, Pix e cartões
- **Quitação sem registro de pagamento**: existia um caminho antigo (sem uso na tela) que marcava a conta como paga sem lançar o pagamento — o dinheiro não aparecia no extrato. Foi removido

### Adicionado
- **Histórico de alterações do crediário**: editar o valor, o vencimento ou os itens de uma conta, e excluir uma conta, agora fica registrado na auditoria — quem fez, quando e qual era o valor antes

## [v1.33.0] — 2026-09-30

### Mudado
- **Crediário separado por compra**: a conta de crediário juntava os itens de todas as compras numa lista corrida só — numa conta que acumulava comanda, venda no balcão e mais comanda, ninguém sabia o que era de qual dia. Agora cada compra aparece numa linha própria, com data, origem (comanda, venda no balcão, lançamento manual) e valor, e os itens ficam fechados dentro dela. Compra estornada continua visível, riscada e marcada como estornada. Quando o valor da conta foi editado à mão e não bate com a soma das compras, a diferença aparece como "ajuste manual". A impressão e a edição de itens seguem o mesmo agrupamento. Contas antigas são convertidas sozinhas no primeiro start: o que já estava acumulado vira um bloco "Compras anteriores"

### Corrigido
- **Pagamento dividido passava do saldo**: no pagamento em dois métodos só o primeiro era comparado com o saldo — um Pix de R$ 50 + R$ 30 em dinheiro numa dívida de R$ 50 era aceito e registrava R$ 80 recebidos. Agora a soma dos dois é conferida
- **Pix pago depois do acerto sumia**: se a conta era acertada por outro meio com uma cobrança Pix ainda aberta e o cliente pagasse o Pix depois, o dinheiro caía no banco sem aparecer em lugar nenhum. Agora, ao lançar pagamento ou excluir a conta, as cobranças Pix abertas dela são canceladas no Inter (se o cliente tiver acabado de pagar, o sistema avisa e não lança duas vezes). E se mesmo assim um Pix for pago além do saldo, o pagamento é registrado inteiro e o que passou vira crédito no saldo do cliente
- **Estorno de compra acumulada não baixava a dívida**: estornar uma comanda que tinha sido somada numa conta já aberta devolvia o estoque mas deixava a dívida cobrando — o estorno só achava a comanda que abriu a conta. Agora cada compra é encontrada e só o valor dela sai da conta. Junto disso, o estorno deixou de ser travado por qualquer pagamento anterior na conta: só é recusado quando o que o cliente já pagou fica maior que o que sobra (aí tem devolução a acertar). E o valor baixado é o que de fato foi pro crediário, sem contar pontos, desconto e a parte paga em outro método

## [v1.32.1] — 2026-09-14

### Adicionado
- **Prazo pra pagar a inscrição editável na tela**: o tempo que a vaga fica guardada esperando o Pix (padrão de 30 minutos) só dava pra mudar direto no banco. Agora é um campo nos modais de novo campeonato e de edição, que só aparece quando o campeonato tem taxa — sem cobrança a vaga já é firme na hora. Aceita de 1 a 1440 minutos, e a contagem regressiva que o jogador vê passa a seguir o prazo configurado

### Corrigido
- **Timer de torneio ainda rodava fora do painel**: a v1.29.1 tirou o botão do timer da vitrine, mas o relógio por trás dele continuava ligado — com o dono logado no mesmo navegador, a consulta e o alarme seguiam rodando na loja e na tela da mesa. Agora o timer inteiro vive só no painel do admin

## [v1.32.0] — 2026-09-08

### Adicionado
- **Conferência de decks do campeonato**: botão novo na aba de participantes que abre a lista inteira de uma vez — quantos registraram deck, quantos estão com alguma irregularidade e quantos não registraram nada. Cada jogador mostra o deck, o total de cartas e o resumo da conferência; clicando, o deck abre **carta por carta**, com quantidade, coleção e número. As regras conferidas são as mesmas que o cliente vê ao montar o deck: tamanho do formato (60 cartas no Pokémon e Magic, 50 no One Piece e Riftbound) e limite de cópias (energia do Pokémon não conta, por regra oficial)
- **Folha de conferência impressa**: um deck ou o campeonato inteiro, um jogador por página, com caixinha pra riscar carta a carta, os alertas do deck no topo e espaço pra assinatura do juiz e do jogador. É o papel que vai pra mesa
- **Decks no histórico do cliente**: nova aba **Decks** ao lado de Campeonatos, em Clientes → Ver Histórico. Lista os decks que a pessoa montou no sistema (jogo, formato, número de cartas) e abre cada um carta por carta, na mesma tela de conferência. Serve pra conferir sem depender de o cliente estar inscrito em algum campeonato

### Mudado
- **"Ver deck" no lugar do olhinho**: na lista de participantes o acesso ao deck era um ícone de 14 pixels que ninguém achava. Agora é um botão escrito, e quem **não** registrou deck aparece marcado com "Sem deck" em vez de simplesmente não ter botão — antes não dava pra diferenciar quem não informou de quem não tinha onde clicar

## [v1.31.0] — 2026-09-08

### Adicionado
- **A cobrança da inscrição agora diz de quem ela é**: em cima do QR aparece "Inscrição de **Fulano** · jogador **#7**". Antes o jogador via só um QR e um valor — pagava sem nenhuma pista de que aquilo estava amarrado à conta dele, e ficava a dúvida de como a loja saberia quem pagou
- **Confirmação com identificação e caminho**: a tela de "Pagamento confirmado!" repete o nome e o número do jogador e aponta para **Meus Campeonatos**, onde a inscrição fica registrada com o selo de paga
- **Aviso quando o pagamento é confirmado**: quem pagou e fechou a tela não ficava sabendo de nada — a confirmação acontecia calada no servidor. Agora chega notificação no sininho e push: "Inscrição confirmada — pagamento recebido, sua vaga está garantida e você é o jogador #7". Vale também quando quem confirma é o robô, minutos depois

## [v1.30.0] — 2026-09-08

### Adicionado
- **Contagem regressiva da vaga na inscrição**: campeonato com taxa segura a vaga por 30 minutos (ou o prazo configurado), mas o jogador não via isso em lugar nenhum — pagava atrasado sem saber que existia prazo. Agora, junto do QR do Pix, aparece **"Sua vaga está guardada por 29:47"** correndo em tempo real, e quando o tempo acaba a mensagem explica que a vaga voltou pro público e que pagar ainda vale se o campeonato não tiver lotado. A contagem também aparece no painel do cliente, em Meus Campeonatos, enquanto o Pix está aberto
- **Botão "Já paguei"**: pergunta na hora ao banco se a taxa caiu, em vez de esperar o robô de conciliação, que só roda de 5 em 5 minutos. Se ainda não caiu, avisa sem drama e continua esperando
- **Confirmação automática na própria tela da inscrição**: enquanto o QR está aberto, a tela confere sozinha a cada 6 segundos e troca para "Pagamento confirmado!" assim que o Pix cai — antes a pessoa ficava olhando um QR sem retorno nenhum. O painel do cliente já fazia isso; agora a inscrição feita direto da vitrine também faz

## [v1.29.2] — 2026-09-08

### Corrigido
- **Balão do WhatsApp continuava no painel mesmo com o atendimento desligado**: a correção da v1.29.1 escondia o botão só quando a integração não estava "configurada" — e ela conta como configurada assim que o servidor sobe, porque a chave e o nome da instância vêm da configuração do próprio servidor, mesmo numa loja que nunca leu o QR Code. Agora o botão exige **celular pareado**: aparece quando o WhatsApp está de fato conectado e some quando não está, seja porque nunca foi ligado, porque a sessão caiu ou porque o serviço está fora do ar. O estado é reconferido a cada minuto, então ler o QR Code faz o botão aparecer sozinho, sem recarregar o painel. O atendimento completo continua no menu lateral, em Atendimento → WhatsApp

## [v1.29.1] — 2026-09-08

### Corrigido
- **Comanda ainda fechava sozinha com clique fora**: a correção da v1.29.0 pegou só parte das janelas. Faltavam justamente as da comanda — **Abrir comanda** (perdia o cliente escolhido e a mesa digitada), **Adicionar produto à comanda** (perdia a busca e a quantidade) e **Fechar comanda** (perdia forma de pagamento, desconto, pontos aplicados e a marcação de emitir nota, no meio do fechamento). Agora as três só fecham no X ou no botão de cancelar. Mesma correção no lançamento manual da Liga Mensal, na nova pré-venda e no cadastro de timer
- **Timer aparecia na vitrine do cliente**: a aba lateral do timer de torneio estava montada na base do site inteiro, então quando o dono estava logado no mesmo navegador ela aparecia por cima da loja e da tela de mesa do cliente. Voltou a ser coisa do painel — segue em todas as telas do admin, some do que o cliente vê
- **Botão de WhatsApp no painel sem a integração ligada**: o balão verde de atendimento ficava na tela mesmo sem o WhatsApp configurado, piscando contador de não-lidas que nunca ia chegar, e ainda consultava o servidor a cada 15 segundos. Agora ele só existe quando a integração está configurada, e aparece sozinho assim que ela for ligada
- **Botão "Falar com..." da vitrine sem número cadastrado**: se a loja apagasse o WhatsApp nas configurações do site, o botão flutuante continuava lá e levava pra um link vazio. Sem número, ele e o contato do rodapé simplesmente não aparecem

## [v1.29.0] — 2026-09-08

### Corrigido
- **Venda em andamento não some mais com um clique fora**: no modal de "Nova Venda" da frente de caixa, qualquer clique no fundo escurecido fechava a janela e levava junto o cliente escolhido, o carrinho e a forma de pagamento — sem aviso e sem como voltar. Agora a venda só é descartada no **X** (ou no "Cancelar" da primeira etapa). Mesma correção no modal de detalhe da venda, onde a forma de pagamento é editada, na edição de comanda e no estorno de comanda, que perdia o motivo digitado
- **Banner de cookies pedindo autorização de novo toda hora**: a escolha era guardada só no armazenamento do navegador, que é separado por endereço — quem entrava por `www.santuarionerd.com.br` depois de aceitar em `santuarionerd.com.br` respondia tudo outra vez. Agora a decisão também vai para um cookie válido no domínio inteiro, com validade de um ano, e vale nos dois endereços

### Mudado
- **Banner de cookies refeito**: card com visual do site (acompanha tema claro e escuro), em vez da faixa cinza colada no rodapé. Diz o que é guardado e para quê, com um botão **Personalizar** que abre as categorias: **Necessários** (login, sessão, segurança e a comanda da mesa — sempre ativos) e **Preferências** (tema da tela e a dispensa do convite de instalação do app, opcionais). Também deixa explícito que o site não usa rastreamento, publicidade nem venda de dados — não existem porque o sistema realmente não carrega nada de terceiros
- **Dá para mudar de ideia sobre os cookies**: novo link **"Preferências de cookies"** no rodapé reabre o banner já nas categorias. Recusar as opcionais agora apaga de verdade o que estava guardado (tema e dispensa do app), em vez de valer só dali pra frente
- **Banner não aparece mais no painel e no login**: ali é ferramenta de trabalho autenticada, e o card ficava por cima da frente de caixa. Segue aparecendo em toda a parte pública, inclusive na tela de mesa do cliente
- **Regra de modal padronizada**: janela com campo pra preencher fecha só no X ou no cancelar; janela só de leitura (gráfico, resumo do dia, atalhos de teclado) continua fechando com clique fora

## [v1.28.0] — 2026-08-24

### Adicionado
- **Forma de pagamento no histórico do cliente**: cada compra no painel do cliente agora mostra como foi paga — um selo com "Pix", "Dinheiro", "Crediário", e "Pix + Cashback" quando o pagamento foi dividido. Ao abrir a compra, a conta aparece inteira: pontos aplicados, desconto e quanto saiu em cada forma de pagamento. Compra antiga, de antes do sistema guardar isso, diz "forma de pagamento não registrada" em vez de deixar o espaço em branco
- **Compra no balcão aparece no histórico do cliente**: venda feita na frente de caixa com o cliente identificado só era visível pro admin — o cliente via só as comandas. Agora as duas coisas aparecem na mesma lista, em ordem de data, com ícone próprio pra cada origem. Venda de balcão sem cliente identificado continua fora, porque não tem a quem vincular
- **Filtro por forma de pagamento no histórico**: uma barra de botões no topo da lista — "Tudo", "Pix", "Dinheiro", e por aí — pra ver só as compras pagas de um jeito, com a quantidade em cada um. Só aparecem as formas que o cliente realmente usou, e compra dividida conta nas duas (Pix + Cashback aparece nos dois filtros)
- **Compra estornada aparece marcada, não some**: a compra desfeita pela loja fica na lista riscada, com selo "Estornada", a data e o motivo que a loja registrou — e não entra no "Gasto no Mês". Vale pra venda de balcão e pra comanda

### Mudado
- **"Gasto no Mês" do cliente agora soma comanda + balcão**: antes contava só comanda, então o total não batia com o que a própria tela mostrava

## [v1.27.4] — 2026-08-18

### Corrigido
- **Não dava pra digitar o preço no Mercado de Cartas**: o campo se reescrevia sozinho a cada tecla, então digitar "129,90" terminava em R$ 0,02 e só as setinhas funcionavam — de um centavo em um centavo. Agora o valor é digitado normalmente, aceita vírgula ou ponto, corta na segunda casa decimal e ignora letra. Vale pra anunciar carta nova e pra editar anúncio existente, que já abre com o preço preenchido
- **Preço alto ficava difícil de ler**: a carta de R$ 12.345,67 aparecia como "R$ 12345,67", sem separador de milhar, tanto no painel quanto na vitrine do cliente

## [v1.27.3] — 2026-08-17

### Corrigido
- **Cliente não via quantas unidades tinha reservado**: na aba "Pré-vendas" do painel do cliente, o card mostrava só o nome do produto — quem reservou duas ou três unidades via a mesma coisa de quem reservou uma, e ficava sem confirmação do que pediu. A quantidade aparecia no carrinho na hora de reservar e some depois de confirmar. Agora o card mostra **"2× Nome do Produto"**, tanto na pré-venda quanto na fila de espera. Do lado do admin a quantidade sempre apareceu — era só a tela do cliente que omitia

## [v1.27.2] — 2026-08-12

### Adicionado
- **Vencimento do crediário escolhido na abertura**: ao abrir conta nova — pelo fechamento da comanda, pela frente de caixa ou no cadastro manual de dívida — dá pra definir a data de vencimento em vez de aceitar os 30 dias fixos. Serve pro caso do produto que chega depois: a dívida não vence antes de o cliente receber a mercadoria. Em branco continua sendo 30 dias, e alterar o vencimento de uma conta já existente segue disponível no botão de editar da lista

### Mudado
- **Venda no crediário pela frente de caixa agora pergunta em qual conta lançar**: se o cliente já tem conta aberta, aparece a mesma escolha que o fechamento de comanda já oferecia — acumular numa conta existente ou **abrir conta nova com prazo próprio**. Antes o balcão grudava tudo na primeira conta aberta, sem perguntar, e não dava pra ter duas dívidas separadas (o caso do cliente com dois crediários)

### Corrigido
- **Extrato parecia brigar com a Receita**: o total do extrato aparecia maior que a Receita do topo (ex.: R$ 38.040,70 contra R$ 28.395,47) porque ele soma **entrada de caixa**, e recebimento de crediário entra no caixa sem ser receita nova — a venda fiada já tinha virado receita no dia em que foi feita. Nenhum dos dois números estava errado, faltava dizer isso: agora o painel mostra a conta separada — vendas do período, recebimento de crediário e o total que entrou no caixa
- **Compra nova renovava o prazo da dívida antiga**: ao acumular no crediário pelo PDV, o vencimento da conta inteira era jogado 30 dias pra frente, então dívida velha ganhava prazo novo a cada compra. Agora o vencimento da conta não é alterado ao acumular — o fechamento de comanda já se comportava assim

## [v1.27.1] — 2026-08-12

### Corrigido
- **Cliente que já tem conta conseguia se cadastrar de novo**: a checagem de duplicidade comparava o texto exatamente como foi digitado, então bastava mudar a pontuação — "529.982.247-25" passava por cima de "52998224725", e "+55 (17) 99112-2890" não era reconhecido como o mesmo "17991122890". Agora e-mail, CPF e WhatsApp são comparados normalizados (e a busca também limpa os cadastros antigos, que foram salvos formatados). Vale no cadastro pelo site, no cadastro feito pela loja, na correção de dados do cliente e no login por QR Code — que também criava conta repetida em vez de reencontrar a existente
- **"CPF inválido" para CPF válido**: digitar o CPF com ponto e traço era recusado, porque o validador exigia exatamente 11 dígitos sem pontuação. Agora aceita dos dois jeitos e guarda só os números
- **Aviso de cadastro repetido agora diz o que aconteceu**: em vez de um "erro ao criar conta" genérico, a tela marca o campo repetido (e-mail, CPF ou WhatsApp), explica que já existe conta com aquele dado e oferece o caminho — login ou "esqueci minha senha"
- WhatsApp duplicado passou a ser verificado no cadastro (antes só e-mail e CPF eram checados)

### Segurança
- Índices únicos de e-mail e CPF no banco, criados no deploy **apenas se não houver duplicados** — a checagem da aplicação continua valendo de qualquer forma

## [v1.27.0] — 2026-08-12

### Adicionado
- **Estorno de venda e de comanda**: venda lançada errada agora tem botão de desfazer — no detalhe da venda (frente de caixa) e no histórico de comandas fechadas. O estorno devolve os itens ao estoque, desfaz pontos e cashback usados, retira os pontos de fidelidade ganhos, baixa o crediário que a venda gerou e **tira o valor do faturamento**. Exige motivo, guarda quem fez e fica registrado na auditoria. A venda não é apagada: continua no histórico marcada como estornada
- **Extrato do período no Financeiro**: painel que mostra de onde veio cada real — venda de balcão, comanda, pedido do site, pré-venda e pagamento de crediário — com hora, cliente, forma de pagamento e quem lançou. As estornadas aparecem riscadas com o motivo, e o rodapé separa quanto entrou de quanto foi estornado
- **Total do pedido na pré-venda**: o kanban mostrava só o subtotal de cada item; agora o selo do carrinho traz o total do pedido inteiro, sem precisar somar na mão

### Corrigido
- **Excluir crediário não desfazia a venda**: o produto não voltava pro estoque e o valor continuava no faturamento, porque a receita pertence à venda e o crediário é só o registro da dívida — e venda de balcão nem tinha vínculo com o crediário que gerava. Agora a venda guarda esse vínculo e o estorno resolve os dois lados de uma vez
- Estorno é recusado quando a venda tem **NFC-e autorizada** (o cancelamento da nota tem prazo legal e vai à SEFAZ) ou quando o **crediário já recebeu pagamento**

## [v1.26.1] — 2026-08-11

### Mudado
- **Desconto em % agora aceita qualquer valor digitado**: o seletor só oferecia 5%, 10%, 15% e 20% — qualquer outro percentual obrigava a fazer a conta na mão e lançar em reais. Os atalhos continuam, e ao lado deles tem um campo pra escrever a % que quiser (0 a 100). Vale na **frente de caixa**, no **fechamento da comanda**, na **edição de comanda já fechada**, na **homologação de pré-venda** e no **desconto padrão** das Configurações. É tudo tela de admin — o cliente não escolhe desconto em lugar nenhum

## [v1.26.0] — 2026-08-11

### Adicionado
- **Pré-venda manual com vários itens**: a tela de registrar pré-venda em nome do cliente só aceitava um produto por vez — pra cada item era preciso refazer o modal inteiro, buscar o cliente de novo, e cada item virava um pedido solto (com Pix e homologação separados). Agora dá pra ir adicionando quantos produtos quiser no mesmo pedido, com uma lista pra revisar e remover antes de registrar. Tudo entra num pedido só, e se um item falhar nenhum estoque é baixado
- **Impressão de conferência dos itens** (sem valor fiscal) no PDV e na comanda: lista com quadradinho de check por item, quantidade, valor unitário, subtotal, total e linha de assinatura — pra conferir a mercadoria com o cliente na entrega. Sai em **bobina 80mm**, **bobina 58mm** ou **A4** (pra salvar em PDF). Não substitui NFC-e/cupom fiscal, que continua no fechamento

### Mudado
- **Carrinho do PDV mais largo**: com a coluna estreita o nome do produto ficava cortado no meio e pedido grande não dava pra conferir. A coluna cresceu, o nome aparece inteiro e a barra de rolagem ficou visível
- **Resumo antes de fechar a venda**: a caixinha dos itens na etapa de pagamento mostrava poucas linhas e cortava o nome. Agora é maior, mostra o nome completo, a variante e o total de produtos/unidades

## [v1.25.5] — 2026-08-11

### Corrigido
- **Proteção contra bloqueio do SEFAZ (cStat 656)**: o sistema agora conserva no banco um intervalo seguro de 1h05 entre sincronizações, inclusive após reiniciar; impede que o job automático e o botão manual consultem ao mesmo tempo; desabilita o botão com contagem regressiva; e não mostra mais o falso aviso verde de sucesso quando o SEFAZ bloquear a consulta

## [v1.25.4] — 2026-08-11

### Mudado
- **"Receita hoje" saiu da barra do Dashboard**, a pedido do Maikon. É só a retirada da tira do topo — o número continua sendo calculado normalmente e segue disponível na tab **Análises** e no **Financeiro**

## [v1.25.3] — 2026-08-11

### Corrigido
- **Fundo acinzentado no tema claro**: várias caixas do sistema (as opções de vitrine no cadastro de produto, os blocos de "Dica", os painéis do Financeiro, do Fiscal, do LGPD e das Integrações) apareciam com um cinza escuro chapado por cima do branco. Era o fundo do tema escuro vazando: quando a caixa tem transparência, o tema claro não estava trocando a cor. Agora essas caixas ficam no mesmo tom claro do resto da tela. O tema escuro não mudou em nada

## [v1.25.2] — 2026-08-10

### Mudado
- **Menu lateral reorganizado por tarefa**: existia um grupo "Gestão & Loja" com 16 itens onde Estoque e Categorias ficavam a sete linhas de distância. Agora são grupos curtos — Dia a dia, Catálogo, Clientes, Financeiro, Eventos, Divulgação, Configuração e Ajuda & Sistema — com o que se usa toda hora no topo. Estoque e Categorias ficaram vizinhos e Pré-vendas subiu pro "Dia a dia"
- **O Manual do Sistema entrou no menu** (Ajuda & Sistema). Antes só dava pra chegar nele por dentro da página "Sobre o Sistema"

### Corrigido
- **Manual reorganizado**: a numeração das seções era digitada à mão e já tinha virado 07, 07b, 07c, 07d, 07e. Agora é calculada sozinha (01 a 28) e as seções ficam em capítulos com os mesmos nomes do menu — o que você procura no manual está no mesmo lugar em que está na tela
- Seções novas de **Categorias, Vitrine (parcelamento e Pix), Análises de Clientes, Contas a Pagar/Receber, Liga Mensal e LGPD**, que não estavam documentadas
- A seção de reservas ainda ensinava o botão Homologar antigo, item a item — foi reescrita com o kanban, o carrinho saindo inteiro, o Pix do pedido e a correção de quantidade

## [v1.25.1] — 2026-08-10

### Adicionado
- **Desconto do Pix também item a item**: além do percentual por categoria, cada produto pode ter o seu no cadastro (campo "Desconto no Pix deste item"). Vazio herda da categoria — e da categoria pai, se for subcategoria — e cai no padrão da loja se ninguém tiver definido. **Zero** é decisão de verdade: aquele item não anuncia desconto no Pix, mesmo que a categoria dele tenha
- **O aviso do Pix agora aparece enquanto o cliente navega**, não só depois de abrir o produto: nos cards da vitrine da home, na listagem de Produtos ("R$ 189,14 no Pix · 3% OFF") e no modal de produto da home
- **Total no Pix na hora de fechar a reserva**: o carrinho mostra "Pagando no Pix R$ 260,96 — economia de R$ 13,83", com a conta feita item a item (um produto com 3% e outro com 10% no mesmo carrinho somam certo)

## [v1.25.0] — 2026-08-10

### Adicionado
- **Parcelamento e desconto do Pix na página do produto** (pedido do Maikon): abaixo do preço agora aparece "em até 12x de R$ 16,25 sem juros" e "ou R$ 189,14 com 3% OFF no Pix", igual às lojas grandes. É informação de vitrine — o desconto continua sendo aplicado por você no fechamento
- **O parcelamento é definido item a item**, no cadastro do produto (campo "Parcelar no cartão em até", junto dos botões de marketplace e destaque): deixou vazio, aquele produto não mostra parcelamento nenhum. Produto novo já vem preenchido com o padrão configurado em Personalizar Site — é só mudar ou limpar
- **Cada categoria pode ter o próprio percentual de Pix** (Categorias → Desconto no Pix): Pokémon com 3% enquanto o resto da loja segue o padrão. Subcategoria sem percentual herda o da categoria pai, e quem não tem nada usa o padrão da loja
- Em Personalizar Site → *Vitrine — cartão e Pix* ficam o percentual padrão do Pix, o parcelamento padrão de produto novo e a **parcela mínima** — esta última vale pra loja toda: produto barato parcela em menos vezes sozinho, pra não aparecer "12x de R$ 1,67"
- ⚠️ Os produtos que já estão cadastrados começam **sem parcelamento** (campo vazio). Quem quiser a linha do cartão neles precisa preencher o campo — em massa dá pra fazer depois, se valer a pena

### Corrigido
- **"Reservei 2 itens, só retirou um"**: quando o cliente reservava vários produtos de uma vez, o botão Homologar resolvia só a linha clicada e o resto do carrinho ficava em aberto pra sempre, sem aviso nenhum. Agora um clique homologa o pedido inteiro: o modal lista tudo que vai sair, o desconto é calculado sobre o total do carrinho e o caixa recebe **uma venda só**, com todos os itens. Se algum item for cancelado enquanto você preenche a tela, nada é homologado e o sistema avisa pra reabrir
- **Carrinho de reserva vazava entre contas**: o carrinho ficava salvo no navegador e não era apagado no logout — quem entrasse depois na mesma máquina via itens que nunca tinha escolhido (a bolinha roxa com produto de outra pessoa)
- **Risco de reserva duplicada**: quando o banco pedia pra repetir a operação (falha momentânea de conexão), a reserva da tentativa anterior podia ser gravada de novo junto com a nova, baixando o estoque duas vezes pelo mesmo pedido

## [v1.24.0] — 2026-07-30

### Corrigido — Nota fiscal
- **Nota com desconto era sempre recusada pela SEFAZ**: o desconto ia só no total da nota, sem aparecer em cada produto — e a Receita exige que os dois batam. Venda sem desconto passava, o que escondeu o problema. Agora o desconto é rateado entre os itens, com o acerto dos centavos que sobram da divisão
- **Venda vazia gastava um número fiscal**: fechar uma comanda sem produto com "emitir nota" marcado mandava uma nota em branco pra SEFAZ, que recusava — e o número da sequência já tinha sido consumido, virando um furo que depois precisa ser inutilizado. Agora o sistema avisa antes ("a nota fiscal precisa de pelo menos um produto") e não gasta número
- **Pix era sempre declarado como "dinâmico"**, mesmo quando o cliente pagava na chave fixa. Agora o sistema identifica sozinho: se a cobrança foi gerada pelo sistema, declara dinâmico; se foi na chave, declara estático
- **"Troco NaN" no cupom**: quem consultava a nota pelo QR Code via essa palavra no lugar do troco. Faltava informar o valor (sempre zero, já que o sistema cobra o valor exato)
- **Notas de fornecedor nunca eram baixadas**: a busca automática de NF-e emitidas contra o CNPJ da loja (que vira conta a pagar sozinha) falhava em toda tentativa, a cada 2 horas, por uma configuração faltando

### Corrigido — Dinheiro e números
- **Cotação do dólar estava travada em R$ 5,80 há semanas** — 13% acima da real. Toda carta do TCGPlayer saía mais cara do que devia. O sistema agora usa o **Banco Central** como fonte principal (oficial e sem limite de consulta) e avisa na tela, em amarelo, quando a cotação não é a atual — antes ele mostrava um valor antigo com cara de novo
- **Gráfico de crediário no Financeiro nunca funcionou**: mostrava "Sem dados" mesmo com dezenas de pagamentos listados logo abaixo. Agora mostra os recebimentos dia a dia, e ganhou **"Concedido × Recebido no período"** com a lista de crediários abertos — antes só existia o saldo acumulado, que ignorava o filtro de datas
- **Financeiro inflava o valor ao filtrar por forma de pagamento**: numa venda dividida (R$ 80 no cartão + R$ 20 em Pix), filtrar por Pix mostrava os R$ 100 inteiros, e por cartão mostrava os mesmos R$ 100 de novo. Agora cada filtro mostra só a parte paga naquela forma, e as partes somam o total exato

### Adicionado
- **Inscrição de campeonato direto pelo site**: quem clica em "Inscrever" na página inicial agora se inscreve de verdade, com a vaga reservada no nome dele, e o sistema pergunta **"deseja já pagar a taxa agora?"** oferecendo Pix na hora. Antes só dava pra mandar mensagem no WhatsApp e pagar na chegada. É preciso ter conta — é o que permite reservar a vaga e guardar o histórico de torneios do cliente
- A vaga é garantida **antes** do pagamento: se o campeonato lotar, ninguém paga por um lugar que não existe

### Corrigido — Telas
- **Top Clientes ficava ilegível no Painel Geral**: em tela de notebook menor os nomes sumiam ("Pa...", "Ar...") e o texto quebrava no meio da palavra por cima do valor. Agora as informações ficam empilhadas e legíveis em qualquer largura
- Os botões de forma de pagamento do filtro deixaram de ficar escondidos quando não cabiam na largura

## [v1.23.0] — 2026-07-30

### Corrigido
- **Financeiro inflava o valor ao filtrar por forma de pagamento**: numa venda dividida (ex: R$ 80 no cartão + R$ 20 em Pix), filtrar por Pix mostrava os R$ 100 inteiros — e filtrar por cartão mostrava os mesmos R$ 100 de novo. Agora cada filtro mostra só a parte paga naquela forma, e as partes somam exatamente o total do período. O custo e a margem acompanham a mesma proporção. O card "Formas de pagamento" já fazia a conta certa, então a tela se contradizia sozinha
- **Nota fiscal só saía quando o pagamento era em dinheiro**: cartão, Pix, crediário, pontos e cashback eram recusados pela SEFAZ na hora de emitir. Faltava um dado obrigatório que a Receita exige pra pagamento eletrônico, e uma descrição obrigatória no caso de crediário/pontos/cashback. Agora todas as formas emitem normalmente — vale testar em Homologação antes de confiar no dia a dia
- **Campo NCM travava ao colar com pontos**: colar "1905.90.90" deixava o campo em "190590" e não passava. Agora aceita colado com ou sem pontuação, e avisa quantos dígitos faltam enquanto você digita
- **Certificado de outra empresa era aceito**: dava pra subir um certificado digital que não é da loja e emitir nota em nome de terceiro. Agora o sistema confere o CNPJ do certificado contra o da loja
- **Pagamento de crediário aceitava qualquer forma de pagamento**: dava pra gravar uma forma que não existe, e ela virava uma linha fantasma no relatório financeiro
- Produto não pode mais ser salvo com preço, custo ou estoque negativo — isso chegava a gravar venda com valor negativo no caixa

### Adicionado
- **Análises de Clientes** (Clientes → Análises): ranking dos clientes que mais gastaram, com filtro de **período** (hoje, 7 dias, este mês, tudo ou datas escolhidas), **quantidade** (Top 10/20/50/todos), **forma de pagamento** e opção de **incluir as vendas do caixa**. Antes o Top Clientes somava tudo desde sempre e não dava pra recortar nada
- O mesmo filtro aparece no painel Top Clientes do Painel Geral
- **Campo CEST no cadastro de produto**, ao lado do NCM — obrigatório em produtos com substituição tributária, que sem ele têm a nota recusada

### Mudado
- **Tela de Clientes deixou de quebrar em tablet**: o painel de pontos/cashback da direita agora só aparece depois de escolher um cliente. Antes ele ficava sempre lá ocupando espaço, e em telas médias espremia a lista e desalinhava as linhas

## [v1.22.0] — 2026-07-27

### Mudado
- **O site agora é `santuarionerd.com.br`**: o endereço antigo (`santuarionerd.tech`) continua funcionando e leva pro novo automaticamente — link antigo salvo, QR Code impresso, link no Instagram, tudo continua abrindo normal e cai na página certa. Vale trocar o endereço nos materiais aos poucos, sem pressa
- **Você vai precisar entrar de novo**: por causa da troca de endereço, quem estava logado (admin e clientes) cai na tela de login uma única vez. Depois disso volta ao normal
- E-mails do sistema (recuperação de senha, aviso de fila de espera) agora levam pro endereço novo

## [v1.21.0] — 2026-07-08

### Adicionado
- **Cupom fiscal abre sozinho ao autorizar**: ao fechar uma comanda/venda com "Emitir cupom fiscal" marcado, o sistema agora espera a SEFAZ responder e já abre o cupom numa aba nova se autorizar (ou avisa o motivo se não). Antes a emissão era só em segundo plano, sem retorno nenhum na hora
- **Cliente vê a própria nota fiscal**: nova aba "Notas Fiscais" em Meu Perfil — o cliente acessa e imprime o cupom de qualquer nota autorizada, sem precisar pedir pro admin

### Corrigido
- Botão "Emitir nota fiscal" manual (histórico de comandas/vendas) também abre o cupom sozinho quando autoriza, igual o fluxo automático

## [v1.20.1] — 2026-07-08

### Adicionado
- **Personalizar Site** ganhou mais 2 cores (fundo da página e fundo dos cards, modo claro) e um **preview ao vivo** — o formulário mostra uma miniatura da navbar/hero/card atualizando em tempo real conforme você digita ou muda uma cor, antes de salvar

## [v1.20.0] — 2026-07-08

### Adicionado
- **Personalização do site** (Admin → Personalizar Site): nome da loja, WhatsApp, e-mail, endereço, nome de quem atende, textos da navbar/botões, títulos das seções (Torneios/Produtos/Pontos) e cores (primária, destaque, navbar) agora são editáveis pelo admin num formulário — sem precisar mexer em código. Enquanto ninguém edita nada, o site continua exatamente igual a antes (todo campo tem o valor atual como padrão). Primeiro passo pra virar base de um sistema white-label/multi-tenant

## [v1.19.0] — 2026-07-08

### Adicionado
- **Emissão de NFC-e deixa de ser automática**: ao fechar uma comanda ou registrar uma venda avulsa, agora aparece a opção "Emitir cupom fiscal (NFC-e) agora" — o admin decide na hora, em vez do sistema emitir sozinho sem avisar. Em Admin → Fiscal dá pra marcar quais formas de pagamento (Pix, Dinheiro, Cartão...) vêm com a opção pré-marcada por padrão; sem configurar nada, nenhuma emite sozinha
- Vendas fechadas sem nota fiscal podem receber a nota depois — botão "Emitir nota fiscal" no histórico de comandas e no detalhe de vendas avulsas
- Landing page: link "Mercado de Cartas" na navbar (desktop e mobile); "Produtos" e "Ver Produtos" agora navegam de verdade pra `/produtos` em vez de só rolar a página

### Melhorado
- E-mails de mensageria (anúncios) ganharam versão em texto puro além do HTML, cabeçalho `List-Unsubscribe` e link de descadastro no rodapé — reduz o risco de cair em spam
- Mensagem de "Pendente" no fiscal (Admin → Fiscal) agora mostra o motivo real (ex: certificado não configurado, dados da empresa incompletos) em vez de ficar sem explicação
- Push notification do navegador usa o logo do Santuário Nerd em vez do logo antigo do Maikon

### Corrigido
- Pontos aplicados numa comanda aberta não refletiam no total mostrado pro cliente nem no card do admin — o abatimento sempre foi real no fechamento, mas a tela deixava parecer que "usar pontos" não tinha feito nada

## [v1.18.0] — 2026-07-08

### Mudado
- **Mercado de Cartas deixou de ser C2C**: agora é uma vitrine só do Maikon — só o Admin anuncia carta (`/admin/marketplace`, botão "Novo anúncio"), clientes só navegam e marcam interesse, como sempre funcionou. O botão "Anunciar carta" que existia pro cliente (bloqueado desde antes, mostrava só um aviso) foi removido, junto com a aba "Meus anúncios" — ninguém além do Maikon nunca vai ter anúncio próprio agora
- Interessados numa carta agora aparecem direto na tabela do admin (clique no número de interesses) — WhatsApp de quem autorizou contato, mensagem e data, sem precisar ir na página pública

## [v1.17.0] — 2026-07-08

### Melhorado
- **Mensageria redesenhada**: passos numerados (Mensagem → Canal → Destinatários), preview ao vivo mostrando exatamente como a notificação vai aparecer pro cliente conforme você digita, e resumo do envio (canal, destinatários, se está pronto pra mandar) sempre visível ao lado
- **Pré-vendas redesenhada**: faixa com Aguardando/Em fila/Pré-vendas no topo, abas com contador de badge, lista de espera virou grade de cards de produto (com contagem já carregada, sem precisar abrir um por um), e reservas ganharam barra de progresso visual até o vencimento das 48h (fica vermelha quando está acabando o prazo)

## [v1.16.1] — 2026-07-08

### Corrigido
- **Preço promocional não aparecia pro admin ao adicionar item numa comanda**: o valor cobrado já saía certo (o backend nunca confiou no preço vindo do frontend), mas a lista de produtos mostrava o preço cheio — agora mostra o preço promocional com o de tabela riscado, igual já acontecia no PDV
- Mesmo ajuste no seletor de produto ao editar uma comanda já fechada

## [v1.16.0] — 2026-07-08

### Adicionado
- **Desconto em R$ (valor fixo)** no PDV e na Comanda, além do percentual já existente — igual ao Bling: toggle % ↔ R$ na venda avulsa (Etapa 3), e campo livre de desconto em R$ ao fechar qualquer comanda
- Comanda ganhou campo próprio de desconto administrativo, separado dos pontos de fidelidade do cliente — antes só dava pra dar desconto editando o histórico depois de fechada; agora dá direto no fechamento

### Corrigido
- **Relatório "Formas de Pagamento" (Financeiro e Histórico) subestimava a receita** de qualquer comanda em que o cliente usou pontos de fidelidade — o valor já vinha líquido de pontos ao fechar a comanda, mas o relatório descontava os pontos de novo por cima

## [v1.15.0] — 2026-07-07

### Adicionado
- **Pix na inscrição de campeonato**: pagamento da taxa é opcional (a vaga já vale na hora da inscrição) — o jogador vê um botão "Pagar inscrição via Pix" em Meus Campeonatos, com QR Code/copia-e-cola e confirmação automática; o Maikon acompanha quem pagou (Pix ou balcão) direto na lista de participantes, com botão para marcar pagamento manual de quem pagar no balcão
- **Aviso automático da fila de espera**: quando o estoque de um produto em pré-venda sai de zero, todo mundo na fila recebe notificação in-app + push + e-mail na hora, uma única vez por pessoa
- **Botão "Avisar fila"** em Admin → Pré-vendas → Lista de Espera: leva direto pra Mensageria com os clientes daquela fila já selecionados e o título/imagem do produto preenchidos
- **Minhas Filas** no perfil do cliente: nova aba mostra posição em cada lista de espera e reservas ativas com prazo de expiração, com botão pra sair/cancelar — sem precisar caçar o produto de novo

### Corrigido
- Extrato do Inter importava toda transação como despesa (inclusive Pix recebido) e pulava a maioria por falta de identificador único — a integração usava nomes de campo que não existem na API real do banco. Corrigido usando o schema real e o endpoint `/extrato/completo`, que traz o identificador necessário para não duplicar/perder lançamentos

## [v1.14.0] — 2026-07-07

### Adicionado
- **Pix na comanda do cliente**: quando o admin gera a cobrança, ela aparece **na hora** na tela do cliente (tempo real via SignalR) — QR Code, código copia-e-cola e botão **"Pagar no app do banco"** que abre a lista de apps do celular com o código já copiado; quem estiver com o site fechado recebe push no navegador
- **Confirmação automática do pagamento**: a tela do cliente verifica no Inter a cada 6 segundos — quando o Pix cai, a comanda fecha sozinha e os dois lados são avisados; o modal do admin também verifica sozinho a cada 5 segundos (sem precisar clicar em "Verificar pagamento")
- Se o cliente recarregar a página, a cobrança ativa reaparece (novo endpoint `GET /api/comanda/my/pix`)

### Corrigido
- "Verificar pagamento" mostrava erro genérico — agora exibe a mensagem real retornada pelo Inter quando a consulta falha

## [v1.13.1] — 2026-07-07

### Corrigido
- **Upload do certificado A1 rejeitado em produção ("senha incorreta")**: certificados ICP-Brasil mais antigos usam criptografia legada (RC2/3DES) que o OpenSSL do Linux desativa por padrão desde a versão 3 — e o .NET não confiava de forma consistente na configuração de ambiente pra reativar isso. A leitura do `.pfx` agora usa BouncyCastle (biblioteca própria, sem depender do OpenSSL do sistema) sempre que o carregamento nativo falhar — mesmo caminho usado no upload, na emissão de NFC-e e na Manifestação do Destinatário
- Testado com um certificado sintético gerado com o mesmo algoritmo legado antes de ir pra produção, incluindo assinatura digital real (o mesmo passo que a emissão de NFC-e faz) e rejeição correta de senha errada

## [v1.13.0] — 2026-07-06

### Adicionado
- **Manifestação do Destinatário ("DDA" fiscal)**: o sistema agora descobre automaticamente as NF-e que fornecedores emitem contra o CNPJ da loja, direto na SEFAZ (DFe Distribuição) — sem digitar nada
- **Contas a pagar automáticas**: as duplicatas (`<dup>`) do XML da NF-e viram lançamentos "a pagar" no financeiro, com vencimento, valor, parcela e fornecedor preenchidos; compras à vista geram lançamento único pelo total da nota
- **Aba "Notas Recebidas"** em `/admin/contas-receber`: lista as NF-e destinadas com status do pipeline (aguardando ciência → aguardando XML → contas geradas), botão "Sincronizar agora" e status da consulta automática
- **Ciência da Operação automática**: evento oficial 210210 registrado em lote na SEFAZ para liberar o download do XML completo
- **Cancelamento propagado**: se o fornecedor cancelar a NF-e, as contas a pagar pendentes dela são canceladas automaticamente
- Card SEFAZ em `/admin/integracoes` com botão de sincronização manual e orientação de configuração

### Corrigido
- **Pix sem QR Code e sem copia-e-cola**: o copia-e-cola agora é lido direto da resposta de criação da cobrança (`pixCopiaECola`), e o QR Code é gerado localmente (QRCoder) a partir dele — o modal nunca mais abre vazio quando o endpoint de QR do Inter falha
- **Upload do certificado A1 falhando no servidor**: habilitado o provider legacy do OpenSSL 3 no container — certificados ICP-Brasil empacotados com algoritmos antigos (RC2/3DES) eram rejeitados como "senha incorreta" no Linux; o erro do upload agora também mostra o detalhe técnico real

### Técnico
- Job em background a cada 2h (`SefazDistBackgroundService`), com tratamento de consumo indevido (cStat 656) e NSU incremental persistido por lote
- Novas: tabela `notas_destinadas` e coluna `dist_ultimo_nsu` em `fiscal_config` (criadas no startup)
- Reuso do certificado A1 criptografado e do `Zeus.Net.NFe.NFCe` já existentes — nenhuma dependência nova
- Deduplicação de contas por chave de acesso + número da duplicata (índice único existente em `external_transactions`)

---

## [v1.12.0] — 2026-07-06

### Adicionado
- **Mensageria** (`/admin/mensageria`): envio de notificações in-app, push no navegador e e-mail para clientes — por segmento (todos, com e-mail, crediário aberto, lista de espera, top 20 pontos) ou seleção manual
- **Imagem na notificação**: campo opcional de banner na mensageria — a imagem aparece na notificação in-app (sino), no push do navegador e no corpo do e-mail, com pré-visualização no painel antes do envio
- **Push no navegador**: notificações web push via VAPID — cliente recebe aviso mesmo com o site fechado; comando `gen-vapid` para gerar chaves no VPS
- **NFC-e** (`/admin/fiscal`): módulo completo de emissão de cupom fiscal eletrônico via DFe.NET, com certificado A1 e Natureza de Operação configuráveis
- **Pix Inter**: cobrança Pix com QR Code para Crediário e Comanda via API do Banco Inter (OAuth2 + mTLS, upload de certificado pelo painel de integrações)
- **Grade de variantes**: produtos com tamanho/cor funcionais no PDV e na comanda; estoque total reflete a soma das variantes
- **Fila de espera de pré-venda**: cliente entra na fila pela página pública do produto; admin vê a fila no drawer do produto, na aba Lista de Espera e em card no painel Análises, com botão "Vender"
- **Campeonatos — cadastro público**: criação de conta direto na inscrição do campeonato + vínculo de deck
- **Reset de senha funcional**: fluxo em duas fases em `/reset-password`

### Corrigido
- E-mail de anúncio agora escapa HTML do conteúdo e reaproveita a conexão SMTP no lote — falha em um destinatário não interrompe os demais; contador de enviados reflete apenas sucessos
- Hover quase invisível no tema claro em todo o site; banner promocional apagado pelo overlay escuro; título do modal de aviso ilegível no tema claro
- NCM genérico "inventado" removido do fiscal — nunca emite com valor chutado
- Referência circular ProductVariant→Product que sumia com todos os produtos do estoque
- Build de produção quebrado por `useSearchParams` sem Suspense

### Técnico
- Coluna `image_url` na tabela `notifications` (criada automaticamente no startup)
- `SendAnuncioAsync` retorna a contagem de e-mails enviados com sucesso; aceita imagem e link opcionais (botão "Ver no site")
- Service worker (`sw.js`) exibe o campo `image` do payload push

---

## [v1.11.0] — 2026-06-29

### Adicionado
- **Pré-vendas / Reservas** (`/admin/reservas`): clientes reservam produtos pelo app — estoque é bloqueado imediatamente mas a venda só entra no financeiro quando o admin "homologa"; na homologação, admin escolhe registrar como venda avulsa (frente de caixa) ou lançar em comanda aberta; opção de estender prazo +48h
- **Contas a Pagar / Receber** (`/admin/contas-receber`): módulo financeiro completo com lançamento manual, cards de resumo (a pagar, atrasado, vencendo em 7 dias, a receber, pago no mês) e marcação automática de contas vencidas como "atrasado"
- **Importação OFX**: upload de extrato bancário `.ofx` (qualquer banco que exporte nesse formato) — transações importadas automaticamente com deduplicação por FITID, já classificadas como pago
- **Integrações financeiras** (`/admin/integracoes`): painel com 4 fontes de dados — Inter PJ (OAuth2 + mTLS), Mercado Pago, SEFAZ NF-e (extrato de NF-e por CNPJ, requer certificado A1) e OFX manual; cada integração mostra status de conexão, última sincronização e botão de configurar
- **Criptografia AES-256-GCM**: Client Secrets e tokens OAuth armazenados no banco com criptografia simétrica de 256 bits; chave configurada via variável de ambiente `Encryption__Key` — nunca exposta em respostas de API
- **Marketplace bloqueado**: botão "Anunciar carta" exibe toast informativo enquanto o módulo de anúncios está em desenvolvimento; navegação, interesse e listagens existentes continuam funcionando normalmente

### Técnico
- Novas tabelas: `external_transactions` (transações de qualquer fonte) e `integration_configs` (credenciais criptografadas por integração)
- `EncryptionService`: AES-256-GCM, formato `Base64(nonce[12] + tag[16] + ciphertext)`; modo dev usa chave-zero; prod exige `Encryption__Key` configurado
- `OfxParserService`: parser regex para SGML/XML OFX; extrai FITID, TRNTYPE, DTPOSTED, TRNAMT, NAME/MEMO
- `SefazNfeService`: placeholder pronto para receber certificado A1 via `Sefaz:CertificatePath`
- `ContasReceberController`: CRUD completo + importação OFX + gestão de integrações (salva credenciais criptografadas, nunca as retorna)
- CNPJ Santuário Nerd `42.989.093/0001-79` pré-configurado para integração SEFAZ

---

## [v1.10.1] — 2026-06-28

### Adicionado
- **TCGdex — busca Pokémon em português**: integração com `api.tcgdex.net` (gratuita, sem autenticação) como fonte paralela à pokemontcg.io; agora é possível buscar pelo nome em português diretamente — "Transmissor da Equipe Rocket", "Mewtwo ex da Equipe Rocket", "Pikachu V" — sem precisar saber o nome em inglês
- **Fan-out paralelo**: as duas APIs rodam simultaneamente (`Task.WhenAll`); resultados são mesclados — pokemontcg.io fornece preços completos, TCGdex complementa com nomes PT e imagens WebP de alta qualidade
- **Imagens WebP via TCGdex**: cartas sem imagem no pokemontcg.io recebem automaticamente a imagem do TCGdex (`/low.webp` para thumbnail, `/high.webp` para modal)
- **Cartas exclusivas PT**: edições brasileiras não indexadas no pokemontcg.io aparecem nos resultados via TCGdex

### Corrigido
- **Resultados duplicados**: deduplicação por ID antes de retornar ao frontend elimina cartas repetidas
- **Aviso de idioma na UI**: placeholder e mensagem abaixo da busca indicam que Pokémon aceita nomes em inglês ou português; exemplos práticos (Rocket's Transmission, Dark Mewtwo, Rocket's Mewtwo ex) exibidos no admin
- **Fallback de imagem no deck builder**: `onError` nas tags `<img>` exibe o nome da carta se a URL falhar ao carregar

---

## [v1.10.0] — 2026-06-28

### Adicionado
- **Pokémon TCG — chave de API oficial**: integração com pokemontcg.io autenticada, eliminando limite de requisições da versão pública
- **Busca avançada Pokémon — 14 novos filtros**: além de nome, raridade e set, agora é possível filtrar por Subtipo (Basic/Stage 1/Stage 2/EX/GX/V/VMAX/VSTAR/Supporter/Item/Tool…), Tipo de Energia (Fire/Water/Grass/Lightning/Psychic/Fighting/Darkness/Metal/Dragon/Colorless/Fairy), Regulation Mark (A–H), Legalidade (Standard/Expanded/Unlimited), Série do set (Scarlet & Violet/Sword & Shield/Sun & Moon…), Código PTCGO, Artista, Evolui de, Número do Pokédex, HP mínimo/máximo e intervalo de data de lançamento do set
- **Busca somente por filtros**: agora é possível pesquisar sem digitar nome — apenas com filtros ativos (ex: "todas as cartas com Regulation Mark G legais em Standard")
- **Preços CardMarket (EUR) completos**: cada carta Pokémon agora exibe preços CardMarket — Média de venda, Tendência, Mais baixo, Ex+ baixo, Reverse Holo (venda/baixo/tendência) e médias de 1, 7 e 30 dias
- **Variantes TCGPlayer expandidas**: além de Normal, Holofoil, Reverse e 1ª Edição, agora exibe também Unlimited Normal e Unlimited Holo (relevantes para Base Set e coleções antigas)
- **Novos campos por carta**: SetSeries (série do set), SetPtcgoCode (código PTCGO), SetReleaseDate (data de lançamento), EvolvesFrom, EvolvesTo, NationalPokedexNumbers, Legalities (mapa de legalidade por formato)
- **Filtros Pokémon no Deck Builder**: os mesmos filtros avançados (subtipo, energia, reg mark, legalidade, série, PTCGO code, artista, evolui de) estão disponíveis na busca de cartas ao montar um deck
- **CardMarket no Deck Builder**: a prévia da carta no deck builder também exibe preços CardMarket (EUR: Tendência, Média, Mais baixo, Média 30d)

### Técnico
- Lucene query builder no backend constrói a query correta para cada filtro selecionado na UI
- `TcgController`: 14 novos `[FromQuery]` params + validação `hasFilters` (permite busca sem nome)
- `TcgApiClient`: `SearchPokemonCardsAsync` reescrito com builder completo; `MapPokemonCard` mapeia CardMarket + todos os novos campos; `ExtractAllPokemonPrices` inclui variantes Unlimited
- `ComandaDtos`: nova classe `CardMarketPricesApi` (13 campos); `TcgCardAllPrices` + `UnlimitedNormal`/`UnlimitedHolofoil`; `TcgApiCardResponse` + 8 novos campos
- `CardCache` (MongoDB): espelha todos os novos campos; nova classe `CardMarketCache`
- `lib/api.ts`: tipos `CardMarketPrices`, `TcgSearchParams`; `tcgApi.searchAdvanced(params)`

---

## [v1.9.0] — 2026-06-27

### Adicionado
- **Cartas TCG — filtros por jogo**: filtros dinâmicos de raridade, tipo e set aparecem automaticamente ao selecionar o jogo (Pokémon, MTG, Yu-Gi-Oh!, LoL Riftbound), seguindo os padrões de sites como Limitlesstcg, Scryfall e YGOProDeck
- **Cartas TCG — modal de detalhe da carta**: ao clicar numa carta, abre painel completo com imagem ampliada, todos os campos (HP, ATK/DEF, custo de mana, tipos, subtypes, artista), texto de regras/oracle/efeito, fraquezas e resistências (Pokémon), variantes de preço (Normal, Holo, Reverse, 1ª Ed.) em USD e R$ convertido
- **Cartas TCG — taxa BRL em tempo real**: widget no cabeçalho da tela de cartas mostra a cotação USD → R$ atualizada via AwesomeAPI, com indicador "Xmin atrás" e botão de refresh; cotação aplica-se ao preço de todas as cartas
- **Deck Builder — filtros por jogo**: mesmos filtros do admin (raridade, tipo, set) disponíveis na busca de cartas ao montar um deck
- **Deck Builder — prévia completa**: ao clicar numa carta, exibe texto de regras (MTG), efeito (YGO) e flavor text; fraquezas, resistências e custo de recuo (Pokémon); grid de variantes de preço (Normal / Holo / Reverse / 1ª Ed.) com USD + R$; HP dinâmico por jogo ("HP 120" para Pokémon, "3/4" para MTG, "ATK 2400 / DEF 2000" para YGO)
- **Deck Builder — busca por câmera**: botão de câmera abre galeria/câmera do celular (`<input capture="environment">`); imagem é processada e o texto detectado preenche o campo de busca automaticamente; funciona em 100% dos dispositivos iOS e Android
- **Deck Builder — importar lista**: importa listas no formato PTCG Live / Limitlesstcg (ex: `4 Pikachu PAL 058`); cartas são adicionadas ao deck sem desaparecer; suporte a múltiplas cartas em lote
- **LoL Riftbound — Riftcodex API**: integração com `api.riftcodex.com` (gratuita, sem autenticação) com 944 cartas; busca por nome, filtro por set; campos: nome, tipo, raridade, set, número, domínio, energy/might/power, texto da carta, imagem, keywords/tags
- **LoL Riftbound — Scrydex API**: fonte paralela opcional (`api.scrydex.com`) com preços de mercado (TCGPlayer); ativada configurando `TcgSettings:ScrydexApiKey` e `TcgSettings:ScrydexTeamId`; ignorada silenciosamente se não configurada
- **Multi-source com deduplicação**: busca de LoL Riftbound dispara Riftcodex + Scrydex em paralelo via `Task.WhenAll`; resultados fundidos por chave `nome::setCode::número`; campos faltantes preenchidos da fonte secundária; preços vêm do Scrydex quando disponível
- **Configuração TcgSettings**: nova seção no `appsettings.json` documentando as APIs de cada jogo com instruções de onde obter cada chave; Scryfall, YGOProDeck e Riftcodex não exigem configuração; Pokémon e Scrydex têm chaves opcionais

### Corrigido
- **Busca por código de set (PAL 058)**: busca retornava vazio porque o detector de query estruturada verificava `name.StartsWith("set:")` mas a query gerada era `set.ptcgoCode:PAL number:058`; corrigido para `name.Contains(':')`
- **Cache retornando resultados parciais**: MongoDB cache-aside devolvia apenas cartas já vistas antes; substituído por `IMemoryCache` com TTL de 5 minutos por chave de query — sempre consulta a API e cache o resultado completo
- **Filtros de jogo incorretos na tela de cartas admin**: lista de jogos usava `Magic: The Gathering` e `One Piece TCG` em vez de `Pokemon`, `MTG`, `Yu-Gi-Oh!`, `LoL Riftbound`
- **Importação de deck perdendo cartas**: `importDeckList()` chamava `onAdd({ tcgCardId: '__import__' })` que o componente pai ignorava; corrigido com callback `onImport(DeckCard[])` — pai faz merge das cartas importadas com o deck existente
- **Câmera de busca não funcionando**: `getUserMedia` + `TextDetector` não estão disponíveis na maioria dos navegadores móveis; substituído por `<input type="file" accept="image/*" capture="environment">`
- **MTG — informações trocadas**: `Hp` agora exibe `power/toughness`, `RegulationMark` recebe `manaCost`, `FlavorText` recebe `oracle_text`, `Types` recebe as cores da carta
- **YGO — ATK/DEF e efeito não apareciam**: `Hp` mapeado para `ATK xxx / DEF xxx` (ou nível/rank quando monster), `FlavorText` recebe `desc` (efeito da carta)
- **LoL Riftbound — schema errado no Riftcodex**: mapper usava campos planos (`rarity`, `set_code`, `image_url`) mas o schema real é aninhado (`classification.rarity`, `set.set_id`, `media.image_url`); reescrito completamente
- **LoL Riftbound — params errados na busca Riftcodex**: query usava `?q=` e `per_page=` em vez dos corretos `?query=` e `size=`

---

## [v1.8.1] — 2026-06-26

### Adicionado
- **Financeiro — Curva ABC**: classificação automática de produtos em A (80% da receita), B (95%) e C (restante); gráfico de Pareto com barras coloridas por classe, linha de acumulado e linhas de referência 80%/95%; tabela com colunas ordenáveis (Qtd, Preço Médio, Margem, Receita) e filtros por classe e categoria; painel explicativo do conceito ABC integrado
- **Financeiro — gráfico animado**: entrada suave com animação spring nas barras do gráfico de receita por dia (scaleY + easing cubic-bezier)
- **Financeiro — mini filtro de período**: contador de dias disponível diretamente abaixo do gráfico, sem precisar subir até o topo da página
- **Financeiro — pop-up de detalhe do dia**: ao clicar em uma barra do gráfico, abre modal com donut por forma de pagamento, receita, custo e margem daquele dia
- **Estoque — cards de resumo**: painel com total de peças em estoque, valor imobilizado, contagem de itens com estoque baixo e zerado
- **Estoque — filtros por situação**: chips Todos / Normal / Estoque Baixo / Zerado com contagens em tempo real; ao selecionar Baixo ou Zerado, lista é reordenada automaticamente do pior para o melhor
- **Estoque — drawer de detalhe do produto**: painel deslizante ao clicar em qualquer linha — exibe imagem, nome, categoria, código de barras, preço, custo, barra de margem, barra de estoque vs mínimo, valor imobilizado e botões rápidos de ajuste de quantidade
- **Frente de Caixa — layout 2 colunas no step de produtos**: catálogo de produtos à esquerda + painel de carrinho sempre visível à direita; feedback imediato ao adicionar itens sem precisar avançar para a próxima etapa
- **Assistente IA — navegação por voz**: comando de texto ou voz redireciona o usuário para qualquer página do sistema ("abre o estoque", "vai pro financeiro", "nova venda")
- **Assistente IA — entrada por voz**: botão de microfone no widget; fala é transcrita automaticamente e enviada ao Gemini (Chrome/Edge)
- **Assistente IA — resposta em voz**: toggle de alto-falante no cabeçalho do widget para leitura em voz alta das respostas em PT-BR
- **Assistente IA — contexto atualizado**: Gemini agora conhece todas as categorias da loja (Beyblade, Action Figures, Canecas, etc.), formas de pagamento dos últimos 30 dias, total de peças e produtos zerados em estoque

### Corrigido
- **Financeiro — tooltip saindo do viewBox em barras altas**: tooltip ficava cortado pelo viewBox em produtos com alta receita; corrigido com clamping de posição vertical
- **Financeiro — tooltip do Pareto saindo da área**: mesmo problema no gráfico de Pareto; corrigido com clamping horizontal e vertical
- **Financeiro — pizza 100% invisível**: quando apenas uma forma de pagamento cobria 100% das vendas, o arco SVG degenerava (ponto de início = fim) e ficava transparente; corrigido renderizando como dois semicírculos de 180°
- **Frente de Caixa — backdrop não cobrindo a sidebar**: modal com `position: fixed` ficava preso dentro do `<main overflow-auto>`, não cobrindo o menu lateral; corrigido com `createPortal` renderizando no `document.body`
- **Estoque — drawer sem imagem**: drawer usava apenas o campo `imageUrls` (array), mas a maioria dos produtos salva a imagem em `imageUrl` (string); corrigido com fallback para o campo singular
- **Sidebar — logo incorreta**: avatar do Maikon substituído pela logo oficial em todas as ocorrências da sidebar (desktop e mobile)

---

## [v1.8.0] — 2026-06-25

### Adicionado
- **Atalhos de teclado globais**: navegação por tecla única sem precisar clicar no menu — D (Dashboard), P (PDV), E (Estoque), U (Clientes), C (Crediário), F (Financeiro), R (Relatórios), A (Campeonatos); Esc fecha qualquer modal aberto
- **Painel de ajuda de atalhos**: tecla `?` abre/fecha overlay com todos os atalhos disponíveis e suas descrições
- **Badges de atalho no Sidebar**: ao passar o mouse sobre itens do menu no desktop, a tecla correspondente aparece discretamente ao lado do nome
- **Financeiro — gráfico de pizza para 1 dia**: quando o filtro cobre um único dia, o gráfico de barras é substituído automaticamente por um gráfico de pizza por forma de pagamento com hover interativo
- **Manual atualizado**: nova seção 11 "Atalhos de Teclado" com descrição de todos os atalhos disponíveis

### Corrigido
- **Financeiro — labels sobrepostas no gráfico de barras**: labels do eixo X eram exibidas em toda barra com receita — em meses completos causava ~25 labels sobrepostas; corrigido para exibir apenas labels espaçadas dinamicamente de acordo com a largura disponível
- **Login — mensagem de erro para rate limit**: erro 429 (muitas tentativas) mostrava "E-mail ou senha inválidos" — agora exibe "Muitas tentativas. Aguarde 1 minuto e tente novamente."
- **Rate limiting — IP real com Cloudflare**: o rate limiter usava o IP do nó Cloudflare como chave, fazendo todos os usuários compartilharem o limite de 5 logins/minuto; corrigido para usar o header `CF-Connecting-IP` (IP real do cliente)
- **Acesso de operadores ao Financeiro**: `AnalyticsController` usava `[Authorize(Roles="Admin")]` bloqueando operadores mesmo com permissão `financeiro`; corrigido para `[Authorize(Policy="AdminOnly")]`; `RotasPrefixo[Financeiro]` também atualizado com `/api/analytics/financeiro`
- **Race condition em saldo de pontos/cashback**: deduções simultâneas podiam resultar em saldo negativo; substituído por `ExecuteUpdateAsync` com UPDATE atômico no banco
- **MongoDB — busca TCG com regex de usuário**: input do usuário era passado diretamente a `BsonRegularExpression` permitindo ReDoS; corrigido com `Regex.Escape()`
- **Venda avulsa — erros silenciosos**: `catch(() => {})` na carga inicial e no refresh de vendas do dia substituído por `toast.error()` com mensagem descritiva

---

## [v1.7.5] — 2026-06-23

### Adicionado
- **Edição de comanda fechada (Admin)**: admin pode editar qualquer comanda já fechada — forma de pagamento, segundo pagamento, desconto, cliente e itens (adicionar, remover, alterar quantidade/preço); estoque é ajustado atomicamente e total recalculado automaticamente
- **Badge PROMOÇÃO com cor inline**: letras brancas garantidas via `style` inline, evitando inconsistência de carregamento do Tailwind CSS
- **Logo da mesa em moldura redonda**: tela de login agora exibe o mascote em container circular

### Corrigido
- **Modal de confirmação na comanda do cliente**: z-index elevado para `z-[60]` — não ficava mais escondido atrás do bottom sheet (`z-50`)
- **Mascote removido do cabeçalho da mesa**: o círculo com logo foi removido do header da tela de mesa; mascote mantido flutuando abaixo do cabeçalho
- **Segurança (5 vulnerabilidades)**: refresh token com hash SHA-256, COOKIE_SECURE sem bypass de env var, ProductService com update campo-a-campo e ajuste atômico de estoque com guard de negatividade

---

## [v1.7.4] — 2026-06-22

### Adicionado
- **Histórico de comandas — filtros**: nova barra de filtros na tab Histórico do dashboard com busca por nome do cliente e intervalo de horário (de HH:mm até HH:mm); breakdown por forma de pagamento e total refletem os resultados filtrados
- **Manual atualizado**: seções Dashboard (filtros do histórico), Crediário (recebimentos no financeiro + PDF) e Relatórios (relatório de crediário PDF) atualizadas na página Sobre

---

## [v1.7.3] — 2026-06-22

### Adicionado
- **Financeiro — Crediários recebidos no período**: o card "Crediários abertos" agora exibe no sub-texto o total recebido no período filtrado; ao clicar abre modal com lista detalhada de cada pagamento (cliente, valor, forma de pagamento, horário e observação)
- **Relatório PDF de Crediário**: novo PDF disponível na tela de Relatórios — mostra situação atual de todos os devedores (saldo, dias em atraso, vencimento, WhatsApp) e tabela completa de pagamentos recebidos no mês com subtotal ao final

---

## [v1.7.2] — 2026-06-22

### Corrigido
- **Financeiro — filtro "Hoje" zerado**: `toDateInput` usava `toISOString()` (UTC) em vez de data local — após 21h no Brasil o frontend mandava "amanhã" pro backend, resultando em dados zerados (exceto crediário, que não depende do filtro de data)
- **Gráfico de receita sem labels**: backend retornava dia no formato `dd/MM` mas frontend aplicava `.slice(5)` esperando `yyyy-MM-dd` — labels ficavam em branco; corrigido para ISO no AnalyticsController
- **PDFs de relatório com data incorreta**: funções de geração de PDF (Financeiro Mensal e PDV) usavam `toISOString()` para calcular início/fim, podendo retornar um dia a menos ou a mais por causa do UTC
- **Relatório de vendas e crediário sem fuso horário**: RelatoriosController usava UTC puro — vendas após 21h no Brasil (00h UTC do dia seguinte) podiam cair no mês errado; corrigido para horário de Brasília igual ao AnalyticsController

---

## [v1.7.1] — 2026-06-22

### Adicionado
- **Sistema de preferências por perfil**: VLibras, chat IA, intervalo de atualização do dashboard, painéis visíveis e desconto padrão do PDV configuráveis por usuário — mudanças aplicadas em tempo real sem recarregar a página
- **Dashboard redesenho**: 3 tabs (Ativas / Histórico / Análises) — comandas aparecem imediatamente ao abrir o painel, sem scroll
- **Tab Análises no dashboard**: painéis financeiros colapsáveis com persistência individual, esquema de cores do gráfico (Padrão, Azul, Neon) e intervalo de atualização automática configuráveis
- **PDV — Wizard 3 etapas**: fluxo guiado (cliente → itens → pagamento) com analytics integrados de pico de horário, top produtos e formas de pagamento usadas
- **PDV — Barra flutuante de finalização**: visível em todas as etapas, com desconto rápido embutido e total atualizado em tempo real
- **PDV — Segundo pagamento livre**: valor do segundo método pode ser qualquer valor (antes era calculado automaticamente pelo saldo restante)
- **Carrossel de banners**: rotação automática com setas de navegação na seção de avisos/destaques e no hero da landing page
- **Campeonatos**: confirmação de pré-inscrições recebidas pela landing page + pódio com lista completa de participantes
- **Chat IA**: botão arrastável com posição salva entre sessões, posição fixa configurável por canto da tela

### Corrigido
- Preferências exigiam F5 para serem aplicadas — agora propagam via Context React em tempo real para todos os componentes
- Margem financeira exibida como % sobre custo (padrão de mercado), não em reais absolutos
- Intervalo de polling do dashboard recria o timer imediatamente ao ser alterado nas configurações
- Interceptor de API redireciona por contexto (/admin → /login, /cliente → /entrar) em vez de sempre ir para /login
- Custo de vendas avulsas históricas corrigido via backfill automático

---

## [v1.7.0] — 2026-06-16

### Adicionado
- **Sistema de Perfis de Acesso**: admin cria perfis nomeados (ex: Caixa, Estoquista) com checklist de 14 permissões e os atribui a operadores
- **Aba Operadores** na tela de usuários: cadastro de operadores com e-mail, senha e perfil atribuído
- **Sidebar dinâmica**: operadores veem apenas as seções permitidas pelo seu perfil
- **Renovação automática de sessão**: token renovado silenciosamente a cada 45 min, evitando desconexão por inatividade
- **Manual do usuário** na página Sobre: 9 módulos explicados com seções expansíveis

### Corrigido
- Pontos de fidelidade não são mais acumulados quando cashback é usado em qualquer parte do pagamento (método principal ou secundário)
- Operadores redirecionados corretamente para o painel admin ao fazer login (antes iam para a tela de cliente)

---

## [v1.6.0] — 2026-06-15

### Adicionado
- **Histórico de cliente** na área de usuários: acesse comandas, vendas no caixa (PDV), crediários e campeonatos de cada cliente em um único painel
- Vendas avulsas no caixa agora vinculam o cliente identificado, permitindo rastreamento futuro no histórico
- Estatísticas do cliente: total de visitas, total gasto, primeira e última visita

### Corrigido
- **Crediário**: itens de todas as comandas acumuladas agora aparecem corretamente no painel de crediário — antes apenas a primeira comanda aparecia
- **Venda Avulsa (mobile)**: barra fixa no rodapé do celular com total e botão "Finalizar" sem precisar rolar a página
- **Crediário**: overflow de DateTime ao calcular período de itens de crediário aberto (erro 500 no servidor)

---

## [v1.5.0] — 2026-06-12

### Adicionado
- Página **Sobre o Sistema** com versionamento e histórico de atualizações
- Relatório **PDV** com receita dia a dia, top produtos e formas de pagamento
- Relatório **Clientes** com pontos, validade e status de atividade
- Relatório **Comandas Abertas** com filtro por dias de abertura

### Corrigido
- Datas do relatório PDV exibindo "Invalid Date" (backend enviava apenas dd/MM)
- Pontos de fidelidade expirando em 1 ano em vez de 30 dias em ComandaService e VendaAvulsaService
- Autenticação MongoDB habilitada em produção com script de migração sem downtime

---

## [v1.4.0] — 2026-05-20

### Adicionado
- Pré-inscrições de campeonatos via landing page pública
- Pódio de campeonatos visível no painel do admin
- Painel de LGPD e auditoria de ações

### Corrigido
- Dashboard: barras do gráfico ancoradas corretamente no bottom
- Card do gráfico não esticava mais com o grid

---

## [v1.3.0] — 2026-05-10

### Adicionado
- Relatório de estoque em PDF
- Relatório financeiro e operacional em PDF
- Sistema de crediário com vencimento e histórico de itens

### Corrigido
- Foto de perfil do cliente não aparecia na área administrativa
- QR Codes de gatilho com link correto para o produto

---

## [v1.2.0] — 2026-04-15

### Adicionado
- Frente de Caixa (Venda Avulsa) com múltiplas formas de pagamento
- Pontos de fidelidade: 1 ponto por R$1 gasto, validade de 30 dias
- Cashback e pagamento por pontos acumulados

---

## [v1.1.0] — 2026-03-20

### Adicionado
- Catálogo TCG com busca integrada à API externa
- Campeonatos com inscrições e gerenciamento de rodadas
- Anúncios e banners configuráveis pelo admin

---

## [v1.0.0] — 2026-03-01

### Adicionado
- Lançamento inicial do sistema Santuário Nerd
- Gestão de estoque, categorias e produtos
- Painel administrativo com dashboard financeiro em tempo real
- Comandas de mesa com abertura, itens e fechamento
- Área do cliente com pontos, histórico e perfil
