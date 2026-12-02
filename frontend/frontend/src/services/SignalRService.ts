
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import api from './api'

export function criarConexaoVendas() {
  const baseUrl = api.defaults.baseURL?.replace(/\/api\/?$/, '') ?? ''

  return new HubConnectionBuilder()
    .withUrl(`${baseUrl}/hubs/vendas`, {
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
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build()
}