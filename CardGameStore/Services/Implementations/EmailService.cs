// =============================================================================
// EmailService.cs — Envio de emails via SMTP
//
// Configuração (appsettings.json ou variáveis de ambiente):
//   EmailSettings__Host     → smtp.gmail.com  (ou smtp.sendgrid.net etc.)
//   EmailSettings__Port     → 587
//   EmailSettings__User     → seu@email.com
//   EmailSettings__Password → senha-de-app ou api-key
//   EmailSettings__From     → noreply@softnerd.com.br
//   EmailSettings__AppUrl   → https://softnerd.com.br (para montar o link de reset)
//
// Para Gmail: ative "Senhas de app" nas configurações da conta Google.
// Para SendGrid: use smtp.sendgrid.net:587, usuário "apikey", senha = API Key.
// =============================================================================

using System.Net;
using System.Net.Mail;
using CardGameStore.Services.Interfaces;

namespace CardGameStore.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IConfiguration         _config;
    private readonly ILogger<EmailService>  _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendPasswordResetAsync(string toEmail, string toName, string resetToken)
    {
        var appUrl = _config["SmtpSettings:AppUrl"] ?? _config["EmailSettings:AppUrl"] ?? "https://santuarionerd.com.br";
        var link   = $"{appUrl}/reset-password?token={Uri.EscapeDataString(resetToken)}";

        var body = $"""
            <p>Olá, <strong>{toName}</strong>!</p>
            <p>Recebemos uma solicitação de redefinição de senha para sua conta no <strong>softNerd</strong>.</p>
            <p>
              <a href="{link}" style="background:#f59e0b;color:#000;padding:12px 24px;border-radius:8px;text-decoration:none;font-weight:bold;">
                Redefinir minha senha
              </a>
            </p>
            <p style="color:#888;font-size:12px;">
              Este link expira em 2 horas. Se você não solicitou a redefinição, ignore este email.
            </p>
            """;

        await SendAsync(toEmail, toName, "Redefinição de senha — softNerd", body);
    }

    public async Task SendWelcomeAsync(string toEmail, string toName)
    {
        var body = $"""
            <p>Olá, <strong>{toName}</strong>! Seja bem-vindo(a) ao softNerd!</p>
            <p>Seu cadastro foi criado automaticamente ao escanear o QR Code da mesa.</p>
            <p>Acumule pontos a cada visita e troque por produtos na loja.</p>
            <p style="color:#888;font-size:12px;">
              Dúvidas? Fale com o Maikon no balcão.
            </p>
            """;

        await SendAsync(toEmail, toName, "Bem-vindo(a) ao softNerd!", body);
    }

    public async Task SendCrediarioAbertoAsync(string toEmail, string toName, decimal valor, DateTime vencimento)
    {
        // Vencimento é guardado no fim do dia em Brasília (23:59:59 daqui) — converte pra lá
        var venc = Common.Brasilia.ParaBrasilia(vencimento).ToString("dd/MM/yyyy");
        var body = $"""
            <div style="font-family:sans-serif;max-width:500px">
              <h2 style="color:#7839F3">softNerd — Crediário Aberto</h2>
              <p>Olá, <strong>{toName}</strong>!</p>
              <p>
                Uma comanda foi registrada no seu crediário.
                Por favor, efetue o pagamento até a data de vencimento.
              </p>
              <table style="width:100%;border-collapse:collapse;margin:16px 0">
                <tr>
                  <td style="padding:8px;color:#666">Valor</td>
                  <td style="padding:8px;font-weight:bold;color:#111">{Common.Dinheiro.Brl(valor)}</td>
                </tr>
                <tr style="background:#f9f9f9">
                  <td style="padding:8px;color:#666">Vencimento</td>
                  <td style="padding:8px;font-weight:bold;color:#dc2626">{venc}</td>
                </tr>
              </table>
              <p>
                Você pode acompanhar o saldo e as compras no seu perfil, na aba Dívida.
                Para quitar, é só passar no balcão ou pagar por Pix.
              </p>
              <p style="color:#888;font-size:12px">softNerd — Sistema de Gestão</p>
            </div>
            """;

        await SendAsync(toEmail, toName, $"Crediário aberto — {Common.Dinheiro.Brl(valor)} vence em {venc}", body);
    }

    public Task SendPontosLembreteAsync(string toEmail, string toName, string assunto, string mensagem)
    {
        var texto = System.Text.Encodings.Web.HtmlEncoder.Default.Encode(mensagem);
        return SendAsync(toEmail, toName, assunto,
            $"<h2>Seus pontos de fidelidade</h2><p>{texto}</p><p>Confira o extrato na aba Pontos do seu perfil.</p>",
            propagarFalha: true);
    }

    public async Task SendCrediarioLembreteAsync(string toEmail, string toName, string assunto, string mensagem)
    {
        // Escapa linha a linha: o HtmlEncoder também codificaria a quebra de linha
        var html = string.Join("<br>", mensagem.Split('\n')
            .Select(l => System.Text.Encodings.Web.HtmlEncoder.Default.Encode(l)));
        var body = $"""
            <div style="font-family:sans-serif;max-width:500px;line-height:1.5">
              <h2 style="color:#7839F3">Lembrete do crediário</h2>
              <p>{html}</p>
              <p style="color:#888;font-size:12px">Mensagem automática — se já pagou, pode desconsiderar.</p>
            </div>
            """;

        await SendAsync(toEmail, toName, assunto, body);
    }

    public async Task SendCrediarioPagoAsync(string toEmail, string toName, decimal valor)
    {
        var body = $"""
            <div style="font-family:sans-serif;max-width:500px">
              <h2 style="color:#00F0A8">softNerd — Crediário Quitado</h2>
              <p>Olá, <strong>{toName}</strong>!</p>
              <p>
                Seu crediário de <strong>{Common.Dinheiro.Brl(valor)}</strong> foi quitado com sucesso.
                Obrigado pelo pagamento!
              </p>
              <p style="color:#888;font-size:12px">softNerd — Sistema de Gestão</p>
            </div>
            """;

        await SendAsync(toEmail, toName, "Crediário quitado — softNerd", body);
    }

    // ── Campeonato: comprovante e cobrança (v1.98.0) ─────────────────────────
    // Os dados chegam prontos (EmailDaInscricao): datas em Brasília e o nome da loja do SiteConfig. O modelo
    // antigo assinava "softNerd" e formatava a hora pelo fuso do servidor (UTC no Docker).

    private string UrlDoSite(string caminho)
    {
        var appUrl = (_config["SmtpSettings:AppUrl"] ?? _config["EmailSettings:AppUrl"] ?? "https://santuarionerd.com.br").TrimEnd('/');
        return caminho.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? caminho : $"{appUrl}{(caminho.StartsWith('/') ? "" : "/")}{caminho}";
    }

    private static string Linha(string rotulo, string valor, bool listrada) => $"""
                <tr{(listrada ? " style=\"background:#f6f7fb\"" : "")}>
                  <td style="padding:8px 10px;color:#555">{WebUtility.HtmlEncode(rotulo)}</td>
                  <td style="padding:8px 10px;font-weight:bold;color:#111">{WebUtility.HtmlEncode(valor)}</td>
                </tr>
        """;

    public async Task SendComprovanteInscricaoAsync(string toEmail, ComprovanteInscricaoEmail c)
    {
        var linhas = new List<(string, string)>
        {
            ("Campeonato", c.Campeonato), ("Jogo", c.Jogo), ("Data", c.DataDoCampeonato),
            ("Jogador", c.Jogador), ("Nº do jogador", $"#{c.NumeroDoJogador}"),
        };
        if (c.Valor is not null)
        {
            linhas.Add(("Inscrição", c.Valor));
            if (c.FormaDePagamento is not null) linhas.Add(("Pago via", c.FormaDePagamento));
            if (c.PagoEm is not null) linhas.Add(("Pago em", c.PagoEm));
        }
        else linhas.Add(("Inscrição", "Gratuita"));
        linhas.Add(("Código da inscrição", c.Codigo));

        var tabela = string.Concat(linhas.Select((l, i) => Linha(l.Item1, l.Item2, i % 2 == 1)));
        var loja = WebUtility.HtmlEncode(c.Loja);
        var body = $"""
            <div style="font-family:sans-serif;max-width:520px;color:#111">
              <h2 style="color:#1d4ed8;margin-top:0">Inscrição confirmada ✅</h2>
              <p>Olá, <strong>{WebUtility.HtmlEncode(c.Jogador)}</strong>! Sua vaga está garantida.</p>
              <table style="width:100%;border-collapse:collapse;margin:16px 0;font-size:14px">
                {tabela}
              </table>
              <p>Mostre este comprovante (ou o botão "Comprovante" na sua conta) no dia do campeonato.</p>
              <p style="margin:20px 0">
                <a href="{UrlDoSite(c.Link)}"
                   style="display:inline-block;background:#1d4ed8;color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:bold">
                  Ver na minha conta
                </a>
              </p>
              <p style="color:#777;font-size:12px">Comprovante de inscrição, sem valor fiscal. {loja}.<br/>
                Não quer receber estes e-mails? Desligue em Configurações, na sua conta.</p>
            </div>
            """;

        await SendAsync(toEmail, c.Jogador, $"{c.Loja} — inscrição confirmada: {c.Campeonato}", body);
    }

    public async Task SendComprovanteCompraAsync(string toEmail, ComprovanteCompraEmail c)
    {
        string Td(string v, bool direita = false, bool negrito = false) =>
            $"<td style=\"padding:7px 10px;{(direita ? "text-align:right;" : "")}{(negrito ? "font-weight:bold;" : "")}\">{WebUtility.HtmlEncode(v)}</td>";
        var itens = string.Concat(c.Itens.Select((i, n) =>
            $"<tr{(n % 2 == 1 ? " style=\"background:#f6f7fb\"" : "")}>{Td($"{i.Quantidade}× {i.Nome}")}{Td(i.Subtotal, direita: true)}</tr>"));
        var extras = "";
        if (c.Desconto is not null) extras += $"<tr>{Td("Desconto")}{Td("−" + c.Desconto, direita: true)}</tr>";
        if (c.Pontos is not null)   extras += $"<tr>{Td("Pontos usados")}{Td("−" + c.Pontos, direita: true)}</tr>";
        var pagamento = string.Join("<br/>", c.Pagamento.Select(WebUtility.HtmlEncode));
        var loja = WebUtility.HtmlEncode(c.Loja);
        var body = $"""
            <div style="font-family:sans-serif;max-width:520px;color:#111">
              <h2 style="color:#1d4ed8;margin-top:0">Comprovante de compra</h2>
              <p>Olá, <strong>{WebUtility.HtmlEncode(c.Cliente)}</strong>! Obrigado pela compra na {loja}.</p>
              <p style="color:#555;margin:0">{WebUtility.HtmlEncode(c.Origem)} · {WebUtility.HtmlEncode(c.Quando)}</p>
              <table style="width:100%;border-collapse:collapse;margin:14px 0;font-size:14px">
                {itens}
                {extras}
                <tr style="border-top:2px solid #111">{Td("Total", negrito: true)}{Td(c.Total, direita: true, negrito: true)}</tr>
              </table>
              <p style="margin:0 0 4px;color:#555">Pagamento</p>
              <p style="margin:0 0 14px;font-weight:bold">{pagamento}</p>
              <p style="color:#555;margin:0">Código da compra: <strong>{WebUtility.HtmlEncode(c.Codigo)}</strong></p>
              <p style="margin:20px 0">
                <a href="{UrlDoSite(c.Link)}"
                   style="display:inline-block;background:#1d4ed8;color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:bold">
                  Ver minhas compras
                </a>
              </p>
              <p style="color:#777;font-size:12px">Comprovante de compra, sem valor fiscal. {loja}.<br/>
                Não quer receber estes e-mails? Desligue em Configurações, na sua conta.</p>
            </div>
            """;

        await SendAsync(toEmail, c.Cliente, $"{c.Loja} — comprovante de compra ({c.Total})", body);
    }

    public async Task SendCobrancaInscricaoAsync(string toEmail, CobrancaInscricaoEmail c)
    {
        var loja  = WebUtility.HtmlEncode(c.Loja);
        var prazo = c.PrazoDaVaga is null ? "" : $"""
              <p style="background:#fff7ed;border:1px solid #fdba74;border-radius:8px;padding:10px 12px;color:#9a3412">
                <strong>Sua vaga fica guardada até {WebUtility.HtmlEncode(c.PrazoDaVaga)}.</strong> Depois disso ela volta pro público.
              </p>
            """;
        var body = $"""
            <div style="font-family:sans-serif;max-width:520px;color:#111">
              <h2 style="color:#1d4ed8;margin-top:0">Pague sua inscrição</h2>
              <p>Olá, <strong>{WebUtility.HtmlEncode(c.Jogador)}</strong>! A loja inscreveu você em
                 <strong>{WebUtility.HtmlEncode(c.Campeonato)}</strong>. Pague <strong>{WebUtility.HtmlEncode(c.Valor)}</strong>
                 pelo site para garantir a vaga.</p>
              {prazo}
              <p style="margin:20px 0">
                <a href="{UrlDoSite(c.Link)}"
                   style="display:inline-block;background:#16a34a;color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:bold">
                  Pagar inscrição
                </a>
              </p>
              <p style="color:#555;font-size:13px">O botão abre a sua conta no site da {loja}, onde aparecem o QR Code e o código Pix.
                 Por segurança, a loja nunca manda o código Pix por e-mail.</p>
              <p style="color:#777;font-size:12px">Não quer receber estes e-mails? Desligue em Configurações, na sua conta.</p>
            </div>
            """;

        await SendAsync(toEmail, c.Jogador, $"{c.Loja} — pague a inscrição: {c.Campeonato}", body);
    }

    public async Task SendWaitListNotifiedAsync(string toEmail, string toName, string productName, string productUrl)
    {
        var body = $"""
            <div style="font-family:sans-serif;max-width:500px">
              <h2 style="color:#7C3AED">softNerd — Chegou sua vez! 🎉</h2>
              <p>Olá, <strong>{toName}</strong>!</p>
              <p>
                Boa notícia! Você é o próximo da lista de espera para o produto
                <strong>{productName}</strong>.
              </p>
              <p>
                <a href="{productUrl}"
                   style="display:inline-block;background:#7C3AED;color:#fff;padding:12px 24px;border-radius:8px;text-decoration:none;font-weight:bold;">
                  Ver produto
                </a>
              </p>
              <p style="color:#888;font-size:12px">
                Se não conseguir finalizar a compra, entre em contato com a loja pelo WhatsApp.
              </p>
              <p style="color:#888;font-size:12px">softNerd — Sistema de Gestão</p>
            </div>
            """;

        await SendAsync(toEmail, toName, $"Chegou sua vez — {productName}", body);
    }

    public async Task<int> SendAnuncioAsync(IEnumerable<(string email, string name)> destinatarios, string titulo, string corpo,
                                            string? imageUrl = null, string? link = null)
    {
        var appUrl = (_config["SmtpSettings:AppUrl"] ?? _config["EmailSettings:AppUrl"] ?? "https://santuarionerd.com.br").TrimEnd('/');

        // Conteúdo vem de campos de texto livre do admin: escapa HTML e preserva quebras de linha.
        var tituloHtml = WebUtility.HtmlEncode(titulo);
        var corpoHtml  = WebUtility.HtmlEncode(corpo).Replace("\n", "<br/>");

        string AbsoluteUrl(string url) =>
            url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? url : $"{appUrl}{(url.StartsWith('/') ? "" : "/")}{url}";

        var imagemHtml = string.IsNullOrWhiteSpace(imageUrl) ? "" : $"""
              <img src="{AbsoluteUrl(imageUrl)}" alt=""
                   style="width:100%;max-width:520px;border-radius:12px;display:block;margin:0 0 16px 0"/>
            """;

        var botaoHtml = string.IsNullOrWhiteSpace(link) ? "" : $"""
              <p style="margin:20px 0">
                <a href="{AbsoluteUrl(link)}"
                   style="display:inline-block;background:#7839F3;color:#fff;padding:12px 28px;border-radius:8px;text-decoration:none;font-weight:bold">
                  Ver no site
                </a>
              </p>
            """;

        var host     = _config["SmtpSettings:Host"];
        var portStr  = _config["SmtpSettings:Port"];
        var user     = _config["SmtpSettings:Username"];
        var password = _config["SmtpSettings:Password"];
        var from     = _config["SmtpSettings:FromEmail"] ?? user;
        var fromName = _config["SmtpSettings:FromName"] ?? "softNerd";

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning("EmailService: SmtpSettings não configurado. Anúncio '{Titulo}' não foi enviado.", titulo);
            return 0;
        }

        var unsubscribeMailto = $"mailto:{from}?subject={Uri.EscapeDataString("Cancelar inscrição - " + titulo)}";

        var body = $"""
            <div style="font-family:sans-serif;max-width:520px">
              {imagemHtml}
              <h2 style="color:#7839F3;margin-top:0">{tituloHtml}</h2>
              <div style="margin:16px 0;color:#333;line-height:1.6">
                {corpoHtml}
              </div>
              {botaoHtml}
              <hr style="border:none;border-top:1px solid #eee;margin:24px 0"/>
              <p style="color:#888;font-size:12px">
                Você recebe este email por ser cliente softNerd.<br/>
                Dúvidas? Fale com o Maikon no balcão.<br/>
                Não quer mais receber estes avisos? <a href="{unsubscribeMailto}" style="color:#888">Clique aqui para se descadastrar</a>.
              </p>
            </div>
            """;

        var textBody = $"""
            {titulo}

            {corpo}

            {(string.IsNullOrWhiteSpace(link) ? "" : $"Ver no site: {AbsoluteUrl(link)}\n")}
            --
            Você recebe este email por ser cliente softNerd. Dúvidas? Fale com o Maikon no balcão.
            Não quer mais receber estes avisos? Responda este email pedindo para ser descadastrado.
            """;

        var port = int.TryParse(portStr, out var p) ? p : 587;
        using var client = new SmtpClient(host, port)
        {
            Credentials    = new NetworkCredential(user, password),
            EnableSsl      = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
        };

        // Reutiliza a mesma conexão SMTP para o lote inteiro — falha em um
        // destinatário não interrompe os demais.
        var enviados = 0;
        foreach (var (email, name) in destinatarios)
        {
            try
            {
                using var msg = new MailMessage
                {
                    From       = new MailAddress(from!, fromName),
                    Subject    = $"softNerd — {titulo}",
                    Body       = textBody,
                    IsBodyHtml = false,
                };
                msg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(body, null, "text/html"));
                msg.Headers.Add("List-Unsubscribe", $"<{unsubscribeMailto}>");
                msg.To.Add(new MailAddress(email, name));
                await client.SendMailAsync(msg);
                enviados++;
            }
            catch (Exception ex)
            {
                // Sem o destinatário (dado privado) e sem o título cru (texto de fora vira linha falsa no log)
                _logger.LogError(ex, "Falha ao enviar um anúncio por e-mail");
            }
        }

        _logger.LogInformation("Anúncio '{Titulo}': {Ok} de {Total} e-mails enviados.", titulo, enviados, destinatarios.Count());
        return enviados;
    }

    // ── LGPD ──────────────────────────────────────────────────────────────────

    public async Task SendLgpdConfirmationAsync(
        string   toEmail,
        string   toName,
        string   protocol,
        string   requestType,
        DateTime deadline)
    {
        var prazo = deadline.ToLocalTime().ToString("dd/MM/yyyy");
        var body = $"""
            <div style="font-family:sans-serif;max-width:560px;color:#222">
              <h2 style="color:#7839F3">softNerd — Solicitação LGPD Recebida</h2>
              <p>Olá, <strong>{toName}</strong>!</p>
              <p>
                Sua solicitação de <strong>{requestType}</strong> de dados pessoais foi recebida
                com sucesso pela <strong>softNerd</strong>.
              </p>
              <table style="width:100%;border-collapse:collapse;margin:20px 0;font-size:14px">
                <tr style="background:#f5f0ff">
                  <td style="padding:10px 14px;color:#555;width:40%">Número de Protocolo</td>
                  <td style="padding:10px 14px;font-weight:bold;font-family:monospace">{protocol}</td>
                </tr>
                <tr>
                  <td style="padding:10px 14px;color:#555">Tipo de Solicitação</td>
                  <td style="padding:10px 14px;font-weight:bold">{requestType}</td>
                </tr>
                <tr style="background:#f5f0ff">
                  <td style="padding:10px 14px;color:#555">Prazo de Resposta</td>
                  <td style="padding:10px 14px;font-weight:bold;color:#dc2626">{prazo}</td>
                </tr>
              </table>
              <p>
                Nos termos da Lei Geral de Proteção de Dados (LGPD — Lei 13.709/2018, Art. 18 § 5°),
                sua solicitação será respondida em até <strong>15 dias corridos</strong>.
              </p>
              <p>
                Guarde seu número de protocolo para acompanhar o andamento em:
                <br/>
                <a href="https://softnerd.com.br/lgpd" style="color:#7839F3">softnerd.com.br/lgpd</a>
              </p>
              <hr style="border:none;border-top:1px solid #eee;margin:24px 0"/>
              <p style="color:#888;font-size:12px">
                Dúvidas? Entre em contato: <a href="mailto:privacidade@softnerd.com.br">privacidade@softnerd.com.br</a><br/>
                softNerd — São José do Rio Preto, SP
              </p>
            </div>
            """;

        await SendAsync(toEmail, toName, $"Solicitação LGPD recebida — Protocolo {protocol}", body);
    }

    public async Task SendLgpdResponseAsync(
        string toEmail,
        string toName,
        string protocol,
        string requestType,
        string response)
    {
        var body = $"""
            <div style="font-family:sans-serif;max-width:560px;color:#222">
              <h2 style="color:#7839F3">softNerd — Resposta à sua Solicitação LGPD</h2>
              <p>Olá, <strong>{toName}</strong>!</p>
              <p>
                Sua solicitação de <strong>{requestType}</strong> (Protocolo: <code>{protocol}</code>)
                foi analisada e respondida pela <strong>softNerd</strong>.
              </p>
              <div style="background:#f5f0ff;border-left:4px solid #7839F3;padding:16px;margin:20px 0;border-radius:4px">
                <p style="margin:0;font-weight:bold;color:#555;font-size:13px;margin-bottom:8px">RESPOSTA DA SOFTNERD:</p>
                <p style="margin:0;white-space:pre-wrap">{response}</p>
              </div>
              <p>
                Caso não esteja satisfeito(a) com a resposta, você tem o direito de apresentar
                reclamação à Autoridade Nacional de Proteção de Dados (ANPD) através do portal:
                <a href="https://www.gov.br/anpd" style="color:#7839F3">www.gov.br/anpd</a>
              </p>
              <hr style="border:none;border-top:1px solid #eee;margin:24px 0"/>
              <p style="color:#888;font-size:12px">
                Dúvidas? Entre em contato: <a href="mailto:privacidade@softnerd.com.br">privacidade@softnerd.com.br</a><br/>
                softNerd — São José do Rio Preto, SP
              </p>
            </div>
            """;

        await SendAsync(toEmail, toName, $"Resposta à sua solicitação LGPD — Protocolo {protocol}", body);
    }

    public async Task<bool> SendDiagnosticEmailAsync(string toEmail)
    {
        var body = $"""
            <h2>Teste de Diagnóstico — softNerd</h2>
            <p>Se você está lendo isso, a configuração de SMTP do servidor está <strong>funcional</strong>!</p>
            <hr/>
            <p><strong>Timestamp:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
            <p><strong>Servidor:</strong> {Environment.MachineName}</p>
            """;

        try
        {
            await SendAsync(toEmail, "Admin Teste", "Diagnóstico de Email — softNerd", body);
            return true;
        }
        catch
        {
            return false;
        }
    }

    // ── Interno ───────────────────────────────────────────────────────────────

    private async Task SendAsync(string toEmail, string toName, string subject, string htmlBody, bool propagarFalha = false)
    {
        var host     = _config["SmtpSettings:Host"];
        var portStr  = _config["SmtpSettings:Port"];
        var user     = _config["SmtpSettings:Username"];
        var password = _config["SmtpSettings:Password"];
        var from     = _config["SmtpSettings:FromEmail"] ?? user;
        var fromName = _config["SmtpSettings:FromName"] ?? "softNerd";

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(password))
        {
            if (propagarFalha) throw new InvalidOperationException("SMTP não configurado.");
            _logger.LogWarning(
                "EmailService: SmtpSettings não configurado. Email para {To} ('{Subject}') não foi enviado.",
                toEmail, subject);
            return;
        }

        try
        {
            var port   = int.TryParse(portStr, out var p) ? p : 587;
            using var client = new SmtpClient(host, port)
            {
                Credentials       = new NetworkCredential(user, password),
                EnableSsl         = true,
                DeliveryMethod    = SmtpDeliveryMethod.Network,
            };

            using var msg = new MailMessage
            {
                From       = new MailAddress(from!, fromName),
                Subject    = subject,
                Body       = htmlBody,
                IsBodyHtml = true,
            };
            msg.To.Add(new MailAddress(toEmail, toName));

            await client.SendMailAsync(msg);
            _logger.LogInformation("Email '{Subject}' enviado para {To}", subject, toEmail);
        }
        catch (Exception ex)
        {
            // Falha de email não derruba o fluxo principal
            _logger.LogError(ex, "Falha ao enviar email '{Subject}'", subject.Replace("\r", "").Replace("\n", ""));
            if (propagarFalha) throw;
        }
    }
}
