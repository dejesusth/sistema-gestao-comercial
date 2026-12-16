import { useState, useEffect, useRef } from 'react'
import { useParams } from 'react-router-dom'
import { produtoService } from '../services/produtoservice'
import FotoUpload from '../components/Produtos/FotoUpload'
import './produto.css'

interface Props {
  onProdutoCriado: () => void
}

function ProdutoForm({ onProdutoCriado }: Props) {
  // Verifica se há um ID na URL para saber se a tela está editando ou criando um produto
  const { id } = useParams()
  const modoEdicao = !!id

  const [nome, setNome] = useState('')
  const [descricao, setDescricao] = useState('')
  const [preco, setPreco] = useState('')
  const [estoque, setEstoque] = useState<number | string>(0)
  const [loading, setLoading] = useState(false)
  const [gerandoDescricao, setGerandoDescricao] = useState(false)
  const [erro, setErro] = useState<string | null>(null)

  const [fotoBase64Atual, setFotoBase64Atual] = useState<string | null>(null)

  // Estados da foto escolhida durante o cadastro
  const [arquivoFoto, setArquivoFoto] = useState<File | null>(null)
  const [previewFoto, setPreviewFoto] = useState<string | null>(null)
  const inputFotoRef = useRef<HTMLInputElement | null>(null)

  useEffect(() => {
    if (modoEdicao) {
      carregarProduto()
    }
  }, [id])

  // Preenche o formulário com os dados atuais do produto no modo edição
  async function carregarProduto() {
    if (!id) return

    try {
      const produto = await produtoService.buscarPorId(Number(id))

      if (produto) {
        setNome(produto.nome)
        setDescricao(produto.descricao ?? '')
        setPreco(produto.preco.toString())
        setEstoque(produto.estoque)
        setFotoBase64Atual(produto.fotoBase64 ?? null)
      }
    } catch {
      setErro('Erro ao carregar dados do produto.')
    }
  }

  // Guarda o arquivo escolhido e cria uma prévia da imagem na tela
  function handleSelecionarFoto(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0] ?? null
    setArquivoFoto(file)

    if (file) {
      setPreviewFoto(URL.createObjectURL(file))
    } else {
      setPreviewFoto(null)
    }
  }

  // Limpa a foto selecionada do formulário
  function limparFotoSelecionada() {
    setArquivoFoto(null)
    setPreviewFoto(null)
    if (inputFotoRef.current) {
      inputFotoRef.current.value = ''
    }
  }

  // Envia o nome do produto para a IA e preenche o campo de descrição automaticamente
  async function handleGerarDescricao() {
    if (!nome.trim()) {
      setErro('Digite o nome do produto primeiro.')
      return
    }

    try {
      setGerandoDescricao(true)
      setErro(null)

      const texto = await produtoService.gerarDescricao(nome)

      setDescricao(texto)
    } catch (error) {
      console.error(error)
      setErro('Não foi possível gerar a descrição. Tente novamente.')
    } finally {
      setGerandoDescricao(false)
    }
  }

  // Salva o produto (novo ou editado) e envia a foto se houver
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setErro(null)

    try {
      setLoading(true)

      const dados = {
        nome,
        descricao,
        preco: Number(preco),
        estoque: Number(estoque)
      }

      if (modoEdicao) {
        await produtoService.atualizar(Number(id), dados)
      } else {
        // Cria o produto primeiro para obter o ID gerado no banco
        const novoProduto = await produtoService.criar(dados)

        // Envia a foto vinculada ao ID do novo produto
        if (arquivoFoto && novoProduto?.id) {
          await produtoService.uploadFoto(novoProduto.id, arquivoFoto)
        }
      }

      if (!modoEdicao) {
        setNome('')
        setDescricao('')
        setPreco('')
        setEstoque(0)
        limparFotoSelecionada()
      }

      onProdutoCriado()
    } catch (error) {
      console.error(error)
      setErro(
        modoEdicao
          ? 'Erro ao atualizar produto.'
          : 'Erro ao cadastrar. Tente novamente.'
      )
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="produto-container">
      <h2 className="produto-titulo">
        {modoEdicao ? 'Editar Produto' : 'Cadastrar Produto'}
      </h2>

      {erro && (
        <p style={{ color: '#dc2626', marginBottom: '12px', fontWeight: 500 }}>
          {erro}
        </p>
      )}

      <form className="produto-form" onSubmit={handleSubmit}>
        <div className="form-group">
          <label htmlFor="nome">Nome</label>

          <input
            id="nome"
            className="form-input"
            type="text"
            placeholder="Ex: Teclado Mecânico"
            value={nome}
            onChange={e => {
              if (erro) setErro(null)
              setNome(e.target.value)
            }}
            disabled={loading || gerandoDescricao}
            required
            autoFocus
          />
        </div>

        {/* Campo de descrição com botão para gerar texto automático via Gemini */}
        <div className="form-group">
          <label htmlFor="descricao">Descrição do produto</label>

          <textarea
            id="descricao"
            className="form-input"
            placeholder="Digite uma descrição ou gere com inteligência artificial..."
            value={descricao}
            onChange={e => setDescricao(e.target.value)}
            disabled={loading || gerandoDescricao}
            rows={4}
          />

          <button
            type="button"
            onClick={handleGerarDescricao}
            disabled={loading || gerandoDescricao}
            style={{
              marginTop: '10px',
              padding: '10px 16px',
              borderRadius: '8px',
              border: 'none',
              background: '#7c3aed',
              color: '#fff',
              cursor: 'pointer',
              fontWeight: 600
            }}
          >
            {gerandoDescricao
              ? 'Gerando descrição...'
              : '✨ Gerar descrição com Gemini'}
          </button>
        </div>

        <div className="form-group">
          <label htmlFor="preco">Preço (R$)</label>

          <input
            id="preco"
            className="form-input"
            type="number"
            step="0.01"
            min="0.01"
            placeholder="0.00"
            value={preco}
            onChange={e => setPreco(e.target.value)}
            disabled={loading}
            required
          />
        </div>

        <div className="form-group">
          <label htmlFor="estoque">Estoque (Qtd)</label>

          <input
            id="estoque"
            className="form-input"
            type="number"
            min="0"
            placeholder="0"
            value={estoque}
            onChange={e => setEstoque(e.target.value)}
            disabled={loading}
            required
          />
        </div>

        {/* Seleção de foto apenas no cadastro inicial */}
        {!modoEdicao && (
          <div className="form-group">
            <label htmlFor="foto-cadastro">Foto do Produto (opcional)</label>

            <input
              ref={inputFotoRef}
              id="foto-cadastro"
              type="file"
              accept="image/png, image/jpeg, image/webp, image/gif"
              onChange={handleSelecionarFoto}
              disabled={loading}
              style={{ display: 'none' }}
            />

            <div style={{ display: 'flex', alignItems: 'center', gap: '12px', marginTop: '4px' }}>
              <button
                type="button"
                onClick={() => inputFotoRef.current?.click()}
                disabled={loading}
                style={{
                  padding: '10px 16px',
                  borderRadius: '8px',
                  border: '1px solid #3f3f46',
                  background: '#27272a',
                  color: '#fff',
                  cursor: 'pointer',
                  fontWeight: 500
                }}
              >
                📷 {arquivoFoto ? 'Trocar foto' : 'Escolher foto'}
              </button>

              {arquivoFoto && (
                <>
                  <span style={{ fontSize: '0.9rem', color: '#a1a1aa' }}>
                    {arquivoFoto.name}
                  </span>
                  <button
                    type="button"
                    onClick={limparFotoSelecionada}
                    style={{
                      background: 'transparent',
                      border: 'none',
                      color: '#ef4444',
                      cursor: 'pointer',
                      fontSize: '0.85rem'
                    }}
                  >
                    Remover
                  </button>
                </>
              )}
            </div>

            {previewFoto && (
              <div style={{ marginTop: '10px' }}>
                <img
                  src={previewFoto}
                  alt="Preview da foto selecionada"
                  style={{
                    width: '100px',
                    height: '100px',
                    objectFit: 'cover',
                    borderRadius: '8px',
                    border: '1px solid #3f3f46'
                  }}
                />
              </div>
            )}
          </div>
        )}

        <button
          type="submit"
          className="btn-cadastrar"
          disabled={loading || gerandoDescricao}
        >
          {loading
            ? 'Salvando...'
            : modoEdicao
              ? 'Salvar Dados'
              : 'Cadastrar'}
        </button>
      </form>

      {/* Área de troca/remoção de foto no modo edição */}
      {modoEdicao && (
        <div
          style={{
            marginTop: '20px',
            paddingTop: '16px',
            borderTop: '1px solid #27272a'
          }}
        >
          <FotoUpload
            produtoId={Number(id)}
            fotoBase64Atual={fotoBase64Atual}
            onAtualizar={carregarProduto}
          />
        </div>
      )}
    </div>
  )
}

export default ProdutoForm