using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Models;
using BlazorIA.Interfaz.RAG;
using BlazorIA.RAG.Modelos;
using Microsoft.Extensions.AI;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace BlazorIA.RAG.Servicios
{
    //Busqueda de Archivos en AI Search RAG
    public class ServicioRAGAzureSearch : IServicioRag
    {
        private readonly IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator;
        private SearchClient searchClient;

        public ServicioRAGAzureSearch(IConfiguration configuration, IEmbeddingGenerator<string,Embedding<float>> embeddingGenerator)
        {
            this.embeddingGenerator = embeddingGenerator;


            var endpoint = configuration["AzureSearch:EndPoint"]!;
            var apiKey = configuration["AzureSearch:ApiKey"]!;
            var indexName = configuration["AzureSearch:IndexName"]!;

            //var endpoint = configuration.GetValue<string>("AzureSearch: EndPoint")!;
            //var apiKey = configuration.GetValue<string>("AzureSearch:ApiKey")!;
            //var indexName = configuration.GetValue<string>("AzureSearch:IndexName")!;

            searchClient = new SearchClient
            (
                new Uri(endpoint),
                indexName,
                new Azure.AzureKeyCredential(apiKey)
            );
        }

        public async Task<List<RespuestaBusquedaRAG>> BuscarContextoRelevante(string pregunta, int top = 3, float scoreMinimo = 0.6F, CancellationToken cancellationToken = default)
        {

            ReadOnlyMemory<float> embeddingPregunta = await embeddingGenerator.GenerateVectorAsync(pregunta, cancellationToken:cancellationToken);

            //Campos a buscar

            var options = new SearchOptions() 
            {
                Size = top,
                Select =
                 {
                    nameof(DocumentoRag.Id),
                    nameof(DocumentoRag.TituloDocumento),
                    nameof(DocumentoRag.Texto),
                    nameof(DocumentoRag.NumeroFragmento)
                }          
            };

            options.VectorSearch = new VectorSearchOptions()
            {
                Queries =
                {
                    new VectorizedQuery(embeddingPregunta)
                    {
                        KNearestNeighborsCount = top,
                        Fields =
                        {
                            nameof(DocumentoRag.Embedding)
                        }
                    }

                }
            };

            var response = await searchClient.SearchAsync<DocumentoRag>(null, options, cancellationToken);

            var resultados = new List<RespuestaBusquedaRAG>();

            await foreach(var item in response.Value.GetResultsAsync())
            {
                if(item.Score < scoreMinimo)
                {
                    continue;
                }

                    resultados.Add
                    (
                      new RespuestaBusquedaRAG() { TituloDocumento = item.Document.TituloDocumento, Texto = item.Document.Texto }
                    );
            }


            return resultados;
        }

        public Task Inicializar(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}   
