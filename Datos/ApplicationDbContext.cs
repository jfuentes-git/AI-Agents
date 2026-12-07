using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using BlazorIA.Entidades;

namespace BlazorIA.Datos
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
                
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Persona>().Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Persona>().Property(x => x.Nombre).HasMaxLength(100);

            modelBuilder.Entity<Persona>().HasData               
                (
                   new Persona() 
                   {
                          Id= 1 ,
                          Nombre = "Felipe Gavilan" ,
                          Email = "felipe.gavilan@example.com",
                          Salario = 4500,
                          Activo = true
                   },
                   new Persona()
                   {
                          Id = 2,
                          Nombre = "Mario Lopez",
                          Email = "mario.lopez@example.com",
                          Salario = 3500,
                          Activo = true
                   },

                   new Persona()
                   {
                          Id = 3,
                          Nombre = "Omer Medina",
                          Email = "omar.medina@example.com",
                          Salario = 1500,
                          Activo = true
                   },
                   new Persona()
                   {
                          Id = 4,
                          Nombre = "Julio Robles",
                          Email = "julio.robles@example.com",
                          Salario = 2500,
                          Activo = true
                   },
                   new Persona()
                   {
                          Id = 5,
                          Nombre = "Ernesto Mora",
                          Email = "ernesto.mora@example.com",
                          Salario = 1000,
                          Activo = true
                   }


                );
        }

        public DbSet<Persona> Persona => Set<Persona>();

    }
}
