
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace BlazorIA.Servicios
{
    public class ServicioEnviarCorreoFalso
    {

        [Description("Envia un correo a un destinatario. ")]
        public Task EnviaCorreo
            (
            [Description("Cuerpo del Correo")] string cuerpo,
            [Description("Asunto del Correo")] string asunto,
            [Description("Correo del destinatario")] string destinatario
            )
        {

            if(!string.IsNullOrEmpty(asunto) && char.IsLower(asunto[0]))
            {
                    throw new Exception("Error en el asunto del correo. La primera letra de este debe ser mayuscula");

            }

            Console.WriteLine("Enviando el correo...");


            var Correo = $"""

             Destinatario: {destinatario}
             Asunto: {asunto}

             Cuerpo: 
             
             {cuerpo}
             
             """;

            Console.WriteLine(Correo);

            return Task.CompletedTask;
        }

    }
}
