'use client'
import { useEffect, useState } from 'react'
import { usePreferences } from '@/hooks/usePreferences'
import { BrainCircuit, Bell, Tag, Check, Loader2, Accessibility, LayoutDashboard, RotateCcw, Timer } from 'lucide-react'
import { PageHeader } from '@/components/ui/PageHeader'
import { Switch } from '@/components/ui/Switch'
import clsx from 'clsx'
import toast, { Toaster } from 'react-hot-toast'
import { UserPreferences, DashboardPanels, DEFAULT_DASHBOARD_PANELS } from '@/lib/api'
import { getRole } from '@/lib/auth'
import { TravaLocalComanda, IconeComandaPelaConta } from '@/components/admin/TravaLocalComanda'

const CORNERS = [
  { value: 'bottom-right', label: 'Inferior direito' },
  { value: 'bottom-left',  label: 'Inferior esquerdo' },
  { value: 'top-right',    label: 'Superior direito' },
  { value: 'top-left',     label: 'Superior esquerdo' },
] as const

const DISCOUNTS = [0, 5, 10, 15, 20] as const

function Section({ title, icon, children }: { title: string; icon: React.ReactNode; children: React.ReactNode }) {
  return (
    <div className="card space-y-4">
      <h2 className="font-bold text-white flex items-center gap-2">
        {icon}{title}
      </h2>
      {children}
    </div>
  )
}

function Row({ label, desc, children }: { label: string; desc?: string; children: React.ReactNode }) {
  return (
    // flex-wrap: quando o controle é largo (fileira de descontos, posições) ele desce pra linha de
    // baixo no celular, em vez de espremer o texto numa coluna de 3 letras
    <div className="flex flex-wrap items-center justify-between gap-x-4 gap-y-2">
      <div className="min-w-0 flex-1 basis-40">
        <p className="text-sm font-medium text-white">{label}</p>
        {desc && <p className="text-xs text-gray-500 mt-0.5">{desc}</p>}
      </div>
      <div className="shrink-0">{children}</div>
    </div>
  )
}

function Toggle({ value, onChange, label }: { value: boolean; onChange: (v: boolean) => void; label: string }) {
  return <Switch ligado={value} onChange={onChange} label={label} cor="marca" />
}

export default function ConfiguracoesPage() {
  const { prefs, loading, saving, update } = usePreferences()
  const [browserPermission, setBrowserPermission] = useState<NotificationPermission | 'unsupported'>('default')
  // A trava da comanda pela conta vale pra loja toda: só o dono vê (a API também só deixa o dono)
  const [ehDono, setEhDono] = useState(false)
  useEffect(() => { setEhDono(getRole() === 'Admin') }, [])

  useEffect(() => {
    setBrowserPermission('Notification' in window ? Notification.permission : 'unsupported')
  }, [])

  function set<K extends keyof UserPreferences>(section: K, patch: Partial<UserPreferences[K]>) {
    update({ ...prefs, [section]: { ...prefs[section], ...patch } })
    toast.success('Salvo!', { duration: 1500 })
  }

  async function setBrowserNotifications(enabled: boolean) {
    if (!enabled) {
      set('notifications', { browserEnabled: false })
      return
    }
    if (!('Notification' in window)) {
      toast.error('Este navegador não oferece notificações.')
      return
    }
    const permission = await Notification.requestPermission()
    setBrowserPermission(permission)
    if (permission !== 'granted') {
      toast.error('Autorize as notificações nas configurações do navegador.')
      return
    }
    set('notifications', { browserEnabled: true })
  }

  if (loading) {
    return (
      <div className="flex items-center justify-center py-24">
        <Loader2 className="w-6 h-6 animate-spin text-brand-400" />
      </div>
    )
  }

  return (
    <div className="p-4 sm:p-6 space-y-4 sm:space-y-5">
      <Toaster position="top-center" />

      <PageHeader
        title="Configurações"
        subtitle="Preferências salvas por perfil de usuário"
        actions={saving && <Loader2 className="w-4 h-4 animate-spin text-gray-400" />}
      />

      {/* ── Botão IA ── */}
      <Section title="Assistente IA" icon={<BrainCircuit className="w-5 h-5 text-violet-400" />}>
        <Row label="Ativar chat IA" desc="Exibe o botão flutuante do assistente">
          <Toggle label="Ativar chat IA" value={prefs.aiButton.enabled} onChange={v => set('aiButton', { enabled: v })} />
        </Row>

        {prefs.aiButton.enabled && (
          <>
            <Row label="Botão arrastável" desc="Arraste o botão para qualquer lugar da tela">
              <Toggle label="Botão arrastável" value={prefs.aiButton.mode === 'draggable'} onChange={v => set('aiButton', { mode: v ? 'draggable' : 'fixed' })} />
            </Row>

            {prefs.aiButton.mode === 'fixed' && (
              <div>
                <p className="text-xs text-gray-400 mb-2">Posição fixa</p>
                <div className="grid grid-cols-2 gap-2">
                  {CORNERS.map(c => (
                    <button
                      key={c.value}
                      onClick={() => set('aiButton', { corner: c.value })}
                      className={clsx(
                        'flex items-center gap-2 px-3 py-2 rounded-lg text-sm border transition-all',
                        prefs.aiButton.corner === c.value
                          ? 'bg-violet-600/20 border-violet-500/60 text-violet-300'
                          : 'bg-surface-700 border-surface-500 text-gray-400'
                      )}
                    >
                      {prefs.aiButton.corner === c.value && <Check className="w-3.5 h-3.5" />}
                      {c.label}
                    </button>
                  ))}
                </div>
              </div>
            )}
          </>
        )}
      </Section>

      {/* ── VLibras ── */}
      <Section title="VLibras (Acessibilidade)" icon={<Accessibility className="w-5 h-5 text-blue-400" />}>
        <Row label="Ativar VLibras" desc="Exibe o botão de tradução em Libras">
          <Toggle label="Ativar VLibras" value={prefs.vlibras.enabled} onChange={v => set('vlibras', { enabled: v })} />
        </Row>

        {prefs.vlibras.enabled && (
          <div>
            <p className="text-xs text-gray-400 mb-2">Posição na tela</p>
            <div className="grid grid-cols-2 gap-2">
              {CORNERS.map(c => (
                <button
                  key={c.value}
                  onClick={() => set('vlibras', { corner: c.value })}
                  className={clsx(
                    'flex items-center gap-2 px-3 py-2 rounded-lg text-sm border transition-all',
                    prefs.vlibras.corner === c.value
                      ? 'bg-blue-600/20 border-blue-500/60 text-blue-300'
                      : 'bg-surface-700 border-surface-500 text-gray-400'
                  )}
                >
                  {prefs.vlibras.corner === c.value && <Check className="w-3.5 h-3.5" />}
                  {c.label}
                </button>
              ))}
            </div>
          </div>
        )}
      </Section>

      {/* ── Timer de torneio ── */}
      <Section title="Timer de Torneio" icon={<Timer className="w-5 h-5 text-emerald-400" />}>
        <Row label="Widget lateral" desc="Deixa o timer preso na lateral em qualquer tela do sistema">
          <Toggle label="Widget lateral" value={prefs.timer.enabled} onChange={v => set('timer', { enabled: v })} />
        </Row>

        {prefs.timer.enabled && (
          <div>
            <p className="text-xs text-gray-400 mb-2">Posição na tela</p>
            <div className="grid grid-cols-2 gap-2">
              {CORNERS.map(c => (
                <button
                  key={c.value}
                  onClick={() => set('timer', { corner: c.value })}
                  className={clsx(
                    'flex items-center gap-2 px-3 py-2 rounded-lg text-sm border transition-all',
                    prefs.timer.corner === c.value
                      ? 'bg-emerald-600/20 border-emerald-500/60 text-emerald-300'
                      : 'bg-surface-700 border-surface-500 text-gray-400'
                  )}
                >
                  {prefs.timer.corner === c.value && <Check className="w-3.5 h-3.5" />}
                  {c.label}
                </button>
              ))}
            </div>
          </div>
        )}
      </Section>

      {/* ── Notificações ── */}
      <Section title="Notificações" icon={<Bell className="w-5 h-5 text-amber-400" />}>
        <Row label="Sons" desc="Toca um som ao receber notificações">
          <Toggle label="Sons" value={prefs.notifications.soundEnabled} onChange={v => set('notifications', { soundEnabled: v })} />
        </Row>
        <Row label="Notificações do navegador" desc="Permite notificações push mesmo com a aba em segundo plano">
          <Toggle label="Notificações do navegador"
            value={prefs.notifications.browserEnabled && browserPermission === 'granted'}
            onChange={setBrowserNotifications}
          />
        </Row>
      </Section>

      {/* ── Comanda pela conta (loja toda, só o dono) ── */}
      {ehDono && (
        <Section title="Comanda pela conta" icon={IconeComandaPelaConta}>
          <TravaLocalComanda />
        </Section>
      )}

      {/* ── PDV ── */}
      <Section title="Frente de Caixa" icon={<Tag className="w-5 h-5 text-accent-green" />}>
        <Row label="Desconto padrão" desc="Pré-seleciona este desconto ao abrir uma nova venda">
          <div className="flex gap-1 items-center">
            {DISCOUNTS.map(d => (
              <button
                key={d}
                onClick={() => set('pdv', { defaultDiscount: d })}
                className={clsx(
                  'w-10 h-8 rounded text-xs font-bold border transition-all',
                  prefs.pdv.defaultDiscount === d
                    ? 'bg-accent-green/20 border-accent-green/60 text-accent-green'
                    : 'bg-surface-700 border-surface-500 text-gray-400'
                )}
              >
                {d === 0 ? '—' : `${d}%`}
              </button>
            ))}
            {/* Qualquer outro percentual, digitado */}
            <div className="relative w-16">
              <input
                type="text"
                inputMode="numeric"
                placeholder="outro"
                value={DISCOUNTS.includes(prefs.pdv.defaultDiscount as typeof DISCOUNTS[number]) ? '' : String(prefs.pdv.defaultDiscount)}
                onChange={e => {
                  const n = parseInt(e.target.value.replace(/\D/g, ''), 10)
                  set('pdv', { defaultDiscount: Number.isNaN(n) ? 0 : Math.min(100, Math.max(0, n)) })
                }}
                className={clsx(
                  'w-full h-8 pl-2 pr-5 rounded text-xs font-bold border text-center transition-all',
                  DISCOUNTS.includes(prefs.pdv.defaultDiscount as typeof DISCOUNTS[number])
                    ? 'bg-surface-700 border-surface-500 text-white'
                    : 'bg-accent-green/20 border-accent-green/60 text-accent-green'
                )}
              />
              <span className="absolute right-1.5 top-1/2 -translate-y-1/2 text-[10px] text-gray-500 pointer-events-none">%</span>
            </div>
          </div>
        </Row>
      </Section>

      {/* ── Dashboard ── */}
      <Section title="Dashboard" icon={<LayoutDashboard className="w-5 h-5 text-brand-400" />}>

        {/* Atualização automática */}
        <Row label="Atualização automática" desc="Intervalo para buscar novos dados das comandas">
          <div className="flex gap-1">
            {([15, 30, 60, 0] as const).map(v => (
              <button
                key={v}
                onClick={() => set('dashboard', { refreshInterval: v })}
                className={clsx(
                  'px-3 h-8 rounded text-xs font-bold border transition-all',
                  prefs.dashboard.refreshInterval === v
                    ? 'bg-brand-600/20 border-brand-500/60 text-brand-300'
                    : 'bg-surface-700 border-surface-500 text-gray-400'
                )}
              >
                {v === 0 ? 'Manual' : v === 60 ? '1min' : `${v}s`}
              </button>
            ))}
          </div>
        </Row>

        {/* Cores do gráfico */}
        <div>
          <p className="text-sm font-medium text-white mb-1">Cores do gráfico de receita</p>
          <p className="text-xs text-gray-500 mb-2">Esquema de cores das barras dos últimos 7 dias</p>
          <div className="grid grid-cols-3 gap-2">
            {([
              { value: 'default', label: 'Padrão',   colors: ['bg-accent-gold','bg-accent-green','bg-brand-600','bg-red-400'] },
              { value: 'blue',    label: 'Azul',      colors: ['bg-cyan-300','bg-brand-400','bg-brand-600','bg-blue-900'] },
              { value: 'neon',    label: 'Neon',      colors: ['bg-violet-400','bg-emerald-400','bg-fuchsia-500','bg-orange-500'] },
            ] as const).map(s => (
              <button
                key={s.value}
                onClick={() => set('dashboard', { chartScheme: s.value })}
                className={clsx(
                  'flex flex-col items-center gap-2 p-3 rounded-xl border transition-all',
                  prefs.dashboard.chartScheme === s.value
                    ? 'bg-brand-600/20 border-brand-500/50'
                    : 'bg-surface-700 border-surface-500 hover:border-surface-400'
                )}
              >
                <div className="flex gap-1 items-end h-6">
                  {s.colors.map((c, i) => (
                    <div key={i} className={clsx('w-3 rounded-t', c)} style={{ height: `${[24,16,20,10][i]}px` }} />
                  ))}
                </div>
                <span className="text-xs text-gray-400">{s.label}</span>
                {prefs.dashboard.chartScheme === s.value && <Check className="w-3 h-3 text-brand-400" />}
              </button>
            ))}
          </div>
        </div>

        {/* Painéis visíveis */}
        <div>
          <p className="text-sm font-medium text-white mb-1">Painéis visíveis</p>
          <p className="text-xs text-gray-500 mb-3">Oculta permanentemente painéis que você não usa</p>
          <div className="space-y-2">
            {([
              { key: 'finHoje',       label: 'Detalhe financeiro hoje' },
              { key: 'grafico',       label: 'Gráfico de receita (7 dias)' },
              { key: 'previsao',      label: 'Previsão financeira do mês' },
              { key: 'patrimonio',    label: 'Patrimônio em estoque' },
              { key: 'clientes',      label: 'Top Clientes' },
              { key: 'produtos',      label: 'Top Produtos (7 dias)' },
              { key: 'lgpd',          label: 'LGPD' },
              { key: 'preInscricoes', label: 'Pré-inscrições campeonatos' },
              { key: 'preVenda',      label: 'Lista de espera pré-venda' },
            ] as { key: keyof DashboardPanels; label: string }[]).map(({ key, label }) => (
              <Row key={key} label={label}>
                <Toggle label={label}
                  value={prefs.dashboard.panels[key]}
                  onChange={v => set('dashboard', { panels: { ...prefs.dashboard.panels, [key]: v } })}
                />
              </Row>
            ))}
          </div>
        </div>

        {/* Reset layout */}
        <div className="pt-2 border-t border-surface-500">
          <Row label="Resetar layout" desc="Reabre todos os painéis colapsados (preferência local)">
            <button
              onClick={() => {
                const keys = ['grafico','previsao','patrimonio','clientes','produtos','lgpd','preinscricoes','finHoje']
                keys.forEach(k => localStorage.removeItem(`dash_panel_${k}`))
                toast.success('Layout resetado!', { duration: 2000 })
              }}
              className="flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium border border-surface-500 text-gray-400 hover:border-surface-400 hover:text-gray-200 transition-all"
            >
              <RotateCcw className="w-3.5 h-3.5" /> Resetar
            </button>
          </Row>
        </div>

      </Section>
    </div>
  )
}
