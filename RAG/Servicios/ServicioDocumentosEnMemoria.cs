using BlazorIA.RAG.Modelos;

namespace BlazorIA.RAG.Servicios
{
    //Prueba busqueda Embeddings en Memoria.
    public class ServicioDocumentosEnMemoria
    {
        public List<Documento> ObtenerDocumentos()
        {
            return new List<Documento>()
            {
                new Documento
                {
                    Titulo = "Política de Vacaciones",
                    Contenido = """
                     Todo empleado tiene derecho a 14 días hábiles de vacaciones después de cumplir un año en la empresa.
                     La solicitud debe presentarse con al menos 15 días de anticipación.
                     El jefe directo debe aprobar la solicitud antes de que el empleado tome sus vacaciones.
                     Las vacaciones no pueden dividirse en periodos menores a 2 días, a menos que Recursos Humanos lo autorice de manera excepcional.
                    """,
                    Id = 1
                },
                new Documento
                {
                    Titulo = "Trabajo Remoto",
                    Contenido = """
                     Los empleados pueden trabajar de forma remota hasta 3 días por semana.
                     Deben asistir presencialmente a las reuniones estratégicas cuando se les solicite.
                     El empleado debe garantizar una conexión a internet estable y un entorno adecuado para realizar videollamadas.
                     El equipo proporcionado por la empresa debe utilizarse exclusivamente para fines laborales.
                     """,
                     Id = 2
                },
                new Documento
                {
                    Titulo = "Solicitudes de Equipo",
                    Contenido = """
                     Para solicitar una nueva computadora portátil o un accesorio, el empleado debe abrir un ticket con la mesa de ayuda.
                     El ticket debe incluir la justificación laboral y la aprobación del supervisor.
                     El tiempo estimado de entrega para los equipos disponibles en inventario es de 3 días hábiles.
                     Si el equipo no está disponible, el departamento de Compras proporcionará una fecha estimada de reabastecimiento.
                    """,
                    Id = 3
                },
                new Documento
                {
                    Titulo = "Soporte Técnico",
                    Contenido = """
                     El horario de soporte técnico es de lunes a viernes, de 8:00 a. m. a 6:00 p. m.
                     Los incidentes críticos tienen alta prioridad y deben reportarse a través del canal de emergencias.
                     Las contraseñas no deben compartirse bajo ninguna circunstancia.
                     Los restablecimientos de contraseñas pueden solicitarse a través del portal de autoservicio.
                    """,
                    Id = 4
                }

            };
        }
    }
}
