'use client'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/navigation'
import Link from 'next/link'
import ContaCrediarioCliente from '@/components/cliente/ContaCrediarioCliente'
import ExtratoPontos from '@/components/cliente/ExtratoPontos'
import { useComandaPelaConta, BotaoAbrirComanda } from '@/components/cliente/AbrirComandaPelaConta'
import {
  userApi, UserProfile, crediarioApi, CrediariosDto, comandaApi, ComandaDto, championshipApi, MyParticipation,
  reservationApi, MyReservation, COMANDA_PAYMENT_METHODS,
  minhasComprasApi, MinhaCompraDto,
} from '@/lib/api'
import { getUserName, clearAuth } from '@/lib/auth'
import { authApi } from '@/lib/api'
import {
  Star, User, Phone, CreditCard, Clock, AlertCircle, ArrowLeft, LogOut,
  Wallet, CalendarClock, Receipt, ChevronDown, ChevronUp,
  ShoppingBag, XCircle, Trophy, Coins, ShieldCheck, Mail, Settings, BookOpen,
  Bell, Package, X, Hourglass, Pencil, Check, Loader2 as Loader2Icon,
  QrCode, ShoppingCart, ChevronRight, Swords, FileText,
} from 'lucide-react'
import { printComprovanteCompra } from '@/lib/printComprovanteCompra'
import { useSiteConfig } from '@/lib/useSiteConfig'
import PixReservaModal from '@/components/PixReservaModal'
import MinhaLiga from '@/components/cliente/MinhaLiga'
import clsx from 'clsx'
import { useFuncionalidade } from '@/lib/useFuncionalidade'
import toast, { Toaster } from 'react-hot-toast'
import { FORMAS_PAGAMENTO } from '@/lib/pagamentos'
import { brl as fmtBRL, brl } from '@/lib/format'
import { fotoLeve } from '@/lib/fotoLeve'
import EscolherPokemon from '@/components/pokemon/EscolherPokemon'
import ParceiroDaConta from '@/components/pokemon/ParceiroDaConta'
import { nomeDoId } from '@/lib/pokemonPreferido'
import { rotasDoEvento } from '@/lib/caminhosTorneio'
import { rotuloMesa, soDigitosTelefone, telefoneBR } from '@/lib/rotulos'

/** Data com hora — "12/08/2026 às 14:32". Sem a hora, duas compras no mesmo dia
 *  ficam indistinguíveis pra quem quer conferir o que pagou e quando. */
const fmtDataHora = (iso: string) => {
  const d = new Date(iso)
  return `${d.toLocaleDateString('pt-BR')} às ${d.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' })}`
}

// Origem da compra de balcão, na mesma divisão do Financeiro: pedido do site e
// pré-venda entram como venda avulsa, e chamar os dois de "balcão" seria mentira.
const ORIGEM_LABEL: Record<string, string> = {
  Balcao:   'Compra no balcão',
  Site:     'Pedido pelo site',
  PreVenda: 'Pré-venda',
}
const origemLabel = (origem: string) => ORIGEM_LABEL[origem] ?? 'Compra no balcão'

// ── Forma de pagamento ────────────────────────────────────────────────────────
// Rótulos curtos para caber no card do histórico; cai no rótulo do admin se
// aparecer um método novo que ainda não estiver mapeado aqui.
// Nomes curtos das formas: catálogo único (lib/pagamentos)
const PM_SHORT: Record<string, string> = Object.fromEntries(FORMAS_PAGAMENTO.map(f => [f.value, f.curto]))
const pmLabel = (key: string) =>
  PM_SHORT[key] ?? COMANDA_PAYMENT_METHODS.find(m => m.value === key)?.label ?? key

/** Parte de pagamento comum a comanda e venda de balcão. */
type Pagamento = {
  paymentMethod: string | null
  secondPaymentMethod: string | null
  secondPaymentAmountInCents: number
}

const temSegundoPagamento = (p: Pagamento) =>
  !!p.secondPaymentMethod && p.secondPaymentAmountInCents > 0

/** Resumo curto para o chip: "Pix" ou "Pix + Cashback". */
function pagamentoResumo(p: Pagamento): string | null {
  if (!p.paymentMethod) return null
  return temSegundoPagamento(p)
    ? `${pmLabel(p.paymentMethod)} + ${pmLabel(p.secondPaymentMethod!)}`
    : pmLabel(p.paymentMethod)
}

/** Posição na ordem canônica dos métodos; o que não estiver na lista vai pro fim. */
const ordemDaForma = (forma: string) => {
  const i = COMANDA_PAYMENT_METHODS.findIndex(m => m.value === forma)
  return i < 0 ? COMANDA_PAYMENT_METHODS.length : i
}

/** Uma compra "usou" a forma tanto no pagamento principal quanto no segundo. */
const usouForma = (p: Pagamento, forma: string) =>
  p.paymentMethod === forma || (temSegundoPagamento(p) && p.secondPaymentMethod === forma)

/** Chip de forma de pagamento no cabeçalho do card do histórico. */
function ChipPagamento({ pagamento }: { pagamento: Pagamento }) {
  const resumo = pagamentoResumo(pagamento)
  if (!resumo) return null
  return (
    <span className="mt-1.5 inline-flex items-center gap-1 rounded-full bg-gray-100 border border-gray-200 px-2 py-0.5 text-[10px] font-black text-gray-500 uppercase tracking-tight">
      <CreditCard className="w-3 h-3" />
      {resumo}
    </span>
  )
}

/**
 * Quebra do que foi pago, dentro do card expandido.
 * `total` é o valor líquido (comanda e venda avulsa já chegam descontadas);
 * o valor da forma principal sai do total menos o segundo pagamento.
 */
function DetalhePagamento({ pagamento, total, pointsAppliedInCents = 0, discountInReais = 0 }: {
  pagamento: Pagamento
  total: number
  pointsAppliedInCents?: number
  discountInReais?: number
}) {
  if (!pagamento.paymentMethod) {
    return (
      <div className="pt-3 mt-1 border-t border-gray-200">
        <p className="text-[11px] text-gray-400 italic">Forma de pagamento não registrada nesta compra.</p>
      </div>
    )
  }

  const hasSecond  = temSegundoPagamento(pagamento)
  const secondAmt  = pagamento.secondPaymentAmountInCents / 100
  const primaryAmt = hasSecond ? total - secondAmt : total

  return (
    <div className="pt-3 mt-1 border-t border-gray-200 space-y-1.5">
      <p className="text-[10px] font-black text-gray-400 uppercase tracking-wider">Como foi pago</p>
      {pointsAppliedInCents > 0 && (
        <div className="flex justify-between items-center text-xs">
          <span className="text-gray-500 font-medium">Pontos aplicados</span>
          <span className="font-bold text-amber-500">− {fmtBRL(pointsAppliedInCents / 100)}</span>
        </div>
      )}
      {discountInReais > 0 && (
        <div className="flex justify-between items-center text-xs">
          <span className="text-gray-500 font-medium">Desconto</span>
          <span className="font-bold text-emerald-500">− {fmtBRL(discountInReais)}</span>
        </div>
      )}
      <div className="flex justify-between items-center text-xs">
        <span className="text-gray-600 font-bold">{pmLabel(pagamento.paymentMethod)}</span>
        <span className="font-bold text-gray-900">{fmtBRL(primaryAmt)}</span>
      </div>
      {hasSecond && (
        <div className="flex justify-between items-center text-xs">
          <span className="text-gray-600 font-bold">{pmLabel(pagamento.secondPaymentMethod!)}</span>
          <span className="font-bold text-gray-900">{fmtBRL(secondAmt)}</span>
        </div>
      )}
    </div>
  )
}

/** Formas do comprovante de compra: uma linha por forma; com duas, cada uma com o seu valor. */
function linhasDePagamento(p: Pagamento, total: number): string[] {
  if (!p.paymentMethod) return ['Forma não registrada']
  if (!temSegundoPagamento(p)) return [pmLabel(p.paymentMethod)]
  const segundo = p.secondPaymentAmountInCents / 100
  return [`${pmLabel(p.paymentMethod)} — ${fmtBRL(total - segundo)}`, `${pmLabel(p.secondPaymentMethod!)} — ${fmtBRL(segundo)}`]
}

/** Histórico do cliente = comandas + vendas de balcão, na mesma linha do tempo. */
type HistoricoItem =
  | { kind: 'comanda'; id: string; quando: number; comanda: ComandaDto }
  | { kind: 'balcao';  id: string; quando: number; compra: MinhaCompraDto }

const pagamentoDe = (h: HistoricoItem): Pagamento =>
  h.kind === 'comanda' ? h.comanda : h.compra

function EditProfileModal({ profile, onClose, onSaved }: {
  profile: UserProfile
  onClose: () => void
  onSaved: (updated: UserProfile) => void
}) {
  const [name, setName]         = useState(profile.name)
  const [email, setEmail]       = useState(profile.email ?? '')
  const [whatsApp, setWhatsApp] = useState(telefoneBR(profile.whatsApp))
  const [saving, setSaving]     = useState(false)

  async function handleSave(e: React.FormEvent) {
    e.preventDefault()
    if (!name.trim()) { toast.error('O nome não pode ficar vazio.'); return }
    // Conta com senha não pode ficar sem e-mail — login e redefinição dependem dele
    if (profile.hasPassword && !email.trim()) {
      toast.error('Sua conta usa e-mail e senha para entrar — o e-mail não pode ficar vazio.')
      return
    }
    setSaving(true)
    try {
      const { data } = await userApi.updateMe({
        name: name.trim(),
        email: email.trim(),
        whatsApp: soDigitosTelefone(whatsApp),
      })
      toast.success('Dados atualizados!')
      onSaved(data)
      onClose()
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Erro ao salvar seus dados.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="fixed inset-0 z-50 bg-black/50 flex items-end sm:items-center justify-center p-0 sm:p-4"
      onClick={onClose}>
      <form onSubmit={handleSave}
        className="bg-white w-full sm:max-w-sm rounded-t-3xl sm:rounded-3xl p-6 space-y-4 max-h-[90vh] overflow-y-auto"
        onClick={e => e.stopPropagation()}>
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-black text-gray-900">Editar meus dados</h2>
          <button type="button" onClick={onClose} className="text-gray-400 hover:text-gray-600">
            <X className="w-5 h-5" />
          </button>
        </div>

        <div>
          <label className="text-xs font-black text-gray-400 uppercase tracking-wider">Nome</label>
          <input
            value={name} onChange={e => setName(e.target.value)}
            className="mt-1 w-full rounded-xl border border-gray-200 px-4 py-2.5 text-sm text-gray-900 focus:outline-none focus:border-[#1E4FD6]"
            placeholder="Seu nome"
          />
        </div>

        <div>
          <label className="text-xs font-black text-gray-400 uppercase tracking-wider">
            E-mail {profile.hasPassword && <span className="text-red-400">· obrigatório</span>}
          </label>
          <input
            type="email" value={email} onChange={e => setEmail(e.target.value)}
            required={profile.hasPassword}
            className="mt-1 w-full rounded-xl border border-gray-200 px-4 py-2.5 text-sm text-gray-900 focus:outline-none focus:border-[#1E4FD6]"
            placeholder="seu@email.com"
          />
        </div>

        <div>
          <label className="text-xs font-black text-gray-400 uppercase tracking-wider">WhatsApp</label>
          <input
            type="tel" inputMode="tel" value={whatsApp} onChange={e => setWhatsApp(telefoneBR(e.target.value))}
            className="mt-1 w-full rounded-xl border border-gray-200 px-4 py-2.5 text-sm text-gray-900 focus:outline-none focus:border-[#1E4FD6]"
            placeholder="(17) 99999-9999"
          />
        </div>

        {profile.cpf && (
          <div>
            <label className="text-xs font-black text-gray-400 uppercase tracking-wider">CPF</label>
            <div className="mt-1 w-full rounded-xl border border-gray-100 bg-gray-50 px-4 py-2.5 text-sm text-gray-400">
              {profile.cpf}
            </div>
            <p className="text-[11px] text-gray-400 mt-1">CPF errado? Fale com o Maikon no balcão pra corrigir.</p>
          </div>
        )}

        <button type="submit" disabled={saving}
          className="w-full flex items-center justify-center gap-2 rounded-xl py-3 font-black text-white transition-colors disabled:opacity-60"
          style={{ background: 'linear-gradient(135deg, #2F63E8, #1E4FD6)' }}>
          {saving ? <Loader2Icon className="w-4 h-4 animate-spin" /> : <Check className="w-4 h-4" />}
          Salvar alterações
        </button>
      </form>
    </div>
  )
}

export default function PerfilPage() {
  const router = useRouter()
  const site = useSiteConfig()
  const comprovanteCompra = useFuncionalidade('comprovante-compra') === true
  const pontosMensais = useFuncionalidade('pontos-por-ganho')
  const [profile,        setProfile]        = useState<UserProfile | null>(null)
  const [crediarios,     setCrediarios]     = useState<CrediariosDto[]>([])
  const [history,        setHistory]        = useState<ComandaDto[]>([])
  const [compras,        setCompras]        = useState<MinhaCompraDto[]>([])
  const [participations, setParticipations] = useState<MyParticipation[]>([])
  const [fila,           setFila]           = useState<MyReservation[]>([])
  const [reservations,   setReservations]   = useState<MyReservation[]>([])
  const [loading,        setLoading]        = useState(true)
  const [expanded,       setExpanded]       = useState<string | null>(null)
  const [tab,            setTab]            = useState<'pontos' | 'historico' | 'torneios' | 'crediario' | 'filas'>('pontos')

  // "Qual o seu Pokémon preferido?" (chave pokemon-preferido): 'boas-vindas' = acabou de criar a conta
  const [escolhendoPokemon, setEscolhendoPokemon] = useState<false | 'boas-vindas' | 'trocar'>(false)
  const pokemonLigado = useFuncionalidade('pokemon-preferido') === true
  const campeonatoSeparado = useFuncionalidade('campeonato-separado') === true

  // ?tab= abre direto numa aba: o lembrete de vencimento usa ?tab=crediario e o "Minhas reservas"
  // da sacola usa ?tab=reservas (abria em Pontos — teste do fluxo, 06/11).
  // Lido do window em vez de useSearchParams pra não precisar de Suspense na página inteira.
  useEffect(() => {
    const pedida = new URLSearchParams(window.location.search).get('tab')
    const aba = pedida === 'reservas' ? 'filas' : pedida
    if (aba === 'pontos' || aba === 'historico' || aba === 'torneios' || aba === 'crediario' || aba === 'filas') setTab(aba)
  }, [])

  // Conta nova pergunta o Pokémon preferido UMA vez: cadastro e primeiro acesso chegam com
  // ?pokemon=escolher; quem nasceu por outro caminho (primeiro login com Google, QR da mesa) é
  // reconhecido pela conta criada há menos de 15 min. O link some da barra e o navegador lembra
  // que já perguntou — atualizar a página não abre de novo. Quem já tem Pokémon não é perguntado.
  useEffect(() => {
    if (!pokemonLigado || !profile) return
    const url = new URL(window.location.href)
    const pedido = url.searchParams.get('pokemon') === 'escolher'
    if (pedido) {
      url.searchParams.delete('pokemon')
      window.history.replaceState(null, '', url.pathname + url.search)
    }
    const contaNovinha = Date.now() - new Date(profile.createdAt).getTime() < 15 * 60_000
    if (profile.pokemonFavorito || !(pedido || contaNovinha)) return
    const chave = `pokemon-perguntado:${profile.id}`
    try { if (localStorage.getItem(chave)) return; localStorage.setItem(chave, '1') } catch { /* sem storage: pergunta assim mesmo */ }
    setEscolhendoPokemon('boas-vindas')
  }, [pokemonLigado, profile])
  const [filtroPagamento, setFiltroPagamento] = useState<string | null>(null)
  const [isUploading,    setIsUploading]    = useState(false)
  const [editingProfile, setEditingProfile] = useState(false)
  const [pixGroupId,     setPixGroupId]     = useState<string | null>(null)
  /** Comanda aberta agora — o atalho pra ela é o que evita reler o QR Code da mesa. */
  const [comandaAberta,  setComandaAberta]  = useState<ComandaDto | null>(null)
  const pelaConta = useComandaPelaConta()

  async function refetchReservas() {
    try {
      const r = await reservationApi.mine()
      setReservations(r.data.filter(x => x.kind === 'pre_venda' && x.status === 'active'))
      setFila(r.data.filter(x => x.kind === 'fila' && x.status === 'waiting'))
    } catch { /* silencioso */ }
  }

  useEffect(() => {
    Promise.all([
      userApi.me().then(r => setProfile(r.data)).catch(() => {}),
      crediarioApi.meuHistorico().then(r => setCrediarios(r.data)).catch(() => {}),
      comandaApi.myHistory().then(r => setHistory(r.data)).catch(() => {}),
      // 404 = nenhuma comanda aberta; qualquer outro erro também só esconde o atalho.
      comandaApi.myComanda().then(r => setComandaAberta(r.data)).catch(() => setComandaAberta(null)),
      minhasComprasApi.list().then(r => setCompras(r.data)).catch(() => {}),
      championshipApi.myParticipations().then(r => setParticipations(r.data)).catch(() => {}),
      reservationApi.mine().then(r => {
        setReservations(r.data.filter(x => x.kind === 'pre_venda' && x.status === 'active'))
        setFila(r.data.filter(x => x.kind === 'fila' && x.status === 'waiting'))
      }).catch(() => {}),
    ]).finally(() => setLoading(false))
  }, [])

  async function handleLeaveFila(entry: MyReservation) {
    try {
      await reservationApi.cancel(entry.id)
      setFila(prev => prev.filter(e => e.id !== entry.id))
      toast.success('Você saiu da fila.')
    } catch { toast.error('Erro ao sair da fila.') }
  }

  async function handleCancelReservation(res: MyReservation) {
    if (!confirm('Cancelar esta pré-venda? O item volta para o estoque da loja.')) return
    try {
      await reservationApi.cancel(res.id)
      setReservations(prev => prev.filter(r => r.id !== res.id))
      toast.success('Pré-venda cancelada.')
    } catch { toast.error('Erro ao cancelar pré-venda.') }
  }

  // Pré-vendas agrupadas por pedido (a lista vem por item, do mais recente pro mais antigo)
  const pedidos = Object.values(reservations.reduce<Record<string, { groupId: string; itens: MyReservation[]; semPagar: boolean }>>(
    (acc, r) => {
      const p = acc[r.reservationGroupId] ??= { groupId: r.reservationGroupId, itens: [], semPagar: false }
      p.itens.push(r)
      if (r.expiresAt) p.semPagar = true
      return acc
    }, {}))
  const pedidosSemPagar = pedidos.filter(p => p.semPagar)
  const pixJuntoLigado = useFuncionalidade('pedido-pix-junto') === true
  const [juntando, setJuntando] = useState(false)

  // Pedidos feitos em momentos diferentes viram um só e o Pix sai com o total
  async function handlePagarTudoJunto() {
    setJuntando(true)
    try {
      const { data } = await reservationApi.juntarMeus()
      await refetchReservas()
      if (data.naoJuntados > 0)
        toast(`${data.naoJuntados === 1 ? 'Um pedido não pôde' : `${data.naoJuntados} pedidos não puderam`} entrar agora — o Pix sai com o resto.`)
      setPixGroupId(data.groupId)
    } catch (e) {
      const msg = (e as { response?: { data?: { message?: string } } })?.response?.data?.message
      toast.error(msg ?? 'Não deu pra juntar os pedidos agora. Tente de novo.')
    } finally {
      setJuntando(false)
    }
  }

  // O cliente pode ter várias contas abertas, cada uma com seu prazo — mostra todas.
  const dividasAbertas = crediarios
    .filter(c => c.status !== 'Pago')
    .sort((a, b) => a.dataVencimento.localeCompare(b.dataVencimento))
  const totalDevido = dividasAbertas.reduce((s, c) => s + c.saldoRestanteEmReais, 0)
  const contasQuitadas = crediarios
    .filter(c => c.status === 'Pago')
    .sort((a, b) => (b.dataPagamento ?? '').localeCompare(a.dataPagamento ?? ''))
  const [verQuitadas, setVerQuitadas] = useState(false)

  const agora = new Date()
  const doMesAtual = (iso: string) => {
    const d = new Date(iso)
    return d.getMonth() === agora.getMonth() && d.getFullYear() === agora.getFullYear()
  }

  // Gasto do mês soma comanda + balcão — o histórico mostra os dois, o total
  // tem que bater com o que está na tela.
  const consumoMensal =
    history
      .filter(c => !!c.closedAt && c.status === 'Fechada' && doMesAtual(c.closedAt))
      .reduce((s, c) => s + c.totalInReais, 0)
    + compras
      .filter(v => !v.estornada && doMesAtual(v.soldAt))
      .reduce((s, v) => s + v.totalInReais, 0)

  const historico: HistoricoItem[] = [
    ...history.map(c => ({
      kind: 'comanda' as const, id: c.id, comanda: c,
      quando: new Date(c.closedAt ?? c.openedAt).getTime(),
    })),
    ...compras.map(v => ({
      kind: 'balcao' as const, id: v.id, compra: v,
      quando: new Date(v.soldAt).getTime(),
    })),
  ].sort((a, b) => b.quando - a.quando)

  // Filtro por forma de pagamento: só entram os métodos que aparecem no histórico
  // do cliente — chip de "Crediário" pra quem nunca comprou fiado é ruído.
  // Compra dividida conta nas duas formas.
  //
  // As formas saem dos próprios dados, não da lista fixa: o fechamento de comanda
  // grava a string que receber, sem passar por PaymentMethod.IsValid como a venda
  // avulsa faz. Se aparecer um valor fora da lista, ele vira chip com o rótulo cru
  // em vez de a compra sumir do filtro — que seria o oposto do que essa tela serve.
  const formasUsadas = Array.from(new Set(
    historico
      .flatMap(h => {
        const p = pagamentoDe(h)
        return [p.paymentMethod, temSegundoPagamento(p) ? p.secondPaymentMethod : null]
      })
      .filter((f): f is string => !!f)
  )).sort((a, b) => ordemDaForma(a) - ordemDaForma(b))

  const historicoFiltrado = filtroPagamento
    ? historico.filter(h => usouForma(pagamentoDe(h), filtroPagamento))
    : historico

  function aplicarFiltro(forma: string | null) {
    setFiltroPagamento(forma)
    setExpanded(null)   // o card aberto pode não estar no novo recorte
  }

  async function handleLogout() {
    try { await authApi.logout() } catch {}
    clearAuth()
    router.push('/')
  }

  async function handleAvatarClick() {
    document.getElementById('avatar-upload')?.click()
  }

  async function handleFileChange(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0]
    if (!file) return
    if (file.size > 5 * 1024 * 1024) {
      toast.error('A imagem deve ter no máximo 5MB.')
      return
    }
    setIsUploading(true)
    try {
      const { data } = await authApi.uploadProfileImage(file)
      setProfile(prev => prev ? { ...prev, profileImageUrl: data.url } : prev)
      toast.success('Avatar atualizado!')
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Erro ao enviar imagem.')
    } finally {
      setIsUploading(false)
      e.target.value = ''
    }
  }

  const isExpired = profile?.pointsExpired
  // Abas com nomes de cliente, pontos uma vez só (com o valor em reais), "voltar" sempre pra
  // área do cliente e Decks/Configurações/Sair juntos em "Mais".
  const tabs = [
    { id: 'pontos',    icon: Star,    label: 'Pontos'      },
    { id: 'historico', icon: Receipt, label: 'Compras'     },
    { id: 'filas',     icon: Bell,    label: 'Reservas', badge: fila.length + reservations.length },
    { id: 'torneios',  icon: Trophy,  label: 'Campeonatos' },
    { id: 'crediario', icon: Wallet,  label: 'Crediário'   },
  ] as const

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col">
      <Toaster position="bottom-center" toastOptions={{ style: { background: '#fff', color: '#1a1a2e', border: '1px solid #e5e7eb' } }} />

      {/* ── HEADER GRADIENTE ── */}
      <header className="relative pb-20 pt-safe"
        style={{ background: 'linear-gradient(160deg, #2F63E8 0%, #1E4FD6 60%, #163CA8 100%)' }}>

        {/* Nuvens decorativas */}
        <div className="absolute inset-0 overflow-hidden pointer-events-none" aria-hidden>
          <div className="absolute top-4 left-2 w-20 h-6 bg-white/20 rounded-full blur-md" />
          <div className="absolute top-8 left-16 w-32 h-5 bg-white/15 rounded-full blur-md" />
          <div className="absolute top-3 right-4 w-24 h-6 bg-white/20 rounded-full blur-md" />
        </div>

        {/* Barra de navegação */}
        <div className="relative flex items-center justify-between px-5 pt-12 pb-4 max-w-lg mx-auto">
          <button
            onClick={() => router.push('/cliente')}
            className="w-9 h-9 rounded-full bg-white/20 flex items-center justify-center text-white hover:bg-white/30 transition-colors active:scale-90"
            aria-label="Voltar pro início"
          >
            <ArrowLeft className="w-4 h-4" />
          </button>
          <h1 className="text-sm font-black uppercase tracking-[0.2em]" style={{ color: '#FFFFFF' }}>Minha Conta</h1>
          <button
            onClick={handleLogout}
            className="w-9 h-9 rounded-full bg-white/20 flex items-center justify-center text-white hover:bg-red-400/60 transition-colors"
            aria-label="Sair"
          >
            <LogOut className="w-4 h-4" />
          </button>
        </div>

        {/* Avatar + nome (centro do header) */}
        <div className="relative flex flex-col items-center px-4 max-w-lg mx-auto">
          <input
            type="file" id="avatar-upload"
            accept="image/jpeg, image/png, image/webp"
            className="hidden"
            onChange={handleFileChange}
          />
          {/* Foto + Pokémon preferido sentado ao lado (a foto fica no centro; o Pokémon não empurra) */}
          <div className="relative">
          <button
            onClick={handleAvatarClick}
            disabled={isUploading}
            className="relative w-20 h-20 rounded-full shadow-xl overflow-hidden group ring-4 ring-white/40 hover:ring-white/70 transition-all"
          >
            {isUploading ? (
              <div className="w-full h-full bg-[#1E4FD6] flex items-center justify-center">
                <Loader2 className="w-8 h-8 text-white" />
              </div>
            ) : profile?.profileImageUrl ? (
              <>
                <img
                  src={`${process.env.NEXT_PUBLIC_API_URL || 'https://santuarionerd.com.br'}${profile.profileImageUrl}`}
                  alt="Avatar"
                  className="w-full h-full object-cover"
                  crossOrigin="anonymous"
                />
                <div className="absolute inset-0 bg-black/40 flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity">
                  <span className="text-[9px] font-black uppercase tracking-wider text-white">Editar</span>
                </div>
              </>
            ) : (
              <div className="w-full h-full bg-[#1E4FD6] flex items-center justify-center">
                <User className="w-9 h-9 text-white/80" />
                <div className="absolute inset-0 bg-black/30 flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity">
                  <span className="text-[9px] font-black uppercase tracking-wider text-white">Editar</span>
                </div>
              </div>
            )}
          </button>
          {pokemonLigado && profile?.pokemonFavorito && (
            <div className="absolute left-full bottom-0 ml-1">
              <ParceiroDaConta id={profile.pokemonFavorito} shiny={!!profile.pokemonFavoritoShiny} nome={nomeDoId(profile.pokemonFavorito)} />
            </div>
          )}
          </div>

          {!loading && (
            <div className="mt-3 text-center">
              {/* Cor no style: o tema claro troca .text-white por escuro e o nome sumia no azul */}
              <h2 className="text-lg font-black leading-tight" style={{ color: '#FFFFFF' }}>
                {profile?.name ?? getUserName() ?? 'Visitante'}
              </h2>
              <div className="flex flex-col items-center gap-1 mt-1">
                {profile?.email && (
                  <span className="flex items-center gap-1.5 text-[11px] text-white/70 font-medium">
                    <Mail className="w-3 h-3" /> {profile.email}
                  </span>
                )}
                {profile?.whatsApp && (
                  <span className="flex items-center gap-1.5 text-[11px] text-white/70 font-medium">
                    <Phone className="w-3 h-3" /> {telefoneBR(profile.whatsApp)}
                  </span>
                )}
              </div>
              <button
                onClick={() => setEditingProfile(true)}
                className="mt-2 inline-flex items-center gap-1.5 text-[11px] font-bold bg-white/15 hover:bg-white/25 transition-colors px-3 py-1.5 rounded-full"
                style={{ color: '#FFFFFF' }}
              >
                <Pencil className="w-3 h-3" /> Editar dados
              </button>
              {pokemonLigado && profile && (
                <button
                  onClick={() => setEscolhendoPokemon('trocar')}
                  className="mt-2 ml-2 inline-flex items-center gap-1.5 text-[11px] font-bold bg-white/15 hover:bg-white/25 transition-colors px-3 py-1.5 rounded-full"
                  style={{ color: '#FFFFFF' }}
                >
                  {profile.pokemonFavorito ? 'Trocar Pokémon' : 'Qual o seu Pokémon preferido?'}
                </button>
              )}
            </div>
          )}
        </div>
      </header>

      {escolhendoPokemon && profile && (
        <EscolherPokemon
          atual={profile.pokemonFavorito ? { id: profile.pokemonFavorito, shiny: !!profile.pokemonFavoritoShiny } : null}
          titulo={escolhendoPokemon === 'boas-vindas' ? 'Conta criada! Qual o seu Pokémon preferido?' : undefined}
          subtitulo={escolhendoPokemon === 'boas-vindas' ? 'Ele vai ficar do seu lado aqui na sua conta. Dá pra trocar quando quiser.' : undefined}
          onClose={() => setEscolhendoPokemon(false)}
          onSalvo={(pokemonFavorito, pokemonFavoritoShiny) => setProfile(prev => prev ? { ...prev, pokemonFavorito, pokemonFavoritoShiny } : prev)}
        />
      )}

      {editingProfile && profile && (
        <EditProfileModal
          profile={profile}
          onClose={() => setEditingProfile(false)}
          onSaved={updated => setProfile(updated)}
        />
      )}

      {pixGroupId && (
        <PixReservaModal
          groupId={pixGroupId}
          onClose={() => setPixGroupId(null)}
          onPago={refetchReservas}
        />
      )}

      {/* ── CARD PRINCIPAL (sobrepõe o header) ──
          O fundo cinza ocupa a largura toda (antes ficava com max-w-lg e sobravam duas faixas
          azuis nas laterais, com um "degrau" à direita); só o conteúdo fica centralizado. */}
      <div className="flex-1 -mt-12 bg-gray-50 rounded-t-[2rem] relative z-10 w-full">
      <div className="px-4 pt-6 pb-20 max-w-lg mx-auto w-full">

        {loading ? (
          <div className="flex flex-col items-center justify-center py-24 gap-4">
            <Loader2 className="w-8 h-8 text-[#1E4FD6]" />
            <p className="text-sm text-gray-400 font-semibold">Consultando registros...</p>
          </div>
        ) : (
          <>
            {/* ── COMANDA ABERTA ──
                Atalho direto pra comanda: entrar pela conta agora dá acesso a ela,
                sem precisar escanear o QR Code da mesa de novo. */}
            {comandaAberta && (
              <Link
                href="/cliente"
                className="mb-5 flex items-center gap-3 rounded-2xl bg-white p-4 shadow-sm border border-[#1E4FD6]/40 transition-all active:scale-[0.98]"
              >
                <div className="w-11 h-11 rounded-xl bg-[#1E4FD6]/15 flex items-center justify-center shrink-0">
                  <ShoppingCart className="w-5 h-5 text-[#1E4FD6]" />
                </div>
                <div className="flex-1 min-w-0">
                  <p className="text-[10px] font-black text-[#1E4FD6] uppercase tracking-wider">Comanda aberta</p>
                  <p className="text-sm font-black text-gray-900 leading-tight">
                    {rotuloMesa(comandaAberta.tableIdentifier)}
                    {' · '}
                    {comandaAberta.items.length} {comandaAberta.items.length === 1 ? 'item' : 'itens'}
                  </p>
                  <p className="text-[11px] text-gray-400">Toque para ver e adicionar itens</p>
                </div>
                <div className="text-right shrink-0">
                  <p className="text-base font-black text-gray-900">
                    {brl(comandaAberta.totalInReais)}
                  </p>
                  <ChevronRight className="w-4 h-4 text-gray-300 ml-auto" />
                </div>
              </Link>
            )}

            {/* ── ABRIR COMANDA (v1.101.1) ── sem comanda aberta, abre daqui mesmo, sem procurar outra tela */}
            {!comandaAberta && pelaConta?.disponivel && (
              <div className="mb-5 rounded-2xl bg-white p-4 shadow-sm border border-[#1E4FD6]/40 space-y-3">
                <div className="flex items-center gap-3">
                  <div className="w-11 h-11 rounded-xl bg-[#1E4FD6]/15 flex items-center justify-center shrink-0">
                    <ShoppingCart className="w-5 h-5 text-[#1E4FD6]" />
                  </div>
                  <div className="min-w-0">
                    <p className="text-sm font-black text-gray-900 leading-tight">Nenhuma comanda aberta</p>
                    <p className="text-[11px] text-gray-500">Está na loja? Abra aqui mesmo, sem ler o QR Code.</p>
                  </div>
                </div>
                <BotaoAbrirComanda precisaLocalizacao={pelaConta.precisaLocalizacao} cor="#1E4FD6"
                  onAberta={() => router.push('/cliente#comanda')} />
              </div>
            )}

            {/* ── STATS RÁPIDOS ── */}
            <div className="grid grid-cols-2 gap-3 mb-5">
              <div className="bg-white rounded-2xl p-4 shadow-sm border border-gray-100">
                <p className="text-[10px] font-black text-[#1E4FD6] uppercase tracking-wider mb-1">Pontos Nerd</p>
                <p className="text-2xl font-black text-gray-900">{(profile?.pointsBalance ?? 0).toLocaleString('pt-BR')}</p>
                {!isExpired && (profile?.pointsBalance ?? 0) > 0 && (
                  <p className="text-[11px] font-bold text-gray-500 mt-0.5">= {brl((profile?.pointsBalance ?? 0) / 100)} de desconto</p>
                )}
                {isExpired && (
                  <p className="text-[9px] text-red-500 font-bold mt-0.5 flex items-center gap-1">
                    <AlertCircle className="w-3 h-3" /> Expirado
                  </p>
                )}
              </div>
              <div className="bg-white rounded-2xl p-4 shadow-sm border border-gray-100">
                <p className="text-[10px] font-black text-[#1E4FD6] uppercase tracking-wider mb-1">Gasto no Mês</p>
                <p className="text-2xl font-black text-gray-900">
                  {brl(consumoMensal)}
                </p>
              </div>
            </div>

            {/* ── TABS ── Celular: grade de 3 colunas (todas as abas à vista, nenhuma cortada na direita);
                maior: uma linha. Em tela bem estreita (320px) o ícone some e o texto encolhe. */}
            <nav className="grid grid-cols-3 gap-1.5 min-[400px]:gap-2 mb-5 sm:flex sm:flex-wrap" aria-label="Seções da conta">
              {tabs.map(t => (
                <button key={t.id} onClick={() => setTab(t.id)}
                  className={clsx('relative min-w-0 inline-flex items-center justify-center gap-1 sm:gap-1.5 px-1.5 sm:px-4 py-2.5 rounded-full text-[11px] min-[400px]:text-xs font-black border transition-all',
                    tab === t.id ? 'shadow-md' : 'hover:bg-gray-50')}
                  style={tab === t.id
                    ? { backgroundColor: '#1E4FD6', borderColor: '#1E4FD6', color: '#FFFFFF' }
                    : { backgroundColor: '#FFFFFF', borderColor: '#E5E7EB', color: '#4B5563' }}
                  aria-current={tab === t.id ? 'page' : undefined}>
                  <t.icon className="w-3.5 h-3.5 shrink-0 max-[359px]:hidden" />
                  <span className="truncate">{t.label}</span>
                  {'badge' in t && t.badge > 0 && (
                    <span className="shrink-0 min-w-[18px] h-[18px] px-1 rounded-full text-[10px] font-black flex items-center justify-center"
                      style={tab === t.id ? { backgroundColor: '#FFE45E', color: '#3D2E00' } : { backgroundColor: '#EF4444', color: '#FFFFFF' }}>
                      {t.badge}
                    </span>
                  )}
                </button>
              ))}
            </nav>

            {/* ── TAB: PONTOS ── */}
            {tab === 'pontos' && (
              <div className="space-y-4 animate-in fade-in slide-in-from-bottom-2 duration-300">
                <ExtratoPontos />
                <div className="bg-white border border-gray-100 rounded-2xl p-5 shadow-sm">
                  <p className="text-xs font-black text-[#1E4FD6] uppercase tracking-widest mb-3">Como funcionam os pontos</p>
                  <ul className="space-y-2.5 text-sm text-gray-700">
                    <li className="flex gap-2.5"><span className="w-6 h-6 rounded-full bg-[#EAF0FD] text-[#1E4FD6] text-xs font-black flex items-center justify-center shrink-0">1</span>Identifique-se na compra. Cada R$ 1 em compras elegíveis gera 1 ponto.</li>
                    <li className="flex gap-2.5"><span className="w-6 h-6 rounded-full bg-[#EAF0FD] text-[#1E4FD6] text-xs font-black flex items-center justify-center shrink-0">2</span><span><strong>100 pontos = R$ 1,00</strong> de desconto.</span></li>
                    <li className="flex gap-2.5"><span className="w-6 h-6 rounded-full bg-[#EAF0FD] text-[#1E4FD6] text-xs font-black flex items-center justify-center shrink-0">3</span>Na comanda, toque em usar pontos — o desconto sai na hora.</li>
                  </ul>
                  {pontosMensais && (
                    <p className="mt-3 text-sm leading-relaxed text-gray-700">
                      Comprou em dezembro, mesmo no dia 31? Use esses pontos até <strong>5 de fevereiro, às 23h59</strong> (Brasília).
                      {' '}Os pontos de janeiro valem até 5 de março. Novas compras não prorrogam o prazo anterior.
                    </p>
                  )}
                  {isExpired && (
                    <div className="mt-4 p-3 bg-red-50 border border-red-100 rounded-xl flex items-center gap-3 text-red-500 text-xs font-medium">
                      <AlertCircle className="w-4 h-4 shrink-0" />
                      Seus pontos expiraram. Continue frequentando para ganhar novos!
                    </div>
                  )}
                </div>

                <div className="bg-white border border-gray-100 rounded-2xl p-4 shadow-sm flex items-center justify-between">
                  <div className="flex items-center gap-3">
                    <div className="w-10 h-10 rounded-full bg-emerald-50 border border-emerald-100 flex items-center justify-center">
                      <ShieldCheck className="w-5 h-5 text-emerald-500" />
                    </div>
                    <div>
                      <p className="text-[10px] font-black text-gray-400 uppercase tracking-wider">Status</p>
                      <p className="text-sm font-black text-emerald-500">Ativo</p>
                    </div>
                  </div>
                  {profile && profile.balanceInCents > 0 && (
                    <div className="text-right">
                      <p className="text-[10px] font-black text-gray-400 uppercase tracking-wider">Cashback</p>
                      <p className="text-sm font-black text-emerald-500">
                        {brl((profile.balanceInCents / 100))}
                      </p>
                    </div>
                  )}
                </div>
              </div>
            )}

            {/* ── TAB: HISTÓRICO ── */}
            {tab === 'historico' && (
              <div className="space-y-3 animate-in fade-in slide-in-from-bottom-2 duration-300">
                {formasUsadas.length > 1 && (
                  <div className="flex gap-2 overflow-x-auto pb-1 -mx-1 px-1">
                    <button
                      onClick={() => aplicarFiltro(null)}
                      className={clsx(
                        'shrink-0 rounded-full border px-3 py-1.5 text-[11px] font-black uppercase tracking-tight transition-colors',
                        filtroPagamento === null
                          ? 'bg-[#1E4FD6] border-[#1E4FD6] text-white'
                          : 'bg-white border-gray-200 text-gray-500 hover:bg-gray-50',
                      )}
                    >
                      Tudo
                    </button>
                    {formasUsadas.map(forma => {
                      const qtd = historico.filter(h => usouForma(pagamentoDe(h), forma)).length
                      return (
                        <button
                          key={forma}
                          onClick={() => aplicarFiltro(filtroPagamento === forma ? null : forma)}
                          className={clsx(
                            'shrink-0 inline-flex items-center gap-1.5 rounded-full border px-3 py-1.5 text-[11px] font-black uppercase tracking-tight transition-colors',
                            filtroPagamento === forma
                              ? 'bg-[#1E4FD6] border-[#1E4FD6] text-white'
                              : 'bg-white border-gray-200 text-gray-500 hover:bg-gray-50',
                          )}
                        >
                          {pmLabel(forma)}
                          <span className={clsx(
                            'rounded-full px-1.5 text-[10px]',
                            filtroPagamento === forma ? 'bg-white/25' : 'bg-gray-100 text-gray-400',
                          )}>
                            {qtd}
                          </span>
                        </button>
                      )
                    })}
                  </div>
                )}

                {historicoFiltrado.length === 0 ? (
                  <div className="bg-white border border-gray-100 rounded-2xl py-14 text-center shadow-sm">
                    <Clock className="w-10 h-10 mx-auto mb-3 text-gray-200" />
                    <p className="text-sm text-gray-400 italic">
                      {filtroPagamento
                        ? `Nenhuma compra paga com ${pmLabel(filtroPagamento)}...`
                        : 'Nenhum registro encontrado...'}
                    </p>
                  </div>
                ) : (
                  historicoFiltrado.map(h => {
                    const open = expanded === h.id

                    // Cada origem tem seu cabeçalho; o corpo (itens + pagamento) é o mesmo.
                    const c      = h.kind === 'comanda' ? h.comanda : null
                    const v      = h.kind === 'balcao'  ? h.compra  : null
                    const titulo = c
                      ? `Comanda ${c.closedAt ? fmtDataHora(c.closedAt) : 'Ativa'}`
                      : fmtDataHora(v!.soldAt)
                    const legenda = c
                      ? `${c.items.length} itens • ${c.status}`
                      : `${v!.items.length} itens • ${origemLabel(v!.origem)}`
                    const total = c ? c.totalInReais : v!.totalInReais

                    // Compra desfeita continua na lista, riscada: o registro de que ela
                    // existiu é justamente o que o cliente precisa poder conferir.
                    const estornada     = c ? c.status === 'Estornada' : v!.estornada
                    const estornadaEm   = c ? c.estornadaEm   : v!.estornadaEm
                    const motivoEstorno = c ? c.motivoEstorno : v!.motivoEstorno

                    return (
                      <div key={h.id} className="bg-white border border-gray-100 rounded-2xl overflow-hidden shadow-sm">
                        <button
                          onClick={() => setExpanded(open ? null : h.id)}
                          className="w-full p-4 flex items-center justify-between hover:bg-gray-50 transition-colors"
                        >
                          <div className="flex items-center gap-3 text-left">
                            <div className={clsx(
                              'w-10 h-10 rounded-xl flex items-center justify-center border',
                              estornada ? 'bg-gray-100 border-gray-200'
                                        : c ? 'bg-blue-50 border-blue-100' : 'bg-amber-50 border-amber-100',
                            )}>
                              {c
                                ? <Receipt className={clsx('w-5 h-5', estornada ? 'text-gray-400' : 'text-[#1E4FD6]')} />
                                : v!.origem === 'Balcao'
                                  ? <ShoppingBag className={clsx('w-5 h-5', estornada ? 'text-gray-400' : 'text-amber-500')} />
                                  : <Package     className={clsx('w-5 h-5', estornada ? 'text-gray-400' : 'text-amber-500')} />}
                            </div>
                            <div>
                              <p className={clsx(
                                'text-sm font-bold',
                                estornada ? 'text-gray-400 line-through' : 'text-gray-900',
                              )}>
                                {titulo}
                              </p>
                              <p className="text-[10px] text-gray-400 font-bold uppercase tracking-tighter">
                                {legenda}
                              </p>
                              <div className="flex flex-wrap items-center gap-1.5">
                                <ChipPagamento pagamento={c ?? v!} />
                                {estornada && (
                                  <span className="mt-1.5 inline-flex items-center gap-1 rounded-full bg-rose-50 border border-rose-100 px-2 py-0.5 text-[10px] font-black text-rose-500 uppercase tracking-tight">
                                    <XCircle className="w-3 h-3" />
                                    Estornada
                                  </span>
                                )}
                              </div>
                            </div>
                          </div>
                          <div className="flex items-center gap-3">
                            <span className={clsx(
                              'font-black text-sm',
                              estornada ? 'text-gray-400 line-through' : 'text-emerald-500',
                            )}>
                              {fmtBRL(total)}
                            </span>
                            {open
                              ? <ChevronUp className="w-4 h-4 text-gray-400" />
                              : <ChevronDown className="w-4 h-4 text-gray-400" />}
                          </div>
                        </button>
                        {open && (
                          <div className="px-4 pb-4 border-t border-gray-100 bg-gray-50 space-y-2 pt-3">
                            {estornada && (
                              <div className="rounded-xl bg-rose-50 border border-rose-100 p-3 mb-1">
                                <p className="text-[11px] font-black text-rose-500 uppercase tracking-wider">
                                  {c ? 'Comanda estornada' : 'Compra estornada'}
                                  {estornadaEm && ` em ${new Date(estornadaEm).toLocaleDateString('pt-BR')}`}
                                </p>
                                {motivoEstorno && (
                                  <p className="text-xs text-rose-500 mt-1">Motivo: {motivoEstorno}</p>
                                )}
                                <p className="text-[11px] text-rose-400 mt-1">Este valor não entra no seu gasto do mês.</p>
                              </div>
                            )}

                            {c
                              ? c.items.map((item, idx) => (
                                  <div key={idx} className="flex justify-between items-center text-xs">
                                    <span className="text-gray-500 font-medium">{item.quantity}x {item.itemNameSnapshot}</span>
                                    <span className="text-gray-700 font-bold">{fmtBRL(item.subtotalInReais)}</span>
                                  </div>
                                ))
                              : v!.items.map((item, idx) => (
                                  <div key={idx} className="flex justify-between items-center text-xs">
                                    <span className="text-gray-500 font-medium">{item.quantity}x {item.productName}</span>
                                    <span className="text-gray-700 font-bold">{fmtBRL(item.subtotalInReais)}</span>
                                  </div>
                                ))}

                            {c
                              ? <DetalhePagamento
                                  pagamento={c}
                                  total={c.totalInReais}
                                  pointsAppliedInCents={c.pointsApplied}
                                  discountInReais={c.discountInCents / 100}
                                />
                              : <DetalhePagamento
                                  pagamento={v!}
                                  total={v!.totalInReais}
                                  discountInReais={v!.discountInReais}
                                />}

                            {/* v1.99.0 (chave comprovante-compra): comprovante pra imprimir ou salvar em PDF */}
                            {comprovanteCompra && !estornada && (!c || c.status === 'Fechada') && (
                              <button type="button"
                                onClick={() => printComprovanteCompra({
                                  loja: site?.siteName || 'Santuário Nerd',
                                  cliente: profile?.name ?? '',
                                  id: h.id,
                                  origem: c ? (c.tableIdentifier ? `Comanda · Mesa ${c.tableIdentifier}` : 'Comanda') : origemLabel(v!.origem),
                                  quando: c ? (c.closedAt ?? c.openedAt) : v!.soldAt,
                                  itens: c
                                    ? c.items.map(i => ({ nome: i.itemNameSnapshot, quantidade: i.quantity, subtotalEmReais: i.subtotalInReais }))
                                    : v!.items.map(i => ({ nome: i.productName, quantidade: i.quantity, subtotalEmReais: i.subtotalInReais })),
                                  descontoEmReais: c ? c.discountInCents / 100 : v!.discountInReais,
                                  pontosEmReais: c ? c.pointsApplied / 100 : 0,
                                  totalEmReais: total,
                                  pagamento: linhasDePagamento(c ?? v!, total),
                                })}
                                className="mt-2 inline-flex min-h-9 items-center gap-1.5 rounded-full border border-blue-100 bg-blue-50 px-3 text-[11px] font-black text-[#1E4FD6] transition-all active:scale-95">
                                <FileText className="w-3.5 h-3.5" /> Comprovante
                              </button>
                            )}
                          </div>
                        )}
                      </div>
                    )
                  })
                )}
              </div>
            )}

            {/* ── TAB: TORNEIOS ── */}
            {tab === 'torneios' && (
              <div className="space-y-3 animate-in fade-in slide-in-from-bottom-2 duration-300">
                {/* Liga do jogador (v1.60.0): posição, decks com % de vitória e etapas */}
                <MinhaLiga />
                {participations.length === 0 ? (
                  <div className="bg-white border border-gray-100 rounded-2xl py-14 text-center shadow-sm">
                    <Trophy className="w-10 h-10 mx-auto mb-3 text-gray-200" />
                    <p className="text-sm text-gray-400 italic">Você ainda não entrou em batalhas...</p>
                  </div>
                ) : (
                  participations.map(p => (
                    <div key={p.participationId} className="bg-white border border-gray-100 rounded-2xl p-5 shadow-sm space-y-3">
                      <div className="flex justify-between items-start">
                        <div>
                          <p className="text-[11px] font-black text-[#1E4FD6] uppercase tracking-widest">{p.game}</p>
                          <h3 className="text-base font-black text-gray-900 leading-tight mt-0.5">{p.championshipName}</h3>
                        </div>
                        <div className="px-2.5 py-1 rounded-full bg-emerald-50 border border-emerald-100 text-[10px] font-black text-emerald-600 uppercase shrink-0">
                          Inscrito
                        </div>
                      </div>
                      <div className="flex items-center gap-4 pt-2 border-t border-gray-100">
                        <div className="flex items-center gap-1.5 text-xs text-gray-500 font-medium">
                          <CalendarClock className="w-3.5 h-3.5 text-[#1E4FD6]" />
                          {new Date(p.startDate).toLocaleDateString('pt-BR')}
                        </div>
                        <div className="flex items-center gap-1.5 text-xs text-gray-500 font-medium">
                          <Coins className="w-3.5 h-3.5 text-[#1E4FD6]" />
                          {p.entryFeeInReais > 0 ? brl(p.entryFeeInReais) : 'Grátis'}
                        </div>
                      </div>
                      {/* Volta pra tela do jogo (mesa, resultado, relógio) — antes só dizia "Inscrito" */}
                      {p.formato === 'Suico' && (p.status === 'Inscricoes' || p.status === 'EmAndamento') && (
                        <Link href={`${rotasDoEvento(p.modalidade, campeonatoSeparado).jogar}?t=${p.championshipId}`}
                          className="w-full flex items-center justify-center gap-2 py-2.5 rounded-xl text-sm font-black text-white bg-[#1E4FD6] transition-all active:scale-95">
                          <Swords className="w-4 h-4" /> Abrir o torneio
                        </Link>
                      )}
                    </div>
                  ))
                )}
              </div>
            )}

            {/* ── TAB: PEDIDOS (reservas/pré-vendas) & FILA ── */}
            {tab === 'filas' && (
              <div className="space-y-5 animate-in fade-in slide-in-from-bottom-2 duration-300">
                {fila.length === 0 && reservations.length === 0 ? (
                  <div className="bg-white border border-gray-100 rounded-2xl py-14 text-center shadow-sm">
                    <Bell className="w-10 h-10 mx-auto mb-3 text-gray-200" />
                    <p className="text-sm text-gray-400 italic">Você não tem pedidos em aberto nem está em nenhuma fila.</p>
                  </div>
                ) : (
                  <>
                    {reservations.length > 0 && (
                      <div className="space-y-2">
                        {/* "Pré-vendas" só quando todos são de produto de pré-venda; pedido de produto com estoque é "Pedidos" */}
                        <p className="text-[10px] font-black text-gray-400 uppercase tracking-widest px-1">
                          {reservations.every(r => r.productIsPreVenda) ? 'Pré-vendas' : 'Pedidos'}
                        </p>
                        {/* Mais de um pedido sem pagar: um Pix só com tudo (chave pedido-pix-junto) */}
                        {pixJuntoLigado && pedidosSemPagar.length > 1 && (
                          <button onClick={handlePagarTudoJunto} disabled={juntando}
                            className="w-full flex items-center justify-center gap-2 py-3 rounded-2xl font-black text-sm text-white bg-[#1E4FD6] shadow-sm transition-all active:scale-95 disabled:opacity-60">
                            {juntando ? <Loader2Icon className="w-4 h-4 animate-spin" /> : <QrCode className="w-4 h-4" />}
                            Pagar tudo num Pix só ({pedidosSemPagar.length} pedidos)
                          </button>
                        )}
                        {/* Um cartão por PEDIDO, não por item: o Pix é do pedido inteiro (antes cada item
                            tinha o seu botão de Pix e parecia um Pix por item) */}
                        {pedidos.map(({ groupId, itens, semPagar }) => (
                          <div key={groupId} className="bg-white border border-gray-100 rounded-2xl p-3 shadow-sm space-y-2">
                            <div className="flex items-center justify-between gap-2">
                              {semPagar ? (
                                <p className="text-[11px] text-amber-500 font-bold flex items-center gap-1">
                                  <Hourglass className="w-3 h-3" /> Separado · pague no Pix ou na retirada
                                </p>
                              ) : (
                                <p className="text-[11px] text-emerald-500 font-black uppercase tracking-wide">
                                  Paga ✓ — aguardando retirada
                                </p>
                              )}
                              <p className="text-[11px] text-gray-400 font-semibold whitespace-nowrap shrink-0">
                                {itens.length} {itens.length === 1 ? 'item' : 'itens'}
                                {itens.every(r => r.subtotalEmReais != null) && (
                                  <> · <span className="text-gray-900 font-black">{brl(itens.reduce((s, r) => s + (r.subtotalEmReais ?? 0), 0))}</span></>
                                )}
                              </p>
                            </div>
                            {itens.map(r => (
                              <div key={r.id} className="flex items-center gap-3">
                                <div className="w-11 h-11 rounded-xl bg-amber-50 border border-amber-100 flex items-center justify-center shrink-0 overflow-hidden">
                                  {r.productImageUrl
                                    ? <img src={fotoLeve(r.productImageUrl, 160)} alt={r.productName} className="w-full h-full object-cover" loading="lazy" />
                                    : <Package className="w-5 h-5 text-amber-400" />}
                                </div>
                                <div className="flex-1 min-w-0">
                                  <p className="text-sm font-bold text-gray-900 truncate">
                                    <span className="text-amber-500">{r.quantity}×</span> {r.productName}
                                  </p>
                                  {r.variantLabel && <p className="text-[11px] text-gray-400">{r.variantLabel}</p>}
                                  {r.subtotalEmReais != null && (
                                    <p className="text-[11px] text-gray-500 font-semibold">
                                      {r.quantity > 1 && r.precoUnitarioEmReais != null ? `${brl(r.precoUnitarioEmReais)} cada · ` : ''}{brl(r.subtotalEmReais)}
                                    </p>
                                  )}
                                  {r.preVendaReleaseDate && (
                                    <p className="text-[11px] text-gray-400 mt-0.5">
                                      Retirada a partir de {new Date(r.preVendaReleaseDate).toLocaleDateString('pt-BR', { timeZone: 'UTC' })}
                                    </p>
                                  )}
                                </div>
                                <button onClick={() => handleCancelReservation(r)}
                                  className="w-8 h-8 rounded-full flex items-center justify-center text-gray-400 hover:text-red-500 hover:bg-red-50 transition-colors shrink-0"
                                  title="Cancelar este item">
                                  <X className="w-4 h-4" />
                                </button>
                              </div>
                            ))}
                            {semPagar && (
                              <button onClick={() => setPixGroupId(groupId)}
                                className="w-full flex items-center justify-center gap-2 py-2.5 rounded-xl text-sm font-bold border border-[#D5E1FB] text-[#1E4FD6] hover:bg-[#EAF0FD] transition-colors">
                                <QrCode className="w-4 h-4" />
                                {itens.length === 1 ? 'Pagar no Pix' : `Pagar no Pix (${itens.length} itens juntos)`}
                              </button>
                            )}
                          </div>
                        ))}
                      </div>
                    )}

                    {fila.length > 0 && (
                      <div className="space-y-2">
                        <p className="text-[10px] font-black text-gray-400 uppercase tracking-widest px-1">Na fila</p>
                        {fila.map(f => (
                          <div key={f.id} className="bg-white border border-gray-100 rounded-2xl p-3 shadow-sm flex items-center gap-3">
                            <div className="w-11 h-11 rounded-xl bg-[#EAF0FD] border border-[#D5E1FB] flex items-center justify-center shrink-0 overflow-hidden">
                              {f.productImageUrl
                                ? <img src={fotoLeve(f.productImageUrl, 160)} alt={f.productName} className="w-full h-full object-cover" loading="lazy" />
                                : <Package className="w-5 h-5 text-[#5B7FE3]" />}
                            </div>
                            <div className="flex-1 min-w-0">
                              <p className="text-sm font-bold text-gray-900 truncate">
                                <span className="text-[#1E4FD6]">{f.quantity}×</span> {f.productName}
                              </p>
                              <p className="text-[11px] text-[#1E4FD6] font-bold mt-0.5">
                                {f.posicaoFila ? `#${f.posicaoFila} na fila` : 'Na fila'}
                              </p>
                              <p className="text-[11px] text-gray-400 mt-0.5">Avisamos quando chegar — aí vira pré-venda</p>
                            </div>
                            <button onClick={() => handleLeaveFila(f)}
                              className="w-8 h-8 rounded-full flex items-center justify-center text-gray-400 hover:text-red-500 hover:bg-red-50 transition-colors shrink-0"
                              title="Sair da fila">
                              <X className="w-4 h-4" />
                            </button>
                          </div>
                        ))}
                      </div>
                    )}
                  </>
                )}
              </div>
            )}

            {/* ── TAB: CREDIÁRIO ── */}
            {tab === 'crediario' && (
              <div className="animate-in fade-in slide-in-from-bottom-2 duration-300">
                {dividasAbertas.length === 0 ? (
                  <div className="bg-white border border-gray-100 rounded-2xl p-8 text-center shadow-sm space-y-4">
                    <div className="w-16 h-16 bg-emerald-50 border border-emerald-100 rounded-full flex items-center justify-center mx-auto">
                      <ShieldCheck className="w-8 h-8 text-emerald-500" />
                    </div>
                    <div className="space-y-1">
                      <p className="font-black text-gray-900 text-lg">Tudo limpo!</p>
                      <p className="text-gray-400 text-sm">Você não possui dívidas ativas no santuário.</p>
                    </div>
                  </div>
                ) : (
                  <div className="space-y-3">
                    <div className="bg-white border border-red-100 rounded-2xl p-6 text-center shadow-sm space-y-1">
                      <div className="w-14 h-14 bg-red-50 border border-red-100 rounded-full flex items-center justify-center mx-auto mb-3">
                        <Wallet className="w-7 h-7 text-red-500" />
                      </div>
                      <p className="text-xs font-black text-red-500 uppercase tracking-widest">
                        {dividasAbertas.length > 1 ? `${dividasAbertas.length} dívidas pendentes` : 'Dívida pendente'}
                      </p>
                      <p className="text-4xl font-black text-gray-900">
                        {brl(totalDevido)}
                      </p>
                      {dividasAbertas.length > 1 && dividasAbertas[0].pagamentoToken && (
                        <Link
                          href={`/pagar/${dividasAbertas[0].pagamentoToken}?tudo=1`}
                          className="inline-flex items-center justify-center gap-2 mt-3 px-5 py-2.5 rounded-xl text-sm font-black text-white bg-[#1E4FD6] hover:bg-[#1A43B8] transition-colors"
                        >
                          Pagar tudo com Pix
                        </Link>
                      )}
                    </div>

                    {dividasAbertas.map(c => <ContaCrediarioCliente key={c.id} c={c} />)}

                    <p className="text-[10px] text-gray-400 italic text-center">
                      * Dá pra pagar por Pix aqui mesmo ou no balcão da loja.
                    </p>
                  </div>
                )}

                {contasQuitadas.length > 0 && (
                  <div className="mt-4">
                    <button
                      onClick={() => setVerQuitadas(v => !v)}
                      className="w-full text-center text-xs font-bold text-gray-500 hover:text-gray-700 py-2"
                    >
                      {verQuitadas ? 'Esconder' : 'Ver'} contas já quitadas ({contasQuitadas.length})
                    </button>
                    {verQuitadas && (
                      <div className="space-y-3 mt-2">
                        {contasQuitadas.map(c => <ContaCrediarioCliente key={c.id} c={c} />)}
                      </div>
                    )}
                  </div>
                )}
              </div>
            )}

            <p className="text-[10px] font-black text-gray-400 uppercase tracking-widest mt-8 mb-1 px-1">Mais</p>
            {/* ── MEUS DECKS ── */}
            <Link
              href="/cliente/decks"
              className="flex items-center justify-between bg-white border border-gray-100 rounded-2xl p-4 shadow-sm mt-4 hover:bg-gray-50 transition-colors active:scale-[0.98]"
            >
              <div className="flex items-center gap-3">
                <div className="w-10 h-10 rounded-full bg-[#EAF0FD] border border-[#D5E1FB] flex items-center justify-center">
                  <BookOpen className="w-5 h-5 text-[#1E4FD6]" />
                </div>
                <div>
                  <p className="text-sm font-black text-gray-900">Meus Decks</p>
                  <p className="text-[10px] text-gray-400 font-bold uppercase tracking-wider">Crie e gerencie seus decks</p>
                </div>
              </div>
              <ChevronDown className="w-4 h-4 text-gray-300 -rotate-90" />
            </Link>

            {/* ── CONFIGURAÇÕES ── */}
            <Link
              href="/cliente/configuracoes"
              className="flex items-center justify-between bg-white border border-gray-100 rounded-2xl p-4 shadow-sm mt-2 hover:bg-gray-50 transition-colors active:scale-[0.98]"
            >
              <div className="flex items-center gap-3">
                <div className="w-10 h-10 rounded-full bg-blue-50 border border-blue-100 flex items-center justify-center">
                  <Settings className="w-5 h-5 text-[#1E4FD6]" />
                </div>
                <div>
                  <p className="text-sm font-black text-gray-900">Configurações</p>
                  <p className="text-[10px] text-gray-400 font-bold uppercase tracking-wider">Acessibilidade e notificações</p>
                </div>
              </div>
              <ChevronDown className="w-4 h-4 text-gray-300 -rotate-90" />
            </Link>

            <button onClick={handleLogout}
              className="w-full flex items-center justify-between bg-white border border-gray-100 rounded-2xl p-4 shadow-sm mt-2 hover:bg-red-50 transition-colors active:scale-[0.98]">
              <div className="flex items-center gap-3">
                <div className="w-10 h-10 rounded-full bg-red-50 border border-red-100 flex items-center justify-center">
                  <LogOut className="w-5 h-5 text-red-500" />
                </div>
                <p className="text-sm font-black text-red-600">Sair da conta</p>
              </div>
            </button>
            
          </>
        )}
      </div>
      </div>
    </div>
  )
}

function Loader2({ className }: { className?: string }) {
  return (
    <svg className={clsx('animate-spin', className)} xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
      <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
      <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z" />
    </svg>
  )
}
