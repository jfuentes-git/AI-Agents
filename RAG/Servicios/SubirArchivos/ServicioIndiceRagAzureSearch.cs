using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using BlazorIA.RAG.Modelos;
using System.Runtime.CompilerServices;

namespace BlazorIA.RAG.Servicios.SubirArchivos
{
    //Crear Indice en AI Search
    public class ServicioIndiceRagAzureSearch
    {

        //Distintas tabla, cada uno con su ChatBot
        private  string indexName { get; set; }
        private SearchIndexClient indexClient { get; set; }
        public ServicioIndiceRagAzureSearch(IConfiguration configuration)       
        {
            var endpoint = configuration["AzureSearch:EndPoint"]!;
            var apiKey = configuration["AzureSearch:ApiKey"]!;
            indexName = configuration["AzureSearch:IndexName"]!;

            //var endpoint = configuration.GetValue<string>("AzureSearch: EndPoint")!;
            //var apiKey = configuration.GetValue<string>("AzureSearch:ApiKey")!;  
            //indexName = configuration.GetValue<string>("AzureSearch:IndexName")!;


            indexClient = new SearchIndexClient
            (
                new Uri(endpoint),
                new Azure.AzureKeyCredential(apiKey)
            );
        }

        public async Task CrearIndiceSiNoExiste(CancellationToken cancellationtoken = default)
        {

            var existentes = await indexClient.GetIndexNamesAsync(cancellationtoken).ToListAsync(cancellationtoken);


            if (existentes.Contains(indexName, StringComparer.OrdinalIgnoreCase))
            {
                return;
            }

            var fields = new FieldBuilder().Build(typeof(DocumentoRag));

            var profiles = new VectorSearchProfile("perfil-vector", "algoritmo-hnsw");
            var algorithms = new HnswAlgorithmConfiguration("algoritmo-hnsw");

            var vectorSearch = new VectorSearch();
            vectorSearch.Profiles.Add(profiles);
            vectorSearch.Algorithms.Add(algorithms);
      
            var index = new SearchIndex(indexName)
            {
                Fields = fields,
                VectorSearch = vectorSearch          
            };


            await indexClient.CreateIndexAsync(index, cancellationtoken);

        }
    }
}
