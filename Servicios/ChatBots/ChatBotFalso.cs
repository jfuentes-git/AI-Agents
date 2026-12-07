using BlazorIA.DTOs;
using BlazorIA.Interfaz;
using Microsoft.Extensions.AI;

namespace BlazorIA.Servicios.ChatBots
{
    public class ChatBotFalso : IChatBot
    {
        public List<MensajeChatUI> Conversacion { get; } = [];
        public bool EstaProcesando => false;
        public event Action? OnChange;
        public SolicitudAprobacionUI? AprobacionPendiente { get; private set; }

        public void CancelarRespuestaActual()
        {

        }

        public async Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {
            Conversacion.Add(new MensajeChatUI() { Rol = RolMensaje.Usuario, Texto = textoUsuario });

            await Task.Delay(5000);

            Conversacion.Add(new MensajeChatUI() { Rol = RolMensaje.IA, Texto = "Esto es un mensaje de prueba , aun no te conectas a la IA" });

            NotificarCambio();
        }

        //Aviso a todos los que estén suscritos a OnChange de que ocurrió un cambio
        public void NotificarCambio()
        {
            this.OnChange?.Invoke();
        }

        public Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public void SetearModelo(string modelo)
        {
   
        }
    }
}
