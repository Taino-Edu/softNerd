// Ajudantes da Central da Liguinha: comparar nomes e ler listas coladas.

/** "  José   da Silva " e "jose da silva" são o mesmo nome (mesma regra do servidor). */
export function normalizarNome(nome: string): string {
  return nome.normalize('NFD').replace(/[̀-ͯ]/g, '').split(/\s+/).filter(Boolean).join(' ').toLowerCase()
}

/**
 * Uma linha por jogador, na ordem da colocação. Aceita numeração na frente ("1.", "1º", "#1", "1)")
 * e o deck depois de " - ", " – ", " — ", ";" ou tab.
 */
export function lerLista(texto: string): { nome: string; deck: string | null }[] {
  return texto.split(/\r?\n/)
    .map(l => l.trim())
    .filter(Boolean)
    .map(l => l.replace(/^#?\s*\d+\s*(?:º|°|ª|\.|\)|-)?\s+/, ''))
    .map(l => {
      const [nome, ...resto] = l.split(/\s+[-–—]\s+|;|\t/)
      const deck = resto.join(' ').trim()
      return { nome: nome.trim(), deck: deck || null }
    })
    .filter(j => j.nome.length > 0)
}

/** Primeiro dia (Brasília) com o ponto de participação pra todos — mesmo corte do servidor (RegraDePontosLiga). */
const PARTICIPACAO_DESDE = '2026-11-01'

/**
 * A regra nova vale pra um evento nesta data? Chave "liga-ponto-participacao" ligada e evento
 * a partir de novembro/2026 (no calendário de Brasília).
 */
export function valeParticipacao(inicioIso: string | null | undefined, chaveLigada: boolean | undefined) {
  if (!chaveLigada || !inicioIso) return false
  const dia = new Intl.DateTimeFormat('fr-CA', { timeZone: 'America/Sao_Paulo', year: 'numeric', month: '2-digit', day: '2-digit' })
    .format(new Date(inicioIso))
  return dia >= PARTICIPACAO_DESDE
}

/** A regra nova vale pra este mês (ano/mês do calendário)? Mesmo corte de valeParticipacao. */
export function valeParticipacaoNoMes(ano: number | undefined, mes: number | undefined, chaveLigada: boolean | undefined) {
  if (!chaveLigada || !ano || !mes) return false
  return `${ano}-${String(mes).padStart(2, '0')}-01` >= PARTICIPACAO_DESDE
}

/** A tabela de pontos por etapa, pra mostrar ao jogador: "1º 11 · 2º 8 · 3º 6 · 4º 4 · demais 1". */
export function tabelaDePontos(participacao: boolean) {
  return [1, 2, 3, 4].map(p => `${p}º ${pontosPorColocacao(p, participacao)}`).join(' · ') + ' · demais 1'
}

/**
 * Mesma pontuação do servidor (RegraDePontosLiga). Antiga: 1º=10, 2º=7, 3º=5, 4º=3, demais=1.
 * Com participação pra todos: o Top 4 ganha +1 (1º=11, 2º=8, 3º=6, 4º=4) e os demais ficam com 1.
 */
export function pontosPorColocacao(p: number, participacao = false) {
  const base = p === 1 ? 10 : p === 2 ? 7 : p === 3 ? 5 : p === 4 ? 3 : 1
  return participacao && p <= 4 ? base + 1 : base
}

/** Data/hora no calendário de Brasília (nunca toISOString().slice(0, 10)). */
export function dataBR(iso: string, opcoes: Intl.DateTimeFormatOptions = { day: '2-digit', month: 'short' }) {
  return new Intl.DateTimeFormat('pt-BR', { timeZone: 'America/Sao_Paulo', ...opcoes }).format(new Date(iso))
}

/** "2026-10" do instante, no calendário de Brasília. */
export function mesBR(iso: string) {
  return new Intl.DateTimeFormat('fr-CA', { timeZone: 'America/Sao_Paulo', year: 'numeric', month: '2-digit' }).format(new Date(iso))
}
