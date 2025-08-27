using Microsoft.AspNetCore.Mvc;
using WebApplication1.models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class carroController : ControllerBase
    {
        private List<carro> carros = new()
        {
            new carro { color = "Azul", placa = "TX145" },
            new carro { color = "Rojo", placa = "TX144" }


        };

        [HttpGet]
        public IEnumerable<carro> GetCarros()
        {
            return carros;
        }

        [HttpPost]
        public ActionResult<carro> CreateCarro(carro carro)
        {
            carros.Add(carro);
            return carro;
        }
    }
}