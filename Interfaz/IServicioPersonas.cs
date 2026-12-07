using BlazorIA.Entidades;

namespace BlazorIA.Interfaz
{
    public interface IServicioPersonas
    {
       Task<IEnumerable<Persona>> ObtenerTodas();
    }
}