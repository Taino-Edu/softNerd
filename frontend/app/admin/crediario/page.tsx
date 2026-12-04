'use client'
import { Fragment, useEffect, useState, useCallback } from 'react'
import {
  crediarioApi, userApi, CrediariosDto, CrediariosClienteDto, PagamentoCrediarioDto,
  FORMAS_PAGAMENTO_CREDIARIO, UserSummary, LancamentoCrediarioDto, OrigemLancamentoCrediario,
} from '@/lib/api'
import { PageHeader } from '@/components/ui/PageHeader'
import { Badge } from '@/components/ui/Badge'
import toast from 'react-hot-toast'
import {
  CreditCard, CheckCircle, Clock, AlertTriangle,
  Filter, Loader2, User, Calendar, ChevronDown, ChevronUp,
  Plus, History, DollarSign, X, Search, Pencil, FileText, Package, Trash2,
  MessageCircle, RefreshCw, QrCode, Send,
} from 'lucide-react'
import { ItemCrediarioDto } from '@/lib/api'
import { CobrancaPixModal } from '@/components/admin/CobrancaPixModal'
import { agruparItens, totalUnidades } from '@/lib/crediario'
import { gerarSumulaCrediario } from '@/lib/sumula-crediario'
import { AvisosAutomaticosButton, AvisarModal, UltimoAviso } from '@/components/admin/CrediarioAvisos'
import clsx from 'clsx'
import { brl as fmt, brl, hojeBrasil } from '@/lib/format'

const fmtDate = (d: string) => new Date(d).toLocaleDateString('pt-BR')
const fmtDateHour = (d: string) =>
  new Date(d).toLocaleString('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })

type FilterStatus = 'todos' | 'Aberto' | 'Pago'

const ORIGEM_LABEL: Record<OrigemLancamentoCrediario, string> = {
  Comanda:     'Comanda',
  VendaAvulsa: 'Venda no balcão',
  Manual:      'Lançamento manual',
  Ajuste:      'Itens adicionados na edição',
  Legado:      'Compras anteriores',
}

// Conta sem lançamento só aparece se a conversão das contas antigas falhou no startup:
// mostra os itens soltos como um bloco só, igual era antes.
function comprasDa(c: CrediariosDto): LancamentoCrediarioDto[] {
  if (c.lancamentos.length > 0) return c.lancamentos
  if (c.itensComanda.length === 0) return []
  return [{
    id: 'legado', origem: 'Legado', comandaId: null, vendaAvulsaId: null, descricao: null,
    valorEmReais: c.valorEmReais, createdAt: c.dataAbertura, estornadoEm: null, itens: c.itensComanda,
  }]
}

// ── Modal de nova dívida manual ───────────────────────────────────────────────

interface ItemForm { nome: string; qty: string; preco: string }

const hoje = () => hojeBrasil()

function NovaDividaModal({ onClose, onSuccess }: { onClose: () => void; onSuccess: () => void }) {
  const [search, setSearch]         = useState('')
  const [results, setResults]       = useState<UserSummary[]>([])
  const [searching, setSearching]   = useState(false)
  const [selected, setSelected]     = useState<UserSummary | null>(null)
  const [showDrop, setShowDrop]     = useState(false)
  const [valor, setValor]           = useState('')
  const [obs, setObs]               = useState('')
  const [dataAbertura, setDataAbertura] = useState(hoje())
  // Vencimento escolhido pelo admin — o backend já aceitava, mas a tela só sabia
  // fazer abertura + 30 dias, e o Maikon precisa casar o prazo com a entrega.
  const [dataVencimento, setDataVencimento] = useState('')
  const [loading, setLoading]       = useState(false)
  const [itens, setItens]           = useState<ItemForm[]>([])
  const [novoItem, setNovoItem]     = useState<ItemForm>({ nome: '', qty: '1', preco: '' })

  useEffect(() => {
    if (search.trim().length < 2) { setResults([]); return }
    const t = setTimeout(async () => {
      setSearching(true)
      try {
        const { data } = await userApi.list(search)
        setResults(data.filter(u => u.role === 'Customer' && u.isActive).slice(0, 6))
        setShowDrop(true)
      } catch { /* ignore */ }
      finally { setSearching(false) }
    }, 300)
    return () => clearTimeout(t)
  }, [search])

  function selectUser(u: UserSummary) {
    setSelected(u)
    setSearch(u.name)
    setShowDrop(false)
  }

  // Calcula total dos itens em R$
  const totalItens = itens.reduce((acc, i) => {
    const q = parseFloat(i.qty) || 0
    const p = parseFloat(i.preco.replace(',', '.')) || 0
    return acc + q * p
  }, 0)

  // Sincroniza campo de valor quando itens mudam
  function addItem() {
    const q = parseFloat(novoItem.qty) || 0
    const p = parseFloat(novoItem.preco.replace(',', '.')) || 0
    if (!novoItem.nome.trim() || q <= 0 || p <= 0) {
      toast.error('Preencha nome, quantidade e preço do item.')
      return
    }
    const novos = [...itens, { ...novoItem }]
    setItens(novos)
    const total = novos.reduce((acc, i) => acc + (parseFloat(i.qty) || 0) * (parseFloat(i.preco.replace(',', '.')) || 0), 0)
    setValor(total.toFixed(2).replace('.', ','))
    setNovoItem({ nome: '', qty: '1', preco: '' })
  }

  function removeItem(idx: number) {
    const novos = itens.filter((_, i) => i !== idx)
    setItens(novos)
    if (novos.length > 0) {
      const total = novos.reduce((acc, i) => acc + (parseFloat(i.qty) || 0) * (parseFloat(i.preco.replace(',', '.')) || 0), 0)
      setValor(total.toFixed(2).replace('.', ','))
    }
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    if (!selected) { toast.error('Selecione um cliente'); return }
    const valorNum = parseFloat(valor.replace(',', '.'))
    if (isNaN(valorNum) || valorNum <= 0) { toast.error('Informe um valor válido'); return }

    const itensDto = itens.length > 0 ? itens.map(i => ({
      itemName:        i.nome,
      quantity:        parseInt(i.qty) || 1,
      unitPriceInReais: parseFloat(i.preco.replace(',', '.')) || 0,
      subtotalInReais:  (parseInt(i.qty) || 1) * (parseFloat(i.preco.replace(',', '.')) || 0),
    })) : undefined

    setLoading(true)
    try {
      await crediarioApi.criarManual({
        userId:          selected.id,
        valorEmCentavos: Math.round(valorNum * 100),
        observacao:      obs || undefined,
        dataAbertura:    dataAbertura || undefined,
        dataVencimento:  dataVencimento || undefined,
        itens:           itensDto,
      })
      toast.success(`Crediário de ${brl(valorNum)} criado para ${selected.name}!`)
      onSuccess()
      onClose()
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
      toast.error(msg || 'Erro ao criar crediário')
    } finally { setLoading(false) }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/70 p-4">
      <div className="bg-surface-800 border border-surface-500 rounded-2xl w-full max-w-md shadow-2xl">
        {/* Header */}
        <div className="flex items-center justify-between px-6 py-4 border-b border-surface-500">
          <div>
            <h2 className="font-bold text-white text-lg flex items-center gap-2">
              <CreditCard className="w-5 h-5 text-amber-400" /> Nova Dívida
            </h2>
            <p className="text-sm text-gray-400 mt-0.5">Registrar dívida anterior ao sistema</p>
          </div>
          <button onClick={onClose} className="text-gray-500 hover:text-white">
            <X className="w-5 h-5" />
          </button>
        </div>

        <form onSubmit={handleSubmit} className="px-6 py-5 space-y-4">
          {/* Busca de cliente */}
          <div>
            <label className="label">Cliente</label>
            <div className="relative">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-gray-500" />
              <input
                type="text"
                placeholder="Buscar por nome ou CPF..."
                value={search}
                onChange={e => { setSearch(e.target.value); setSelected(null) }}
                onFocus={() => results.length > 0 && setShowDrop(true)}
                className="input pl-9"
                autoComplete="off"
              />
              {searching && (
                <Loader2 className="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 animate-spin text-gray-400" />
              )}
              {showDrop && results.length > 0 && (
                <div className="absolute top-full left-0 right-0 z-10 mt-1 bg-surface-700 border border-surface-500 rounded-xl shadow-xl overflow-hidden">
                  {results.map(u => (
                    <button
                      key={u.id}
                      type="button"
                      onClick={() => selectUser(u)}
                      className="w-full flex items-center gap-3 px-4 py-2.5 hover:bg-surface-500 transition-colors text-left"
                    >
                      <User className="w-4 h-4 text-gray-500 shrink-0" />
                      <div className="min-w-0">
                        <p className="text-sm text-white font-medium truncate">{u.name}</p>
                        {u.cpf && <p className="text-xs text-gray-500">CPF: {u.cpf}</p>}
                      </div>
                    </button>
                  ))}
                </div>
              )}
            </div>
            {selected && (
              <p className="text-xs text-accent-green mt-1.5 flex items-center gap-1">
                <CheckCircle className="w-3 h-3" /> {selected.name} selecionado
              </p>
            )}
          </div>

          {/* Itens da dívida */}
          <div>
            <label className="label flex items-center gap-1">
              <Package className="w-3.5 h-3.5" /> Itens da dívida (opcional)
            </label>

            {/* Lista de itens adicionados */}
            {itens.length > 0 && (
              <div className="bg-surface-900 rounded-xl border border-surface-500 divide-y divide-surface-500 mb-2">
                {itens.map((it, idx) => (
                  <div key={idx} className="flex items-center gap-2 px-3 py-2 text-sm">
                    <span className="flex-1 text-white truncate">{it.nome}</span>
                    <span className="text-gray-400 shrink-0">{it.qty}× {brl(parseFloat(it.preco.replace(',', '.')))}</span>
                    <button type="button" onClick={() => removeItem(idx)} className="text-gray-400 hover:text-red-400 transition-colors shrink-0">
                      <Trash2 className="w-3.5 h-3.5" />
                    </button>
                  </div>
                ))}
                <div className="px-3 py-2 flex justify-between text-xs font-semibold text-accent-gold">
                  <span>Total calculado</span>
                  <span>{brl(totalItens)}</span>
                </div>
              </div>
            )}

            {/* Formulário de novo item */}
            <div className="grid grid-cols-[1fr_60px_80px_32px] gap-1.5 items-end">
              <input
                type="text"
                placeholder="Nome do item"
                value={novoItem.nome}
                onChange={e => setNovoItem(p => ({ ...p, nome: e.target.value }))}
                className="input text-sm"
              />
              <input
                type="number"
                min="1"
                placeholder="Qtd"
                value={novoItem.qty}
                onChange={e => setNovoItem(p => ({ ...p, qty: e.target.value }))}
                className="input text-sm text-center"
              />
              <input
                type="text"
                inputMode="decimal"
                placeholder="R$ unit."
                value={novoItem.preco}
                onChange={e => setNovoItem(p => ({ ...p, preco: e.target.value }))}
                className="input text-sm"
              />
              <button
                type="button"
                onClick={addItem}
                className="btn-secondary h-10 px-2 justify-center"
                title="Adicionar item"
              >
                <Plus className="w-4 h-4" />
              </button>
            </div>
          </div>

          {/* Valor */}
          <div>
            <label className="label">Valor total da dívida (R$)</label>
            <input
              type="text"
              inputMode="decimal"
              placeholder="0,00"
              value={valor}
              onChange={e => setValor(e.target.value)}
              className="input"
              required
            />
            {itens.length > 0 && (
              <p className="text-xs text-gray-500 mt-1">Calculado automaticamente pelos itens. Pode ajustar manualmente se necessário.</p>
            )}
          </div>

          {/* Data da dívida */}
          <div>
            <label className="label flex items-center gap-1">
              <Calendar className="w-3.5 h-3.5" /> Data da dívida
            </label>
            <input
              type="date"
              value={dataAbertura}
              onChange={e => setDataAbertura(e.target.value)}
              className="input"
            />
            <p className="text-xs text-gray-400 mt-1">Quando a dívida foi gerada.</p>
          </div>

          {/* Vencimento */}
          <div>
            <label className="label flex items-center gap-1">
              <Calendar className="w-3.5 h-3.5" /> Vencimento
            </label>
            <input
              type="date"
              value={dataVencimento}
              onChange={e => setDataVencimento(e.target.value)}
              className="input"
            />
            <p className="text-xs text-gray-400 mt-1">
              Em branco = 30 dias após a data da dívida. É esta data que manda na cobrança e nos avisos.
            </p>
          </div>

          {/* Observação */}
          <div>
            <label className="label">Observação (opcional)</label>
            <input
              type="text"
              placeholder='Ex: "Dívida do torneio de abril"'
              value={obs}
              onChange={e => setObs(e.target.value)}
              className="input"
              maxLength={500}
            />
          </div>

          <div className="flex gap-3 pt-2">
            <button type="button" onClick={onClose} className="btn-secondary flex-1 justify-center">
              Cancelar
            </button>
            <button type="submit" disabled={loading || !selected} className="btn-primary flex-1 justify-center">
              {loading
                ? <><Loader2 className="w-4 h-4 animate-spin" /> Salvando...</>
                : <><CreditCard className="w-4 h-4" /> Criar Crediário</>
              }
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}

// ── Modal de edição do crediário ─────────────────────────────────────────────
interface EditarModalProps {
  crediario: CrediariosDto
  onClose: () => void
  onSuccess: () => void
}

function EditarCrediarioModal({ crediario, onClose, onSuccess }: EditarModalProps) {
  const [valor, setValor]     = useState(crediario.valorEmReais.toFixed(2).replace('.', ','))
  const [obs, setObs]         = useState(crediario.observacao ?? '')
  // Data no fuso de Brasília: o vencimento é guardado no fim do dia daqui, que em UTC já é o dia seguinte
  const vencOriginal = new Intl.DateTimeFormat('fr-CA', { timeZone: 'America/Sao_Paulo' }).format(new Date(crediario.dataVencimento))
  const [venc, setVenc]       = useState(vencOriginal)
  const [loading, setLoading] = useState(false)

  // Editor de itens
  const [itens, setItens]           = useState<ItemCrediarioDto[]>(crediario.itensComanda)
  const [itensEditado, setItensEditado] = useState(false)
  const [novoNome, setNovoNome]     = useState('')
  const [novoQtd, setNovoQtd]       = useState('1')
  const [novoPreco, setNovoPreco]   = useState('')

  // Item novo soma no valor da conta e item tirado desconta (o Maikon adicionava o item e o total
  // ficava o mesmo). O campo continua editável pra acertar na mão.
  function somarNoValor(deltaReais: number) {
    setValor(v => {
      const atual = parseFloat(v.replace(',', '.')) || 0
      return Math.max(0, Math.round((atual + deltaReais) * 100) / 100).toFixed(2).replace('.', ',')
    })
  }

  function addItem() {
    const qtd   = parseInt(novoQtd) || 1
    const preco = parseFloat(novoPreco.replace(',', '.'))
    if (!novoNome.trim() || isNaN(preco) || preco <= 0) {
      toast.error('Preencha nome e preço corretamente')
      return
    }
    setItens(prev => [...prev, {
      itemName:        novoNome.trim(),
      quantity:        qtd,
      unitPriceInReais: preco,
      subtotalInReais:  preco * qtd,
    }])
    somarNoValor(preco * qtd)
    setItensEditado(true)
    setNovoNome('')
    setNovoQtd('1')
    setNovoPreco('')
  }

  function removeItem(idx: number) {
    // Só desconta sozinho o item novo ou do bloco de ajuste: a compra de comanda/balcão continua
    // valendo o valor cheio, e o estorno dela tira esse valor da conta — com o total já descontado
    // aqui, o estorno era recusado (Codex no PR #126). Pra esses, o valor se acerta na mão.
    const item = itens[idx]
    const origem = crediario.lancamentos.find(l => l.id === item?.lancamentoId)?.origem
    if (item && (!item.lancamentoId || origem === 'Ajuste')) somarNoValor(-item.subtotalInReais)
    setItens(prev => prev.filter((_, i) => i !== idx))
    setItensEditado(true)
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    const valorNum = parseFloat(valor.replace(',', '.'))
    if (isNaN(valorNum) || valorNum <= 0) { toast.error('Informe um valor válido'); return }

    setLoading(true)
    try {
      await crediarioApi.editar(crediario.id, {
        valorEmCentavos: Math.round(valorNum * 100),
        observacao:      obs || undefined,
        // Só manda o vencimento se mudou: conta vencida recusava qualquer edição ("não pode ser no passado")
        dataVencimento:  venc && venc !== vencOriginal ? venc : undefined,
        itens:           itensEditado ? itens : undefined,
      })
      toast.success('Crediário atualizado!')
      onSuccess()
      onClose()
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
      toast.error(msg || 'Erro ao editar crediário')
    } finally { setLoading(false) }
  }

  const totalItens = itens.reduce((s, i) => s + i.subtotalInReais, 0)

  // Os itens chegam agrupados por compra; item novo (sem compra) fica no fim.
  function nomeCompra(id?: string | null) {
    const l = crediario.lancamentos.find(x => x.id === id)
    return l ? `${fmtDate(l.createdAt)} · ${ORIGEM_LABEL[l.origem] ?? l.origem}` : 'Itens novos'
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/70 p-4">
      <div className="bg-surface-800 border border-surface-500 rounded-2xl w-full max-w-lg shadow-2xl flex flex-col max-h-[90vh]">
        {/* Header */}
        <div className="flex items-center justify-between px-6 py-4 border-b border-surface-500 shrink-0">
          <div>
            <h2 className="font-bold text-white text-lg flex items-center gap-2">
              <Pencil className="w-5 h-5 text-brand-400" /> Editar Crediário
            </h2>
            <p className="text-sm text-gray-400 mt-0.5">{crediario.userName}</p>
          </div>
          <button onClick={onClose} className="text-gray-500 hover:text-white">
            <X className="w-5 h-5" />
          </button>
        </div>

        <form onSubmit={handleSubmit} className="overflow-y-auto flex-1">
          <div className="px-6 py-5 space-y-4">
            {/* Valor + Vencimento lado a lado */}
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="label">Valor total (R$)</label>
                <input
                  type="text"
                  inputMode="decimal"
                  placeholder="0,00"
                  value={valor}
                  onChange={e => setValor(e.target.value)}
                  className="input"
                  required
                />
                {crediario.valorPagoEmReais > 0 && (
                  <p className="text-[10px] text-amber-400 mt-1">
                    Já pago: {brl(crediario.valorPagoEmReais)}
                  </p>
                )}
              </div>
              <div>
                <label className="label">Vencimento</label>
                <input type="date" value={venc} onChange={e => setVenc(e.target.value)} className="input" />
              </div>
            </div>

            {/* Observação */}
            <div>
              <label className="label">Observação</label>
              <input
                type="text"
                placeholder="Ex: Torneio de abril, comanda mesa 3..."
                value={obs}
                onChange={e => setObs(e.target.value)}
                className="input"
                maxLength={500}
              />
            </div>

            {/* ── Editor de itens ── */}
            <div>
              <div className="flex items-center justify-between mb-2">
                <label className="label mb-0">
                  Itens da dívida
                  {itensEditado && <span className="text-brand-400 ml-1">*</span>}
                </label>
                {itens.length > 0 && (
                  <span className="text-xs text-gray-500">
                    total itens: {brl(totalItens)}
                  </span>
                )}
              </div>

              {/* Lista de itens existentes */}
              {itens.length > 0 ? (
                <div className="bg-surface-900 rounded-xl border border-surface-500 divide-y divide-surface-700 mb-3 max-h-56 overflow-y-auto">
                  {itens.map((item, idx) => (
                    <Fragment key={idx}>
                    {(idx === 0 || itens[idx - 1].lancamentoId !== item.lancamentoId) && (
                      <p className="px-3 pt-2 pb-1 text-[10px] uppercase tracking-wide text-gray-400 bg-surface-800">
                        {nomeCompra(item.lancamentoId)}
                      </p>
                    )}
                    <div className="flex items-center gap-2 px-3 py-2">
                      <span className="text-xs text-gray-400 flex-1 truncate">
                        {item.quantity}× {item.itemName}
                      </span>
                      <span className="text-xs text-accent-gold font-mono shrink-0">
                        {brl(item.subtotalInReais)}
                      </span>
                      <button
                        type="button"
                        onClick={() => removeItem(idx)}
                        className="text-red-500 hover:text-red-400 shrink-0 ml-1"
                      >
                        <Trash2 className="w-3.5 h-3.5" />
                      </button>
                    </div>
                    </Fragment>
                  ))}
                </div>
              ) : (
                <p className="text-xs text-gray-600 mb-3 italic">Nenhum item cadastrado.</p>
              )}

              {/* Adicionar novo item */}
              <div className="bg-surface-700 rounded-xl p-3 space-y-2">
                <p className="text-[10px] text-gray-500 uppercase tracking-wide">Adicionar item</p>
                <div className="flex gap-2">
                  <input
                    type="text"
                    placeholder="Nome do produto"
                    value={novoNome}
                    onChange={e => setNovoNome(e.target.value)}
                    className="input text-sm flex-1"
                    onKeyDown={e => e.key === 'Enter' && (e.preventDefault(), addItem())}
                  />
                </div>
                <div className="flex gap-2">
                  <div className="flex flex-col gap-1 w-16">
                    <span className="text-[10px] text-gray-500">Qtd</span>
                    <input
                      type="number"
                      min="1"
                      value={novoQtd}
                      onChange={e => setNovoQtd(e.target.value)}
                      className="input text-sm text-center"
                    />
                  </div>
                  <div className="flex flex-col gap-1 flex-1">
                    <span className="text-[10px] text-gray-500">Preço unitário (R$)</span>
                    <input
                      type="text"
                      inputMode="decimal"
                      placeholder="0,00"
                      value={novoPreco}
                      onChange={e => setNovoPreco(e.target.value)}
                      className="input text-sm"
                      onKeyDown={e => e.key === 'Enter' && (e.preventDefault(), addItem())}
                    />
                  </div>
                  <div className="flex flex-col gap-1 justify-end">
                    <span className="text-[10px] text-gray-500 invisible">btn</span>
                    <button
                      type="button"
                      onClick={addItem}
                      className="btn-primary text-sm px-3 py-2 whitespace-nowrap"
                    >
                      <Plus className="w-4 h-4" />
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Footer fixo */}
          <div className="px-6 pb-5 shrink-0">
            <div className="flex gap-3">
              <button type="button" onClick={onClose} className="btn-secondary flex-1 justify-center">
                Cancelar
              </button>
              <button type="submit" disabled={loading} className="btn-primary flex-1 justify-center">
                {loading
                  ? <><Loader2 className="w-4 h-4 animate-spin" /> Salvando...</>
                  : <><Pencil className="w-4 h-4" /> Salvar</>
                }
              </button>
            </div>
          </div>
        </form>
      </div>
    </div>
  )
}

// ── Modal de pagamento parcial ─────────────────────────────────────────────────
interface PagamentoModalProps {
  crediario: CrediariosDto
  onClose: () => void
  onSuccess: () => void
}

function PagamentoModal({ crediario, onClose, onSuccess }: PagamentoModalProps) {
  const saldo = crediario.saldoRestanteEmReais

  const [valor,   setValor]   = useState(saldo.toFixed(2).replace('.', ','))
  const [forma,   setForma]   = useState('Dinheiro')
  const [split,   setSplit]   = useState(false)
  const [forma2,  setForma2]  = useState('Pix')
  const [valor2,  setValor2]  = useState('')
  const [obs,     setObs]     = useState('')
  const [loading, setLoading] = useState(false)

  const valorNum  = parseFloat(valor.replace(',',  '.')) || 0
  const valor2Num = parseFloat(valor2.replace(',', '.')) || 0
  const totalPago = split ? valorNum + valor2Num : valorNum
  const quita     = totalPago >= saldo - 0.005

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    if (valorNum <= 0) { toast.error('Informe um valor válido'); return }
    if (split && valor2Num <= 0) { toast.error('Informe o valor do segundo método'); return }
    if (totalPago > saldo + 0.005) {
      toast.error(`Total (${fmt(totalPago)}) maior que o saldo restante (${fmt(saldo)})`)
      return
    }

    setLoading(true)
    try {
      await crediarioApi.registrarPagamento(crediario.id, {
        valorEmCentavos:       Math.round(valorNum * 100),
        formaPagamento:        forma,
        secondFormaPagamento:  split ? forma2 : undefined,
        secondValorEmCentavos: split ? Math.round(valor2Num * 100) : undefined,
        observacao:            obs || undefined,
      })
      toast.success(quita ? 'Crediário quitado!' : `Pagamento de ${fmt(totalPago)} registrado!`)
      onSuccess()
      onClose()
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
      toast.error(msg ?? 'Erro ao registrar pagamento')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/70 p-4">
      <div className="bg-surface-800 border border-surface-500 rounded-2xl w-full max-w-md shadow-2xl">
        {/* Header */}
        <div className="flex items-center justify-between px-6 py-4 border-b border-surface-500">
          <div>
            <h2 className="font-bold text-white text-lg flex items-center gap-2">
              <DollarSign className="w-5 h-5 text-accent-green" /> Registrar Pagamento
            </h2>
            <p className="text-sm text-gray-400 mt-0.5">
              {crediario.userName}
              {crediario.observacao && <span className="text-gray-600"> · {crediario.observacao}</span>}
            </p>
          </div>
          <button onClick={onClose} className="text-gray-500 hover:text-white">
            <X className="w-5 h-5" />
          </button>
        </div>

        {/* Saldo info */}
        <div className="px-6 pt-4 pb-2 grid grid-cols-3 gap-3">
          {[
            { label: 'Total',    val: crediario.valorEmReais,         cls: 'text-gray-400'    },
            { label: 'Pago',     val: crediario.valorPagoEmReais,     cls: 'text-accent-green' },
            { label: 'Restante', val: crediario.saldoRestanteEmReais, cls: 'text-accent-gold' },
          ].map(({ label, val, cls }) => (
            <div key={label} className="bg-surface-700 rounded-xl px-3 py-2 text-center">
              <p className={clsx('text-base font-bold', cls)}>{fmt(val)}</p>
              <p className="text-[10px] text-gray-500 mt-0.5">{label}</p>
            </div>
          ))}
        </div>

        {/* Form */}
        <form onSubmit={handleSubmit} className="px-6 py-4 space-y-4">

          {/* Método principal */}
          <div>
            <label className="label">{split ? 'Método 1' : 'Forma de pagamento'}</label>
            <div className="flex gap-2">
              <select value={forma} onChange={e => setForma(e.target.value)} className="input flex-1">
                {FORMAS_PAGAMENTO_CREDIARIO.map(f => (
                  <option key={f.value} value={f.value}>{f.label}</option>
                ))}
              </select>
              <input
                type="text"
                inputMode="decimal"
                placeholder={split ? 'R$' : `${fmt(saldo)}`}
                value={valor}
                onChange={e => setValor(e.target.value)}
                className="input w-28 text-right"
                required
              />
            </div>
          </div>

          {/* Split toggle */}
          <button
            type="button"
            onClick={() => { setSplit(v => !v); setValor2('') }}
            className={clsx(
              'text-xs flex items-center gap-1.5 transition-colors',
              split ? 'text-brand-400 hover:text-brand-300' : 'text-gray-500 hover:text-gray-300'
            )}
          >
            <Plus className="w-3.5 h-3.5" />
            {split ? 'Remover segundo método' : 'Adicionar segundo método de pagamento'}
          </button>

          {/* Método secundário */}
          {split && (
            <div>
              <label className="label">Método 2</label>
              <div className="flex gap-2">
                <select value={forma2} onChange={e => setForma2(e.target.value)} className="input flex-1">
                  {FORMAS_PAGAMENTO_CREDIARIO.map(f => (
                    <option key={f.value} value={f.value}>{f.label}</option>
                  ))}
                </select>
                <input
                  type="text"
                  inputMode="decimal"
                  placeholder="R$"
                  value={valor2}
                  onChange={e => setValor2(e.target.value)}
                  className="input w-28 text-right"
                  required={split}
                />
              </div>
              {valorNum > 0 && valor2Num > 0 && (
                <p className="text-xs text-gray-500 mt-1">
                  Total: {fmt(totalPago)}
                  {quita && <span className="text-accent-green ml-2">· Quita a dívida</span>}
                </p>
              )}
            </div>
          )}

          {/* Observação */}
          <div>
            <label className="label">Observação (opcional)</label>
            <input
              type="text"
              placeholder="Ex: Pago no balcão"
              value={obs}
              onChange={e => setObs(e.target.value)}
              className="input"
              maxLength={500}
            />
          </div>

          <div className="flex gap-3 pt-1">
            <button type="button" onClick={onClose} className="btn-secondary flex-1 justify-center">
              Cancelar
            </button>
            <button type="submit" disabled={loading} className="btn-success flex-1 justify-center">
              {loading
                ? <><Loader2 className="w-4 h-4 animate-spin" /> Salvando...</>
                : <><CheckCircle className="w-4 h-4" /> {quita ? 'Quitar dívida' : 'Confirmar'}</>
              }
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}

// ── Card do crediário ─────────────────────────────────────────────────────────

// ── Compras dentro da conta ───────────────────────────────────────────────────
// Cada compra (comanda, venda do balcão, lançamento manual) vira uma linha com
// data e valor; os itens ficam dentro, fechados — antes todos os itens de todas
// as compras apareciam numa lista corrida só.

function CompraRow({ l, inicialAberta }: { l: LancamentoCrediarioDto; inicialAberta: boolean }) {
  const [aberta, setAberta] = useState(inicialAberta)
  const estornada = !!l.estornadoEm
  const temItens  = l.itens.length > 0
  // Linhas repetidas somadas: a lista corrida das contas antigas ficava com dezenas de "1× Coca"
  const itens     = agruparItens(l.itens)
  const unidades  = totalUnidades(l.itens)

  return (
    <div className={clsx('bg-surface-700 rounded-lg', estornada && 'opacity-60')}>
      <button
        type="button"
        onClick={() => temItens && setAberta(v => !v)}
        className={clsx('w-full flex items-center gap-2 px-3 py-2 text-xs text-left rounded-lg', temItens && 'hover:bg-surface-700')}
      >
        {temItens
          ? (aberta
              ? <ChevronUp className="w-3 h-3 text-gray-400 shrink-0" />
              : <ChevronDown className="w-3 h-3 text-gray-400 shrink-0" />)
          : <span className="w-3 shrink-0" />}
        <span className="text-gray-400 shrink-0">{fmtDate(l.createdAt)}</span>
        <span className="text-gray-200 font-medium truncate">{ORIGEM_LABEL[l.origem] ?? l.origem}</span>
        {l.descricao && l.origem !== 'Ajuste' && (
          <span className="text-gray-400 truncate hidden sm:inline">— {l.descricao}</span>
        )}
        {estornada && (
          <span className="text-[10px] uppercase tracking-wide text-red-400 border border-red-500/30 rounded px-1.5 shrink-0">
            estornada
          </span>
        )}
        <span className="ml-auto text-gray-400 shrink-0">
          {unidades} {unidades === 1 ? 'item' : 'itens'}
        </span>
        {l.valorEmReais > 0 && (
          <span className={clsx('font-mono shrink-0 w-20 text-right', estornada ? 'line-through text-gray-400' : 'text-accent-gold')}>
            {fmt(l.valorEmReais)}
          </span>
        )}
      </button>
      {aberta && temItens && (
        <div className="border-t border-surface-600 px-3 py-1.5 space-y-0.5">
          {itens.map((item, idx) => (
            <div key={idx} className="flex items-center justify-between text-xs py-1 pl-5">
              <span className="text-gray-300 truncate">{item.quantity}× {item.itemName}</span>
              <span className="text-gray-400 font-mono ml-2 shrink-0">{fmt(item.subtotalInReais)}</span>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

function ComprasDaConta({ c, inicialAberto }: { c: CrediariosDto; inicialAberto: boolean }) {
  const [aberto, setAberto]         = useState(inicialAberto)
  const [porCompra, setPorCompra]   = useState(false)
  const [gerando, setGerando]       = useState(false)
  const compras = comprasDa(c)
  if (compras.length === 0) return null

  const ativas      = compras.filter(l => !l.estornadoEm)
  const somaCompras = ativas.reduce((s, l) => s + l.valorEmReais, 0)
  // Valor da conta editado à mão não bate com a soma das compras — mostra a diferença.
  const ajusteValor = c.lancamentos.length > 0 ? c.valorEmReais - somaCompras : 0
  const todosItens  = ativas.flatMap(l => l.itens)
  const totalItens  = totalUnidades(todosItens)
  const qtdCompras  = ativas.filter(l => l.origem !== 'Ajuste').length
  // Tudo somado: "Coca Cola Lata × 23" em vez de 23 linhas. O detalhe por compra
  // (data, hora, de onde veio) fica no "ver por compra" e na súmula em PDF.
  const resumo      = agruparItens(todosItens).sort((a, b) => b.subtotalInReais - a.subtotalInReais)

  async function sumula() {
    setGerando(true)
    try { await gerarSumulaCrediario(c) }
    catch { toast.error('Erro ao gerar a súmula') }
    finally { setGerando(false) }
  }

  return (
    <div className="mt-3 border-t border-surface-500 pt-3">
      <div className="flex items-center justify-between mb-2">
        <button
          onClick={() => setAberto(v => !v)}
          className="flex items-center gap-1.5 text-xs text-gray-400 hover:text-white transition-colors"
        >
          <Package className="w-3.5 h-3.5" />
          {totalItens} {totalItens === 1 ? 'item' : 'itens'} · {qtdCompras} compra{qtdCompras !== 1 ? 's' : ''}
          {aberto ? <ChevronUp className="w-3 h-3 ml-1" /> : <ChevronDown className="w-3 h-3 ml-1" />}
        </button>
        <button
          onClick={sumula}
          disabled={gerando}
          className="flex items-center gap-1 text-xs text-brand-400 hover:text-brand-300 transition-colors disabled:opacity-60"
        >
          {gerando ? <Loader2 className="w-3.5 h-3.5 animate-spin" /> : <FileText className="w-3.5 h-3.5" />} Súmula (PDF)
        </button>
      </div>
      {aberto && (
        <div className="space-y-2">
          {resumo.length > 0 && (
            <div className="bg-surface-700 rounded-lg px-3 py-2 space-y-0.5">
              {resumo.map(i => (
                <div key={`${i.itemName}|${i.unitPriceInReais}`} className="flex items-center justify-between text-xs py-0.5">
                  <span className="text-gray-200 truncate">
                    <span className="font-semibold text-white">{i.quantity}×</span> {i.itemName}
                    <span className="text-gray-400"> · {fmt(i.unitPriceInReais)}</span>
                  </span>
                  <span className="text-accent-gold font-mono ml-2 shrink-0">{fmt(i.subtotalInReais)}</span>
                </div>
              ))}
            </div>
          )}

          {Math.abs(ajusteValor) >= 0.01 && (
            <div className="flex items-center justify-between px-3 py-2 text-xs rounded-lg border border-dashed border-surface-500">
              <span className="text-gray-400">Ajuste manual no valor da conta</span>
              <span className="font-mono text-gray-300">{ajusteValor > 0 ? '+' : '−'} {fmt(Math.abs(ajusteValor))}</span>
            </div>
          )}

          <button
            onClick={() => setPorCompra(v => !v)}
            className="flex items-center gap-1 text-[11px] text-gray-400 hover:text-white transition-colors"
          >
            {porCompra ? <ChevronUp className="w-3 h-3" /> : <ChevronDown className="w-3 h-3" />}
            {porCompra ? 'Esconder' : 'Ver'} por compra ({compras.length})
          </button>
          {porCompra && (
            <div className="space-y-1.5">
              {compras.map(l => (
                <CompraRow key={l.id} l={l} inicialAberta={false} />
              ))}
            </div>
          )}
        </div>
      )}
    </div>
  )
}

function CrediarioCard({
  c,
  compact = false,
  onPagamento,
  onEditar,
  onDeletar,
  onCobrancaPix,
  onAvisar,
}: {
  c: CrediariosDto
  compact?: boolean
  onPagamento: (c: CrediariosDto) => void
  onEditar: (c: CrediariosDto) => void
  onDeletar: (c: CrediariosDto) => void
  onCobrancaPix: (c: CrediariosDto) => void
  onAvisar: (c: CrediariosDto) => void
}) {
  const [expandido,   setExpandido]   = useState(false)

  const progresso = c.valorEmReais > 0
    ? Math.min(100, (c.valorPagoEmReais / c.valorEmReais) * 100)
    : 0

  return (
    <div className={clsx(
      compact ? 'bg-surface-700 rounded-xl p-4 border border-surface-500' : 'card',
      c.vencido && 'border-red-500/30'
    )}>
      {/* Linha principal */}
      <div className="flex flex-col sm:flex-row sm:items-center gap-4">
        {/* Ícone + info */}
        <div className="flex items-start gap-3 flex-1 min-w-0">
          <div className={clsx(
            'w-10 h-10 rounded-xl flex items-center justify-center shrink-0',
            c.status === 'Pago'   ? 'bg-accent-green/10'
            : c.vencido           ? 'bg-red-500/10'
            :                       'bg-amber-500/10'
          )}>
            {c.status === 'Pago'
              ? <CheckCircle className="w-5 h-5 text-accent-green" />
              : c.vencido
                ? <AlertTriangle className="w-5 h-5 text-red-400" />
                : <Clock className="w-5 h-5 text-amber-400" />
            }
          </div>
          <div className="min-w-0 flex-1">
            <div className="flex items-center gap-2 flex-wrap">
              {!compact && <p className="font-semibold text-white">{c.userName}</p>}
              <StatusBadge status={c.status} vencido={c.vencido} />
            </div>
            {!compact && c.userEmail && (
              <p className="text-xs text-gray-500 mt-0.5">{c.userEmail}</p>
            )}
            <div className="flex items-center gap-3 mt-1.5 text-xs text-gray-500 flex-wrap">
              <span className="flex items-center gap-1">
                <Calendar className="w-3 h-3" /> Aberto: {fmtDate(c.dataAbertura)}
              </span>
              <span className={clsx(
                'flex items-center gap-1',
                c.vencido ? 'text-red-400' : c.diasRestantes <= 7 ? 'text-amber-400' : 'text-gray-500'
              )}>
                <Clock className="w-3 h-3" />
                {c.status === 'Pago'
                  ? `Quitado em ${fmtDate(c.dataPagamento!)}`
                  : c.vencido
                    ? `Vencido há ${Math.abs(c.diasRestantes)} dias`
                    : `Vence em ${c.diasRestantes} dias (${fmtDate(c.dataVencimento)})`
                }
              </span>
              {c.status !== 'Pago' && <UltimoAviso avisos={c.avisos} />}
            </div>
          </div>
        </div>

        {/* Valores + ação. Celular: valor e lixeira numa linha, botões embaixo em 2 colunas
            (antes os 4 botões em coluna espremiam o valor, que quebrava em "R$ / 109,50") */}
        <div className="flex flex-wrap items-center gap-3 sm:flex-col sm:flex-nowrap sm:items-end shrink-0">
          <div className="flex-1 text-left sm:flex-none sm:text-right">
            {c.status !== 'Pago' && c.valorPagoEmReais > 0 ? (
              <>
                <p className="text-xs text-gray-500">Restante</p>
                <p className="text-xl font-bold text-gray-200 whitespace-nowrap">{fmt(c.saldoRestanteEmReais)}</p>
                <p className="text-xs text-gray-500 mt-0.5">de {fmt(c.valorEmReais)}</p>
              </>
            ) : (
              <p className={clsx(
                'text-xl font-bold whitespace-nowrap',
                c.status === 'Pago' ? 'text-gray-500' : 'text-accent-gold'
              )}>
                {fmt(c.valorEmReais)}
              </p>
            )}
          </div>
          {c.status !== 'Pago' && (
            <div className="order-3 basis-full grid grid-cols-2 gap-2 sm:order-none sm:basis-auto sm:flex sm:flex-col">
              <button
                onClick={() => onPagamento(c)}
                className="btn-success col-span-2 justify-center text-sm py-1.5 px-4 whitespace-nowrap"
              >
                <Plus className="w-4 h-4" /> Registrar Pagamento
              </button>
              <button
                onClick={() => onCobrancaPix(c)}
                className="btn-secondary justify-center text-sm py-1.5 px-3 sm:px-4 whitespace-nowrap"
              >
                <QrCode className="w-4 h-4" /> Cobrar via Pix
              </button>
              <button
                onClick={() => onAvisar(c)}
                className="btn-secondary justify-center text-sm py-1.5 px-3 sm:px-4 whitespace-nowrap"
              >
                <Send className="w-4 h-4" /> Avisar
              </button>
              <button
                onClick={() => onEditar(c)}
                className="btn-secondary col-span-2 justify-center text-sm py-1.5 px-4 whitespace-nowrap"
              >
                <Pencil className="w-4 h-4" /> Editar Valor
              </button>
            </div>
          )}
          <button
            onClick={() => onDeletar(c)}
            className="order-2 sm:order-none text-gray-400 hover:text-red-400 transition-colors p-1 mt-1"
            title="Excluir crediário"
          >
            <Trash2 className="w-4 h-4" />
          </button>
        </div>
      </div>

      {/* Barra de progresso */}
      {c.status !== 'Pago' && c.valorPagoEmReais > 0 && (
        <div className="mt-3">
          <div className="h-1.5 bg-surface-600 rounded-full overflow-hidden">
            <div
              className="h-full bg-accent-green rounded-full transition-all duration-500"
              style={{ width: `${progresso}%` }}
            />
          </div>
          <p className="text-[10px] text-gray-500 mt-1">
            {progresso.toFixed(0)}% pago ({fmt(c.valorPagoEmReais)} de {fmt(c.valorEmReais)})
          </p>
        </div>
      )}

      {/* Compras que entraram na conta, cada uma com seus itens */}
      <ComprasDaConta c={c} inicialAberto={compact} />

      {c.valorExcedenteEmReais > 0 && (
        <p className="mt-3 text-xs text-brand-400 bg-brand-500/10 border border-brand-500/20 rounded-lg px-3 py-2">
          {fmt(c.valorExcedenteEmReais)} pagos a mais (Pix pago depois do acerto) — o valor virou crédito no saldo do cliente.
        </p>
      )}

      {/* Histórico de pagamentos */}
      {c.pagamentos.length > 0 && (
        <div className="mt-3 border-t border-surface-500 pt-3">
          <button
            onClick={() => setExpandido(v => !v)}
            className="flex items-center gap-1.5 text-xs text-gray-400 hover:text-white transition-colors"
          >
            <History className="w-3.5 h-3.5" />
            {c.pagamentos.length} pagamento{c.pagamentos.length > 1 ? 's' : ''} registrado{c.pagamentos.length > 1 ? 's' : ''}
            {expandido ? <ChevronUp className="w-3 h-3 ml-1" /> : <ChevronDown className="w-3 h-3 ml-1" />}
          </button>
          {expandido && (
            <div className="mt-2 space-y-1.5">
              {c.pagamentos.map((p: PagamentoCrediarioDto) => (
                <div key={p.id} className="flex items-center justify-between bg-surface-700 rounded-lg px-3 py-2">
                  <div>
                    <span className="text-xs text-white font-medium">{p.formaPagamento}</span>
                    {p.observacao && (
                      <span className="text-xs text-gray-500 ml-2">— {p.observacao}</span>
                    )}
                    <p className="text-[10px] text-gray-500 mt-0.5">{fmtDateHour(p.createdAt)}</p>
                  </div>
                  <span className="text-sm font-bold text-accent-green">{fmt(p.valorEmReais)}</span>
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </div>
  )
}

// ── Card colapsável por cliente ───────────────────────────────────────────────

function ClienteCrediarioCard({
  grupo,
  onPagamento,
  onEditar,
  onDeletar,
  onCobrancaPix,
  onAvisar,
}: {
  grupo: CrediariosClienteDto
  onPagamento: (c: CrediariosDto) => void
  onEditar: (c: CrediariosDto) => void
  onDeletar: (c: CrediariosDto) => void
  onCobrancaPix: (c: CrediariosDto) => void
  onAvisar: (c: CrediariosDto) => void
}) {
  const [aberto, setAberto] = useState(grupo.temVencido)

  const whatsUrl = grupo.userWhatsApp
    ? `https://wa.me/55${grupo.userWhatsApp.replace(/\D/g, '')}`
    : null

  return (
    <div className={clsx('card', grupo.temVencido && 'border-red-500/30')}>
      {/* Cabeçalho da pessoa */}
      <button
        onClick={() => setAberto(v => !v)}
        className="w-full flex items-center gap-2 sm:gap-3 text-left"
      >
        {/* No celular o ícone some: o nome do cliente precisa do espaço (o selo "Com vencido" já avisa) */}
        <div className={clsx(
          'w-10 h-10 rounded-xl hidden sm:flex items-center justify-center shrink-0',
          grupo.temVencido ? 'bg-red-500/10' : 'bg-amber-500/10'
        )}>
          {grupo.temVencido
            ? <AlertTriangle className="w-5 h-5 text-red-400" />
            : <User className="w-5 h-5 text-amber-400" />
          }
        </div>

        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-2 flex-wrap">
            <p className="font-bold text-white">{grupo.userName}</p>
            {grupo.temVencido && (
              <span className="text-[10px] px-2 py-0.5 rounded-full bg-red-500/15 text-red-400 border border-red-500/20 font-semibold">
                Com vencido
              </span>
            )}
          </div>
          <p className="text-xs text-gray-500 mt-0.5">
            {grupo.totalDividas} {grupo.totalDividas === 1 ? 'dívida' : 'dívidas'} · Próx. venc.{' '}
            {new Date(grupo.proximoVencimento).toLocaleDateString('pt-BR')}
          </p>
        </div>

        <div className="flex items-center gap-1.5 sm:gap-3 shrink-0">
          {whatsUrl && (
            <a
              href={whatsUrl}
              target="_blank"
              rel="noopener noreferrer"
              onClick={e => e.stopPropagation()}
              className="p-1.5 text-green-400 hover:text-green-300 hover:bg-green-400/10 rounded-lg transition-colors"
              title="Abrir WhatsApp"
            >
              <MessageCircle className="w-4 h-4" />
            </a>
          )}
          <div className="text-right">
            <p className="text-base sm:text-lg font-bold text-accent-gold whitespace-nowrap">
              {fmt(grupo.saldoTotal)}
            </p>
            <p className="text-[10px] text-gray-500">total em aberto</p>
          </div>
          {aberto
            ? <ChevronUp className="w-4 h-4 text-gray-500" />
            : <ChevronDown className="w-4 h-4 text-gray-500" />
          }
        </div>
      </button>

      {/* Dívidas individuais */}
      {aberto && (
        <div className="mt-4 space-y-3 border-t border-surface-500 pt-4">
          {grupo.dividas.map(c => (
            <CrediarioCard
              key={c.id}
              c={c}
              compact
              onPagamento={onPagamento}
              onEditar={onEditar}
              onDeletar={onDeletar}
              onCobrancaPix={onCobrancaPix}
              onAvisar={onAvisar}
            />
          ))}
        </div>
      )}
    </div>
  )
}

// ── Página principal ──────────────────────────────────────────────────────────

export default function CrediarioPage() {
  const [crediarios, setCrediarios]   = useState<CrediariosDto[]>([])
  const [clienteGroups, setClienteGroups] = useState<CrediariosClienteDto[]>([])
  const [filter, setFilter]           = useState<FilterStatus>('Aberto')
  const [credSearch, setCredSearch]   = useState('')
  const [loading, setLoading]         = useState(true)
  const [modalCrediario, setModalCrediario]   = useState<CrediariosDto | null>(null)
  const [editarCrediario, setEditarCrediario] = useState<CrediariosDto | null>(null)
  const [pixCrediario, setPixCrediario]       = useState<CrediariosDto | null>(null)
  const [showNovaDivida, setShowNovaDivida] = useState(false)
  const [avisarCrediario, setAvisarCrediario] = useState<CrediariosDto | null>(null)

  async function handleDeletar(crediario: CrediariosDto) {
    if (!window.confirm(`Excluir o crediário de ${crediario.userName}?\nEsta ação não pode ser desfeita.`)) return
    try {
      await crediarioApi.deletar(crediario.id)
      toast.success('Crediário excluído!')
      fetchCrediarios()
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
      toast.error(msg || 'Erro ao excluir crediário')
    }
  }

  const fetchCrediarios = useCallback(async () => {
    setLoading(true)
    try {
      if (filter === 'Aberto') {
        const { data } = await crediarioApi.porCliente()
        setClienteGroups(data)
        setCrediarios([])
      } else {
        const { data } = await crediarioApi.list(filter === 'todos' ? undefined : filter)
        setCrediarios(data)
        setClienteGroups([])
      }
    } catch {
      toast.error('Erro ao carregar crediários')
    } finally {
      setLoading(false)
    }
  }, [filter])

  useEffect(() => { fetchCrediarios() }, [fetchCrediarios])

  // KPIs: para 'Aberto' usa grupos, para outros usa lista flat
  const totaisAbertos = clienteGroups.reduce((acc, g) => {
    acc.saldo     += g.saldoTotal
    acc.dividas   += g.totalDividas
    acc.vencidos  += g.dividas.filter(d => d.vencido).length
    return acc
  }, { saldo: 0, dividas: 0, vencidos: 0 })

  const totais = filter === 'Aberto' ? {
    abertos:     totaisAbertos.dividas,
    vencidos:    totaisAbertos.vencidos,
    pagos:       0,
    valorAberto: totaisAbertos.saldo,
  } : {
    abertos:     crediarios.filter(c => c.status !== 'Pago').length,
    vencidos:    crediarios.filter(c => c.vencido).length,
    pagos:       crediarios.filter(c => c.status === 'Pago').length,
    valorAberto: crediarios
      .filter(c => c.status !== 'Pago')
      .reduce((s, c) => s + c.saldoRestanteEmReais, 0),
  }

  const credSearchLower = credSearch.toLowerCase()
  const filteredGroups = credSearchLower
    ? clienteGroups.filter(g => g.userName.toLowerCase().includes(credSearchLower))
    : clienteGroups
  const filteredCrediarios = credSearchLower
    ? crediarios.filter(c => c.userName.toLowerCase().includes(credSearchLower))
    : crediarios

  return (
    <div className="p-4 sm:p-6 space-y-4 sm:space-y-6">
      {/* Modais */}
      {showNovaDivida && (
        <NovaDividaModal
          onClose={() => setShowNovaDivida(false)}
          onSuccess={fetchCrediarios}
        />
      )}
      {modalCrediario && (
        <PagamentoModal
          crediario={modalCrediario}
          onClose={() => setModalCrediario(null)}
          onSuccess={fetchCrediarios}
        />
      )}
      {editarCrediario && (
        <EditarCrediarioModal
          crediario={editarCrediario}
          onClose={() => setEditarCrediario(null)}
          onSuccess={fetchCrediarios}
        />
      )}
      {avisarCrediario && (
        <AvisarModal
          crediario={avisarCrediario}
          onClose={() => setAvisarCrediario(null)}
          onSuccess={fetchCrediarios}
        />
      )}
      {pixCrediario && (
        <CobrancaPixModal
          clienteNome={pixCrediario.userName}
          gerar={() => crediarioApi.gerarPix(pixCrediario.id)}
          verificar={txid => crediarioApi.statusPix(pixCrediario.id, txid)}
          onClose={() => setPixCrediario(null)}
          onSuccess={fetchCrediarios}
        />
      )}

      <PageHeader
        title="Crediário"
        subtitle="Clientes com pagamento em aberto — suporta pagamentos parciais"
        actions={
          <div className="flex flex-wrap gap-2">
            <AvisosAutomaticosButton />
            <button onClick={() => setShowNovaDivida(true)} className="btn-primary shrink-0">
              <Plus className="w-4 h-4" /> Nova Dívida
            </button>
          </div>
        }
      />

      {/* KPIs */}
      <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
        {[
          { label: 'Em Aberto',      value: totais.abertos,              icon: CreditCard,     color: 'text-amber-400',    bg: 'bg-amber-500/10'  },
          { label: 'Vencidos',       value: totais.vencidos,             icon: AlertTriangle,  color: 'text-red-400',      bg: 'bg-red-500/10'    },
          { label: 'Saldo Restante', value: fmt(totais.valorAberto),     icon: DollarSign,     color: 'text-accent-gold',  bg: 'bg-amber-500/10'  },
          { label: 'Quitados',       value: totais.pagos,                icon: CheckCircle,    color: 'text-accent-green', bg: 'bg-accent-green/10'},
        ].map(m => (
          <div key={m.label} className="card flex items-center gap-2 sm:gap-3 py-3 px-3 sm:px-5 min-w-0">
            <div className={clsx('w-9 h-9 sm:w-10 sm:h-10 rounded-xl flex items-center justify-center shrink-0', m.bg)}>
              <m.icon className={clsx('w-5 h-5', m.color)} />
            </div>
            <div className="min-w-0">
              <p className="text-base sm:text-lg font-bold text-white whitespace-nowrap">{m.value}</p>
              <p className="text-xs text-gray-400">{m.label}</p>
            </div>
          </div>
        ))}
      </div>

      {/* Filtro + Busca */}
      <div className="flex flex-col sm:flex-row sm:items-center gap-3">
        <div className="flex items-center gap-2 shrink-0">
          <Filter className="w-4 h-4 text-gray-500" />
          <div className="flex gap-1 bg-surface-800 p-1 rounded-lg">
            {(['Aberto', 'Pago', 'todos'] as FilterStatus[]).map(f => (
              <button
                key={f}
                onClick={() => setFilter(f)}
                className={clsx(
                  'px-4 py-1.5 rounded-md text-sm font-medium transition-all capitalize',
                  filter === f
                    ? 'bg-brand-600 text-white'
                    : 'text-gray-400 hover:text-gray-200'
                )}
              >
                {f === 'todos' ? 'Todos' : f === 'Aberto' ? 'Em Aberto' : 'Quitados'}
              </button>
            ))}
          </div>
        </div>
        <div className="relative flex-1">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-gray-500" />
          <input
            className="input pl-9 w-full"
            placeholder="Buscar por cliente..."
            value={credSearch}
            onChange={e => setCredSearch(e.target.value)}
          />
        </div>
      </div>

      {/* Lista */}
      {loading ? (
        <div className="flex items-center justify-center py-24">
          <div className="w-8 h-8 border-2 border-brand-500 border-t-transparent rounded-full animate-spin" />
        </div>
      ) : filter === 'Aberto' ? (
        filteredGroups.length === 0 ? (
          <div className="flex flex-col items-center justify-center py-24 text-center">
            <div className="w-16 h-16 bg-surface-700 rounded-2xl flex items-center justify-center mb-4">
              <CreditCard className="w-8 h-8 text-gray-400" />
            </div>
            <p className="text-gray-400 font-medium">
              {credSearch ? 'Nenhum cliente encontrado para essa busca' : 'Nenhuma dívida em aberto'}
            </p>
          </div>
        ) : (
          <div className="space-y-3">
            {filteredGroups.map(g => (
              <ClienteCrediarioCard
                key={g.userId}
                grupo={g}
                onPagamento={setModalCrediario}
                onEditar={setEditarCrediario}
                onDeletar={handleDeletar}
                onCobrancaPix={setPixCrediario}
                onAvisar={setAvisarCrediario}
              />
            ))}
          </div>
        )
      ) : filteredCrediarios.length === 0 ? (
        <div className="flex flex-col items-center justify-center py-24 text-center">
          <div className="w-16 h-16 bg-surface-700 rounded-2xl flex items-center justify-center mb-4">
            <CreditCard className="w-8 h-8 text-gray-400" />
          </div>
          <p className="text-gray-400 font-medium">
            {credSearch ? 'Nenhum cliente encontrado para essa busca' : 'Nenhum crediário encontrado'}
          </p>
        </div>
      ) : (
        <div className="space-y-3">
          {filteredCrediarios.map(c => (
            <CrediarioCard
              key={c.id}
              c={c}
              onPagamento={setModalCrediario}
              onEditar={setEditarCrediario}
              onDeletar={handleDeletar}
              onCobrancaPix={setPixCrediario}
              onAvisar={setAvisarCrediario}
            />
          ))}
        </div>
      )}
    </div>
  )
}

function StatusBadge({ status, vencido }: { status: string; vencido: boolean }) {
  if (status === 'Pago') return <Badge tone="success">Quitado</Badge>
  if (vencido) return <Badge tone="danger">Vencido</Badge>
  return <Badge tone="warning">Em Aberto</Badge>
}
