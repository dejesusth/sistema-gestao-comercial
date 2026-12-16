import { useEffect, useState } from 'react'
import type { Produto } from '../types/Produto'
import { produtoService } from '../services/produtoservice.ts'
import ProdutoForm from '../components/produtoform.tsx'
import ProdutoList from '../components/produtolist.tsx'
import { mostrarToast } from '../services/toastService.ts'
import { ConfirmModal } from '../components/ConfirmModal'

function ProdutosPage() {
  const [produtos, setProdutos] = useState<Produto[]>([])
  const [loading, setLoading] = useState(false)
  const [erro, setErro] = useState<string | null>(null)
  const [produtoParaExcluir, setProdutoParaExcluir] = useState<Produto | null>(null)

  // Busca a lista atualizada de produtos no servidor
  const carregarProdutos = async () => {
    try {
      setLoading(true)
      setProdutos(await produtoService.listar())
    } catch {
      const mensagemErro = 'Erro ao carregar produtos.'
      setErro(mensagemErro)
      mostrarToast(mensagemErro, 'erro')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    carregarProdutos()
  }, [])

  // Recarrega a lista e exibe aviso quando um novo produto é cadastrado
  const handleProdutoCriado = () => {
    carregarProdutos()
    mostrarToast('Produto cadastrado com sucesso!', 'sucesso')
  }

  // Exclui o produto selecionado após confirmação no modal
  const handleConfirmarExclusao = async () => {
    if (!produtoParaExcluir) return

    try {
      await produtoService.deletar(produtoParaExcluir.id)
      mostrarToast('Produto excluído com sucesso!', 'sucesso')
      carregarProdutos()
    } catch {
      mostrarToast('Erro ao tentar excluir o produto.', 'erro')
    } finally {
      setProdutoParaExcluir(null)
    }
  }

  return (
    <div className="page-container">
      {/* Cabeçalho da página */}
      <div className="page-header">
        <h1 className="page-title">Gestão de Produtos</h1>
      </div>

      {/* Formulário para cadastrar novos produtos */}
      <ProdutoForm onProdutoCriado={handleProdutoCriado} />

      {/* Mensagem de erro caso falhe ao carregar */}
      {erro && <div className="dashboard-error">{erro}</div>}

      {/* Lista de produtos cadastrados */}
      <ProdutoList
        produtos={produtos}
        loading={loading}
        onExcluir={(produto) => setProdutoParaExcluir(produto)}
      />

      {/* Janela de confirmação antes de excluir um produto */}
      <ConfirmModal
        isOpen={produtoParaExcluir !== null}
        title="Excluir Produto"
        message={`Tem certeza que deseja excluir o produto "${produtoParaExcluir?.nome || ''}"? Esta ação não poderá ser desfeita.`}
        confirmText="Sim, Excluir"
        cancelText="Cancelar"
        variant="danger"
        onConfirm={handleConfirmarExclusao}
        onClose={() => setProdutoParaExcluir(null)}
      />
    </div>
  )
}

export default ProdutosPage