using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LAB14.Response;

namespace LAB14.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        // Endpoint con autorización general (sin rol específico)
        [Authorize]
        [HttpGet("personas1", Name = "GetPersonas1")]
        public IEnumerable<PersonResponse> GetPersonas1()
        {
            List<PersonResponse> personas = new List<PersonResponse>();

            for (int i = 1; i <= 10; i++)
            {
                PersonResponse persona = new PersonResponse();
                persona.FirstName = "Persona" + i;
                persona.LastName = "Apellido" + i;

                personas.Add(persona);
            }

            return personas;
        }

        // Endpoint con rol correcto (Administrador)
        [Authorize(Policy = "Administrador")]
        [HttpGet("personas2", Name = "GetPersonas2")]
        public IEnumerable<PersonResponse> GetPersonas2()
        {
            List<PersonResponse> personas = new List<PersonResponse>();

            for (int i = 1; i <= 10; i++)
            {
                PersonResponse persona = new PersonResponse();
                persona.FirstName = "Persona" + i;
                persona.LastName = "Apellido" + i;

                personas.Add(persona);
            }

            return personas;
        }

        // Endpoint con rol incorrecto (Vendedor)
        [Authorize(Policy = "Vendedor")]
        [HttpGet("personas3", Name = "GetPersonas3")]
        public IEnumerable<PersonResponse> GetPersonas3()
        {
            List<PersonResponse> personas = new List<PersonResponse>();

            for (int i = 1; i <= 10; i++)
            {
                PersonResponse persona = new PersonResponse();
                persona.FirstName = "Persona" + i;
                persona.LastName = "Apellido" + i;

                personas.Add(persona);
            }

            return personas;
        }
    }
}
