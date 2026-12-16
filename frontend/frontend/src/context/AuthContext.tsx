import { createContext, useContext, useState, type ReactNode } from 'react'
import type { AuthUser } from '../types/Auth'

interface AuthContextType {
  user: AuthUser | null
  isAuthenticated: boolean
  login: (u: AuthUser) => void
  logout: () => void
}

// Compartilha o estado do usuário logado com todas as telas do sistema
const AuthContext = createContext<AuthContextType | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  // Recupera o usuário salvo no navegador ao abrir ou recarregar a página (F5)
  const [user, setUser] = useState<AuthUser | null>(() => {
    const saved = localStorage.getItem('auth')
    return saved ? JSON.parse(saved) : null
  })

  // Salva os dados e o token do usuário após concluir as duas etapas do login
  const login = (u: AuthUser) => {
    setUser(u)
    localStorage.setItem('auth', JSON.stringify(u))
  }

  // Encerra a sessão e apaga os dados salvos no navegador
  const logout = () => {
    setUser(null)
    localStorage.removeItem('auth')
  }

  return (
    <AuthContext.Provider value={{
      user, isAuthenticated: user !== null, login, logout
    }}>
      {children}
    </AuthContext.Provider>
  )
}

// Atalho para acessar os dados do usuário logado em qualquer componente
export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth deve ser usado dentro de AuthProvider')
  return ctx
}