namespace BlazorIA.Utilidades
{
    public static class ModelosIA
    {
        private static Dictionary<string, string> Modelos = new(StringComparer.OrdinalIgnoreCase)
        {

            ["gpt-5-nano"] = "openai",
            ["claude-haiku-5-5"] = "anthropic",
            ["qwen3.5:2b"] = "ollama"

        };       

        public static string ObtenerProveedor(string modelo)
        {
            if (Modelos.TryGetValue(modelo, out string? proveedor))
            {
                return proveedor;
            }

            throw new ArgumentException($"Modelo no soportado: {modelo}");
        }

        public static IEnumerable<string> ObtenerModelosDisponibles() => Modelos.Keys;
        public static string ObtenerModeloPorDefecto => "gpt-5-nano";
    }
}
