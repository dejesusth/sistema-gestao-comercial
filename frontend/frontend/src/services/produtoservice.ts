
import api from './api'
import type { Produto } from '../types/Produto'

export const produtoService = {
  listar: async (): Promise<Produto[]> => {
    const { data } = await api.get('/produto')
    return data
  },

  buscarPorId: async (id: number): Promise<Produto> => {
    const { data } = await api.get(`/produto/${id}`)
    return data
  },

  criar: async (body: Omit<Produto, 'id'>): Promise<Produto> => {
    const { data } = await api.post('/produto', body)
    return data
  },

  atualizar: async (
    id: number,
    body: Partial<Omit<Produto, 'id'>>
  ): Promise<void> => {
    await api.put(`/produto/${id}`, body)
  },

  deletar: async (id: number): Promise<void> => {
    await api.delete(`/produto/${id}`)
  },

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

  removerFoto: async (id: number): Promise<void> => {
    await api.delete(`/produto/${id}/foto`)
  },

  // Gerar descrição utilizando o Google Gemini
  gerarDescricao: async (nomeProduto: string): Promise<string> => {
    const { data } = await api.post('/ia/gerar-descricao', {
      nomeProduto
    })

    return data.descricao
  }
}
