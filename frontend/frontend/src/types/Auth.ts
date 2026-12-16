export interface LoginRequest {
  email: string
  senha: string
}

export interface LoginResponse {
  token: string
  nome: string
  email: string
}

export interface Etapa2FAResponse {
  requer2FA: boolean
  email: string
  message: string
}

export interface Verificar2FARequest {
  email: string
  codigo: string
}

export type AuthUser = LoginResponse
