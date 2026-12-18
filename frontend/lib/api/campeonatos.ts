// lib/api/campeonatos.ts — Campeonatos, timer e liga mensal
// Importe sempre de "@/lib/api" (lib/api/index.ts junta todos).
import { api } from './client'
import type { PixCobrancaDto } from './crediario'

/** Liga = soma na Liga Mensal; Campeonato = evento avulso, não soma. */
export type Modalidade = 'Liga' | 'Campeonato'

export interface Championship {
  id: string; name: string; game: string; status: string
  startDate: string; entryFeeInCents: number; entryFeeInReais: number; maxParticipants: number | null
  /** Minutos que a vaga fica segurada esperando o pagamento da inscrição. */
  minutosParaPagar?: number
  description?: string | null; participantCount?: number
  preInscricaoCount?: number; listaEsperaCount?: number
  registrationDeadline?: string | null; endDate?: string | null
  imageUrl?: string | null; podioJson?: string | null
  participants?: ChampionshipParticipant[]
  /** "Livre" (campeonato comum ou etapa lançada de fora) ou "Suico" (liguinha rodada no sistema). */
  formato?: 'Livre' | 'Suico'
  modalidade?: Modalidade
  rodadaAtual?: number; numeroRodadas?: number | null
  /** Participantes com check-in feito. */
  presentesCount?: number
}

export interface ChampionshipPreInscricao {
  id: string; nome: string; whatsApp: string; isListaEspera?: boolean
  numero?: number; createdAt: string; deckId?: string | null; deckName?: string | null
}

export interface TimerDto {
  id: string; name: string; durationSeconds: number; pausedRemaining: number | null
  state: 'stopped' | 'running' | 'paused' | 'finished'
  startedAt: string | null; soundPreset: string; warnAtSeconds: number
  /** Timer de campeonato (liguinha): reinicia sozinho a cada rodada gerada. */
  championshipId?: string | null; rodada?: number | null
  /** Hora do servidor na resposta: acerta o relógio do aparelho (lib/relogioServidor). */
  agora?: string
  /** Última mudança: "finished" antigo (torneio esquecido) não toca alarme. */
  updatedAt?: string
}

export interface NovoTimerRequest {
  name: string; durationSeconds: number; soundPreset: string; warnAtSeconds: number
  /** "É de campeonato?" — liga ao campeonato do dia (ou ao escolhido). */
  deCampeonato?: boolean; championshipId?: string | null
}

export interface PodioItem { lugar: number; nome: string }

export interface ChampionshipParticipant {
  id: string; userId: string; userName: string; playerNumber: number
  deckName?: string | null; deckId?: string | null; placement?: number | null; registeredAt: string
  entryFeePaidAt?: string | null; entryFeePaymentMethod?: string | null
  /** Até quando a vaga fica segurada esperando pagamento. Null = vaga firme. */
  inscricaoExpiraEm?: string | null
  /** Valor da cobrança Pix da inscrição (null = sem cobrança: grátis ou pago no balcão). */
  valorInscricaoEmCentavos?: number | null
  /** Tem cobrança Pix ativa e ainda não pagou. */
  cobrancaEmAberto?: boolean
}

export interface MyParticipation {
  participationId: string; championshipId: string
  championshipName: string; game: string; startDate: string; status: string
  entryFeeInReais: number; playerNumber: number; deckName: string | null
  placement: number | null; registeredAt: string
  entryFeePaidAt?: string | null; entryFeePaymentMethod?: string | null
  /** Prazo pra pagar e não perder a vaga. Null = vaga firme (grátis, paga ou antiga). */
  inscricaoExpiraEm?: string | null
  /** "Suico" tem tela do jogador; com a modalidade, dá o caminho dela (lib/caminhosTorneio). */
  formato?: string
  modalidade?: string
}

export const championshipApi = {
  list:             () => api.get<Championship[]>('/api/championship'),
  update:           (id: string, c: Partial<Championship>) => api.put<Championship>(`/api/championship/${id}`, c),
  myParticipations: () => api.get<MyParticipation[]>('/api/championship/my-participations'),
  listAll:          (search?: string) => api.get<Championship[]>('/api/championship/admin/all', { params: search ? { search } : {} }),
  create:           (c: Partial<Championship>) => api.post<Championship>('/api/championship', c),
  delete:           (id: string) => api.delete(`/api/championship/${id}`),
  /** Inscreve o PRÓPRIO usuário logado (o backend usa o token, não confia em userId do corpo).
   *  Em campeonato pago, o backend já devolve o Pix obrigatório na mesma operação. */
  selfRegister:     (id: string, deckName?: string, deckId?: string) =>
    api.post<{ participant: ChampionshipParticipant; pix: PixCobrancaDto | null }>(
      `/api/championship/${id}/register`, { deckName, deckId }),
  /** Pergunta ao Inter se a taxa caiu e, se caiu, confirma a inscrição na hora.
   *  Mesmo caminho de baixa do robô de conciliação — só que sem esperar o ciclo dele. */
  verificarPixInscricao: (id: string) =>
    api.post<{ status: string; pagoEm?: string | null }>(
      `/api/championship/${id}/my-inscription/pix/verificar`),
  adminRegister:    (id: string, userId: string, deckName?: string, deckId?: string) =>
    api.post<ChampionshipParticipant>(`/api/championship/${id}/admin-register`, { userId, deckName, deckId }),
  participants:     (id: string) =>
    api.get<ChampionshipParticipant[]>(`/api/championship/${id}/participants`),
  removeParticipant:(id: string, participantId: string) =>
    api.delete(`/api/championship/${id}/participants/${participantId}`),
  setStatus:        (id: string, status: string) =>
    api.put(`/api/championship/${id}/status`, { status }),
  setPlacement:     (id: string, participantId: string, placement: number) =>
    api.put(`/api/championship/${id}/participants/${participantId}/placement`, { placement }),
  /** Gera a cobrança da inscrição, mostra na conta do jogador e manda notificação. */
  cobrarInscricao:  (participantId: string) =>
    api.post<PixCobrancaDto & { message: string }>(`/api/championship/participants/${participantId}/cobrar`),
  getPreInscricoes: (id: string) =>
    api.get<ChampionshipPreInscricao[]>(`/api/championship/${id}/preinscricoes`),
  deletePreInscricao: (championshipId: string, preInscricaoId: string) =>
    api.delete(`/api/championship/${championshipId}/preinscricoes/${preInscricaoId}`),
  setPodio:         (id: string, podioJson: string) =>
    api.patch(`/api/championship/${id}/podio`, { podioJson }),
}

// ── Timers ────────────────────────────────────────────────────────────────────

export const timerApi = {
  list:   () => api.get<TimerDto[]>('/api/timers'),
  create: (t: NovoTimerRequest) => api.post<TimerDto>('/api/timers', t),
  update: (id: string, req: { action: string; name?: string; durationSeconds?: number; soundPreset?: string; warnAtSeconds?: number; fromRemaining?: number }) =>
    api.put<TimerDto>(`/api/timers/${id}`, req),
  remove: (id: string) => api.delete(`/api/timers/${id}`),
}

// ── Liga Mensal (ranking agregado dos campeonatos semanais) ───────────────────

export interface LigaMensalRankingDto {
  /** Posição. Desempate: mais etapas jogadas, depois mais etapas vencidas; empatado em tudo divide (1º, 1º, 3º). */
  position: number
  /** Etapas vencidas (1º lugar) no período. */
  titles: number
  /** Pokémon preferido (foto no ranking); sem ele, a foto sai do deck. */
  pokemon?: string | null; shiny?: boolean
  userId: string
  playerName: string
  totalPoints: number
  eventsPlayed: number
  bestPlacement: number
  decks: string[]
}

export interface LigaMensalDto {
  ano: number
  mes: number
  mesLabel: string
  ranking: LigaMensalRankingDto[]
}

export interface LigaMensalMesDto {
  ano: number
  mes: number
  mesLabel: string
}

export interface LigaMensalManualEntryDto {
  id: string
  ano: number
  mes: number
  playerName: string
  totalPoints: number
  decks?: string | null
  observacao?: string | null
  createdAt: string
  updatedAt: string
}

export interface SaveLigaMensalManualEntry {
  ano: number
  mes: number
  playerName: string
  totalPoints: number
  decks?: string
  observacao?: string
}

/** Métricas da Liga num período (semana seg–dom, mês ou temporada), calculadas na hora. */
export type PeriodoLiga = 'semana' | 'mes' | 'ano'
export interface LigaJogadorStats {
  posicao: number; userId: string; nome: string; pontos: number; etapas: number; titulos: number
  /** Vezes em 2º e em 3º lugar no período */
  segundos: number; terceiros: number; top4: number
  /** 0 = só lançamento manual */
  melhorColocacao: number
  vitorias: number; empates: number; derrotas: number
  /** null = sem partida do suíço registrada (etapa lançada de fora só tem colocação) */
  pctVitoria: number | null
  deckPrincipal: string | null; decks: string[]
}
export interface LigaEtapa { id: string; nome: string; data: string; jogadores: number; suico: boolean; campeao: string | null; deckCampeao: string | null }
export interface LigaDeckStats {
  deck: string; usos: number; jogadores: number; titulos: number; top4: number
  partidas: number; vitorias: number; empates: number; derrotas: number; pctVitoria: number | null
}
export interface LigaEstatisticasDto {
  periodo: PeriodoLiga; rotulo: string; inicio: string; fim: string
  resumo: { etapas: number; jogadoresUnicos: number; mediaPorEtapa: number; novatos: number; partidas: number; maiorEtapa: number }
  ranking: LigaJogadorStats[]; etapas: LigaEtapa[]; decks: LigaDeckStats[]
}

/** A Liga do jogador logado: a linha dele no ranking, o desempenho com cada deck e as etapas jogadas. */
export interface MinhaLigaDto {
  periodo: PeriodoLiga; rotulo: string
  eu: LigaJogadorStats | null; totalJogadores: number
  meusDecks: LigaDeckStats[]
  etapas: { id: string; nome: string; data: string; colocacao: number; jogadores: number; pontos: number; deck: string | null }[]
}

export const ligaMensalApi = {
  ranking: (ano?: number, mes?: number) =>
    api.get<LigaMensalDto>('/api/liga-mensal', { params: { ano, mes } }),
  estatisticas: (params: { periodo: PeriodoLiga; ano?: number; mes?: number; dia?: string }) =>
    api.get<LigaEstatisticasDto>('/api/liga-mensal/estatisticas', { params }),
  /** A Liga do jogador logado (área do cliente). */
  minha: (params: { periodo: PeriodoLiga; ano?: number; mes?: number }) =>
    api.get<MinhaLigaDto>('/api/liga-mensal/minha', { params }),
  meses: () => api.get<LigaMensalMesDto[]>('/api/liga-mensal/meses'),
  manualList:   (ano: number, mes: number) =>
    api.get<LigaMensalManualEntryDto[]>('/api/liga-mensal/manual', { params: { ano, mes } }),
  manualCreate: (body: SaveLigaMensalManualEntry) =>
    api.post<LigaMensalManualEntryDto>('/api/liga-mensal/manual', body),
  manualUpdate: (id: string, body: SaveLigaMensalManualEntry) =>
    api.put<LigaMensalManualEntryDto>(`/api/liga-mensal/manual/${id}`, body),
  manualDelete: (id: string) => api.delete(`/api/liga-mensal/manual/${id}`),
}
