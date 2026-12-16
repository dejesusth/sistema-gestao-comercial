import { useCallback, useEffect, useRef, useState } from 'react'
import { dashboardService } from '../services/DashboardService'
import { criarConexaoVendas } from '../services/SignalRService'
import { mostrarToast } from '../services/toastService.ts'

import type {
  DashboardResumo,
  VendasPorDia,
  TopProduto,
  UltimaVenda,
  ProdutoEstoqueBaixo
} from '../types/Dashboard'

import { formatarMoeda } from '../utils/Formatadores'
import CardResumo from '../components/Dashboard/CardResumo'
import GraficoVendas from '../components/Dashboard/GraficoVendas'
import TopProdutos from '../components/Dashboard/TopProdutos.tsx'
import UltimasVendas from '../components/Dashboard/UltimasVendas.tsx'
import EstoqueBaixo from '../components/Dashboard/EstoqueBaixo.tsx'

function DashboardPage() {
  const [dias, setDias] = useState(30)
  const [resumo, setResumo] = useState<DashboardResumo | null>(null)
  const [vendasDia, setVendasDia] = useState<VendasPorDia[]>([])
  const [top, setTop] = useState<TopProduto[]>([])
  const [ultimas, setUltimas] = useState<UltimaVenda[]>([])
  const [estoque, setEstoque] = useState<ProdutoEstoqueBaixo[]>([])
  const [loading, setLoading] = useState(false)
  const [erro, setErro] = useState<string | null>(null)

  // Busca todos os dados do dashboard ao mesmo tempo conforme o período escolhido
  const carregarDados = useCallback(async () => {
    try {
      setLoading(true)
      setErro(null)

      const [r, v, t, u, e] = await Promise.all([
        dashboardService.resumo(dias),
        dashboardService.vendasPorDia(dias),
        dashboardService.topProdutos(dias, 5),
        dashboardService.ultimasVendas(5),
        dashboardService.estoqueBaixo(5)
      ])

      setResumo(r)
      setVendasDia(v)
      setTop(t)
      setUltimas(u)
      setEstoque(e)
    } catch {
      setErro('Erro ao carregar o dashboard.')
    } finally {
      setLoading(false)
    }
  }, [dias])

  useEffect(() => {
    carregarDados()
  }, [carregarDados])

  // Guarda a função atualizada para o SignalR usar o filtro de dias mais recente
  const carregarDadosRef = useRef(carregarDados)

  useEffect(() => {
    carregarDadosRef.current = carregarDados
  }, [carregarDados])

  // Escuta novas vendas em tempo real para atualizar a tela automaticamente e mostrar aviso
  useEffect(() => {
    const conexao = criarConexaoVendas()

    const atualizarDashboard = (dados?: { id?: number; mensagem?: string }) => {
      carregarDadosRef.current()
      mostrarToast(dados?.mensagem ?? 'Uma nova venda foi registrada!', 'sucesso')
    }

    conexao.on('NovaVenda', atualizarDashboard)

    const iniciarConexao = async () => {
      try {
        await conexao.start()
      } catch (error) {
        console.error('Erro ao conectar ao SignalR:', error)
      }
    }

    iniciarConexao()

    // Encerra a conexão ao sair da página
    return () => {
      conexao.off('NovaVenda', atualizarDashboard)
      conexao.stop()
    }
  }, [])

  const linha = (colunas: string) => ({
    display: 'grid',
    gridTemplateColumns: colunas,
    gap: 16,
    marginBottom: 16
  })

  return (
    <div style={{ opacity: loading ? 0.65 : 1, transition: 'opacity 0.2s ease' }}>
      {/* Cabeçalho com o título e o filtro de período */}
      <header
        style={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          gap: 16,
          marginBottom: 24,
          flexWrap: 'wrap'
        }}
      >
        <div>
          <h1
            style={{
              margin: 0,
              fontSize: '1.75rem',
              fontWeight: 700,
              color: 'var(--text-primary)',
              lineHeight: 1.2
            }}
          >
            Dashboard
          </h1>
          <p
            style={{
              margin: '4px 0 0',
              fontSize: '0.875rem',
              color: 'var(--text-secondary)'
            }}
          >
            Visão geral de vendas, faturamento e estoque
          </p>
        </div>

        <select
          aria-label="Período do dashboard"
          value={dias}
          onChange={e => setDias(Number(e.target.value))}
          style={{
            width: 'auto',
            minWidth: 185,
            padding: '10px 14px',
            borderRadius: 8,
            border: '1px solid var(--border-color)',
            backgroundColor: 'var(--bg-surface)',
            color: 'var(--text-primary)',
            fontSize: '0.9rem',
            fontWeight: 500,
            cursor: 'pointer'
          }}
        >
          <option value={7}>Últimos 7 dias</option>
          <option value={15}>Últimos 15 dias</option>
          <option value={30}>Últimos 30 dias</option>
        </select>
      </header>

      {erro && (
        <div
          style={{
            padding: '12px 16px',
            marginBottom: 16,
            borderRadius: 8,
            backgroundColor: 'rgba(239, 68, 68, 0.12)',
            border: '1px solid rgba(239, 68, 68, 0.3)',
            color: '#ef4444',
            fontSize: '0.9rem'
          }}
        >
          {erro}
        </div>
      )}

      {!resumo && loading && (
        <p style={{ color: 'var(--text-secondary)', marginBottom: 16 }}>
          Carregando dashboard...
        </p>
      )}

      {/* Cards com os totais principais */}
      {resumo && (
        <div style={linha('repeat(auto-fit, minmax(220px, 1fr))')}>
          <CardResumo
            icone="💰"
            titulo="Faturamento"
            destaque
            valor={formatarMoeda(resumo.faturamento)}
          />

          <CardResumo
            icone="🛒"
            titulo="Vendas"
            valor={String(resumo.totalVendas)}
          />

          <CardResumo
            icone="🎯"
            titulo="Ticket médio"
            valor={formatarMoeda(resumo.ticketMedio)}
          />

          <CardResumo
            icone="👤"
            titulo="Clientes ativos"
            valor={String(resumo.totalClientes)}
          />
        </div>
      )}

      {/* Gráfico de vendas e produtos mais vendidos */}
      <div style={linha('repeat(auto-fit, minmax(360px, 1fr))')}>
        <GraficoVendas dados={vendasDia} />
        <TopProdutos dados={top} />
      </div>

      {/* Últimas vendas e produtos com estoque baixo */}
      <div style={linha('repeat(auto-fit, minmax(360px, 1fr))')}>
        <UltimasVendas dados={ultimas} />
        <EstoqueBaixo dados={estoque} />
      </div>
    </div>
  )
}

export default DashboardPage