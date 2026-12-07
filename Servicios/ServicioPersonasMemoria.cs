using BlazorIA.Entidades;
using BlazorIA.Interfaz;

namespace BlazorIA.Servicios
{
    public class ServicioPersonasMemoria : IServicioPersonas
    {
        public Task<IEnumerable<Persona>> ObtenerTodas()
        {
            var personas = new List<Persona>
            {
                new() { Id = 1, Nombre = "Juan Pérez", Email = "juan.perez@correo.com", Salario = 15000m, Activo = true },
                new() { Id = 2, Nombre = "María García", Email = "maria.garcia@correo.com", Salario = 18500m, Activo = true },
                new() { Id = 3, Nombre = "Carlos López", Email = "carlos.lopez@correo.com", Salario = 12000m, Activo = false },
                new() { Id = 4, Nombre = "Ana Martínez", Email = "ana.martinez@correo.com", Salario = 22000m, Activo = true },
                new() { Id = 5, Nombre = "Luis Hernández", Email = "luis.hernandez@correo.com", Salario = 16500m, Activo = true },
                new() { Id = 6, Nombre = "Laura Rodríguez", Email = "laura.rodriguez@correo.com", Salario = 14000m, Activo = false },
                new() { Id = 7, Nombre = "Miguel Sánchez", Email = "miguel.sanchez@correo.com", Salario = 25000m, Activo = true },
                new() { Id = 8, Nombre = "Sofía Ramírez", Email = "sofia.ramirez@correo.com", Salario = 19500m, Activo = true },
                new() { Id = 9, Nombre = "Pedro Torres", Email = "pedro.torres@correo.com", Salario = 11000m, Activo = false },
                new() { Id = 10, Nombre = "Gabriela Flores", Email = "gabriela.flores@correo.com", Salario = 21000m, Activo = true },
                new() { Id = 11, Nombre = "Ricardo Gómez", Email = "ricardo.gomez@correo.com", Salario = 17500m, Activo = true },
                new() { Id = 12, Nombre = "Fernanda Díaz", Email = "fernanda.diaz@correo.com", Salario = 23000m, Activo = true },
                new() { Id = 13, Nombre = "Roberto Cruz", Email = "roberto.cruz@correo.com", Salario = 13500m, Activo = false },
                new() { Id = 14, Nombre = "Valeria Morales", Email = "valeria.morales@correo.com", Salario = 20000m, Activo = true },
                new() { Id = 15, Nombre = "Jorge Reyes", Email = "jorge.reyes@correo.com", Salario = 16000m, Activo = true },
                new() { Id = 16, Nombre = "Daniela Ortiz", Email = "daniela.ortiz@correo.com", Salario = 28000m, Activo = true },
                new() { Id = 17, Nombre = "Alejandro Ruiz", Email = "alejandro.ruiz@correo.com", Salario = 14500m, Activo = false },
                new() { Id = 18, Nombre = "Patricia Mendoza", Email = "patricia.mendoza@correo.com", Salario = 19000m, Activo = true },
                new() { Id = 19, Nombre = "Fernando Castillo", Email = "fernando.castillo@correo.com", Salario = 24000m, Activo = true },
                new() { Id = 20, Nombre = "Elena Vargas", Email = "elena.vargas@correo.com", Salario = 17500m, Activo = false }
            };

            return Task.FromResult<IEnumerable<Persona>>(personas);
        }
    }
}