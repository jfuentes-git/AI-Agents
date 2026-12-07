namespace BlazorIA.Utilidades
{
    public class Utilidades
    {
        internal static void CargarVariablesDeAmbiente()
        {
            var xmlFile = ".env";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            foreach (var item in File.ReadAllLines(xmlPath))
            {
                if (item is not null && item.Length > 0)
                {
                    var partes = item.Split('=');
                    if (partes.Length == 2)
                    {
                        Environment.SetEnvironmentVariable(partes[0], partes[1]);

                    }
                }
            }
        }
    }
}
