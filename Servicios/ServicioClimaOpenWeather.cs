using BlazorIA.Interfaz;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace BlazorIA.Servicios
{
    [Description("Obtiene el clima actual de la ciudad indicada")]
    internal class ServicioClimaOpenWeather: IServicioClima
    {
        public HttpClient _httpClient { get; }
        public IConfiguration _configuration { get; }

        public ServicioClimaOpenWeather(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        [Description("obtener_clima")]
        public async Task<string> ObtenerClima(string ciudad)
        {
            var apiKey = _configuration.GetValue<string>("CLIMA_API_KEY");
            var ciudadUrl = Uri.EscapeDataString(ciudad);
            
            var url =$"v1/current.json?key={apiKey}&q={ciudadUrl}&aqi=no&lang=es";

            var weatherResponse = await _httpClient.GetFromJsonAsync<WheaterResponse>(url);

            return weatherResponse!.Current.Condition.Text;

        }

        public class WheaterResponse
        {
            [JsonPropertyName("current")]
            public Current Current { get; set; } = default!;

            [JsonPropertyName("location")]
            public Location Loation { get; set; } = default!;
        }

        public class Current
        {
            [JsonPropertyName("condition")]
            public Condition Condition { get; set; } = default!;
        }

        public class Location
        {
            [JsonPropertyName("name")]
            public string name { get; set; } = default!;
        }

        public class Condition
        {
            [JsonPropertyName("text")]
            public string Text { get; set; } = default!;
        }

    }
}
