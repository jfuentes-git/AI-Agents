using Microsoft.AspNetCore.Components.Forms;

namespace BlazorIA.Interfaz.SubirArchivos
{
    public interface IVectorStore
    {
        Task SubirArchivos(List<IBrowserFile> archivos, CancellationToken cancellationToken = default);
    }
}
