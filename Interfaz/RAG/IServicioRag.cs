using BlazorIA.RAG.Modelos;

namespace BlazorIA.Interfaz.RAG
{
    public interface IServicioRag
    {
        Task Inicializar(CancellationToken cancellationToken = default);
        //Buscar fragmentos con similitud semántica a la pregunta o promp que envie el usuario que va a servir de contexto par ala IA
        Task<List<RespuestaBusquedaRAG>> BuscarContextoRelevante(string pregunta, int top = 3, float scoreMinimo = 0.6f, CancellationToken cancellationToken = default);
    }
}
