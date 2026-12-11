import { useState } from 'react'
import { useNavigate, Navigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { authService } from '../services/authService'
import '../components/Login.css'
import { mostrarToast } from '../services/toastService'

function LoginPage() {
  const [email, setEmail]       = useState('')
  const [senha, setSenha]       = useState('')
  const [codigo, setCodigo]     = useState('')
  const [etapa2FA, setEtapa2FA] = useState(false)
  const [loading, setLoading]   = useState(false)
  const [erro, setErro]         = useState<string | null>(null)
  const { login, isAuthenticated } = useAuth()
  const navigate = useNavigate()

  // Redireciona se já estiver autenticado
  if (isAuthenticated) return <Navigate to="/dashboard" replace />

  // ETAPA 1: Valida e-mail e senha e dispara o código por e-mail
  const handleSubmitLogin = async (e: React.FormEvent) => {
    e.preventDefault()
    setErro(null)
    try {
      setLoading(true)
      const resp = await authService.login({ email, senha })

      if (resp.requer2FA) {
        setEtapa2FA(true)
        setCodigo('')
        mostrarToast(resp.message || 'Código enviado para o seu e-mail!', 'sucesso')
      }
    } catch {
      const mensagemErro = 'E-mail ou senha incorretos.'
      setErro(mensagemErro)
      mostrarToast(mensagemErro, 'erro')
    } finally {
      setLoading(false)
    }
  }

  // ETAPA 2: Valida o código de 6 dígitos e finaliza o login
  const handleSubmit2FA = async (e: React.FormEvent) => {
    e.preventDefault()
    setErro(null)
    try {
      setLoading(true)
      const resp = await authService.verificar2FA({ email, codigo })
      login(resp) // Aqui resp é LoginResponse (com token), compatível com AuthContext
      mostrarToast('Login realizado com sucesso!', 'sucesso')
      navigate('/produtos')
    } catch (err: any) {
      const mensagemErro =
        err?.response?.data?.message || 'Código inválido ou expirado.'
      setErro(mensagemErro)
      mostrarToast(mensagemErro, 'erro')
    } finally {
      setLoading(false)
    }
  }

  const handleVoltar = () => {
    setEtapa2FA(false)
    setCodigo('')
    setErro(null)
  }

  return (
    <div className="login-wrapper">
      <div className="login-card">
        <div className="login-header">
          <span className="login-icon">{etapa2FA ? '📧' : '🔐'}</span>
          <h2>{etapa2FA ? 'Verificação em 2 Etapas' : 'Acessar Conta'}</h2>
          <p>
            {etapa2FA
              ? `Digite o código de 6 dígitos enviado para ${email}`
              : 'Digite suas credenciais para continuar'}
          </p>
        </div>

        {erro && <div className="error-message">{erro}</div>}

        {!etapa2FA ? (
          <form onSubmit={handleSubmitLogin} className="login-form">
            <div className="form-group">
              <label htmlFor="email">E-mail</label>
              <input
                id="email"
                type="email"
                placeholder="email@exemplo.com"
                value={email}
                onChange={e => setEmail(e.target.value)}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="senha">Senha</label>
              <input
                id="senha"
                type="password"
                placeholder=""
                value={senha}
                onChange={e => setSenha(e.target.value)}
                required
              />
            </div>

            <button type="submit" className="login-button" disabled={loading}>
              {loading ? 'Verificando...' : 'Entrar'}
            </button>
          </form>
        ) : (
          <form onSubmit={handleSubmit2FA} className="login-form">
            <div className="form-group">
              <label htmlFor="codigo">Código de Verificação</label>
              <input
                id="codigo"
                type="text"
                inputMode="numeric"
                maxLength={6}
                placeholder="000000"
                value={codigo}
                onChange={e => setCodigo(e.target.value.replace(/\D/g, ''))}
                style={{ letterSpacing: '0.4em', textAlign: 'center', fontSize: '1.25rem' }}
                autoFocus
                required
              />
            </div>

            <button
              type="submit"
              className="login-button"
              disabled={loading || codigo.length < 6}
            >
              {loading ? 'Confirmando...' : 'Confirmar Código'}
            </button>

            <button
              type="button"
              onClick={handleVoltar}
              disabled={loading}
              style={{
                marginTop: '0.75rem',
                background: 'transparent',
                border: 'none',
                color: '#6b7280',
                cursor: 'pointer',
                textDecoration: 'underline',
                width: '100%'
              }}
            >
              Voltar e alterar e-mail
            </button>
          </form>
        )}
      </div>
    </div>
  )
}

export default LoginPage