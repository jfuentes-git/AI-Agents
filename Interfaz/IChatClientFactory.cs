using Microsoft.Extensions.AI;

namespace BlazorIA.Interfaz
{
    public interface IChatClientFactory
    {
        IChatClient Modelo(string modelo);
    }
}
