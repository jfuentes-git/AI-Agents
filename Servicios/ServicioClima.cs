using BlazorIA.Interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlazorIA.Servicios
{
    public class ServicioClima : IServicioClima
    {
        public async Task<string> ObtenerClima(string ciudad)
        {
            return ciudad switch
            {
                "Los Angeles" => "Caluroso",
                "Nueva York" => "Lluvioso",
                "CDMX" => "Soleado",
                _ => "No tengo información del clima para esa ciudad."

            };
        }
    }
}
