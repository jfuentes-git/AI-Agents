
using BlazorIA.Datos;
using BlazorIA.DTOs;
using BlazorIA.Entidades;
using BlazorIA.Modelo;
using BlazorIA.Servicios.ChatBots;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazorIA.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[Controller]")]
    public class WeatherController : ControllerBase
    {

        private readonly ApplicationDbContext _contexto;

        public WeatherController(ApplicationDbContext contexto)
        {
             _contexto = contexto;
        }

        [HttpGet("GetAll")]
        public ActionResult<List<WeatherForecast>> GetAll()
        {

            var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };

            return Enumerable.Range(1, 10).Select
                (
                              index => new WeatherForecast(
                              DateOnly.FromDateTime(DateTime.Now).AddDays(index),
                              Random.Shared.Next(-20, 55),
                              summaries[Random.Shared.Next(summaries.Length)]
                )).ToList();
        }

     
        //[HttpGet("GetPersonas")]
        //public ActionResult<List<Persona>> GetPersonas()
        //{

        //    return new List<Persona>()
        //    {
        //        new Persona(){Id = 1 ,Nombre = "Juan", Activo = true , Email="luis@gmail.com", Salario = 1000},
        //        new Persona(){Id = 2 ,Nombre = "Omar", Activo = true , Email="omar@gmail.com", Salario = 1000}

        //    };


        //}
    }
}
