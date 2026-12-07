using BlazorIA.Interfaz.RAG;
using BlazorIA.Modelo;
using BlazorIA.RAG.Modelos;
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using System.Collections.ObjectModel;
using System.Runtime.Intrinsics.X86;

namespace BlazorIA.RAG.Servicios
{
    //Busqueda de Archivos en RAG en memoria.
    public class ServicioRagMemoria : IServicioRag
    {
        public ServicioDocumentosEnMemoria _ServicioDocumentosEnMemoria { get; }
        public IEmbeddingGenerator<string, Embedding<float>> _EmbeddingGenerator { get; }
        private InMemoryCollection<Guid, FragmentoDocumentoVector> _collection;
        private bool Inicializado;
        public ServicioRagMemoria
        (
            ServicioDocumentosEnMemoria servicioDocumentosEnMemoria ,
            IEmbeddingGenerator<string,Embedding<float>> embeddingGenerator,
            InMemoryVectorStore vectorStore)
        {
            _ServicioDocumentosEnMemoria = servicioDocumentosEnMemoria;
            _EmbeddingGenerator = embeddingGenerator;

            //Fragmento documento vector en base de datos , embeddig.
            _collection = vectorStore.GetCollection<Guid, FragmentoDocumentoVector>("documentos");
        }

        //Se hace un embedding de la pregunta con los vectores que se encuentran en el collection.
        public async Task<List<RespuestaBusquedaRAG>>BuscarContextoRelevante(string pregunta, int top = 3, float scoreMinimo = 0.6f,
            CancellationToken cancellationToken = default
            )
        {
            await Inicializar(cancellationToken);

            //Se crea un vector de la pregunta.
            var preguntaEmbedding = await _EmbeddingGenerator.GenerateVectorAsync<string,float>(pregunta, cancellationToken: cancellationToken);

            var resultados = new List<RespuestaBusquedaRAG>();

            //Se buscan vectores que esten más cerca de la pregunta que realizo el usuario, con un top 3, los 3 más cercanos.
            await foreach (var resultado in _collection.SearchAsync(preguntaEmbedding, top: top , cancellationToken: cancellationToken))
            {
                var score = resultado.Score;

                if (resultado.Score < scoreMinimo)
                    continue;

                var item = new RespuestaBusquedaRAG()
                {
                    TituloDocumento = resultado.Record.TituloDocumento,
                    Texto = resultado.Record.Texto

                };

                resultados.Add(item);
               
            }
          
            //Se pasa esa información a la IA , como parte del prompt que le voy a pasar
            //Tengo estos 3 fragmentos de texto que podrian responder la pregunta.

            return resultados;
        }

        //Cada que se invoque, se agregaran lo documentos convertidos en vectores a la base de datos.
        public async Task Inicializar(CancellationToken cancellationToken = default)
        {
            if (Inicializado)
            {
                return;
            }

            //Crea el espacio en memoria para simular la BD para insertar los fragmentos de los documentos convertidos en vectores.
            await _collection.EnsureCollectionExistsAsync(cancellationToken);

            //Para convertir sus fragmentos en vectores y poder guardarlos en la base de datos de vectores.
            var documentos = _ServicioDocumentosEnMemoria.ObtenerDocumentos().OrderBy(x=>x.Id);

            foreach(var documento in documentos)
            {
                var fragmentos = documento.Contenido //Divido cada documento en fragmentos (cada salto de linea es un fragmento)
                                          .Split("\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

                foreach (var fragmento in fragmentos)
                {
                    var vector = await _EmbeddingGenerator.GenerateVectorAsync(fragmento, cancellationToken:cancellationToken);

                    var registro = new FragmentoDocumentoVector
                    {
                        Id = Guid.NewGuid(),
                        TituloDocumento = documento.Titulo,
                        Texto = fragmento,
                        Embedding = vector

                    };

                    //Inserta cada documento convertido en vector en la coleccion.
                    await _collection.UpsertAsync(registro, cancellationToken);
                }
            }

            Inicializado = true;

        }
    }
}
