using System;
using System.Collections.Generic;
using System.Text;

namespace BlazorIA.Servicios
{
    public class ServicioEvaluaCondiciones
    {
        public string EvaluarCondiciones(string condicionDelClima)
        {

            condicionDelClima = condicionDelClima.ToLower();

            //Lluvia / Llovizna / Precipitaciones.

            if (condicionDelClima.Contains("lluvia") ||
                condicionDelClima.Contains("llovizna") ||
                condicionDelClima.Contains("chubasco") ||
                condicionDelClima.Contains("precipitaciones"))
                return "No es un buen momento para actividades al aire libre";

            //Tormentas.

            if (condicionDelClima.Contains("tormenta") ||
                condicionDelClima.Contains("tormentosos"))
                return "Evitar salir , condiciones climáticas peligrosas";

            //Nieve / Nevadas / Ventisca

            if (condicionDelClima.Contains("nieve") ||
                condicionDelClima.Contains("nevadas") ||
                condicionDelClima.Contains("ventisca"))
                return "Condiciones frías y posiblemente peligrosas, sal sólo si es necesario";


            //Neblina / Niebla

            if (condicionDelClima.Contains("neblina") ||
                condicionDelClima.Contains("niebla"))
                return "Precaución al salir , la visibilidad puede estar reducida";


            //Soleado

            if (condicionDelClima.Contains("soleado"))
                return "Excelente clima para salir";

            return "Condiciones Normales";
        }

    }
}
