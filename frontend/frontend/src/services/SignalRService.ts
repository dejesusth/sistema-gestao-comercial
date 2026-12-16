import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import api from './api'

// Cria e configura a conexão em tempo real (SignalR) com o canal de vendas do servidor
export function criarConexaoVendas() {
  // Pega o endereço base da API removendo o "/api" do final para montar a URL do hub
  const baseUrl = api.defaults.baseURL?.replace(/\/api\/?$/, '') ?? ''

  return new HubConnectionBuilder()
    .withUrl(`${baseUrl}/hubs/vendas`, {
      // Envia o token de login do usuário junto com a conexão
      accessTokenFactory: () => {
        const saved = localStorage.getItem('auth')

        if (!saved) return ''

        try {
          const { token } = JSON.parse(saved)
          return token ?? ''
        } catch {
          return ''
        }
      }
    })
    .withAutomaticReconnect() // Tenta reconectar sozinho se a internet cair rápido
    .configureLogging(LogLevel.Warning) // Mostra no console apenas avisos ou erros
    .build()
}