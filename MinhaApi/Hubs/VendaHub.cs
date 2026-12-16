using Microsoft.AspNetCore.SignalR;

namespace MinhaApi.Hubs
{
    // Canal de comunicação em tempo real entre o servidor e os navegadores conectados.
    // Fica vazio porque os avisos são disparados pelo VendaController assim que uma venda é salva.
    public class VendaHub : Hub
    {
    }
}