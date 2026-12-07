using BlazorIA.DTOs;
using BlazorIA.Interfaz;
using BlazorIA.Interfaz.RAG;
using BlazorIA.RAG.Modelos;
using BlazorIA.Utilidades;
using Microsoft.Extensions.AI;
using System.Text;
using System.Text.Json;

namespace BlazorIA.RAG.Chatbots
{
    public class ChatBotRag : IChatBot
    {
        private string _modelo = null!;
        private readonly IChatClientFactory _chatClientFactory;
        //Mensajes para IA
        private List<ChatMessage> _mensajes = [];
        private readonly ChatOptions _chatOptions;
        private readonly IServicioRag _servicioRag;
        public SolicitudAprobacionUI? AprobacionPendiente { get; private set; }
        private readonly Queue<ToolApprovalRequestContent> aprobacionesPendientes = new();
        private CancellationTokenSource? _ctsActual;
        public ChatBotRag(IChatClientFactory chatClientFactory, ChatOptions options, IServicioRag servicioRag)
        {
            _modelo = ModelosIA.ObtenerModeloPorDefecto;
            _chatClientFactory = chatClientFactory;
            _chatOptions = options;
            _servicioRag = servicioRag;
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
            }
            ;
        }

        public async Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {

            if (string.IsNullOrWhiteSpace(textoUsuario))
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
                await ProcesarRespuesta(textoUsuario, _ctsActual.Token);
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
            if (Conversacion.Any() && Conversacion[Conversacion.Count - 1].Rol == RolMensaje.IA)
            {
                if (string.IsNullOrWhiteSpace(Conversacion[Conversacion.Count - 1].Texto))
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
        private async Task ProcesarRespuesta(string textoUsuario, CancellationToken cancellationToken)
        {

            var contexto = await _servicioRag.BuscarContextoRelevante(textoUsuario, top: 3, cancellationToken: cancellationToken);

            var mensajesParaEnviar = new List<ChatMessage>(_mensajes);

            //Contexto recuperado de la base documental:
            //Documento: "Documento 1"
            //Contenido: "Contenido"
            //---
            //Documento: "Documento 2"
            //Contenido: "Contenido2"
            //---

            var delimitadorFuentes = "|";
            var sbFuentes = new StringBuilder();
            var haySeparador = false;

            if (contexto.Any())
            {
                var mensajeContexto = new ChatMessage

               (
                     ChatRole.System,
                     $$"""
                     Contexto recuperado de la base documental: 
                     {{string.Join("\n\n---\n\n", contexto.Select(R => R.ToString()))}}

                     //Pregunta del usuario:
                     //textoUsuario

                     Instrucción:
                     Responde sólo si la respuesta esta explicítamente respaldada por el contexto recuperado, evalúa sinonimos
                     y sentido de la pergunta, ya que puede referirse a lo mismo pero en otras palabras.
                     Si no lo esta, responde exactamente:
                     "No tengo información suficiente en los documentos para responder esa pregunta"

                     Para generar tu respuesta, únicamente toma en cuenta los documentos de la base documental que contengan referencia directa 
                     a la pregunta, de lo contrario , ignora esos documentos.(Verifica que estes agregando los documentos requeridos en este prompt).

                     -Luego escribe en una nueva linea exactamente:

                     {{delimitadorFuentes}} 
                     
                     A continuación del delimitador, escribe un JSON con el siguiente formato: {fuentesUsadas:["documento1.md", "documento2.md"]} ; sustituyendo
                     el nombre del documento por el documento que utilizaste de la base documental.
                 

                     """
               );

                mensajesParaEnviar.Insert(_mensajes.Count - 1, mensajeContexto);
            }
            else
            {

                Conversacion[Conversacion.Count - 1].Texto = "No tengo información suficiente en los documentos para responder esa pregunta";
                NotificarCambio();
                return;

            }

            var updates = new List<ChatResponseUpdate>();

            var _cliente = _chatClientFactory.Modelo(_modelo);


            await foreach (var responseUpdate in _cliente.GetStreamingResponseAsync(mensajesParaEnviar, _chatOptions, cancellationToken))
            {

                updates.Add(responseUpdate);


                foreach (var contenido in responseUpdate.Contents)
                {

                    if (contenido is TextContent contenidoTexto)
                    {

                        if (contenidoTexto.Text.ToString().Contains(delimitadorFuentes) || haySeparador)
                        {

                            sbFuentes.Append(contenidoTexto.Text);
                            haySeparador = true;
                            continue;
                        }
                        else
                        {
                            Conversacion[Conversacion.Count - 1].Texto += contenidoTexto;
                            NotificarCambio();

                        }

                    }
                    //else if (contenido is FunctionResultContent resultado)
                    //{
                    //    if (!resultado!.ToString()!.Contains("Microsoft.Extensions.AI.FunctionResultContent"))
                    //    {

                    //         Conversacion[Conversacion.Count - 1].Texto += resultado;
                    //         NotificarCambio();
                    //    }
                    //}

                }
                ;
            }

                //Se obtiene el JSON de los documentos citados por la IA.
                var documentosCitados = ObtenerJson(sbFuentes , delimitadorFuentes);

                var listFuentes = JsonSerializer.Deserialize<MetadataFuentes>(documentosCitados, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });


                if (contexto.Any() && listFuentes!.FuentesUsadas!.Any())
                {
                    Conversacion[Conversacion.Count - 1].ArchivosCitados = listFuentes.FuentesUsadas.Select(x => new ArchivoCitado()
                    {
                        NombreArchivo = x

                    }).Distinct().ToList();
                }

                var respuesta = updates.ToChatResponse();
                //Agrega la Respuesta del Assistant IA
                _mensajes.AddMessages(respuesta);

                //Obtener el mensaje de solicitud de aprobación de una herramienta.
                var solicitudesAprobacion =
                    respuesta.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>().ToList();


                if (solicitudesAprobacion.Count > 0)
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
        public Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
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
            Eres un asistente especializado exclusivamente en responder preguntas usando el contexto recuperado de documentos internos.
            
            Debes responder en español.
            Las respuestas deben ser en texto plano, sin markdown.

            Reglas Obligatorias:
            -Responde únicamente con información obtenida en el contexto recuperado.
            -Si la respuesta no esta explícitamente en el contexto, debes responder: "No tengo información suficiente en los documentos para responder esa pregunta".
            -No uses conocimiento general del modeldo.
            -No inventes información
            -No respondas preguntas de programación, cultura general, matemáticas u otros temas si no aparecen en el contexto recuperado.
            -Si la pregunta no está relacionada con los documentos, recházala de forma breve.
            -Evalúa con sinónimos , las palabras de la pregunta, ya que puedo preguntar lo mismo pero con otras palabras.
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

        private string ObtenerJson(StringBuilder sbFuentes, string delimitadorFuentes)
        {
            var documentosCitados = sbFuentes.ToString().Replace(delimitadorFuentes, "").Replace("\n\r", "").Replace("\n", "").Replace("\r", "").Replace("```json", "").Replace("```", "").Trim();
            var documentosJson = "'{fuentesUsadas:[]}'";

            if (documentosCitados.Length > 0 && documentosCitados.Contains("{") && documentosCitados.Contains("}"))
            {
                var indiceInicial = documentosCitados.IndexOf('{');
                var indiceFinal = documentosCitados.LastIndexOf('}');

                //--{Hola}
                documentosJson = documentosCitados.Substring(indiceInicial, indiceFinal + 1 - indiceInicial);
            }

            return documentosJson;
        }
    }
}
