import api from './api'
import type { Produto } from '../types/Produto'

// Reúne todas as chamadas da API ligadas ao cadastro e gerenciamento de produtos
export const produtoService = {
  // Lista todos os produtos cadastrados
  listar: async (): Promise<Produto[]> => {
    const { data } = await api.get('/produto')
    return data
  },

  // Busca os dados de um produto específico pelo ID
  buscarPorId: async (id: number): Promise<Produto> => {
    const { data } = await api.get(`/produto/${id}`)
    return data
  },

  // Cadastra um novo produto no sistema
  criar: async (body: Omit<Produto, 'id'>): Promise<Produto> => {
    const { data } = await api.post('/produto', body)
    return data
  },

  // Atualiza os dados de um produto existente
  atualizar: async (
    id: number,
    body: Partial<Omit<Produto, 'id'>>
  ): Promise<void> => {
    await api.put(`/produto/${id}`, body)
  },

  // Exclui um produto pelo ID
  deletar: async (id: number): Promise<void> => {
    await api.delete(`/produto/${id}`)
  },

  // Envia a imagem do produto para o servidor e retorna a foto salva
  uploadFoto: async (id: number, arquivo: File): Promise<string> => {
    const formData = new FormData()
    formData.append('arquivo', arquivo)

    const { data } = await api.post(
      `/produto/${id}/foto`,
      formData,
      { headers: { 'Content-Type': 'multipart/form-data' } }
    )

    return data.fotoBase64
  },

  // Remove a foto atual do produto
  removerFoto: async (id: number): Promise<void> => {
    await api.delete(`/produto/${id}/foto`)
  },

  // Envia o nome do produto para a API e retorna a descrição gerada pela IA (Gemini)
  gerarDescricao: async (nomeProduto: string): Promise<string> => {
    const { data } = await api.post('/ia/gerar-descricao', {
      nomeProduto
    })

    return data.descricao
  }
}