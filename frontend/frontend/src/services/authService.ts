import api from './api'
import type {
  LoginRequest,
  LoginResponse,
  Etapa2FAResponse,
  Verificar2FARequest
} from '../types/Auth'

// Reúne as chamadas da API para o processo de login em duas etapas (2FA)
export const authService = {
  // Etapa 1: envia e-mail e senha para validar os dados e solicitar o código por e-mail
  login: async (req: LoginRequest): Promise<Etapa2FAResponse> => {
    const { data } = await api.post<Etapa2FAResponse>('/auth/login', req)
    return data
  },

  // Etapa 2: envia o código de 6 dígitos digitado pelo usuário para liberar o token de acesso
  verificar2FA: async (req: Verificar2FARequest): Promise<LoginResponse> => {
    const { data } = await api.post<LoginResponse>('/auth/verificar-2fa', req)
    return data
  }
}