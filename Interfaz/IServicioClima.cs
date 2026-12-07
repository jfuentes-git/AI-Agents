using System;
using System.Collections.Generic;
using System.Text;

namespace BlazorIA.Interfaz
{
    public interface IServicioClima
    {
           Task<string> ObtenerClima(string ciudad);
    }
}
