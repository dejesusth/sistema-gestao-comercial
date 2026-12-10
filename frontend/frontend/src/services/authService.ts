import api from './api'
import type {
  LoginRequest,
  LoginResponse,
  Etapa2FAResponse,
  Verificar2FARequest
} from '../types/Auth'

export const authService = {
  login: async (req: LoginRequest): Promise<Etapa2FAResponse> => {
    const { data } = await api.post<Etapa2FAResponse>('/auth/login', req)
    return data
  },

  verificar2FA: async (req: Verificar2FARequest): Promise<LoginResponse> => {
    const { data } = await api.post<LoginResponse>('/auth/verificar-2fa', req)
    return data
  }
}