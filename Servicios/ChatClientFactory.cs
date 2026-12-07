using Anthropic;
using BlazorIA.Interfaz;
using BlazorIA.Utilidades;
using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using System.Linq;
using OllamaSharp;

namespace BlazorIA.Servicios
{
    public class ChatClientFactory : IChatClientFactory
    {
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider _sp;

        public ChatClientFactory(IConfiguration configuration, IServiceProvider sp)
        {
            _configuration = configuration;
            _sp = sp;
        }

        public IChatClient Modelo(string modelo)
        {
            var llaveOpenAI = _configuration.GetValue<string>("OPENAI_LLAVE") ?? "";
            var llaveAnthropic = _configuration.GetValue<string>("ANTHROPIC_LLAVE");
            var apiOllama = _configuration.GetValue<string>("OLLAMA_API") ?? "";

            var proveedor = ModelosIA.ObtenerProveedor(modelo);

            var cliente = proveedor switch
            {
                "openai" => new OpenAI.Chat.ChatClient(modelo, llaveOpenAI).AsIChatClient(),

                "anthropic" =>
                new AnthropicClient() { ApiKey = llaveAnthropic }.AsIChatClient().AsBuilder().ConfigureOptions
                (
                    c => c.ModelId = modelo

                ).Build(),

                "ollama" => new OllamaApiClient(apiOllama, "qwen3.5:2b "),

                _ => throw new InvalidOperationException($"Proveedor no encontrado")
            };

           return cliente.AsBuilder().UseFunctionInvocation
           (
              null, c =>
              {
                    c.IncludeDetailedErrors = true;
              }

           ).Build(_sp);

        }
    }
}
