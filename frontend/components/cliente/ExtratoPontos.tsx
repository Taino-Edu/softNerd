'use client'

import { useEffect, useState } from 'react'
import { userApi, type ExtratoDePontos } from '@/lib/api'
import { brl, dataHoraBR } from '@/lib/format'

const pts = (n: number) => n.toLocaleString('pt-BR') + ' pts'

type Movimento = ExtratoDePontos['movimentos'][number]

/** Uma operação que usou pontos de vários vencimentos grava uma linha por vencimento: aqui vira uma só. */
function porOperacao(movimentos: Movimento[]) {
  const operacoes: { tipo: string; origem: string; quando: string; quantidade: number; saldo: number; partes: Movimento[] }[] = []
  for (const m of movimentos) {
    const atual = operacoes[operacoes.length - 1]
    if (atual && atual.tipo === m.tipo && atual.origem === m.origem && atual.quando === m.quando) {
      atual.quantidade += m.quantidade
      atual.partes.push(m)
    } else operacoes.push({ ...m, partes: [m] })
  }
  return operacoes
}

export default function ExtratoPontos({ clienteId }: { clienteId?: string }) {
  const [dados, setDados] = useState<ExtratoDePontos>()
  const [antes, setAntes] = useState<number>()
  const [tentativa, setTentativa] = useState(0)
  const [erro, setErro] = useState(false)
  const [carregando, setCarregando] = useState(true)
  const [temMais, setTemMais] = useState(false)

  useEffect(() => {
    const controle = new AbortController()
    setCarregando(true)
    setErro(false)
    userApi.extratoPontos(clienteId, antes, controle.signal).then(({ data }) => {
      if (controle.signal.aborted) return
      setDados(atual => antes && atual
        ? { ...data, movimentos: [...atual.movimentos, ...data.movimentos] }
        : data)
      setTemMais(data.movimentos.length === 30 && data.movimentos[29].ordem > 1)
    }).catch(() => {
      if (!controle.signal.aborted) setErro(true)
    }).finally(() => {
      if (!controle.signal.aborted) setCarregando(false)
    })
    return () => controle.abort()
  }, [clienteId, antes, tentativa])

  const historico = dados?.movimentos ?? []
  const discreto = clienteId ? 'text-gray-400' : 'text-gray-500'
  return (
    <section className={clienteId
      ? 'rounded-xl bg-surface-800 p-4 text-white'
      : 'rounded-2xl border border-gray-100 bg-white p-5 text-gray-900 shadow-sm'}>
      <h3 className="text-sm font-bold">{clienteId ? 'Histórico de pontos' : 'Vencimentos e extrato'}</h3>
      {dados && <>
        {clienteId && <p className="my-2 text-lg font-bold tabular-nums">
          {pts(dados.saldo)} · {brl(dados.saldo / 100)}
        </p>}
        <p className={`mt-1 text-xs ${discreto}`}>
          {dados.mensal ? 'Os pontos de cada mês valem até o fim do dia 5 do segundo mês seguinte. Você usa primeiro os que vencem antes.' : 'Cada ganho renova o saldo por 30 dias.'}
          {' '}Horários de Brasília.
        </p>
        {dados.vencimentos.length > 0 && <ul className="mt-3 space-y-2 max-h-44 overflow-y-auto">
          {dados.vencimentos.map(l => <li key={l.venceEm} className="flex flex-wrap justify-between gap-x-2 text-xs tabular-nums">
            <span>Até {dataHoraBR(l.venceEm)}</span>
            <strong>{pts(l.restante)} · {brl(l.restante / 100)}</strong>
          </li>)}
        </ul>}
        <details className="mt-3 text-xs" open>
          <summary className="cursor-pointer py-1 font-bold">Movimentações</summary>
          {!historico.length && <p className={discreto}>Ainda não há movimentações.</p>}
          <ol>
            {porOperacao(historico).map(m => <li key={m.partes[0].ordem} className="py-2 border-t border-current/10">
              <div className="flex justify-between gap-2 font-bold">
                <span>{m.tipo}</span>
                <span className="tabular-nums">{m.quantidade === 0 ? 'Sem alteração' : (m.quantidade > 0 ? '+' : '') + pts(m.quantidade)}</span>
              </div>
              <div className={`flex flex-wrap justify-between gap-x-2 ${discreto}`}>
                <span>{dataHoraBR(m.quando)}</span><span>Saldo {pts(m.saldo)}</span>
              </div>
              <details className={`mt-1 break-words ${discreto}`}>
                <summary className="cursor-pointer">{m.origem.split(' ')[0]} · detalhes</summary>
                <p className="break-all">{m.origem}</p>
                <p>Saldo anterior {pts(m.saldo - m.quantidade)}</p>
                {m.partes.map(p => <p key={p.ordem}>
                  {m.partes.length > 1 && <>{pts(Math.abs(p.quantidade))} · </>}Validade {dataHoraBR(p.venceEm)}
                </p>)}
                {m.partes[0].responsavel && <p>Responsável {m.partes[0].responsavel}</p>}
                {m.partes[0].motivo && <p>{m.partes[0].motivo}</p>}
              </details>
            </li>)}
          </ol>
          {temMais && !carregando && !erro && <button type="button" className="py-2 underline"
            onClick={() => setAntes(historico[historico.length - 1].ordem)}>Carregar anteriores</button>}
        </details>
      </>}
      {carregando && <p role="status" className="mt-2 text-xs">Carregando extrato…</p>}
      {erro && <p role="alert" className="mt-2 text-xs">Não foi possível carregar o extrato.{' '}
        <button type="button" className="underline" onClick={() => setTentativa(t => t + 1)}>Tentar novamente</button>
      </p>}
    </section>
  )
}
