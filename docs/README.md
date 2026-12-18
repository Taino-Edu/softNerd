# Documentação — Santuário Nerd

| Documento | Do que trata |
|---|---|
| **[mapa/README.md](mapa/README.md)** | **Onde fica cada coisa e o que muda junto** — comece por aqui antes de alterar algo. Inclui as listas geradas de endpoints, telas, componentes e tabelas (`python scripts/gerar-mapa.py`) |
| [DOCUMENTACAO-TECNICA.md](DOCUMENTACAO-TECNICA.md) | Stack e versões, como rodar, banco, autenticação, integrações, variáveis, deploy e testes |
| [requisitos/ELICITACAO.md](requisitos/ELICITACAO.md) | Partes interessadas, técnicas de elicitação, requisitos funcionais e não funcionais, regras de negócio, o que foi descartado |
| [arquitetura/DIAGRAMAS.md](arquitetura/DIAGRAMAS.md) | Diagramas em Mermaid: contexto, rede e portas, camadas, fluxos (Pix, mesa, login, liguinha), estados, CI/CD e MER |
| [arquitetura/MAPA-ENDPOINTS-E-TOQUE.md](arquitetura/MAPA-ENDPOINTS-E-TOQUE.md) | Endpoints por assunto e por nível de acesso, superfície pública, e o mapa de pontos de contato (jornada do cliente) |
| [seguranca/ANALISE-SEGURANCA.md](seguranca/ANALISE-SEGURANCA.md) | Superfície de ataque, controles, achados com severidade, STRIDE, LGPD e plano de ação |
| [liguinha.md](liguinha.md) | Arquitetura do torneio suíço (rodadas, partidas, tempo real) |
| [Manual-da-Liguinha.pdf](../frontend/public/manual/Manual-da-Liguinha.pdf) | Manual dos jogadores da Liguinha (7 páginas, formato de celular). O texto mora em [liguinha.html](../frontend/public/manual/liguinha.html), que o site abre em `/liga/manual`; mudou o texto, gere o PDF de novo pelo "Imprimir → Salvar como PDF" do Chrome, na mesma pasta |
| [operacao/BACKUP.md](operacao/BACKUP.md) | Backup do Postgres/Mongo pro Google Drive (rclone + cron) e restauração |
| [planejamento/BACKLOG.md](planejamento/BACKLOG.md) | Backlog vivo: em andamento, esperando alguém, na fila e feito no mês |
| [planejamento/HISTORICO.md](planejamento/HISTORICO.md) | O que foi feito nos meses anteriores (sai do backlog na virada do mês) |
| [pim/ANALISE-PIM-IV.md](pim/ANALISE-PIM-IV.md) | O que o sistema já atende do manual do PIM IV e o que falta |
| [pim/GUIA-ESCRITA-PIM-IV.md](pim/GUIA-ESCRITA-PIM-IV.md) | Guia para escrever o trabalho do PIM IV |
| [pim/banco/](pim/banco/mer.md) | MER, modelo lógico e físico e o esquema completo, gerados do banco |

Fora desta pasta:

- [`../README.md`](../README.md) — visão geral e links
- [`../frontend/public/CHANGELOG.md`](../frontend/public/CHANGELOG.md) — histórico de versões (exibido em Admin → Sobre)
- [`../tests/README.md`](../tests/README.md) — testes de unidade e arquivos `.http`

Regra: documento que descreve o sistema **diz a data em que foi conferido** contra o código. Quando o
código muda o que um documento afirma, o documento muda no mesmo PR (ou sai). Documentos antigos
(auditorias, devlogs, planejamentos já entregues) foram retirados em 14/09/2026 e em 11/11/2026 e continuam
no histórico do git.
