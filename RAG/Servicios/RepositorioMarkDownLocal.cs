using BlazorIA.Interfaz.RAG;
using System.Linq.Expressions;

namespace BlazorIA.RAG.Servicios
{
    public class RepositorioMarkDownLocal : IRepositorioMarkdown
    {
        public IWebHostEnvironment _env { get; set; }
        public ILogger _logger { get; }

        public RepositorioMarkDownLocal(IWebHostEnvironment environment , ILogger<RepositorioMarkDownLocal> logger)
        {
            _env = environment;
            _logger = logger;
        }

        public async Task<string> ObtenerContenidoPorNombreArchivo(string nombreArchivo)
       {

          try
            {

                var directorioArchivos = Path.Combine(_env.ContentRootPath, "Archivos-markdown");
                var rutaCompleta = Path.Combine(directorioArchivos, nombreArchivo);

                _logger.LogInformation("Ruta física del Markdown: {RutaCompleta}", rutaCompleta);


                if (!File.Exists(rutaCompleta))
                {

                    _logger.LogInformation("No se encontró el archivo: {NombreArchivo}", nombreArchivo);

                    return "";
                }


                var contenido = await File.ReadAllTextAsync(rutaCompleta);

                _logger.LogInformation( "Documento leído correctamente. Caracteres: {Cantidad}", contenido.Length);

                return contenido;

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Error en ObtenerContenidoPorNombreArchivo: {nombreArchivo} ");
                 throw;

            }
        }
    }
}
