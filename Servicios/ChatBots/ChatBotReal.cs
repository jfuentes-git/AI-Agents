using BlazorIA.DTOs;
using BlazorIA.Interfaz;
using BlazorIA.Utilidades;
using Microsoft.Extensions.AI;

namespace BlazorIA.Servicios.ChatBots
{
    public class ChatBotReal : IChatBot
    {
        private string _modelo = null!;
        private readonly IChatClientFactory _chatClientFactory;
        //Mensajes para IA
        private List<ChatMessage> _mensajes = [];
        private readonly ChatOptions _chatOptions;
        public SolicitudAprobacionUI? AprobacionPendiente { get; private set; }
        private readonly Queue<ToolApprovalRequestContent> aprobacionesPendientes = new();
        private CancellationTokenSource? _ctsActual;   
        public ChatBotReal(IChatClientFactory chatClientFactory , ChatOptions options)
        {
            _modelo = ModelosIA.ObtenerModeloPorDefecto;
            _chatClientFactory = chatClientFactory;
            _chatOptions = options;
            _mensajes = GetMensajes();    
        }

        //Mensajes para UI
        public List<MensajeChatUI> Conversacion { get; } = [];
        public bool EstaProcesando { get; private set; }
        public event Action? OnChange;
        public void CancelarRespuestaActual()
        {
            if (EstaProcesando)
            {
                _ctsActual?.Cancel();
            };
        }

        public async Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {

            if(string.IsNullOrWhiteSpace(textoUsuario))
                return;

            if (EstaProcesando || AprobacionPendiente is not null)
                return;

            try
            {
                EstaProcesando = true;
                _ctsActual = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                //UI
                Conversacion.Add(
                    new MensajeChatUI()
                    {
                        Rol = RolMensaje.Usuario,
                        Texto = textoUsuario
                    });

                //ChatBot Mensaje de Usuario
                _mensajes.Add(new ChatMessage(role: ChatRole.User, content: textoUsuario));


                //Preparamos el ultimo espacio de la conversación para que la IA vaya escribiendo su respuesta en tiempo real.
                Conversacion.Add(
                    new MensajeChatUI()
                    {
                        Rol = RolMensaje.IA,
                        Texto = string.Empty
                    });

                NotificarCambio();

                //Se envia nuevamente la respuesta a procesar.
                await ProcesarRespuesta(_ctsActual.Token);
            }
            catch (OperationCanceledException)
            {
                ManejarOperacionCancelada();
            }
            finally
            {
                ManejarFinally();
            }
        }

        private void ManejarOperacionCancelada()
        {
            if(Conversacion.Any() && Conversacion[Conversacion.Count-1].Rol == RolMensaje.IA)
            {
                if(string.IsNullOrWhiteSpace(Conversacion[Conversacion.Count - 1].Texto))
                {
                    Conversacion[Conversacion.Count - 1].Texto = "[Respuesta Cancelada]";
                }
                else
                {
                    Conversacion[Conversacion.Count - 1].Texto += " [Cancelado]";
                }
            }
        }

        private void ManejarFinally()
        {

            _ctsActual?.Dispose();
            _ctsActual = null;

            EstaProcesando = false;
            NotificarCambio();

        }

        //Envia Mensajes a la IA.
        private async Task ProcesarRespuesta(CancellationToken cancellationToken)
        {

            var updates = new List<ChatResponseUpdate>();

            var _cliente = _chatClientFactory.Modelo(_modelo);

            await foreach (var responseUpdate in _cliente.GetStreamingResponseAsync(_mensajes, _chatOptions,cancellationToken))
            {

                updates.Add(responseUpdate);


                foreach (var contenido in responseUpdate.Contents)
                {

                    if (contenido is TextContent contenidoTexto)
                    {                      
                             Conversacion[Conversacion.Count - 1].Texto += contenidoTexto;
                             NotificarCambio();
                       
                    }
                    //else if (contenido is FunctionResultContent resultado)
                    //{
                    //    if (!resultado!.ToString()!.Contains("Microsoft.Extensions.AI.FunctionResultContent"))
                    //    {
                        
                    //         Conversacion[Conversacion.Count - 1].Texto += resultado;
                    //         NotificarCambio();
                    //    }
                    //}

                };
            }

            var respuesta = updates.ToChatResponse();

            //Agrega la Respuesta del Assistant IA
            _mensajes.AddMessages(respuesta);

            //Obtener el mensaje de solicitud de aprobación de una herramienta.
            var solicitudesAprobacion    =
                respuesta.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>().ToList();


            if(solicitudesAprobacion.Count > 0)
            {

                foreach (var solicitud in solicitudesAprobacion)
                {
                    aprobacionesPendientes.Enqueue(solicitud);
                }


                //Remover el mensaje vacío de la IA.
                if (string.IsNullOrEmpty(Conversacion[Conversacion.Count - 1].Texto))
                {
                    Conversacion.RemoveAt(Conversacion.Count - 1);
                }


                MostrarSiguienteAprobacionPendiente();
                NotificarCambio();
                return;       
            }  
        }

        private void MostrarSiguienteAprobacionPendiente()
        {
            if (!aprobacionesPendientes.Any())
            {
                AprobacionPendiente = null;
                return;
            }

            var solicitudAprobacion = aprobacionesPendientes.Dequeue();

            if (solicitudAprobacion.ToolCall is FunctionCallContent functionCall)
            {
                AprobacionPendiente = new SolicitudAprobacionUI()
                {
                    SolicitudAprobacion = solicitudAprobacion,
                    NombreTool = ConvertirNombreDeFuncion(functionCall.Name),
                    Argumentos = functionCall.Arguments?.ToDictionary(kvp => kvp.Key, kvp => kvp.Value) ?? []
                };

            }   
        }
        public async Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default)
        {

            if(AprobacionPendiente is null || EstaProcesando)
            {
                return;
            }

            // Guardamos la solicitud antes de limpiar la aprobación pendiente.
            //var solicitud = AprobacionPendiente.SolicitudAprobacion;

            // Si el usuario rechaza la ejecución de la herramienta.
            //if (!aprobada)
            //{

            //    // Limpiamos la solicitud y las aprobaciones restantes.
            //    AprobacionPendiente = null;
            //    aprobacionesPendientes.Clear();


            //    // Registramos el rechazo en el historial de la interfaz.
            //    Conversacion.Add(new MensajeChatUI
            //    {
            //        Rol = RolMensaje.Sistema,
            //        Texto = "Acción rechazada. La ejecución se ha cancelado."
            //    });


            //    // Liberamos el botón Enviar.
            //    EstaProcesando = false;

            //    NotificarCambio();

            //    // Importante: no volvemos a llamar a la IA.
            //    return;

            //}

            try
            {

                EstaProcesando = true;
                _ctsActual = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                
                var respuestaAprobacion = AprobacionPendiente.SolicitudAprobacion.CreateResponse(aprobada);

                //Se agrega la respuesta al Chat de la IA.
                _mensajes.Add(new ChatMessage(ChatRole.User, [respuestaAprobacion]));

                AprobacionPendiente = null;

                Conversacion.Add(
                    new MensajeChatUI()
                    {
                        Rol = RolMensaje.Sistema,
                        Texto = aprobada ? "Acción aprobada por el usuario." : "Acción rechazada. La ejecución se ha cancelado."
                    });
                

                //Carga la siguiente aprobación pendiente.
                MostrarSiguienteAprobacionPendiente();

                if (AprobacionPendiente is not null)
                {
                    EstaProcesando = false;
                    NotificarCambio();
                    return;
                }

                    Conversacion.Add(
                         new MensajeChatUI()
                         {
                             Rol = RolMensaje.IA,
                             Texto = string.Empty
                         });

                    NotificarCambio();
                    await ProcesarRespuesta(_ctsActual.Token);

            }
            catch(OperationCanceledException)
            {
                ManejarOperacionCancelada();
            }
            finally             
            {
                ManejarFinally();
            }

        }

        //Aviso a todos los que estén suscritos a OnChange de que ocurrió un cambio
        public void NotificarCambio()
        {
            this.OnChange?.Invoke();
        }


        private List<ChatMessage> GetMensajes()
        {

            var mensajes = new List<ChatMessage>();

            var systemPromptGeneral = """
            Eres un asistente que responte preguntas generales
            Debes responder en español.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.

            Si una herramienta falla, NO corrijas inmediatamente los argumentos de la herramienta.

            Primero informa al usuario de la corrección que vas a realizar.

            Debes explicar brevemente:
            - Qué dato causó el error;
            - Qué modificación vas a realizar;
            - Y después volver a ejecutar la herramienta con el dato corregido.

            Por ejemplo, si el error indica que la primera letra del asunto debe ser mayúscula, responde primero:
            "Se realizará la corrección en la primera letra del asunto: cambiaré 'debes llegar temprano al trabajo' por 'Debes llegar temprano al trabajo'."

            Después realiza nuevamente la llamada a la herramienta.
            """;

            mensajes.Add(new ChatMessage(role: ChatRole.System, content: systemPromptGeneral));

            return mensajes;
        }


        private static string ConvertirNombreDeFuncion(string nombre)
        {

           switch (nombre)
           {
                case "EnviaCorreo":
                    return "Enviar Correo";
                case "ObtenerCorreo":
                    return "Obtener Correo";
                default:
                    return nombre;
            }   

        }

        public void SetearModelo(string modelo)
        {
            this._modelo = modelo;
        }
    }
}
