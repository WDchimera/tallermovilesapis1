using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class userController : ControllerBase
    {
        private List<user> users = new()
        {
            new user { Nombre = "Pablo", Edad = 25, Categoria = "Mayor de edad"},
            new user { Nombre = "Arturo", Edad = 31 ,Categoria = "Mayor de edad"},
            new user { Nombre = "Sofia", Edad = 17 ,Categoria = "Menor de edad"}


        };
        // GET → Listado de usuarios
        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(users);
        }

        // POST → Crear usuario
        [HttpPost("create")]
        public IActionResult CreateUser([FromBody] user newUser)
        {
            if (newUser.Edad < 0)
            {
                return BadRequest("La edad no puede ser negativa.");
            }

            // Determinar categoria segun la edad
            newUser.Categoria = newUser.Edad >= 18 ? "Mayor de edad" : "Menor de edad";

            users.Add(newUser);
            return Ok(newUser);
        }
    }
}

