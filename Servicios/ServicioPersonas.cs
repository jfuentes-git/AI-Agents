using BlazorIA.Datos;
using BlazorIA.Entidades;
using BlazorIA.Interfaz;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BlazorIA.Servicios
{
    [Description("Servicio para interactuar con personas")]

    public class ServicioPersonas : IServicioPersonas
    {
        //private readonly IDbContextFactory<ApplicationDbContext> _factory;

        //public ServicioPersonas(IDbContextFactory<ApplicationDbContext> factory)
        //{
        //    _factory = factory;
        //}

        private readonly ApplicationDbContext _contexto;

        public ServicioPersonas(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<IEnumerable<Persona>> ObtenerTodas()
        {

            //await using var _contexto = await _factory.CreateDbContextAsync();
            return await _contexto.Persona.AsNoTracking().ToListAsync();

        }

    }
}
