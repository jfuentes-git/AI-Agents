using System.Runtime.CompilerServices;

namespace BlazorIA.Interfaz.RAG
{
    public interface IRepositorioMarkdown
    {
        Task<string> ObtenerContenidoPorNombreArchivo(string nombreArchivo);
    }
}
