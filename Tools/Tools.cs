using BlazorIA.Interfaz;
using BlazorIA.Servicios;
using Microsoft.Extensions.AI;

namespace BlazorIA.Tools
{
    public class Tools
    {
        private readonly IServicioClima _servicioClima;
        private readonly ServicioEvaluaCondiciones _servicioEvaluaCondiciones;
        private readonly ServicioObtenerCorreoFalso _servicioObtenerCorreoFalso;
        private readonly ServicioEnviarCorreoFalso _servicioEnviarCorreoFalso;
        private readonly IServicioPersonas _servicioPersonas;

        public Tools(IServicioClima servicioClima, ServicioEvaluaCondiciones servicioEvaluaCondiciones,
            ServicioObtenerCorreoFalso servicioObtenerCorreoFalso, ServicioEnviarCorreoFalso servicioEnviarCorreoFalso,
            IServicioPersonas servicioPersonas
            )
        {
            _servicioClima = servicioClima;
            _servicioEvaluaCondiciones = servicioEvaluaCondiciones;
            _servicioObtenerCorreoFalso = servicioObtenerCorreoFalso;
            _servicioEnviarCorreoFalso = servicioEnviarCorreoFalso;
            _servicioPersonas = servicioPersonas;
            
        }

        public IEnumerable<AITool> ObtenerTools()
        {

            yield return AIFunctionFactory.Create
            (

                          _servicioClima.ObtenerClima
                          //,new AIFunctionFactoryOptions
                          //{
                          //    Name = "obtener_clima",
                          //    Description = "Obtiene el clima actual de la ciudad indicada"
                          //}
            );


            yield return AIFunctionFactory.Create
            (
                        _servicioEvaluaCondiciones.EvaluarCondiciones,
            new AIFunctionFactoryOptions
            {
                Name = "evaluar_condiciones_clima",
                Description = "Evalua condición climatica (por ejemplo: 'soleado', 'lluvia ligera','nublado') y determina si es un buen momento para realizar actividades al aire libre"
            }

            );

            yield return AIFunctionFactory.Create
            (
                     _servicioObtenerCorreoFalso.ObtenerCorreo
            );


            var FuncionEnviarCorreo = AIFunctionFactory.Create(_servicioEnviarCorreoFalso.EnviaCorreo);

            //Funcion que requiere aprobación.
            yield return new ApprovalRequiredAIFunction(FuncionEnviarCorreo);


          yield return AIFunctionFactory.Create
          (
                   _servicioPersonas.ObtenerTodas
          );

        }
    }
}
