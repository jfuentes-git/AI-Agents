namespace BlazorIA.RAG.Modelos
{
    public class RespuestaBusquedaRAG
    {
        public string TituloDocumento { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"""
                     Documento: {TituloDocumento},
                     Contenido: {Texto}
                     """;
        }
    }
}
