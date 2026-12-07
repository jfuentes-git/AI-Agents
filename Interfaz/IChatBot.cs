using BlazorIA.DTOs;
using Microsoft.Extensions.AI;

namespace BlazorIA.Interfaz
{
    public interface IChatBot
    {
        List<MensajeChatUI> Conversacion { get; }
        bool EstaProcesando { get; }
        event Action? OnChange;
        public void NotificarCambio();
        void CancelarRespuestaActual();
        Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default);
        Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default);
        SolicitudAprobacionUI? AprobacionPendiente { get; }
        void SetearModelo(string modelo);
    }
}
